; Forward chaining with positive confidence coefficients.
(deftemplate fact-info
  (slot id (type SYMBOL))
  (slot text (type STRING))
  (slot observation (allowed-symbols TRUE FALSE))
  (slot default-cf (type FLOAT)))

(deftemplate belief
  (slot id (type SYMBOL))
  (slot cf (type FLOAT))
  (slot depth (type INTEGER)))

(deftemplate fired
  (slot id (type SYMBOL)))

(deftemplate derivation
  (slot rule (type SYMBOL))
  (slot conclusion (type SYMBOL))
  (slot rule-cf (type FLOAT))
  (slot support (type FLOAT))
  (slot combined (type FLOAT))
  (slot depth (type INTEGER))
  (multislot premises))

(deffunction fact-description (?id)
  (bind ?matches (find-fact ((?f fact-info)) (eq ?f:id ?id)))
  (if (= (length$ ?matches) 0) then (return (str-cat ?id)))
  (return (fact-slot-value (nth$ 1 ?matches) text)))

(deffunction observation-info (?id)
  (return (find-fact ((?f fact-info))
    (and (eq ?f:id ?id) (eq ?f:observation TRUE)))))

; Call after reset and before run. A repeated observation replaces its CF.
(deffunction observe (?id ?cf)
  (bind ?info (observation-info ?id))
  (if (or (= (length$ ?info) 0) (not (numberp ?cf))
          (< ?cf 0) (> ?cf 1))
    then
    (printout t "Invalid observation or CF: " ?id crlf)
    (return FALSE))
  (bind ?existing (find-fact ((?b belief)) (eq ?b:id ?id)))
  (if (> (length$ ?existing) 0)
    then (modify (nth$ 1 ?existing) (cf (float ?cf)) (depth 0))
    else (assert (belief (id ?id) (cf (float ?cf)) (depth 0))))
  (return TRUE))

; Called by the RHS of each production. Each rule contributes at most once.
(deffunction derive (?rule ?conclusion ?rule-cf ?premise-cf ?parent-depth $?premises)
  (assert (fired (id ?rule)))
  (bind ?support (* ?premise-cf ?rule-cf))
  (if (<= ?support 0) then (return FALSE))
  (bind ?depth (+ 1 ?parent-depth))
  (bind ?existing (find-fact ((?b belief)) (eq ?b:id ?conclusion)))
  (bind ?combined ?support)
  (if (> (length$ ?existing) 0)
    then
    (bind ?b (nth$ 1 ?existing))
    (bind ?old (fact-slot-value ?b cf))
    (bind ?combined (min 1.0 (+ ?old (* ?support (- 1.0 ?old)))))
    ; Preserve the depth of the first derivation, as in the C# version.
    (bind ?depth (fact-slot-value ?b depth))
    (modify ?b (cf ?combined))
    else
    (assert (belief (id ?conclusion) (cf ?combined) (depth ?depth))))
  (assert (derivation (rule ?rule) (conclusion ?conclusion)
    (rule-cf ?rule-cf) (support ?support) (combined ?combined)
    (depth ?depth) (premises $?premises)))
  (return TRUE))

(deffunction report ()
  (printout t crlf "Объяснение прямого вывода" crlf)
  (do-for-all-facts ((?d derivation)) TRUE
    (printout t "[" ?d:rule "] "
      (implode$ ?d:premises) " => " ?d:conclusion
      " (" (fact-description ?d:conclusion) ")"
      " | CF правила=" (format nil "%.4f" ?d:rule-cf)
      " | поддержка=" (format nil "%.4f" ?d:support)
      " | накоплено=" (format nil "%.4f" ?d:combined) crlf))
  (printout t crlf "Итоги" crlf)
  (do-for-all-facts ((?b belief)) TRUE
    (printout t ?b:id ": " (fact-description ?b:id)
      " — CF=" (format nil "%.4f" ?b:cf) crlf)))

; Parse a comma-separated line such as O01=0.8,O02=1.0.
(deffunction parse-observations (?line)
  (bind ?entries (create$))
  (bind ?rest ?line)
  (while (neq ?rest "") do
    (bind ?comma (str-index "," ?rest))
    (if ?comma
      then
      (bind ?token (sub-string 1 (- ?comma 1) ?rest))
      (bind ?rest (sub-string (+ ?comma 1) (str-length ?rest) ?rest))
      else (bind ?token ?rest) (bind ?rest ""))
    (bind ?eq (str-index "=" ?token))
    (if ?eq
      then
      (bind ?id-text (sub-string 1 (- ?eq 1) ?token))
      (bind ?cf-text (sub-string (+ ?eq 1) (str-length ?token) ?token))
      (bind ?cf-fields (explode$ ?cf-text))
      (if (or (neq (length$ ?cf-fields) 1)
              (not (numberp (nth$ 1 ?cf-fields))))
        then (printout t "Некорректный CF: " ?token crlf) (return FALSE))
      (bind ?cf (nth$ 1 ?cf-fields))
      else
      (bind ?id-text ?token)
      (bind ?cf FALSE))
    (bind ?id-fields (explode$ (upcase ?id-text)))
    (if (neq (length$ ?id-fields) 1)
      then (printout t "Некорректный ID: " ?token crlf) (return FALSE))
    (bind ?id (nth$ 1 ?id-fields))
    (bind ?info (observation-info ?id))
    (if (= (length$ ?info) 0)
      then (printout t "Неизвестное наблюдение: " ?token crlf) (return FALSE))
    (if (eq ?cf FALSE)
      then (bind ?cf (fact-slot-value (nth$ 1 ?info) default-cf)))
    (if (or (< ?cf 0) (> ?cf 1))
      then (printout t "Допустимы O01–O10 и CF от 0 до 1: " ?token crlf)
      (return FALSE))
    (bind ?entries (create$ ?entries ?id (float ?cf))))
  (loop-for-count (?i 1 (div (length$ ?entries) 2))
    (observe (nth$ (- (* ?i 2) 1) ?entries) (nth$ (* ?i 2) ?entries)))
  (return TRUE))

(deffunction main ()
  (reset)
  (printout t "Прямой вывод CLIPS. 50 фактов, 120 правил." crlf)
  (printout t "Введите наблюдения, например O01=0.8,O02=1.0" crlf)
  (printout t "Пустая строка — выход." crlf "Наблюдения: ")
  (bind ?line (readline))
  (if (or (eq ?line EOF) (eq ?line "")) then (return))
  (if (parse-observations ?line)
    then (run) (report)))

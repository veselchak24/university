(deftemplate keyword (slot name))
(deftemplate priority (slot level))

(defrule urgent
  (declare (salience 10))
  (keyword (name ?))
  (not (priority))
  =>
  (assert (priority (level high))))

(defrule normal
  (declare (salience -10))
  (not (priority))
  =>
  (assert (priority (level normal))))

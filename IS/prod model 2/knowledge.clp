; Generated from data/*.tsv. Edit the TSV files and run generate.py.
(deffacts knowledge-catalog
  (fact-info (id O01) (text "Индикатор питания компьютера не загорается") (observation TRUE) (default-cf 1.0))
  (fact-info (id O02) (text "Вентиляторы не вращаются") (observation TRUE) (default-cf 1.0))
  (fact-info (id O03) (text "Нет изображения при запуске") (observation TRUE) (default-cf 1.0))
  (fact-info (id O04) (text "Слышны звуковые сигналы при запуске") (observation TRUE) (default-cf 1.0))
  (fact-info (id O05) (text "Компьютер самопроизвольно выключается или перезагружается") (observation TRUE) (default-cf 1.0))
  (fact-info (id O06) (text "Температура процессора повышена") (observation TRUE) (default-cf 1.0))
  (fact-info (id O07) (text "Система работает заметно медленнее обычного") (observation TRUE) (default-cf 1.0))
  (fact-info (id O08) (text "Сетевое соединение часто пропадает") (observation TRUE) (default-cf 1.0))
  (fact-info (id O09) (text "При работе слышны щелчки жёсткого диска") (observation TRUE) (default-cf 1.0))
  (fact-info (id O10) (text "Появляется синий экран") (observation TRUE) (default-cf 1.0))
  (fact-info (id A01) (text "Питание компьютера нестабильно") (observation FALSE) (default-cf 1.0))
  (fact-info (id A02) (text "Вероятна неисправность блока питания") (observation FALSE) (default-cf 1.0))
  (fact-info (id A03) (text "Есть признаки сбоя запуска или POST") (observation FALSE) (default-cf 1.0))
  (fact-info (id A04) (text "Вероятна проблема вывода изображения") (observation FALSE) (default-cf 1.0))
  (fact-info (id A05) (text "Нужно проверить монитор и кабель") (observation FALSE) (default-cf 1.0))
  (fact-info (id A06) (text "Вероятен перегрев процессора") (observation FALSE) (default-cf 1.0))
  (fact-info (id A07) (text "Недостаточно эффективно охлаждение") (observation FALSE) (default-cf 1.0))
  (fact-info (id A08) (text "Вероятна высокая нагрузка на систему") (observation FALSE) (default-cf 1.0))
  (fact-info (id A09) (text "Есть признаки сбоя сетевого соединения") (observation FALSE) (default-cf 1.0))
  (fact-info (id A10) (text "Возможна деградация накопителя") (observation FALSE) (default-cf 1.0))
  (fact-info (id A11) (text "Возможны ошибки файловой системы") (observation FALSE) (default-cf 1.0))
  (fact-info (id A12) (text "Вероятна нестабильность ОС или драйвера") (observation FALSE) (default-cf 1.0))
  (fact-info (id A13) (text "Возможна ошибка оперативной памяти") (observation FALSE) (default-cf 1.0))
  (fact-info (id A14) (text "Возможен плохой контакт кабеля или модуля") (observation FALSE) (default-cf 1.0))
  (fact-info (id A15) (text "Вероятна программная причина сбоя") (observation FALSE) (default-cf 1.0))
  (fact-info (id B01) (text "Проверить внешний источник питания") (observation FALSE) (default-cf 1.0))
  (fact-info (id B02) (text "Проверить блок питания компьютера") (observation FALSE) (default-cf 1.0))
  (fact-info (id B03) (text "Проверить кабель и монитор") (observation FALSE) (default-cf 1.0))
  (fact-info (id B04) (text "Проверить видеокарту") (observation FALSE) (default-cf 1.0))
  (fact-info (id B05) (text "Проверить оперативную память и контакты модулей") (observation FALSE) (default-cf 1.0))
  (fact-info (id B06) (text "Проверить кулер и систему охлаждения") (observation FALSE) (default-cf 1.0))
  (fact-info (id B07) (text "Проверить фоновые процессы и драйверы") (observation FALSE) (default-cf 1.0))
  (fact-info (id B08) (text "Проверить сетевой адаптер и настройки") (observation FALSE) (default-cf 1.0))
  (fact-info (id B09) (text "Проверить SMART и состояние накопителя") (observation FALSE) (default-cf 1.0))
  (fact-info (id B10) (text "Собрать сведения из журналов и кодов ошибок") (observation FALSE) (default-cf 1.0))
  (fact-info (id C01) (text "Питание: проверить розетку, кабель и блок питания") (observation FALSE) (default-cf 1.0))
  (fact-info (id C02) (text "Изображение: проверить монитор, кабель и видеокарту") (observation FALSE) (default-cf 1.0))
  (fact-info (id C03) (text "Запуск: проверить POST, память и коды ошибок") (observation FALSE) (default-cf 1.0))
  (fact-info (id C04) (text "Охлаждение: проверить кулеры и тепловой режим") (observation FALSE) (default-cf 1.0))
  (fact-info (id C05) (text "Производительность: проверить нагрузку и накопитель") (observation FALSE) (default-cf 1.0))
  (fact-info (id C06) (text "Сеть: проверить адаптер, настройки и журналы") (observation FALSE) (default-cf 1.0))
  (fact-info (id C07) (text "Накопитель: сохранить данные и проверить SMART") (observation FALSE) (default-cf 1.0))
  (fact-info (id C08) (text "Система: проверить память, драйверы и журналы") (observation FALSE) (default-cf 1.0))
  (fact-info (id C09) (text "Осмотр: проверить кабели, питание и охлаждение") (observation FALSE) (default-cf 1.0))
  (fact-info (id C10) (text "Диагностика: сохранить данные и результаты проверок") (observation FALSE) (default-cf 1.0))
  (fact-info (id D01) (text "Рекомендация: начать с безопасной проверки питания") (observation FALSE) (default-cf 1.0))
  (fact-info (id D02) (text "Рекомендация: проверить монитор, кабель и видеокарту") (observation FALSE) (default-cf 1.0))
  (fact-info (id D03) (text "Рекомендация: проверить память и выполнить тест запуска") (observation FALSE) (default-cf 1.0))
  (fact-info (id D04) (text "Рекомендация: проверить охлаждение и нагрузку") (observation FALSE) (default-cf 1.0))
  (fact-info (id D05) (text "Рекомендация: сначала сохранить данные, затем диагностировать систему") (observation FALSE) (default-cf 1.0))
)

; R001: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R001
  (declare (salience 120))
  (belief (id O01) (cf ?c1) (depth ?d1))
  (belief (id O02) (cf ?c2) (depth ?d2))
  (not (fired (id R001)))
  => (derive R001 A01 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O01 O02))

; R002: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R002
  (declare (salience 119))
  (belief (id O01) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R002)))
  => (derive R002 A01 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O01 O05))

; R003: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R003
  (declare (salience 118))
  (belief (id O02) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R003)))
  => (derive R003 A01 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O02 O05))

; R004: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R004
  (declare (salience 117))
  (belief (id O01) (cf ?c1) (depth ?d1))
  (belief (id O02) (cf ?c2) (depth ?d2))
  (not (fired (id R004)))
  => (derive R004 A02 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O01 O02))

; R005: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R005
  (declare (salience 116))
  (belief (id O01) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R005)))
  => (derive R005 A02 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O01 O05))

; R006: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R006
  (declare (salience 115))
  (belief (id O02) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R006)))
  => (derive R006 A02 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O02 O05))

; R007: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R007
  (declare (salience 114))
  (belief (id O03) (cf ?c1) (depth ?d1))
  (belief (id O04) (cf ?c2) (depth ?d2))
  (not (fired (id R007)))
  => (derive R007 A03 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O03 O04))

; R008: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R008
  (declare (salience 113))
  (belief (id O03) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R008)))
  => (derive R008 A03 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O03 O10))

; R009: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R009
  (declare (salience 112))
  (belief (id O04) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R009)))
  => (derive R009 A03 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O04 O10))

; R010: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R010
  (declare (salience 111))
  (belief (id O03) (cf ?c1) (depth ?d1))
  (belief (id O04) (cf ?c2) (depth ?d2))
  (not (fired (id R010)))
  => (derive R010 A04 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O03 O04))

; R011: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R011
  (declare (salience 110))
  (belief (id O03) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R011)))
  => (derive R011 A04 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O03 O10))

; R012: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R012
  (declare (salience 109))
  (belief (id O04) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R012)))
  => (derive R012 A04 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O04 O10))

; R013: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R013
  (declare (salience 108))
  (belief (id O03) (cf ?c1) (depth ?d1))
  (belief (id O01) (cf ?c2) (depth ?d2))
  (not (fired (id R013)))
  => (derive R013 A05 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O03 O01))

; R014: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R014
  (declare (salience 107))
  (belief (id O03) (cf ?c1) (depth ?d1))
  (belief (id O04) (cf ?c2) (depth ?d2))
  (not (fired (id R014)))
  => (derive R014 A05 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O03 O04))

; R015: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R015
  (declare (salience 106))
  (belief (id O04) (cf ?c1) (depth ?d1))
  (belief (id O01) (cf ?c2) (depth ?d2))
  (not (fired (id R015)))
  => (derive R015 A05 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O04 O01))

; R016: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R016
  (declare (salience 105))
  (belief (id O06) (cf ?c1) (depth ?d1))
  (belief (id O07) (cf ?c2) (depth ?d2))
  (not (fired (id R016)))
  => (derive R016 A06 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O06 O07))

; R017: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R017
  (declare (salience 104))
  (belief (id O06) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R017)))
  => (derive R017 A06 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O06 O05))

; R018: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R018
  (declare (salience 103))
  (belief (id O07) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R018)))
  => (derive R018 A06 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O07 O05))

; R019: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R019
  (declare (salience 102))
  (belief (id O06) (cf ?c1) (depth ?d1))
  (belief (id O02) (cf ?c2) (depth ?d2))
  (not (fired (id R019)))
  => (derive R019 A07 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O06 O02))

; R020: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R020
  (declare (salience 101))
  (belief (id O06) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R020)))
  => (derive R020 A07 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O06 O05))

; R021: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R021
  (declare (salience 100))
  (belief (id O02) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R021)))
  => (derive R021 A07 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O02 O05))

; R022: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R022
  (declare (salience 99))
  (belief (id O07) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R022)))
  => (derive R022 A08 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O07 O05))

; R023: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R023
  (declare (salience 98))
  (belief (id O07) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R023)))
  => (derive R023 A08 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O07 O10))

; R024: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R024
  (declare (salience 97))
  (belief (id O05) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R024)))
  => (derive R024 A08 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O05 O10))

; R025: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R025
  (declare (salience 96))
  (belief (id O08) (cf ?c1) (depth ?d1))
  (belief (id O07) (cf ?c2) (depth ?d2))
  (not (fired (id R025)))
  => (derive R025 A09 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O08 O07))

; R026: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R026
  (declare (salience 95))
  (belief (id O08) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R026)))
  => (derive R026 A09 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O08 O10))

; R027: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R027
  (declare (salience 94))
  (belief (id O07) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R027)))
  => (derive R027 A09 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O07 O10))

; R028: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R028
  (declare (salience 93))
  (belief (id O09) (cf ?c1) (depth ?d1))
  (belief (id O07) (cf ?c2) (depth ?d2))
  (not (fired (id R028)))
  => (derive R028 A10 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O09 O07))

; R029: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R029
  (declare (salience 92))
  (belief (id O09) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R029)))
  => (derive R029 A10 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O09 O10))

; R030: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R030
  (declare (salience 91))
  (belief (id O07) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R030)))
  => (derive R030 A10 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O07 O10))

; R031: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R031
  (declare (salience 90))
  (belief (id O09) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R031)))
  => (derive R031 A11 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O09 O10))

; R032: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R032
  (declare (salience 89))
  (belief (id O09) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R032)))
  => (derive R032 A11 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O09 O05))

; R033: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R033
  (declare (salience 88))
  (belief (id O10) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R033)))
  => (derive R033 A11 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O10 O05))

; R034: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R034
  (declare (salience 87))
  (belief (id O10) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R034)))
  => (derive R034 A12 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O10 O05))

; R035: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R035
  (declare (salience 86))
  (belief (id O10) (cf ?c1) (depth ?d1))
  (belief (id O07) (cf ?c2) (depth ?d2))
  (not (fired (id R035)))
  => (derive R035 A12 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O10 O07))

; R036: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R036
  (declare (salience 85))
  (belief (id O05) (cf ?c1) (depth ?d1))
  (belief (id O07) (cf ?c2) (depth ?d2))
  (not (fired (id R036)))
  => (derive R036 A12 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O05 O07))

; R037: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R037
  (declare (salience 84))
  (belief (id O10) (cf ?c1) (depth ?d1))
  (belief (id O04) (cf ?c2) (depth ?d2))
  (not (fired (id R037)))
  => (derive R037 A13 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O10 O04))

; R038: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R038
  (declare (salience 83))
  (belief (id O10) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R038)))
  => (derive R038 A13 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O10 O05))

; R039: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R039
  (declare (salience 82))
  (belief (id O04) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R039)))
  => (derive R039 A13 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O04 O05))

; R040: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R040
  (declare (salience 81))
  (belief (id O01) (cf ?c1) (depth ?d1))
  (belief (id O03) (cf ?c2) (depth ?d2))
  (not (fired (id R040)))
  => (derive R040 A14 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O01 O03))

; R041: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R041
  (declare (salience 80))
  (belief (id O01) (cf ?c1) (depth ?d1))
  (belief (id O02) (cf ?c2) (depth ?d2))
  (not (fired (id R041)))
  => (derive R041 A14 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O01 O02))

; R042: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R042
  (declare (salience 79))
  (belief (id O03) (cf ?c1) (depth ?d1))
  (belief (id O04) (cf ?c2) (depth ?d2))
  (not (fired (id R042)))
  => (derive R042 A14 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O03 O04))

; R043: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R043
  (declare (salience 78))
  (belief (id O07) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R043)))
  => (derive R043 A15 0.9 (min ?c1 ?c2) (max ?d1 ?d2) O07 O10))

; R044: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R044
  (declare (salience 77))
  (belief (id O07) (cf ?c1) (depth ?d1))
  (belief (id O05) (cf ?c2) (depth ?d2))
  (not (fired (id R044)))
  => (derive R044 A15 0.85 (min ?c1 ?c2) (max ?d1 ?d2) O07 O05))

; R045: Сочетание наблюдаемых симптомов поддерживает это направление первичной диагностики.
(defrule R045
  (declare (salience 76))
  (belief (id O05) (cf ?c1) (depth ?d1))
  (belief (id O10) (cf ?c2) (depth ?d2))
  (not (fired (id R045)))
  => (derive R045 A15 0.8 (min ?c1 ?c2) (max ?d1 ?d2) O05 O10))

; R046: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R046
  (declare (salience 75))
  (belief (id A01) (cf ?c1) (depth ?d1))
  (belief (id A14) (cf ?c2) (depth ?d2))
  (not (fired (id R046)))
  => (derive R046 B01 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A01 A14))

; R047: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R047
  (declare (salience 74))
  (belief (id A02) (cf ?c1) (depth ?d1))
  (belief (id A14) (cf ?c2) (depth ?d2))
  (not (fired (id R047)))
  => (derive R047 B01 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A02 A14))

; R048: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R048
  (declare (salience 73))
  (belief (id A01) (cf ?c1) (depth ?d1))
  (belief (id A02) (cf ?c2) (depth ?d2))
  (not (fired (id R048)))
  => (derive R048 B01 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A01 A02))

; R049: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R049
  (declare (salience 72))
  (belief (id A01) (cf ?c1) (depth ?d1))
  (belief (id A02) (cf ?c2) (depth ?d2))
  (not (fired (id R049)))
  => (derive R049 B02 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A01 A02))

; R050: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R050
  (declare (salience 71))
  (belief (id A02) (cf ?c1) (depth ?d1))
  (belief (id A03) (cf ?c2) (depth ?d2))
  (not (fired (id R050)))
  => (derive R050 B02 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A02 A03))

; R051: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R051
  (declare (salience 70))
  (belief (id A01) (cf ?c1) (depth ?d1))
  (belief (id A03) (cf ?c2) (depth ?d2))
  (not (fired (id R051)))
  => (derive R051 B02 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A01 A03))

; R052: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R052
  (declare (salience 69))
  (belief (id A04) (cf ?c1) (depth ?d1))
  (belief (id A05) (cf ?c2) (depth ?d2))
  (not (fired (id R052)))
  => (derive R052 B03 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A04 A05))

; R053: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R053
  (declare (salience 68))
  (belief (id A03) (cf ?c1) (depth ?d1))
  (belief (id A14) (cf ?c2) (depth ?d2))
  (not (fired (id R053)))
  => (derive R053 B03 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A03 A14))

; R054: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R054
  (declare (salience 67))
  (belief (id A04) (cf ?c1) (depth ?d1))
  (belief (id A14) (cf ?c2) (depth ?d2))
  (not (fired (id R054)))
  => (derive R054 B03 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A04 A14))

; R055: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R055
  (declare (salience 66))
  (belief (id A04) (cf ?c1) (depth ?d1))
  (belief (id A05) (cf ?c2) (depth ?d2))
  (not (fired (id R055)))
  => (derive R055 B04 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A04 A05))

; R056: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R056
  (declare (salience 65))
  (belief (id A04) (cf ?c1) (depth ?d1))
  (belief (id A03) (cf ?c2) (depth ?d2))
  (not (fired (id R056)))
  => (derive R056 B04 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A04 A03))

; R057: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R057
  (declare (salience 64))
  (belief (id A05) (cf ?c1) (depth ?d1))
  (belief (id A03) (cf ?c2) (depth ?d2))
  (not (fired (id R057)))
  => (derive R057 B04 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A05 A03))

; R058: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R058
  (declare (salience 63))
  (belief (id A13) (cf ?c1) (depth ?d1))
  (belief (id A03) (cf ?c2) (depth ?d2))
  (not (fired (id R058)))
  => (derive R058 B05 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A13 A03))

; R059: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R059
  (declare (salience 62))
  (belief (id A13) (cf ?c1) (depth ?d1))
  (belief (id A12) (cf ?c2) (depth ?d2))
  (not (fired (id R059)))
  => (derive R059 B05 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A13 A12))

; R060: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R060
  (declare (salience 61))
  (belief (id A03) (cf ?c1) (depth ?d1))
  (belief (id A12) (cf ?c2) (depth ?d2))
  (not (fired (id R060)))
  => (derive R060 B05 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A03 A12))

; R061: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R061
  (declare (salience 60))
  (belief (id A06) (cf ?c1) (depth ?d1))
  (belief (id A07) (cf ?c2) (depth ?d2))
  (not (fired (id R061)))
  => (derive R061 B06 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A06 A07))

; R062: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R062
  (declare (salience 59))
  (belief (id A06) (cf ?c1) (depth ?d1))
  (belief (id A02) (cf ?c2) (depth ?d2))
  (not (fired (id R062)))
  => (derive R062 B06 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A06 A02))

; R063: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R063
  (declare (salience 58))
  (belief (id A07) (cf ?c1) (depth ?d1))
  (belief (id A02) (cf ?c2) (depth ?d2))
  (not (fired (id R063)))
  => (derive R063 B06 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A07 A02))

; R064: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R064
  (declare (salience 57))
  (belief (id A08) (cf ?c1) (depth ?d1))
  (belief (id A12) (cf ?c2) (depth ?d2))
  (not (fired (id R064)))
  => (derive R064 B07 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A08 A12))

; R065: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R065
  (declare (salience 56))
  (belief (id A15) (cf ?c1) (depth ?d1))
  (belief (id A12) (cf ?c2) (depth ?d2))
  (not (fired (id R065)))
  => (derive R065 B07 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A15 A12))

; R066: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R066
  (declare (salience 55))
  (belief (id A08) (cf ?c1) (depth ?d1))
  (belief (id A15) (cf ?c2) (depth ?d2))
  (not (fired (id R066)))
  => (derive R066 B07 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A08 A15))

; R067: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R067
  (declare (salience 54))
  (belief (id A09) (cf ?c1) (depth ?d1))
  (belief (id A15) (cf ?c2) (depth ?d2))
  (not (fired (id R067)))
  => (derive R067 B08 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A09 A15))

; R068: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R068
  (declare (salience 53))
  (belief (id A09) (cf ?c1) (depth ?d1))
  (belief (id A12) (cf ?c2) (depth ?d2))
  (not (fired (id R068)))
  => (derive R068 B08 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A09 A12))

; R069: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R069
  (declare (salience 52))
  (belief (id A08) (cf ?c1) (depth ?d1))
  (belief (id A09) (cf ?c2) (depth ?d2))
  (not (fired (id R069)))
  => (derive R069 B08 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A08 A09))

; R070: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R070
  (declare (salience 51))
  (belief (id A10) (cf ?c1) (depth ?d1))
  (belief (id A11) (cf ?c2) (depth ?d2))
  (not (fired (id R070)))
  => (derive R070 B09 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A10 A11))

; R071: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R071
  (declare (salience 50))
  (belief (id A10) (cf ?c1) (depth ?d1))
  (belief (id A12) (cf ?c2) (depth ?d2))
  (not (fired (id R071)))
  => (derive R071 B09 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A10 A12))

; R072: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R072
  (declare (salience 49))
  (belief (id A11) (cf ?c1) (depth ?d1))
  (belief (id A12) (cf ?c2) (depth ?d2))
  (not (fired (id R072)))
  => (derive R072 B09 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A11 A12))

; R073: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R073
  (declare (salience 48))
  (belief (id A03) (cf ?c1) (depth ?d1))
  (belief (id A12) (cf ?c2) (depth ?d2))
  (not (fired (id R073)))
  => (derive R073 B10 0.9 (min ?c1 ?c2) (max ?d1 ?d2) A03 A12))

; R074: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R074
  (declare (salience 47))
  (belief (id A10) (cf ?c1) (depth ?d1))
  (belief (id A12) (cf ?c2) (depth ?d2))
  (not (fired (id R074)))
  => (derive R074 B10 0.85 (min ?c1 ?c2) (max ?d1 ?d2) A10 A12))

; R075: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R075
  (declare (salience 46))
  (belief (id A03) (cf ?c1) (depth ?d1))
  (belief (id A10) (cf ?c2) (depth ?d2))
  (not (fired (id R075)))
  => (derive R075 B10 0.8 (min ?c1 ?c2) (max ?d1 ?d2) A03 A10))

; R076: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R076
  (declare (salience 45))
  (belief (id B01) (cf ?c1) (depth ?d1))
  (belief (id B02) (cf ?c2) (depth ?d2))
  (not (fired (id R076)))
  => (derive R076 C01 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B01 B02))

; R077: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R077
  (declare (salience 44))
  (belief (id B01) (cf ?c1) (depth ?d1))
  (belief (id B03) (cf ?c2) (depth ?d2))
  (not (fired (id R077)))
  => (derive R077 C01 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B01 B03))

; R078: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R078
  (declare (salience 43))
  (belief (id B02) (cf ?c1) (depth ?d1))
  (belief (id B03) (cf ?c2) (depth ?d2))
  (not (fired (id R078)))
  => (derive R078 C01 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B02 B03))

; R079: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R079
  (declare (salience 42))
  (belief (id B03) (cf ?c1) (depth ?d1))
  (belief (id B04) (cf ?c2) (depth ?d2))
  (not (fired (id R079)))
  => (derive R079 C02 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B03 B04))

; R080: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R080
  (declare (salience 41))
  (belief (id B03) (cf ?c1) (depth ?d1))
  (belief (id B05) (cf ?c2) (depth ?d2))
  (not (fired (id R080)))
  => (derive R080 C02 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B03 B05))

; R081: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R081
  (declare (salience 40))
  (belief (id B04) (cf ?c1) (depth ?d1))
  (belief (id B05) (cf ?c2) (depth ?d2))
  (not (fired (id R081)))
  => (derive R081 C02 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B04 B05))

; R082: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R082
  (declare (salience 39))
  (belief (id B04) (cf ?c1) (depth ?d1))
  (belief (id B05) (cf ?c2) (depth ?d2))
  (not (fired (id R082)))
  => (derive R082 C03 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B04 B05))

; R083: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R083
  (declare (salience 38))
  (belief (id B04) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R083)))
  => (derive R083 C03 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B04 B10))

; R084: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R084
  (declare (salience 37))
  (belief (id B05) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R084)))
  => (derive R084 C03 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B05 B10))

; R085: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R085
  (declare (salience 36))
  (belief (id B06) (cf ?c1) (depth ?d1))
  (belief (id B07) (cf ?c2) (depth ?d2))
  (not (fired (id R085)))
  => (derive R085 C04 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B06 B07))

; R086: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R086
  (declare (salience 35))
  (belief (id B06) (cf ?c1) (depth ?d1))
  (belief (id B02) (cf ?c2) (depth ?d2))
  (not (fired (id R086)))
  => (derive R086 C04 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B06 B02))

; R087: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R087
  (declare (salience 34))
  (belief (id B07) (cf ?c1) (depth ?d1))
  (belief (id B02) (cf ?c2) (depth ?d2))
  (not (fired (id R087)))
  => (derive R087 C04 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B07 B02))

; R088: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R088
  (declare (salience 33))
  (belief (id B07) (cf ?c1) (depth ?d1))
  (belief (id B09) (cf ?c2) (depth ?d2))
  (not (fired (id R088)))
  => (derive R088 C05 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B07 B09))

; R089: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R089
  (declare (salience 32))
  (belief (id B07) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R089)))
  => (derive R089 C05 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B07 B10))

; R090: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R090
  (declare (salience 31))
  (belief (id B09) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R090)))
  => (derive R090 C05 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B09 B10))

; R091: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R091
  (declare (salience 30))
  (belief (id B08) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R091)))
  => (derive R091 C06 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B08 B10))

; R092: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R092
  (declare (salience 29))
  (belief (id B08) (cf ?c1) (depth ?d1))
  (belief (id B03) (cf ?c2) (depth ?d2))
  (not (fired (id R092)))
  => (derive R092 C06 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B08 B03))

; R093: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R093
  (declare (salience 28))
  (belief (id B10) (cf ?c1) (depth ?d1))
  (belief (id B03) (cf ?c2) (depth ?d2))
  (not (fired (id R093)))
  => (derive R093 C06 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B10 B03))

; R094: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R094
  (declare (salience 27))
  (belief (id B09) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R094)))
  => (derive R094 C07 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B09 B10))

; R095: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R095
  (declare (salience 26))
  (belief (id B09) (cf ?c1) (depth ?d1))
  (belief (id B05) (cf ?c2) (depth ?d2))
  (not (fired (id R095)))
  => (derive R095 C07 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B09 B05))

; R096: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R096
  (declare (salience 25))
  (belief (id B10) (cf ?c1) (depth ?d1))
  (belief (id B05) (cf ?c2) (depth ?d2))
  (not (fired (id R096)))
  => (derive R096 C07 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B10 B05))

; R097: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R097
  (declare (salience 24))
  (belief (id B05) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R097)))
  => (derive R097 C08 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B05 B10))

; R098: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R098
  (declare (salience 23))
  (belief (id B05) (cf ?c1) (depth ?d1))
  (belief (id B07) (cf ?c2) (depth ?d2))
  (not (fired (id R098)))
  => (derive R098 C08 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B05 B07))

; R099: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R099
  (declare (salience 22))
  (belief (id B07) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R099)))
  => (derive R099 C08 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B07 B10))

; R100: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R100
  (declare (salience 21))
  (belief (id B01) (cf ?c1) (depth ?d1))
  (belief (id B03) (cf ?c2) (depth ?d2))
  (not (fired (id R100)))
  => (derive R100 C09 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B01 B03))

; R101: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R101
  (declare (salience 20))
  (belief (id B01) (cf ?c1) (depth ?d1))
  (belief (id B06) (cf ?c2) (depth ?d2))
  (not (fired (id R101)))
  => (derive R101 C09 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B01 B06))

; R102: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R102
  (declare (salience 19))
  (belief (id B03) (cf ?c1) (depth ?d1))
  (belief (id B06) (cf ?c2) (depth ?d2))
  (not (fired (id R102)))
  => (derive R102 C09 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B03 B06))

; R103: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R103
  (declare (salience 18))
  (belief (id B09) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R103)))
  => (derive R103 C10 0.9 (min ?c1 ?c2) (max ?d1 ?d2) B09 B10))

; R104: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R104
  (declare (salience 17))
  (belief (id B05) (cf ?c1) (depth ?d1))
  (belief (id B10) (cf ?c2) (depth ?d2))
  (not (fired (id R104)))
  => (derive R104 C10 0.85 (min ?c1 ?c2) (max ?d1 ?d2) B05 B10))

; R105: Результаты связанных проверок подсказывают следующий диагностический шаг.
(defrule R105
  (declare (salience 16))
  (belief (id B05) (cf ?c1) (depth ?d1))
  (belief (id B09) (cf ?c2) (depth ?d2))
  (not (fired (id R105)))
  => (derive R105 C10 0.8 (min ?c1 ?c2) (max ?d1 ?d2) B05 B09))

; R106: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R106
  (declare (salience 15))
  (belief (id C01) (cf ?c1) (depth ?d1))
  (belief (id C09) (cf ?c2) (depth ?d2))
  (not (fired (id R106)))
  => (derive R106 D01 0.9 (min ?c1 ?c2) (max ?d1 ?d2) C01 C09))

; R107: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R107
  (declare (salience 14))
  (belief (id C01) (cf ?c1) (depth ?d1))
  (belief (id C04) (cf ?c2) (depth ?d2))
  (not (fired (id R107)))
  => (derive R107 D01 0.85 (min ?c1 ?c2) (max ?d1 ?d2) C01 C04))

; R108: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R108
  (declare (salience 13))
  (belief (id C09) (cf ?c1) (depth ?d1))
  (belief (id C04) (cf ?c2) (depth ?d2))
  (not (fired (id R108)))
  => (derive R108 D01 0.8 (min ?c1 ?c2) (max ?d1 ?d2) C09 C04))

; R109: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R109
  (declare (salience 12))
  (belief (id C02) (cf ?c1) (depth ?d1))
  (belief (id C03) (cf ?c2) (depth ?d2))
  (not (fired (id R109)))
  => (derive R109 D02 0.9 (min ?c1 ?c2) (max ?d1 ?d2) C02 C03))

; R110: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R110
  (declare (salience 11))
  (belief (id C02) (cf ?c1) (depth ?d1))
  (belief (id C09) (cf ?c2) (depth ?d2))
  (not (fired (id R110)))
  => (derive R110 D02 0.85 (min ?c1 ?c2) (max ?d1 ?d2) C02 C09))

; R111: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R111
  (declare (salience 10))
  (belief (id C03) (cf ?c1) (depth ?d1))
  (belief (id C09) (cf ?c2) (depth ?d2))
  (not (fired (id R111)))
  => (derive R111 D02 0.8 (min ?c1 ?c2) (max ?d1 ?d2) C03 C09))

; R112: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R112
  (declare (salience 9))
  (belief (id C03) (cf ?c1) (depth ?d1))
  (belief (id C08) (cf ?c2) (depth ?d2))
  (not (fired (id R112)))
  => (derive R112 D03 0.9 (min ?c1 ?c2) (max ?d1 ?d2) C03 C08))

; R113: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R113
  (declare (salience 8))
  (belief (id C03) (cf ?c1) (depth ?d1))
  (belief (id C10) (cf ?c2) (depth ?d2))
  (not (fired (id R113)))
  => (derive R113 D03 0.85 (min ?c1 ?c2) (max ?d1 ?d2) C03 C10))

; R114: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R114
  (declare (salience 7))
  (belief (id C08) (cf ?c1) (depth ?d1))
  (belief (id C10) (cf ?c2) (depth ?d2))
  (not (fired (id R114)))
  => (derive R114 D03 0.8 (min ?c1 ?c2) (max ?d1 ?d2) C08 C10))

; R115: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R115
  (declare (salience 6))
  (belief (id C04) (cf ?c1) (depth ?d1))
  (belief (id C05) (cf ?c2) (depth ?d2))
  (not (fired (id R115)))
  => (derive R115 D04 0.9 (min ?c1 ?c2) (max ?d1 ?d2) C04 C05))

; R116: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R116
  (declare (salience 5))
  (belief (id C04) (cf ?c1) (depth ?d1))
  (belief (id C09) (cf ?c2) (depth ?d2))
  (not (fired (id R116)))
  => (derive R116 D04 0.85 (min ?c1 ?c2) (max ?d1 ?d2) C04 C09))

; R117: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R117
  (declare (salience 4))
  (belief (id C05) (cf ?c1) (depth ?d1))
  (belief (id C09) (cf ?c2) (depth ?d2))
  (not (fired (id R117)))
  => (derive R117 D04 0.8 (min ?c1 ?c2) (max ?d1 ?d2) C05 C09))

; R118: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R118
  (declare (salience 3))
  (belief (id C06) (cf ?c1) (depth ?d1))
  (belief (id C07) (cf ?c2) (depth ?d2))
  (not (fired (id R118)))
  => (derive R118 D05 0.9 (min ?c1 ?c2) (max ?d1 ?d2) C06 C07))

; R119: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R119
  (declare (salience 2))
  (belief (id C06) (cf ?c1) (depth ?d1))
  (belief (id C08) (cf ?c2) (depth ?d2))
  (not (fired (id R119)))
  => (derive R119 D05 0.85 (min ?c1 ?c2) (max ?d1 ?d2) C06 C08))

; R120: Сводные результаты нескольких этапов позволяют сформировать рекомендацию.
(defrule R120
  (declare (salience 1))
  (belief (id C07) (cf ?c1) (depth ?d1))
  (belief (id C08) (cf ?c2) (depth ?d2))
  (not (fired (id R120)))
  => (derive R120 D05 0.8 (min ?c1 ?c2) (max ?d1 ?d2) C07 C08))

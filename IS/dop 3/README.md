# Дополнительное задание 3

Исходное условие сохранено в `task.md`. Первое задание реализовано в `uni_agent/server.py`, второе — в `uni_agent/pipeline.py` и материалах `deploy/`. Краткий отчёт находится в `REPORT.md`.

Альтернативный финальный проект с приватным ботом баллов описан в [GRADES.md](GRADES.md). Его зависимости устанавливаются из `requirements-grades.txt`.

## Подготовка

Рекомендуется Python 3.12. Команды Windows PowerShell выполняются из папки `dop 3`.

```powershell
py -3.12 -m venv .venv
& .\.venv\Scripts\python.exe -m pip install -r requirements.txt
& .\.venv\Scripts\python.exe -m pip install -r requirements-clips.txt
& .\.venv\Scripts\python.exe -m unittest discover -s tests -v
& .\.venv\Scripts\python.exe -m uni_agent.probe
& .\.venv\Scripts\python.exe -m uni_agent.pipeline demo --clips
```

Вторая установка нужна только для бонуса CLIPS. Без неё уберите `--clips`. `.venv` создаётся заново на каждом компьютере. Активация окружения не требуется.

## Настройка сервисов

Скопируйте `.env.example` в `.env`. Заполните токен бота от BotFather и числовые ID разрешённых чатов. ID можно узнать из `getUpdates` бота после сообщения боту. На время получения ID используйте отдельный локальный запрос к Bot API, не публикуйте токен и не запускайте два потребителя одновременно. Используйте отдельного учебного бота без webhook. Добавьте разрешённые адреса в `MAIL_ALLOWED_RECIPIENTS`. Секреты не включайте в архив или Git.

Скопируйте `mail.example.toml` в `mail.local.toml` и заполните `password` паролем приложения Яндекса. Адрес `aanopka@sfedu.ru` и серверы IMAP/SMTP уже указаны. Можно выбрать другой файл переменной `MAIL_CONFIG_FILE`. Локальный конфиг исключён из Git и архива.

По умолчанию отправка выключена. Включайте `ALLOW_SEND=true` только для согласованного тестового адресата. Сервер читает `.env` рядом с проектом при запуске. Переменные окружения имеют приоритет.

## MCP и Hermes CLI

`uni_agent.probe` проверяет инициализацию MCP и выводит список инструментов. Для ручной интеграции с Hermes CLI добавьте в `~/.hermes/config.yaml` блок из `deploy/hermes-config.example.yaml`, заменив оба пути абсолютными путями к Python из `.venv` и `serve.py`. Если `mcp_servers` уже существует, добавьте только вложенную запись `university`. На Windows используйте путь вида `P:/University/IS/dop 3/.venv/Scripts/python.exe` и соответствующий путь к `serve.py`.

Запустите `hermes` и используйте запросы из `deploy/hermes-prompts.md`. Там показаны чтение Telegram, отправка после подтверждения и чтение почты. Модель для Hermes настраивается отдельно через `hermes model`. Hermes Desktop не требуется. Схема конфигурации описана в [документации MCP Hermes](https://setup-hermes.com/docs/user-guide-features-mcp).

## Финальный сценарий

Пример задачи — сводка сообщений учебной команды. V1 выводит исходный текст, V2 создаёт краткое содержание моделью Ollama, V3 добавляет приоритет по правилам CLIPS. В живом режиме сообщения поступают через собственный MCP-сервер. Отправка отчёта в тот же чат включается отдельно.

Установите Ollama на машине с доступной памятью и загрузите выбранную модель, например `ollama pull qwen2.5:3b`. Запустите сервер Ollama и укажите `OLLAMA_MODEL=qwen2.5:3b` в `.env`. При необходимости измените `OLLAMA_URL`. Модель загружается отдельно от Python-зависимостей.

```powershell
& .\.venv\Scripts\python.exe -m uni_agent.pipeline demo --model --clips
& .\.venv\Scripts\python.exe -m uni_agent.pipeline live --clips
# После проверки адресата и установки ALLOW_SEND=true
& .\.venv\Scripts\python.exe -m uni_agent.pipeline live --deliver --clips
```

`demo` работает на фиксированном примере. Без `--model` вызова модели нет. `live` без `--deliver` показывает отчёты и не сохраняет offset. При доставке offset сохраняется в `.state/telegram.json` после отправки. При аварии между отправкой и записью возможен повтор. Для одного бота запускайте один потребитель. Сообщения из других чатов и нетекстовые обновления пропускаются при продвижении offset. История Telegram ограничена сроком хранения обновлений.

Автономный сценарий вызывает Ollama напрямую через HTTP. В сценарии Hermes из `deploy/hermes-prompts.md` выбор MCP-инструментов и составление отчёта выполняет сам агент. Оба используют один сервер. Текст сообщений рассматривается как недоверенные данные, модель не управляет адресатом автоматической отправки.

## Перенос на Linux или WSL

Для готового архива запустите `.venv/bin/python package.py` на Linux или `& .\.venv\Scripts\python.exe package.py` на Windows. Результат находится в `outputs/uni-agent.zip`. Архив содержит исходники и пример конфигурации, исключает `.venv`, `.env` и `.state`.

Скопируйте исходники, `requirements*.txt`, `rules/`, `deploy/` и документацию в `/opt/uni-agent` или другой каталог. Не переносите `.venv`, `.env` и `.state` вместе с исходниками. Создайте `.env` на целевой машине и перенесите секреты защищённым способом. Для продолжения существующего бота отдельно перенесите `.state` после остановки старого потребителя.

```bash
cd /opt/uni-agent
python3.12 -m venv .venv
.venv/bin/python -m pip install -r requirements-clips.txt
cp .env.example .env
cp mail.example.toml mail.local.toml
chmod 600 .env
chmod 600 mail.local.toml
.venv/bin/python -m unittest discover -s tests -v
.venv/bin/python -m uni_agent.probe
```

Настройте `.env`, Ollama и Hermes CLI на сервере. Для периодической автоматизации предусмотрены `deploy/uni-report.service` и `deploy/uni-report.timer`. В примерах указан `/opt/uni-agent` и пользователь `uni-agent`. Создайте этого пользователя или замените `User=` на существующего пользователя. Предоставьте ему доступ на чтение проекта и `.env`, а также запись в `.state`. При другом расположении исправьте пути. Перед включением таймера проверьте ручной запуск `live --deliver --clips` от этого пользователя.

```bash
sudo cp deploy/uni-report.service deploy/uni-report.timer /etc/systemd/system/
sudo systemctl daemon-reload
sudo systemctl enable --now uni-report.timer
systemctl list-timers uni-report.timer
```

Таймер запускает Python-оркестратор. Для демонстрации Hermes на сервере отдельно подключите MCP по примеру конфигурации и выполните запросы из `deploy/hermes-prompts.md`. В WSL для таймера нужен работающий systemd. Без него запускайте `live` вручную или через планировщик ОС.

Для запуска самого Hermes в режиме отчёта используйте

```bash
.venv/bin/python -m uni_agent.hermes_report
```

Этот сценарий запускает Hermes CLI, который должен прочитать Telegram через настроенный MCP и составить отчёт. Команда не запрашивает отправку. Для запуска по расписанию есть `deploy/hermes-report.service`. Его можно указать в отдельном таймере systemd по образцу `uni-report.timer`. Укажите в сервисе абсолютный путь к `hermes` в `PATH`, если он недоступен systemd, и запускайте сервис от пользователя с настроенным Hermes. Отчёт попадает в журнал сервиса. Сценарий повторно читает последние неподтверждённые обновления и не ведёт собственный offset. Не запускайте его одновременно с доставляющим оркестратором для одного бота. Для режима только чтения рекомендуется запретить отправку в конфигурации MCP Hermes через `tools.include` со значением `[telegram_get_updates]` и отключить ненужные инструменты агента.

## Проверки и ограничения

Автотесты проверяют фильтрацию Telegram, ограничения отправки, состояние, обработку ответа модели с подменённым HTTP и правила CLIPS при установленном пакете. `probe` проверяет реальный локальный MCP-сеанс. Доступ к Telegram, почте, Ollama и Hermes требует отдельной проверки с вашими настройками. Автоматический сценарий рассчитан на текстовые сообщения, HTML-письма без текстовой части не извлекаются.

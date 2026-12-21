import requests
import json
import gradio as gr

from api import API_KEY

DEFAULT_SYSTEM_PROMPT = (
    "Ты — полезный русскоязычный ассистент. Отвечай ясно и по делу"
)

API_URL = "http://127.0.0.1:8888/v1/chat/completions"
MODEL_NAME = "Qwen/Qwen2.5-7B-Instruct-GGUF"
REQUEST_TIMEOUT = 120

def ask_llm(
    messages: list[dict[str, str]],
) -> str:
    payload = {
        "model": MODEL_NAME,
        "messages": messages,
        "temperature": 0.7,
        "max_tokens": 512,
    }
    print(
        json.dumps(messages, ensure_ascii=False, indent=2),
        flush=True,
    )

    response = requests.post(
        API_URL,
        json=payload,
        headers={"Authorization": f"Bearer {API_KEY}"} if API_KEY else None,
        timeout=REQUEST_TIMEOUT,
    )
    if response.status_code == 401:
        raise PermissionError(
            "Unsloth отклонил API-ключ (401)"
        )
    response.raise_for_status()

    data = response.json()
    try:
        answer = data["choices"][0]["message"]["content"]
    except (IndexError, KeyError, TypeError) as error:
        raise ValueError(
            "API вернул ответ без поля choices[0].message.content"
        ) from error

    if not isinstance(answer, str):
        raise ValueError("API вернул ответ, в котором content не является строкой")

    return answer

def chat(
    message: str,
    history: list[dict[str, str]],
    system_prompt: str,
) -> tuple[str, list[dict[str, str]], list[dict[str, str]]]:
    message = (message or "").strip()
    next_history = list(history or [])
    if not message:
        return "", next_history, next_history

    next_history.append({"role": "user", "content": message})
    messages = [
        {"role": "system", "content": (system_prompt or "").strip()},
        *next_history,
    ]
    answer = ask_llm(messages)
    next_history.append({"role": "assistant", "content": answer})

    return "", next_history, next_history


def clear_history() -> tuple[list[dict[str, str]], list[dict[str, str]]]:
    return [], []


with gr.Blocks(title="Локальный AI-чат") as demo:
    gr.Markdown("## Локальный AI-чат")
    history_state = gr.State([])
    chatbot = gr.Chatbot(
        label="История диалога",
        height=350,
    )
    system_prompt = gr.Textbox(
        label="Системная инструкция",
        value=DEFAULT_SYSTEM_PROMPT,
        lines=3,
    )

    with gr.Row():
        message_input = gr.Textbox(
            label="Сообщение",
            placeholder="Введите сообщение и нажмите Enter",
            lines=2,
            scale=4,
        )
        send_button = gr.Button("Отправить", variant="primary")
        clear_button = gr.Button("Очистить диалог")

    callback_inputs = [
        message_input,
        history_state,
        system_prompt,
    ]
    callback_outputs = [message_input, chatbot, history_state]

    send_button.click(
        fn=chat,
        inputs=callback_inputs,
        outputs=callback_outputs,
    )
    message_input.submit(
        fn=chat,
        inputs=callback_inputs,
        outputs=callback_outputs,
    )
    clear_button.click(
        fn=clear_history,
        inputs=None,
        outputs=[chatbot, history_state],
    )


if __name__ == "__main__":
    demo.launch()

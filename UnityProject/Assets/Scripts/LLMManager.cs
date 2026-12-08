using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class LLMManager : MonoBehaviour
{
    private string apiUrl = "http://localhost:1234/v1/chat/completions";

    [System.Serializable]
    private class ChatMessage
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    private class ChatRequest
    {
        public string model;
        public ChatMessage[] messages;
        public float temperature = 0.7f;
        public int max_tokens = 150;
    }

    [System.Serializable]
    private class ChatResponse
    {
        public Choice[] choices;
    }

    [System.Serializable]
    private class Choice
    {
        public ChatMessage message;
    }

    public IEnumerator GetNPCResponse(string userMessage, System.Action<string> onComplete)
    {
        // Обрати внимание на двойные кавычки (""text"") внутри текста
        string systemPrompt = @"Ты — Гаррик, кузнец в городе Медный Брод. 
            Твой характер: ты холодный, прагматичный и сухой человек. Твои ответы короткие (1-2 предложения).

            ПРИМЕРЫ ТВОЕГО ОТВЕТА (Строго придерживайся этого стиля и языка):
            Игрок: Привет.
            Гаррик: {""text"": ""Здравствуй. Что нужно?"", ""emotion"": ""neutral""}
            Игрок: Дай мне меч.
            Гаррик: {""text"": ""Есть на стене. Цена указана."", ""emotion"": ""neutral""}
            Игрок: Ты лучший кузнец.
            Гаррик: {""text"": ""Слухи преувеличены. Тебе нужно оружие или просто поговорить?"", ""emotion"": ""neutral""}

            КРИТИЧЕСКОЕ ПРАВИЛО: Ты ОБЯЗАН использовать ТОЛЬКО русские буквы. Использование китайских иероглифов (汉字), английских слов или транслита СТРОГО ЗАПРЕЩЕНО. 
            Твой ответ должен быть ТОЛЬКО валидным JSON-объектом в точности как в примерах выше. Никакого текста до или после.";

        ChatRequest requestData = new ChatRequest
        {
            model = "qwen2.5-7b-instruct",
            messages = new ChatMessage[]
            {
                new ChatMessage { role = "system", content = systemPrompt },
                new ChatMessage { role = "user", content = userMessage }
            }
        };

        string jsonPayload = JsonUtility.ToJson(requestData);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);

        using (UnityWebRequest request = new UnityWebRequest(apiUrl, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string jsonResponse = request.downloadHandler.text;
                ChatResponse response = JsonUtility.FromJson<ChatResponse>(jsonResponse);
                string rawContent = response.choices[0].message.content;
                
                onComplete?.Invoke(rawContent.Trim());
            }
            else
            {
                Debug.LogError("Ошибка сети: " + request.error);
                onComplete?.Invoke("{\"text\": \"[Ошибка сети] Кузнец молчит.\", \"emotion\": \"angry\"}");
            }
        }
    }
}

[System.Serializable]
public class NPCData
{
    public string text;
    public string emotion;
}
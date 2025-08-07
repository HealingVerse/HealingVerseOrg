using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections.Generic;

public class NLPManager : MonoBehaviour
{
    private string apiUrl = "https://api.openai.com/v1/chat/completions";
    private string apiKey;

    private void Awake()
    {
        APIKey apiKeyManager = new APIKey();
        apiKey = apiKeyManager.GetGPTKey();
    }

    public void SendMessageToGPT(string sttMessage, System.Action<string> onResponse)
    {
        StartCoroutine(SendGPTRequest(sttMessage, onResponse));
    }

    private IEnumerator SendGPTRequest(string userMessage, System.Action<string> callback)
    {
        ChatRequest chatRequest = new ChatRequest
        {
            model = "gpt-4-turbo", 
            messages = new List<RequestMessage>
            {
                new RequestMessage { role = "user", content = userMessage }
            }
        };

        string jsonData = JsonConvert.SerializeObject(chatRequest);

        UnityWebRequest request = new UnityWebRequest(apiUrl, "POST");
        byte[] payload = Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(payload);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + apiKey);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string rawJson = request.downloadHandler.text;
            string parsedResponse = ResponseParse(rawJson);
            callback?.Invoke(parsedResponse);
        }
        else
        {
            Debug.LogError("[GPT] API Error: " + request.error);
            callback?.Invoke("API 호출 실패");
        }
    }

    private string ResponseParse(string json)
    {
        try
        {
            ChatResponse response = JsonConvert.DeserializeObject<ChatResponse>(json);
            return response.choices[0].message.content;
        }
        catch
        {
            return "응답 파싱 실패";
        }
    }
}

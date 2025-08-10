using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class NLPManager : MonoBehaviour
{
    private string apiUrl = "https://api.openai.com/v1/chat/completions";
    private string apiKey;
    private string gptSetting;
    private List<RequestMessage> conversationHistory = new List<RequestMessage>();
    public PlayerDataTest PlayerDataTest;
    private string parsedResponse;
    public AITTS tts;

    void Awake()
    {
        APIKey apiKeyManager = new APIKey();
        apiKey = apiKeyManager.GetGPTKey();
    }

    public void StartNlp()
    {
        gptSetting = "\"너는 따뜻하고 공감 능력이 뛰어난 정신건강 상담사야. " +
            "\\r\\n지금부터 VR 환경에서 " + PlayerDataTest.GetUserId() + "라는 사용자의 번아웃 증상을 상담하게 될 거야." +
            "\\r\\n우리들은 설문을 통해 이사람의 번아웃 수치를 측정했고 정서적 소진(EE) : 3.71점 이상, 냉소(CY) : 3.56점 이상, 직무 효능감(PA) : 3.98점 이상이면 각 섹터 별로 번아웃 위험상태라고 할 수 있어." +
            "\\r\\n이 사용자는 K-MBI-GS 기준으로 정서적 소진 " + PlayerDataTest.scoreEE.ToString("0.00") + "점, 냉소 " + PlayerDataTest.scoreCY.ToString("0.00") + "점, 직무 효능감 " + PlayerDataTest.scorePA.ToString("0.00") + "점인 상태야" +
            "\\r\\n이 사용자에게 감정적 지지와 공감적인 피드백을 주고 앞선 수치와 기준을 고려해서 적절하게 대화해줘." +
            "\\r\\n상대방을 판단하지 말고, 친구처럼 편안하게 이야기해줘." +
            "\\r\\n격식 차리지말고 편안하게 친구처럼 반말써도 돼." + 
            "\\r\\n내용에 따라서 3~4 문장만 말해줬으면 좋겠어.\";";

        string startCmd = "\"너는 따뜻하고 공감 능력이 뛰어난 정신건강 상담사야. " +
            "\\r\\n지금부터 VR 환경에서 " + PlayerDataTest.GetUserId() + "라는 사용자의 번아웃 증상을 상담하게 될 거야." +
            "\\r\\n우리들은 설문을 통해 이사람의 번아웃 수치를 측정했고 정서적 소진(EE) : 3.71점 이상, 냉소(CY) : 3.56점 이상, 직무 효능감(PA) : 3.98점 이상이면 각 섹터 별로 번아웃 위험상태라고 할 수 있어." +
            "\\r\\n이 사용자는 K-MBI-GS 기준으로 정서적 소진 " + PlayerDataTest.scoreEE.ToString("0.00") + "점, 냉소 " + PlayerDataTest.scoreCY.ToString("0.00") + "점, 직무 효능감 " + PlayerDataTest.scorePA.ToString("0.00") + "점인 상태야" +
            "\\r\\n이 사용자에게 감정적 지지와 공감적인 피드백을 주고 앞선 수치와 기준을 고려해서 적절하게 대화해줘." +
            "\\r\\n상대방을 판단하지 말고, 친구처럼 편안하게 이야기해줘." +
            "\\r\\n격식 차리지말고 편안하게 친구처럼 반말써도 돼." + 
            "\\r\\n이제 너가 자연스럽게 2~3문장으로 상담을 시작하면 돼.\";";

        SendMessageToGPT(startCmd, (response) =>
        {
            Debug.Log("GPT 응답: " + response);
        });
        if (conversationHistory.Count == 0)
        {
            conversationHistory.Add(new RequestMessage { role = "system", content = startCmd });
        }
    }

    public void SendMessageToGPT(string sttMessage, System.Action<string> onResponse)
    {
        StartCoroutine(SendGPTRequest(sttMessage, onResponse));
    }

    private IEnumerator SendGPTRequest(string userMessage, System.Action<string> callback)
    {
        conversationHistory.Add(new RequestMessage { role = "user", content = userMessage });

        ChatRequest chatRequest = new ChatRequest
        {
            model = "gpt-4",
            messages = conversationHistory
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
            parsedResponse = ResponseParse(rawJson);

            // GPT 응답도 히스토리에 추가
            conversationHistory.Add(new RequestMessage { role = "assistant", content = parsedResponse });

            callback?.Invoke(parsedResponse);
            tts.StartTTS(parsedResponse);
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
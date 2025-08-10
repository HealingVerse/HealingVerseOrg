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

        gptSetting = $@"너는 따뜻하고 공감 능력이 뛰어난 정신건강 상담사야.
지금부터 VR 환경에서 {PlayerDataTest.GetUserId()}라는 사용자의 번아웃 증상을 상담하게 될 거야.
우리는 설문을 통해 번아웃 수치를 측정했고, 정서적 소진(EE): 3.71 이상, 냉소(CY): 3.56 이상, 직무 효능감(PA): 3.98 이상이면 각 섹터 별로 번아웃 위험상태로 본다.
이 사용자는 K-MBI-GS 기준으로 정서적 소진 {PlayerDataTest.scoreEE:0.00}점, 냉소 {PlayerDataTest.scoreCY:0.00}점, 직무 효능감 {PlayerDataTest.scorePA:0.00}점 상태다.
이 사용자에게 감정적 지지와 공감적인 피드백을 주고, 위 수치와 기준을 고려해 적절히 대화해줘.
판단하지 말고 친구처럼 편안하게 반말로 이야기해도 돼.
한 번의 응답은 3~4문장으로 제한하며 한 문장의 기준은 온점또는 물음표이다.";

        SendMessageToGPT("대화의 시작으로 2문장으로 제한해서 의문형식으로 대화를 시작해줘", (response) =>
        {
            Debug.Log("GPT 응답: " + response);
        }); 
    }

    public void SendMessageToGPT(string sttMessage, System.Action<string> onResponse)
    {
        StartCoroutine(SendGPTRequest(sttMessage, onResponse));
    }

    private IEnumerator SendGPTRequest(string userMessage, System.Action<string> callback)
    { 

        if(conversationHistory.Count == 0)
        {
            conversationHistory.Add(new RequestMessage { role = "system", content = gptSetting });
        }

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
            TrimHistory(16);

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

    private void TrimHistory(int maxMessages = 16)
    {
        // 대화 길이가 한도 이하면 유지
        if (conversationHistory.Count <= maxMessages)
            return;

        // system 프롬프트는 항상 0번 인덱스에 있다고 가정
        var keep = new List<RequestMessage> { conversationHistory[0] };

        // 뒤에서 maxMessages - 1개만 가져옴
        int start = Mathf.Max(1, conversationHistory.Count - (maxMessages - 1));
        keep.AddRange(conversationHistory.GetRange(start, conversationHistory.Count - start));

        conversationHistory = keep;
    }
}
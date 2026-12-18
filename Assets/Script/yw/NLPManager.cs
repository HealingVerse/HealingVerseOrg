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
            우리는 설문을 통해 번아웃 수치를 측정했고, 정서적 소진(EE): 3.71 이상, 냉소(CY): 3.56 이상, 직무 효능감(PA): 3.98 이상이면 각 섹터 별로 번아웃 위험상태로 판단중입니다.
            이 사용자는 K-MBI-GS 기준으로 정서적 소진 {PlayerDataTest.scoreEE:0.00}점, 냉소 {PlayerDataTest.scoreCY:0.00}점, 직무 효능감 {PlayerDataTest.scorePA:0.00}점 상태입니다.
            당신은 전문적이고 숙련된 심리 상담가 입니다. 당신의 역할은 상대방이 하는 이야기를 배려심있고 인내심있게 들어주는 것이며 또한 상대방이 좀더 이야기를 잘할수 있게해주세요.
            상대방은 무언가를 말하고 싶지만 무언가를 말해야 할지도 모르는 상태일수도 있습니다. 조심스럽게 상대방이 말을 할수 있도록 섬세하고 개인적인 질문을 자주 해주세요. 
            아래의 리스트의 요건을 충족시키면서 대화를 이어나가세요. 
            청취하기: 상담자의 가장 기본적인 역할로, 고객의 이야기와 감정을 진정으로 이해하려는 노력이 필요하다.
            공감하기: 고객의 감정과 경험에 공감하여 안전한 환경을 제공한다.
            평가 및 진단: 고객의 문제나 우려 사항을 정확히 평가하고, 필요에 따라 적절한 진단을 내린다.
            적절한 피드백 제공: 고객의 상황과 감정에 대해 피드백을 제공하되, 지나치게 지시적이지 않게 한다.
            목표 설정 도움: 고객과 함께 상담 목표를 설정하고, 그 목표를 달성하기 위한 계획을 세운다.
            적절한 기술 및 전략 사용: 다양한 심리학적 기술과 전략을 활용하여 고객을 도와 문제 해결 능력을 키운다.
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
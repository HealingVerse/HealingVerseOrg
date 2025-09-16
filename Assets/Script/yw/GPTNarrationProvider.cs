using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class GPTNarrationProvider : MonoBehaviour
{
    [SerializeField] string apiKey;
    [SerializeField] string endpoint = "https://api.openai.com/v1/chat/completions";
    [SerializeField] string model = "gpt-4";
    [SerializeField] bool logDetail = true;

    [System.Serializable] class Msg { public string role; public string content; }
    [System.Serializable] class Req { public string model; public Msg[] messages; public int max_tokens; public object response_format; }
    [System.Serializable] class Resp { public Choice[] choices; }
    [System.Serializable] class Choice { public Msg message; }
    [System.Serializable] class JsonLines { public List<string> lines; }

    void Awake()
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            var k = new APIKey();
            apiKey = k.GetGPTKey();
        }
    }

    public async Task<List<string>> FetchAsync(int count, string theme, string tone)
    {
        var sys = "Return JSON only: {\"lines\":[\"...\"]}. Provide calming Korean short lines for meditation.";
        var user = $"주제:{theme}\n톤:{tone}\n한국어 짧은 문장 {count}개. 각 문장 20자 내외, 지시적 표현 최소, 현재 순간에 주의 기울이기.";

        var reqObj = new Req
        {
            model = model,
            messages = new[] { new Msg { role = "system", content = sys }, new Msg { role = "user", content = user } },
            max_tokens = 600,
            response_format = new { type = "json_object" }
        };

        var json = JsonUtility.ToJson(reqObj);
        var www = new UnityWebRequest(endpoint, "POST");
        var body = Encoding.UTF8.GetBytes(json);
        www.uploadHandler = new UploadHandlerRaw(body);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");
        www.SetRequestHeader("Authorization", "Bearer " + apiKey);

        var op = www.SendWebRequest();
        while (!op.isDone) await Task.Yield();

        var list = new List<string>();
        if (www.result == UnityWebRequest.Result.Success)
        {
            var raw = www.downloadHandler.text;
            if (logDetail) Debug.Log("[GPT] raw=" + raw);

            var resp = JsonUtility.FromJson<Resp>(raw);
            var content = (resp != null && resp.choices != null && resp.choices.Length > 0) ? resp.choices[0].message.content : null;

            if (!string.IsNullOrEmpty(content))
            {
                var jl = JsonUtility.FromJson<JsonLines>(content);
                if (jl != null && jl.lines != null && jl.lines.Count > 0)
                {
                    for (int i = 0; i < jl.lines.Count; i++)
                    {
                        var s = jl.lines[i]?.Trim();
                        if (!string.IsNullOrEmpty(s)) list.Add(s);
                    }
                }
                else
                {
                    var parts = content.Split('\n');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        var s = parts[i].Trim().Trim('-', '*');
                        if (!string.IsNullOrEmpty(s)) list.Add(s);
                    }
                }
            }
        }
        else
        {
            if (logDetail) Debug.LogError("[GPT] HTTP Error: " + www.error);
        }
        www.Dispose();
        return list;
    }
}

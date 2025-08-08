using System.Collections.Generic;

[System.Serializable]
public class ChatRequest
{
    public string model;
    public List<RequestMessage> messages;
}

[System.Serializable]
public class RequestMessage
{
    public string role;
    public string content;
}

using System.Collections.Generic;

public class ChatResponse
{
    public List<Choice> choices;
}

[System.Serializable]
public class Choice
{
    public ResponseMessage message;
}

[System.Serializable]
public class ResponseMessage
{
    public string role;
    public string content;
}
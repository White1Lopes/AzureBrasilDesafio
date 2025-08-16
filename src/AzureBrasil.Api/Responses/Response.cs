using System.Text.Json.Serialization;

namespace AzureBrasil.Api.Responses;

public class Response<T>
{
    public T? Data { get; set; }
    public List<string> Messages { get; set; } = [];
    public bool Success { get; set; } = true;
    [JsonIgnore]
    public int StatusCode { get; set; } = 200;
    
    public Response(T data)
    {
        Data = data;
    }
    public Response(T data, string message, bool success = true)
    {
        Data = data;
        Messages.Add(message);
        Success = success;
    }
    public Response(T data, string message, int statusCode, bool success = true)
        : this(data, message, success)
    {
        StatusCode = statusCode;
    }
    
    public void AddMessage(string message)
    {
        Messages.Add(message);
    }

    public void AddMessages(IEnumerable<string> messages)
    {
        Messages.AddRange(messages);
    }
    public void SetStatusCode(int statusCode)
    {
        StatusCode = statusCode;
    }

    public void SetSuccess(bool success)
    {
        Success = success;
    }
    
    public void SetData(T? data)
    {
        Data = data;
    }
}
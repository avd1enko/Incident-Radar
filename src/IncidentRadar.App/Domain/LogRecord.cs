namespace IncidentRadar.App.Domain;

public class LogRecord
{
    public string Ip { get; }
    public string RemoteUser { get; }
    public DateTimeOffset TimeLocal { get; }
    
    public string Method { get; }
    public string Resource { get; }
    public string Protocol { get; }
    
    public int StatusCode { get; }
    public long ResponseSize { get; }
    public string HttpReferer { get; }
    public string HttpUserAgent { get; }

    public LogRecord(string ip, string remoteUser, DateTimeOffset timeLocal,
        string method, string resource, string protocol, int statusCode, long responseSize,
        string httpReferer, string httpUserAgent)
    {
        Ip = ip;
        RemoteUser = remoteUser;
        TimeLocal = timeLocal;
        Method = method;
        Resource = resource;
        Protocol = protocol;
        StatusCode = statusCode;
        ResponseSize = responseSize;
        HttpReferer = httpReferer;
        HttpUserAgent = httpUserAgent;
    }
}
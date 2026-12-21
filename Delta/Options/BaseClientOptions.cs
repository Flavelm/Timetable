namespace Delta.Options;

public class BaseClientOptions
{
    public string? Proxy { get; set; }
    public int? MaxConnectionsPerServer { get; set; }
    public required Uri BaseUri { get; set; }
}
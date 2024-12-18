namespace TimetableTelegramBot.Options;

public class SecretOptions
{
   public required long[] Admin { get; set; }
   public required string ApiKey { get; set; }
   public required string TelegramToken { get; set; }
   public string? Proxy { get; set; }
   public string Backend { get; set; }
   public TimetableClientOptions? TimetableClientOptions { get; set; }
   public HookSecretOptions? Hook { get; set; } = new();
}

public class HookSecretOptions
{
   public bool Enabled { get; set; } = false;
   public string Endpoint { get; set; }
}

public class TimetableClientOptions
{
   public string? ScriptUrl { get; set; }
   public string? Proxy { get; set; }
}


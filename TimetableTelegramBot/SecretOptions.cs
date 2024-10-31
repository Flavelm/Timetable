namespace TimetableTelegramBot;

public class SecretOptions
{
   public required List<long> Admin { get; set; }
   public required string ApiKey { get; set; }
   public required string TelegramToken { get; set; }
   public string? Proxy { get; set; }
   public string Backend { get; set; }
}
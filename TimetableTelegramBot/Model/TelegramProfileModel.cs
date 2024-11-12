namespace TimetableTelegramBot.Model;

public class TelegramProfileModel : ProfileModel
{
    public TelegramProfileModel()
    {
        Type = ProfileType.Telegram;
    }
    
    public long ProfileId { get; set; }
    public string? Username { get; set; }
    public string FirstName { get; set; }
    public string? LastName { get; set; }
}
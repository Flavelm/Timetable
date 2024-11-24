using System;

namespace TimetableTelegramBot.Telegram;

public class TelegramTokenHolder
{
    private readonly string _token = Guid.NewGuid().ToString();

    public string Token => _token;
    
    public bool Validate(string token)
    {
        return token == _token;
    }
}
using System;
using System.ComponentModel.DataAnnotations;

namespace TimetableTelegramBot.Model;

public abstract class ProfileModel
{
    [Key] public Guid Id { get; set; }
    public ProfileType Type { get; set; }
    public DateTime CreatedTimestamp { get; set; }
    public Guid? SettingsId { get; set; }
    public UserSettingsModel? Settings { get; set; }
}
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Model;

[Table("UserSettings")]
public class UserSettingsModel
{
    [Key] public Guid Id { get; set; }
    public ICollection<ProfileModel> Profiles { get; set; }
    public bool IsSubscribed { get; set; }
    public IEventFilter[]? EventFilter { get; set; }
}

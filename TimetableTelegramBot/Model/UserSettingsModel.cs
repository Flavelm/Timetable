using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Model;

[Table("UserSettings")]
public class UserSettingsModel
{
    [Key] public Guid Id { get; set; }
    public long TelegramId { get; set; }
    public bool SystemMessagesEnabled { get; set; }
    public IEventFilter[]? EventFilter { get; set; }
}

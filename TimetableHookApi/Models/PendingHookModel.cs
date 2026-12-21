using System.ComponentModel.DataAnnotations.Schema;

namespace TimetableHookApi.Models;

[Table("PendingHook")]
public class PendingHookModel
{
    public required Guid Id { get; set; } = Guid.NewGuid();
}
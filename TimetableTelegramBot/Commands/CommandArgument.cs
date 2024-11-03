namespace TimetableTelegramBot.Commands;

public class CommandArgument
{
    public required string Name { get; init; }
    public required string Regex { get; init; }
    public required bool IsRequired { get; init; }
}
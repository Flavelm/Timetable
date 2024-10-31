using System.Collections.ObjectModel;

namespace TimetableTelegramBot.Commands;

public static class CommandInfoExtensions
{
    public static IDictionary<string, string> ParseArgumentsValues(this ICommandInfo commandInfo, string text)
    {
        string[] split = text.Split(" ");
        
        List<string> args = (split[0] == $"{commandInfo.Symbol}{commandInfo.Name}" ? split.Skip(1) : split).ToList();
        
        if (args.Count % 2 != 0)
            return null;
        
        Dictionary<string, string> values = new(args.Count / 2);
        string? argument = null;
        foreach (string arg in args)
        {
            if (argument == null)
            {
                argument = arg;
                continue;
            }
            
            if (!values.TryAdd(argument, arg))
                values[argument] = arg;
        }
        
        string[] requiredArgs = (commandInfo.Arguments ?? ReadOnlyCollection<CommandArgument>.Empty)
            .Where(e => e.IsRequired)
            .Select(e => e.Name)
            .ToArray();

        foreach (string arg in requiredArgs)
            if (!values.ContainsKey(arg))
                throw new FormatException($"Required argument {arg} not found");

        return values;
    }
}
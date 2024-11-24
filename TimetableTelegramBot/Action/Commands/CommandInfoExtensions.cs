using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace TimetableTelegramBot.Action.Commands;

public static class CommandInfoExtensions
{
    public static IDictionary<string, string> ParseArgumentsValues(this CommandInfo commandInfo, string? text)
    {
        if (text == null)
            return new Dictionary<string, string>();
        
        string? textWithoutSymbol = text.StartsWith(commandInfo.Symbol) ? text.Substring(1) : text;
        string[] split = textWithoutSymbol.SplitWithQuotationMark(' ');
        
        List<string> args = [];
        if (split.Length != 0)
            args = (Regex.IsMatch(split[0], commandInfo.Regex) ? split.Skip(1) : split).ToList();
        
        if (args.Count % 2 != 0 || commandInfo.Arguments is not { Count: > 0 })
            return new Dictionary<string, string>();
        
        Dictionary<string, string> values = new(args.Count / 2);
        string? argument = null;
        foreach (string arg in args)
        {
            if (argument == null)
            {
                foreach (var commandArgument in commandInfo.Arguments)
                {
                    bool isMatch = Regex.IsMatch(arg, commandArgument.Regex);
                    if (isMatch)
                    {
                        argument = commandArgument.Name;
                        goto CONTINUE;
                    }
                }
                throw new ArgumentException("Incorrect arguments");
            }
            if (!values.TryAdd(argument, arg))
                values[argument] = arg;
            argument = null;
            CONTINUE: ;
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

    public static string ToText(this CommandInfo commandInfo, IDictionary<string, string>? dictArgs = null, params string[][] args)
    {
        StringBuilder builder = new StringBuilder();

        builder.Append(commandInfo.Symbol);
        builder.Append(commandInfo.Name);
        builder.Append(' ');

        if (dictArgs == null)
            dictArgs = new Dictionary<string, string>(0);

        void AddToBuilder(KeyValuePair<string, string> keyValuePair)
        {
            builder.Append(keyValuePair.Key);
            builder.Append(' ');
            if (keyValuePair.Value.Contains(' '))
                builder.Append('"');
            builder.Append(keyValuePair.Value);
            if (keyValuePair.Value.Contains(' '))
                builder.Append('"');
        }
        
        foreach (var keyPair in dictArgs)
        {
            AddToBuilder(keyPair);
            builder.Append(' ');
        }
        
        foreach (var keyPair in args)
        {
            if (keyPair.Length != 2)
                throw new ArgumentException();
            AddToBuilder(new(keyPair[0], keyPair[1]));
            builder.Append(' ');
        }
        
        return builder.ToString();
    }

    private static string[] SplitWithQuotationMark(this string str, char symbol)
    {
        List<StringBuilder> result = [];

        StringBuilder pieceOfStr = new StringBuilder();
        bool isInQuotation = false;
        bool isEscaping = false;
        foreach (var charInStr in str)
        {
            if (charInStr == '\\')
            {
                isEscaping = true;
                continue;
            }

            if (isEscaping)
            {
                pieceOfStr.Append(charInStr != 'n' ? charInStr : Environment.NewLine);
                isEscaping = false;
                continue;
            }

            if (charInStr is '"' or '\'')
            {
                isInQuotation = !isInQuotation;
                continue;
            }
            
            if (isInQuotation)
            {
                pieceOfStr.Append(charInStr);
                continue;
            } 

            if (charInStr == symbol)
            {
                result.Add(pieceOfStr);
                pieceOfStr = new StringBuilder();
                continue;
            }
            
            pieceOfStr.Append(charInStr);
        }
        
        if (pieceOfStr.Length != 0)
            result.Add(pieceOfStr);

        return result.Select(e => e.ToString()).ToArray();
    }
}
using System.Text.Json.Serialization;

namespace MessagingBotProto.MessageContent;

[JsonDerivedType(typeof(TextContent))]
[JsonDerivedType(typeof(ButtonsContent))]
public interface IContent
{
    
}
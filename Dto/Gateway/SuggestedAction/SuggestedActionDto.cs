namespace Gateway.Dto;

public class SuggestedActionDto
{
    public string Command { get; set; }
    public Dictionary<string, string> Args { get; set; }    
}
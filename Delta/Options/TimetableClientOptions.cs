namespace Delta.Options;

public abstract class TimetableClientOptions : BaseClientOptions
{
    public required MetaOptions Meta { get; set; }
    public required MainOptions Main { get; set; }

    public class MetaOptions
    {
        public string Groups { get; set; }
        public string Teachers { get; set; }
        public string Rooms { get; set; }
        public string Weeks { get; set; }
    }
    
    public class MainOptions
    {
        public string Groups { get; set; }
    }
}
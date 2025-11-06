namespace TaskMyTime.Models;

public class YouTrackIssue
{
    public string id { get; set; }
    public string idReadable { get; set; }
    public string summary { get; set; }
    public string description { get; set; }
    public bool Resolved { get; set; }
    public YouTrackProject project { get; set; }
}
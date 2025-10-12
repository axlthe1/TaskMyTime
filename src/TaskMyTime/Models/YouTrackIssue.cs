namespace TaskMyTime.Models;

public class YouTrackIssue
{
    public string id { get; set; }
    public string idReadable { get; set; }
    public string summary { get; set; }
    public Project project { get; set; }
}
public class User
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }

    public bool IsYouTrackEanbled { get; set; }
    public string YoutrackLink { get; set; }

    public string YoutrackKey { get; set; }

    public bool IsDarkMode{ get; set; }
}
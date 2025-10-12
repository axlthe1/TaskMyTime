using TaskMyTime.Interfaces;
using TaskMyTime.Models;
using TaskMyTime.RestClient;

namespace TaskMyTime.Services;

public class YouTrackService : IExternalService
{
    private readonly IUserService _userService;

    public YouTrackService(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<List<Project>> GetProjects()
    {
        var user = _userService.GetCurrentUser();
        List<Project> projects = new();
        if (user.IsYouTrackEanbled)
        {
            using (var client = new YouTrackClient(user.YoutrackLink, user.YoutrackKey))
            {
                var ytProjects = await client.GetProjectsAsync();
                foreach (var youTrackProject in ytProjects)
                {
                    projects.Add(new ()
                    {
                        Name = youTrackProject.name,
                        ProjectExternalCode = youTrackProject.id,
                        
                    });
                }
            }
        }
        
        return projects;
    }
}
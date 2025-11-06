using TaskMyTime.Models;

namespace TaskMyTime.Interfaces;

public interface IExternalService
{
    Task<List<Project>> GetProjects();

    Task<List<TaskItem>> GetTaskItems(string project);
}
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TaskMyTime.Models;

namespace TaskMyTime.RestClient;

public class YouTrackClient : IDisposable
{
    private readonly HttpClient _httpClient;

    public YouTrackClient(string baseUrl, string token)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl)
        };
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    // 1. Ottenere i progetti
    public async Task<List<YouTrackProject>> GetProjectsAsync()
    {
        var response = await _httpClient.GetAsync("api/admin/projects?fields=id,name,shortName,description");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<YouTrackProject>>(json);
    }

    // 2. Ottenere i task assegnati all'utente corrente
    public async Task<List<YouTrackIssue>> GetAssignedTasksAsync()
    {
        var response = await _httpClient.GetAsync("api/issues?fields=id,idReadable,summary,description,resolved,project(id,name)&query=Assignee:me");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<YouTrackIssue>>(json);
    }

    // 3. Inserire ore nel timesheet (workItem)
    public async Task AddWorkItemAsync(string issueId, string comment, int durationMinutes)
    {
        var workItem = new
        {
            text = comment,
            duration = new { minutes = durationMinutes }
        };

        var jsonBody = JsonSerializer.Serialize(workItem);
        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync($"api/issues/{issueId}/timeTracking/workItems", content);
        response.EnsureSuccessStatusCode();
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}

    // DTOs per deserializzazione JSON
    
    
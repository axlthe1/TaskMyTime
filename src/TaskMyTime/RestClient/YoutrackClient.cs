using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace TaskMyTime.RestClient;

public class YouTrackClient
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
    public async Task<List<Project>> GetProjectsAsync()
    {
        var response = await _httpClient.GetAsync("api/admin/projects?fields=id,name,shortName");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Project>>(json);
    }

    // 2. Ottenere i task assegnati all'utente corrente
    public async Task<List<Issue>> GetAssignedTasksAsync()
    {
        var response = await _httpClient.GetAsync("api/issues?fields=id,idReadable,summary,project(name)&query=Assignee:me");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Issue>>(json);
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
}

    // DTOs per deserializzazione JSON
    public class Project
    {
        public string id { get; set; }
        public string name { get; set; }
        public string shortName { get; set; }
    }

    public class Issue
    {
        public string id { get; set; }
        public string idReadable { get; set; }
        public string summary { get; set; }
        public Project project { get; set; }
    }
    
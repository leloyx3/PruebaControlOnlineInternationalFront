using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TaskApp.Ui.Services;

public class TasksApi
{
    private readonly HttpClient _http;
    public TasksApi(HttpClient http) => _http = http;

    public Task<List<TaskResponse>?> List(TaskStatus? status = null) =>
        _http.GetFromJsonAsync<List<TaskResponse>>(
            $"api/tasks{(status is null ? "" : $"?status={status}")}"
        );

    public async Task<TaskResponse?> Create(TaskCreateRequest req)
    {
        var r = await _http.PostAsJsonAsync("api/tasks", req);
        r.EnsureSuccessStatusCode();
        return await r.Content.ReadFromJsonAsync<TaskResponse>();
    }

    public async Task UploadPdf(Guid taskId, IBrowserFile file)
    {
        using var content = new MultipartFormDataContent();

        using var stream = file.OpenReadStream(maxAllowedSize: 20_000_000);
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);

        var fileContent = new ByteArrayContent(ms.ToArray());
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");

        content.Add(fileContent, "file", file.Name); // "file" = nombre esperado por tu API

        var r = await _http.PostAsync($"api/tasks/{taskId}/pdf", content);
        r.EnsureSuccessStatusCode();
    }

    public async Task Update(Guid id, TaskUpdateRequest req)
    {
        var r = await _http.PutAsJsonAsync($"api/tasks/{id}", req);
        r.EnsureSuccessStatusCode();
    }

    public async Task Delete(Guid id)
    {
        var r = await _http.DeleteAsync($"api/tasks/{id}");
        r.EnsureSuccessStatusCode();
    }

    public Task<Dictionary<string, int>?> Stats() =>
        _http.GetFromJsonAsync<Dictionary<string, int>>("api/tasks/stats");
}

public enum TaskStatus
{
    ToDo = 0,
    InProgress = 1,
    Done = 2
}

public record TaskResponse(
    Guid Id,
    string Name,
    string? Description,
    int Priority,
    TaskStatus Status,
    bool HasPdf,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record TaskCreateRequest(string Name, string? Description, int Priority, TaskStatus Status);
public record TaskUpdateRequest(string Name, string? Description, int Priority, TaskStatus Status);

using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using KapyTask.Shared.Models;
using KapyTask.WebClient.Api;
using Microsoft.JSInterop;
using Refit;

namespace KapyTask.WebClient.Services;

public class TaskService(IKapyTaskApi api, HttpClient http, IJSRuntime js, AuthState auth)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task LoginAsync(string password)
    {
        using var resp = await http.PostAsJsonAsync("api/auth/login",
            new LoginRequest { Username = "owner", Password = password }, Json);

        if (resp.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized)
            throw new Exception("Неверный пароль или вход временно заблокирован");
        resp.EnsureSuccessStatusCode();

        var r = await resp.Content.ReadFromJsonAsync<LoginResponse>(Json)
                ?? throw new Exception("Пустой ответ сервера");
        await auth.SetAsync("Bearer " + r.Token);
    }

    // ===== Задачи (Refit) =====
    public async Task<List<TaskDto>> GetTasksAsync() =>
        (await api.GetAll()).ToList();

    public async Task<TaskDto?> GetTaskAsync(int id)
    {
        try { return await api.GetById(id); }
        catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound) { return null; }
    }

    public Task<TaskDto> SaveTaskAsync(TaskDto task) => api.Save(task);

    // ===== Вложения (Refit) =====
    public async Task<List<AttachmentDto>> SetAttachmentsAsync(int taskId, List<AttachmentDto> list) =>
        (await api.SetAttachmentsToTask(taskId, list)).ToList();

    public async Task<AttachmentDto> UploadFileAsync(string fileName, string contentType, Stream content)
    {
        using var ms = new MemoryStream();
        await content.CopyToAsync(ms);

        return await api.Upload(new AttachmentUploadDto
        {
            FileName = fileName,
            ContentType = contentType,
            ContentBase64 = Convert.ToBase64String(ms.GetBuffer(), 0, (int)ms.Length)
        });
    }

    public async Task DownloadAsync(AttachmentDto a)
    {
        await a.OpenAsync();
    }
    
    public async Task<List<DisciplineDto>> GetDisciplinesAsync() =>
        (await api.GetDisciplines()).ToList();
}
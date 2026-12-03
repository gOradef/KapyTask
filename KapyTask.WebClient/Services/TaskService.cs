using System.Net;
using System.Text;
using KapyTask.Shared.Models;
using KapyTask.WebClient.Api;
using Microsoft.JSInterop;
using Refit;

namespace KapyTask.WebClient.Services;

public class TaskService(IIKapyTaskApi api, HttpClient http, IJSRuntime js, AuthState auth)
{
    // ===== Логин: заголовок ставится вручную, поэтому не через Refit =====
    // Сейчас /api/login всегда отвечает "1.0" и ничего не проверяет.
    public async Task LoginAsync(string user, string pass)
    {
        var basic = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user}:{pass}"));
        using var req = new HttpRequestMessage(HttpMethod.Get, "api/login");
        req.Headers.TryAddWithoutValidation("Authorization", basic);
        using var resp = await http.SendAsync(req);

        if (resp.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized)
            throw new Exception("Неверный логин или пароль");
        resp.EnsureSuccessStatusCode();

        // Токеном считаем только строку, похожую на JWT; иначе остаёмся на Basic
        var body = (await resp.Content.ReadAsStringAsync()).Trim().Trim('"');
        var looksLikeJwt = body.Count(c => c == '.') == 2;
        await auth.SetAsync(looksLikeJwt ? "Bearer " + body : basic);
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

    // ===== Скачивание: нужен поток для JS, в спецификации у ответа нет схемы =====
    public async Task DownloadAsync(AttachmentDto a)
    {
        using var resp = await http.GetAsync($"api/attachments/{a.Id}/download",
            HttpCompletionOption.ResponseHeadersRead);
        resp.EnsureSuccessStatusCode();
        await using var stream = await resp.Content.ReadAsStreamAsync();
        using var sref = new DotNetStreamReference(stream);
        await js.InvokeVoidAsync("kapy.downloadFile", a.Name, sref);
    }
}
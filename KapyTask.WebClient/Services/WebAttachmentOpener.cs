using KapyTask.Shared.Models;
using KapyTask.Shared.Services;
using Microsoft.JSInterop;

namespace KapyTask.WebClient.Services;

public class WebAttachmentOpener(IJSRuntime js) : IAttachmentOpener
{
    public async Task OpenAsync(AttachmentDto a)
    {
        HttpClient http = new();
        using var resp = await http.GetAsync($"api/attachments/{a.Id}/download",
            HttpCompletionOption.ResponseHeadersRead);
        resp.EnsureSuccessStatusCode();
        await using var stream = await resp.Content.ReadAsStreamAsync();
        using var sref = new DotNetStreamReference(stream);
        await js.InvokeVoidAsync("kapy.downloadFile", a.Name, sref);
    }
}

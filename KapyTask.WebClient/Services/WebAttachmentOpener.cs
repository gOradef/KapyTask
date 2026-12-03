using KapyTask.Shared.Models;
using KapyTask.Shared.Services;
using Microsoft.JSInterop;

namespace KapyTask.WebClient.Services;

public class WebAttachmentOpener(IJSRuntime js) : IAttachmentOpener
{
    public async Task OpenAsync(AttachmentDto attachment)
    {
        var url = attachment.AttachmentType == AttachmentType.WebLink
            ? attachment.Path
            : $"/api/attachments/{attachment.Id}";

        await js.InvokeVoidAsync("open", url, "_blank");
    }
}

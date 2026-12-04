using KapyTask.Shared.Models;
using KapyTask.Shared.Services;

namespace KapyTask.WebClient.Services;

public static class AttachmentDtoExtensions
{
    public static IAttachmentOpener? DefaultOpener { get; set; }
    private static HttpClient http = new();

    public static async Task OpenAsync(this AttachmentDto attachmentDto)
    {
        await DefaultOpener.OpenAsync(attachmentDto);
    }
}
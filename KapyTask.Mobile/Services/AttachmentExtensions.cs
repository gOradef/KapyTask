using KapyTask.Mobile.Database.Tables;
using KapyTask.Shared.Models;
using KapyTask.Shared.Services;

namespace KapyTask.Mobile.Services;

public static class KAttachmentItemExtensions
{
    public static IAttachmentOpener? DefaultOpener { get; set; }

    public static Task OpenAsync(this KAttachmentItem attachment)
    {
        if (DefaultOpener is null)
            throw new InvalidOperationException("AttachmentExtensions.DefaultOpener is not configured.");

        return DefaultOpener.OpenAsync(attachment);
    }
}
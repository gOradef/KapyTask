using System.Diagnostics;
using CommunityToolkit.Maui.Alerts;
using KapyTask.Shared.Models;
using KapyTask.Shared.Services;

namespace KapyTask.Mobile.Services;

public class MauiAttachmentOpener : IAttachmentOpener
{
    public async Task OpenAsync(AttachmentDto attachment)
    {
        try
        {
            if (attachment.AttachmentType == AttachmentType.WebLink)
                await Browser.Default.OpenAsync(attachment.Path);
            else
            {
                if (!File.Exists(attachment.Path))
                {
                    await Toast.Make("Файл не найден").Show();
                    Debug.WriteLine($"Path of nof founded attachment is: {attachment.Path}");
                    return;
                }
                await Launcher.Default.OpenAsync(new OpenFileRequest
                {
                    Title = attachment.Name,
                    File = new ReadOnlyFile(attachment.Path)
                });
            }
        }
        catch(Exception ex)
        {
            await Toast.Make($"Не получилось открыть приложение: {attachment.Name}\n").Show();
            Debug.WriteLine($"Exception: {ex.Message}");
        }
    }
}
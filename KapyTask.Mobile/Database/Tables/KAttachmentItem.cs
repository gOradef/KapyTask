using System.Diagnostics;
using CommunityToolkit.Maui.Alerts;
using KapyTask.Database;
using KapyTask.Database.Tables;
using SQLite;

namespace KapyTask.Database.Tables;

public class KAttachmentItem
{
    
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int TaskId { get; set; }

    public AttachmentType AttachmentType { get; set; }
    public string Path { get; set; }
    public string Name { get; set; }


    [Ignore] 
    public bool MarkDeleted { get; set; }

    public async void Open()
    {
        try
        {
            if (AttachmentType == AttachmentType.WebLink)
                await Browser.Default.OpenAsync(Path);
            else
            {
                if (!File.Exists(Path))
                {
                    await Toast.Make("Файл не найден").Show();
                    Debug.WriteLine($"Path of nof founded attachment is: {Path}");
                    return;
                }
                await Launcher.Default.OpenAsync(new OpenFileRequest
                {
                    Title = Name,
                    File = new ReadOnlyFile(Path)
                });
            }
        }
        catch(Exception ex)
        {
            await Toast.Make($"Не получилось открыть приложение: {Name}\n").Show();
            Debug.WriteLine($"Exception: {ex.Message}");
        }
    }
}

public enum AttachmentType
{
    WebLink,
    File
}
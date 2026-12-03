using System.Diagnostics;
using CommunityToolkit.Maui.Alerts;
using KapyTask.Mobile.Services;
using KapyTask.Shared.Models;
using SQLite;
using AttachmentType = KapyTask.Shared.Models.AttachmentType;

namespace KapyTask.Mobile.Database.Tables;

public class KAttachmentItem
{
    
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int TaskId { get; set; }

    public AttachmentType AttachmentType { get; set; }
    public string Path { get; set; }
    public string Name { get; set; }

    public async Task OpenAsync()
    {
        var dto = new AttachmentDto
        {
            Id = Id,
            TaskId = TaskId,
            AttachmentType = AttachmentType,
            Path = Path,
            Name = Name,
            MarkDeleted = MarkDeleted
        };

        await dto.OpenAsync();
    }
    
    [Ignore] 
    public bool MarkDeleted { get; set; }

}
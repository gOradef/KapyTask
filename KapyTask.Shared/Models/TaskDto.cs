// KapyTask.Shared/Models/TaskDto.cs
namespace KapyTask.Shared.Models;

public class TaskDto
{
    public int Id { get; set; }
    public int? DisciplineId { get; set; }
    public string? DisciplineName { get; set; } // Flattened for easy display in Blazor/UI

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public List<AttachmentDto> Attachments { get; set; } = [];

    public DateTime? UserPlannedTimeTodo { get; set; }
    public DateTime? Deadline { get; set; }
    public DateTime? CreatedAt { get; set; }

    public int? NotificationId { get; set; }
    public DateTime? NotificationTime { get; set; }

    // Safe, platform-independent UI helpers (no MAUI Colors dependency)
    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);
    public bool HasAttachments => Attachments.Count > 0;
    public bool HasNotification => NotificationTime.HasValue;
    public string? DayOfWeekShortName => Deadline?.ToString("ddd");
}
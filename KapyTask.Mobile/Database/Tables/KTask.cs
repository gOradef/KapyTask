using KapyTask.Mobile.Database.Enums;
using SQLite;

namespace KapyTask.Mobile.Database.Tables;

/// <summary>
/// Stands for KapyTask = KTask
/// </summary>
public class KTask
{
    
    [PrimaryKey, AutoIncrement, Indexed]
    public int Id { get; set; }

    [Indexed]
    public int? DisciplineId { get; set; }

    [NotNull]
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }

    [Ignore]
    public List<KAttachmentItem> Attachments { get; set; } = new();
    
    /// <summary>
    ///? Pretty much unused
    /// </summary>
    public DateTime? UserPlannedTimeTodo { get; set; } // sets user as optionable
    public DateTime? Deadline { get; set; } // gets from Schedule
    public DateTime? CreatedAt { get; set; }
    
    // Property for UI
    [Ignore]
    public KDiscipline? Discipline { get; set; }

    
    [Ignore]
    public DaysLeftRecord DaysLeft =>
        Deadline != null ?
            CreateDaysLeftRecord((DateTime)Deadline!) 
            : new("Не установлено", Colors.Gray); // Requires to Deadline property to be set

    [Ignore] 
    public string? DayOfWeekShortName => Deadline?.ToString("ddd");

    private DaysLeftRecord CreateDaysLeftRecord(DateTime DateInput)
    {
        var days = ((TimeSpan)(DateInput - DateTime.Today)).Days;
        return days switch
        {
            < 0 => new($"Просрочено на {Math.Abs(days)}д.", Colors.IndianRed),
            0 => new("Сегодня", Colors.IndianRed),
            >= 4 => new($"Через {days}д.", Colors.CornflowerBlue),
            >= 2 => new($"Осталось {days}д.", Color.FromRgb(233, 213, 2)),
            1 => new("Завтра", Color.FromRgb(233, 213, 2)),
        };
    }

    [Ignore] 
    public bool HasDescription => Description is not null && Description != "";

    [Ignore] public bool HasAttachments => Attachments.Count == 0;
    
    
    public int? NotificationId { get; set; }
    
    // Unix timestamp in seconds
    public long? NotificationTimeUnix { get; set; }
    
    [Ignore]
    public DateTime? NotificationTime
    {
        get => NotificationTimeUnix.HasValue 
            ? DateTimeOffset.FromUnixTimeSeconds(NotificationTimeUnix.Value).LocalDateTime 
            : null;
        set => NotificationTimeUnix = value.HasValue 
            ? new DateTimeOffset(value.Value).ToUnixTimeSeconds() 
            : null;
    }

    [Ignore] public bool IsHasNotification => NotificationTimeUnix is not null;


    [Ignore]
    public string DisciplineNameComputed =>
        Discipline != null ? Discipline.Name : "Не установлено";
}
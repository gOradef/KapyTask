using KapyTask.Mobile.Database.Tables;
using KapyTask.Shared.Models;

namespace KapyTask.Mobile.Database.Mappers;

public static class TaskMapper
{
    public static TaskDto ToDto(this KTask entity) => new()
    {
        Id = entity.Id,
        DisciplineId = entity.DisciplineId,
        DisciplineName = entity.Discipline?.Name,
        Name = entity.Name,
        Description = entity.Description,
        Attachments = entity.Attachments.Select(a => a.ToDto()).ToList(),
        UserPlannedTimeTodo = entity.UserPlannedTimeTodo,
        Deadline = entity.Deadline,
        CreatedAt = entity.CreatedAt,
        NotificationId = entity.NotificationId,
        NotificationTime = entity.NotificationTime
    };

    public static KTask ToEntity(this TaskDto dto) => new()
    {
        Id = dto.Id,
        DisciplineId = dto.DisciplineId,
        Name = dto.Name,
        Description = dto.Description,
        Attachments = dto.Attachments.Select(a => a.ToEntity()).ToList(),
        UserPlannedTimeTodo = dto.UserPlannedTimeTodo,
        Deadline = dto.Deadline,
        CreatedAt = dto.CreatedAt,
        NotificationId = dto.NotificationId,
        NotificationTime = dto.NotificationTime // Automatically updates NotificationTimeUnix
    };
}
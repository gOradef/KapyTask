using KapyTask.Mobile.Database.Tables;
using KapyTask.Shared.Models;

namespace KapyTask.Mobile.Database.Mappers;

public static class AttachmentMapper
{
    public static AttachmentDto ToDto(this KAttachmentItem entity) => new()
    {
        Id = entity.Id,
        TaskId = entity.TaskId,
        AttachmentType = entity.AttachmentType,
        Path = entity.Path,
        Name = entity.Name,
        MarkDeleted = entity.MarkDeleted
    };

    public static KAttachmentItem ToEntity(this AttachmentDto dto) => new()
    {
        Id = dto.Id,
        TaskId = dto.TaskId,
        AttachmentType = dto.AttachmentType,
        Path = dto.Path,
        Name = dto.Name,
        MarkDeleted = dto.MarkDeleted
    };
}
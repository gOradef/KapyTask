using KapyTask.Shared.Models;

namespace KapyTask.Shared.Repositories;

public interface IAttachmentRepository
{
    Task<List<AttachmentDto>> SetAttachmentsToTaskAsync(int taskId, List<AttachmentDto> attachmentDtos);
    Task<AttachmentFileStream?> DownloadFileAsync(int id);
}
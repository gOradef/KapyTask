using KapyTask.Mobile.Database.Mappers;
using KapyTask.Mobile.Database.Tables;
using KapyTask.Shared.Models;
using KapyTask.Shared.Repositories;

namespace KapyTask.Mobile.Database.Repositories;

internal class SqliteAttachmentRepository(KapyTaskDatabase db) : IAttachmentRepository
{
    public async Task<List<AttachmentDto>> SetAttachmentsToTaskAsync(int taskId, List<AttachmentDto> attachmentDtos)
    {
        var settedAttachment = await db.Attachments.SetAttachmentsForTask(
            attachmentDtos.Select(a => a.ToEntity()).ToList(), 
            taskId);
        return settedAttachment.Select(a => a.ToDto()).ToList();
    }

    public async Task<AttachmentFileStream?> DownloadFileAsync(int id)
    {
        var conn = db.Db; // Or your existing GetDb() helper
        var item = await conn.FindAsync<KAttachmentItem>(id);

        if (item is null)
            return null;

        if (item.AttachmentType == AttachmentType.WebLink)
            return new AttachmentFileStream(Stream.Null, item.Name, "text/plain", isWebLink: true, webUrl: item.Path);

        if (string.IsNullOrWhiteSpace(item.Path) || !File.Exists(item.Path))
            return null;

        var stream = File.OpenRead(item.Path);
        var contentType = GetMimeType(item.Name);

        return new AttachmentFileStream(stream, item.Name, contentType);
    }

    private static string GetMimeType(string fileName) =>
        Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".txt" => "text/plain",
            ".json" => "application/json",
            ".zip" => "application/zip",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            _ => "application/octet-stream"
        };

}
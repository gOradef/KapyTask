namespace KapyTask.Shared.Models;

public class AttachmentUploadDto
{
    public string FileName { get; set; } = "";
    public string? ContentType { get; set; }
    public string ContentBase64 { get; set; } = "";
}
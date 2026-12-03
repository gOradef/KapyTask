using System.Text.Json.Serialization;

namespace KapyTask.Shared.Models;

[JsonConverter(typeof(JsonStringEnumConverter<AttachmentType>))]
public enum AttachmentType { WebLink, File }

public class AttachmentDto
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public AttachmentType AttachmentType { get; set; }
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool MarkDeleted { get; set; }
}

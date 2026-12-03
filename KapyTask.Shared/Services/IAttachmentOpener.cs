using KapyTask.Shared.Models;

namespace KapyTask.Shared.Services;

public interface IAttachmentOpener
{
    abstract Task OpenAsync(AttachmentDto attachment);
}
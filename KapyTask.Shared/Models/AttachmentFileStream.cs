namespace KapyTask.Shared.Models;

public sealed class AttachmentFileStream(
    Stream stream,
    string fileName,
    string contentType,
    bool isWebLink = false,
    string? webUrl = null) : IAsyncDisposable
{
    public Stream Stream { get; } = stream;
    public string FileName { get; } = fileName;
    public string ContentType { get; } = contentType;
    public bool IsWebLink { get; } = isWebLink;
    public string? WebUrl { get; } = webUrl;

    public ValueTask DisposeAsync() => Stream.DisposeAsync();
}
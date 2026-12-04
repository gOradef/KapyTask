using KapyTask.Shared.Models;
using KapyTask.Shared.Repositories;
using Shiny.Net.HttpServer;

namespace KapyTask.Mobile.ServerApi;

[Route("/api/attachments")]
[Authorize]
internal class ServerAttachments(IAttachmentRepository attachmentRepository)
{
    [Get("/{id:int}/download")]
    [Produces(200)]
    [Produces(404)]
    public async Task<IActionResult> Download(int id)
    {
        var file = await attachmentRepository.DownloadFileAsync(id);
        if (file is null)
            return new NotFoundResult();

        if (file.IsWebLink && !string.IsNullOrWhiteSpace(file.WebUrl))
        {
            await file.DisposeAsync();
            return new RedirectResult(file.WebUrl);
        }

        return new FileStreamResult(file.Stream, file.ContentType)
        {
            FileDownloadName = file.FileName
        };
    }

    /// <summary>
    /// Saves uploaded file to device storage. Does NOT link it to a task:
    /// use POST /api/tasks/{id}/attachments with the returned dto.
    /// </summary>
    [Post("/upload")]
    [Produces(200, typeof(AttachmentDto))]
    [Produces(400)]
    public async Task<IActionResult> Upload([FromBody] AttachmentUploadDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FileName) || string.IsNullOrEmpty(dto.ContentBase64))
            return new BadRequestResult();

        byte[] bytes;
        try { bytes = Convert.FromBase64String(dto.ContentBase64); }
        catch (FormatException) { return new BadRequestResult(); }

        using var ms = new MemoryStream(bytes);
        var path = await AttachmentStorage.SaveAsync(dto.FileName, ms);

        return new OkObjectResult(new AttachmentDto
        {
            AttachmentType = AttachmentType.File,
            Path = path,
            Name = Path.GetFileName(dto.FileName)
        });
    }
}
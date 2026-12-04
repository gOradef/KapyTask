using KapyTask.Shared.Models;
using KapyTask.Shared.Repositories;
using Shiny.Net.HttpServer;

namespace KapyTask.Mobile.ServerApi;

[Route("/api/tasks")]
[Authorize]
internal class ServerTasks(ITaskRepository tasks, IAttachmentRepository attachmentRepository)
{
    /// <summary>Returns all tasks of user</summary>
    [Get("/")]
    [Produces(200, typeof(List<TaskDto>))]
    public async Task<IActionResult> GetAll() =>
        new OkObjectResult(await tasks.GetAllAsync());

    /// <summary>Returns one task by id</summary>
    [Get("/{id:int}")]
    [Produces(200, typeof(TaskDto))]
    [Produces(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var t = await tasks.GetByIdAsync(id);
        return t is null ? new NotFoundResult() : new OkObjectResult(t);
    }

    /// <summary>Save task. Replaces or inserts depending on id of task</summary>
    [Post("/")]
    [Produces(200, typeof(TaskDto))]
    public async Task<IActionResult> Save([FromBody] TaskDto dto) =>
        new OkObjectResult(await tasks.SaveAsync(dto));

    /// <summary>Sets attachments to task</summary>
    [Post("/{id:int}/attachments")]
    [Produces(200, typeof(List<AttachmentDto>))]
    [Produces(400)]
    public async Task<IActionResult> SetAttachmentsToTask(
        int id, [FromBody] List<AttachmentDto> attachmentDtos)
    {
        foreach (var a in attachmentDtos)
        {
            if (a.AttachmentType == AttachmentType.WebLink)
            {
                // только http/https, чтобы не принять javascript: и т.п.
                if (!Uri.TryCreate(a.Path, UriKind.Absolute, out var u) ||
                    u.Scheme is not ("http" or "https"))
                    return new BadRequestResult();
            }
            else if (a.Id == 0 && !AttachmentStorage.IsInsideRoot(a.Path))
            {
                // новый файл допустим только из папки загрузок: иначе клиент мог бы
                // указать любой путь на телефоне и скачать его через /download
                return new BadRequestResult();
            }
        }

        var t = await attachmentRepository.SetAttachmentsToTaskAsync(id, attachmentDtos);
        return new OkObjectResult(t);
    }
}
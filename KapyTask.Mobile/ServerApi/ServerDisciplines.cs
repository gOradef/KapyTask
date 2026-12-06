using KapyTask.Mobile.Database;
using KapyTask.Shared.Models;
using Shiny.Net.HttpServer;

namespace KapyTask.Mobile.ServerApi;

[Authorize]
[Route("/api/disciplines")]
internal class ServerDisciplines(KapyTaskDatabase db)
{
    /// <summary>Returns all disciplines of user</summary>
    [Get("/")]
    [Produces(200, typeof(List<DisciplineDto>))]
    public async Task<IActionResult> GetDisciplines()
    {
        var list = await db.Disciplines.GetDisciplines();
        var dtos = list.Select(d => new DisciplineDto
        {
            Id = d.Id,
            Name = d.Name,
            ColorHexValue = d.ColorHexValue
        }).ToList();
        return new OkObjectResult(dtos);
    }
}
using Shiny.Net.HttpServer;

namespace KapyTask.Mobile.ServerApi;

[Route("/api")]
internal class ServerAuth
{
    [Get("/login")]
    [Produces(200)]
    [Produces(403)]
    public Task<IActionResult> Login()
    {
        return Task.FromResult<IActionResult>(new OkObjectResult("1.0"));
    }
}
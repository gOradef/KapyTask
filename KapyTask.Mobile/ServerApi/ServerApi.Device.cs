using Shiny.Net.HttpServer;

namespace KapyTask.Mobile.ServerApi;

[Route("/api/device")]
internal class ServerDevice
{
    [Get("/version")]
    [Produces(200, typeof(string))]
    internal Task<IActionResult> GetVersion()
    {
        return Task.FromResult<IActionResult>(new OkObjectResult("1.0"));
    }
}
using Shiny.Net.HttpServer;

namespace KapyTask.Mobile.ServerApi;

[Route("/api/device")]
[Authorize]
internal class ServerDevice
{
    [Get("/version")]
    [Produces(200, typeof(string))]
    internal Task<IActionResult> GetVersion()
    {
        return Task.FromResult<IActionResult>(new OkObjectResult(AppInfo.Current.VersionString));
    }
}
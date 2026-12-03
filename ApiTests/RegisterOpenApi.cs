using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Shiny.Net.HttpServer;
using Shiny.Net.HttpServer.OpenApi;
using Shiny.Net.HttpServer.Testing;

namespace ApiTests;

public class RegisterOpenApi
{
    private const string TargetServerUrl = "http://192.168.1.11:8080";

    [Test]
    public async Task ExportOpenApiSpec()
    {
        // Pass null to generate in-memory (no phone needed), or TargetServerUrl to fetch from live device
        using var client = CreateClient(liveServerUrl: null);
        var rawJson = await client.GetStringAsync("/openapi.json");

        // Inject the target server into the OpenAPI "servers" section
        var formattedJson = InjectServerUrl(rawJson, TargetServerUrl);

        var solutionDir = FindSolutionRoot(AppContext.BaseDirectory);
        var outputPath = Path.Combine(solutionDir, "KapyTask.WebClient", "openapi.json");

        await File.WriteAllTextAsync(outputPath, formattedJson);
        Assert.That(File.Exists(outputPath), Is.True);
    }

    private static string InjectServerUrl(string openApiJson, string serverUrl)
    {
        var doc = JsonNode.Parse(openApiJson)?.AsObject()
            ?? throw new InvalidOperationException("Failed to parse OpenAPI JSON.");

        doc["servers"] = new JsonArray
        {
            new JsonObject
            {
                ["url"] = serverUrl.TrimEnd('/'),
                ["description"] = "KapyTask Mobile Server"
            }
        };

        return doc.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
    }

    private static HttpClient CreateClient(string? liveServerUrl)
    {
        if (!string.IsNullOrWhiteSpace(liveServerUrl))
        {
            return new HttpClient
            {
                BaseAddress = new Uri(liveServerUrl.TrimEnd('/'))
            };
        }

        var services = new ServiceCollection();
        var server = new HttpServer(
            new HttpServerOptions(),
            services.BuildServiceProvider()
        );

        server.MapKapyTaskMobileEndpoints();
        server.MapOpenApi();

        return server.CreateInMemoryClient();
    }

    private static string FindSolutionRoot(string startDir)
    {
        var dir = new DirectoryInfo(startDir);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "KapyTask.WebClient")))
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? throw new DirectoryNotFoundException("Could not find KapyTask.WebClient folder.");
    }
}

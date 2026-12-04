using KapyTask.Shared.Services;
using KapyTask.WebClient;
using KapyTask.WebClient.Api;
using KapyTask.WebClient.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using Refit;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var http = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };

builder.Services.AddSingleton(http);
builder.Services.AddSingleton<IAttachmentOpener, WebAttachmentOpener>();
builder.Services.AddSingleton<AuthState>();
builder.Services.AddSingleton<IIKapyTaskApi>(_ => RestService.For<IIKapyTaskApi>(http));
builder.Services.AddScoped<TaskService>();

var host = builder.Build();
AttachmentDtoExtensions.DefaultOpener = host.Services.GetRequiredService<IAttachmentOpener>();
await host.Services.GetRequiredService<AuthState>()
    .InitAsync(host.Services.GetRequiredService<IJSRuntime>());
await host.RunAsync();
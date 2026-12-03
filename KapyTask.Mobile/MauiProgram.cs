using System.Net;
using Microsoft.Extensions.Logging;
using HorusStudio.Maui.MaterialDesignControls;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui;
using KapyTask.Mobile.Database;
using KapyTask.Mobile.Database.Repositories;
using KapyTask.Mobile.Services;
using KapyTask.Shared.Repositories;
using KapyTask.Shared.Services;
using Plugin.LocalNotification;
using Plugin.LocalNotification.EventArgs;
using Shiny.Net.HttpServer;
using Shiny.Net.HttpServer.FileBrowser;
using Shiny.Net.HttpServer.OpenApi;
using Shiny.Net.HttpServer.Security;
using Shiny.Net.HttpServer.StaticFiles;

namespace KapyTask.Mobile;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkitCore()
            .UseMaterialDesignControls()
            .UseLocalNotification()
            .ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        }).UseMauiCommunityToolkit();
        builder.Services.AddSingleton<KapyTaskDatabase>();
        builder.Services.AddSingleton<ITaskRepository, SqliteTaskRepository>();
        builder.Services.AddSingleton<IAttachmentRepository, SqliteAttachmentRepository>();
        builder.Services.AddSingleton<IAttachmentOpener, MauiAttachmentOpener>();
        
        
        builder.Services.AddShinyHttpServer(
            http =>
            {
                http.Options.Address = IPAddress.Any;
                http.Options.Port = 8080;

                http.Configure(server =>
                {
                    server.MapGet("/ping", ctx => ctx.Response.WriteAsync("pong"));
                   
                    
                    // server.MapFileBrowser("/files", o =>
                    // {
                    //     o.RootPath = FileSystem.AppDataDirectory;
                    //     o.AllowWrite = true;
                    //     o.AllowDelete = true;
                    // });
#if DEBUG
                    server.MapGet("/swagger", ctx =>
                    {
                        ctx.Response.ContentType = "text/html; charset=utf-8";
                        return ctx.Response.WriteAsync("""
                                                       <!DOCTYPE html>
                                                       <html lang="en">
                                                       <head>
                                                         <meta charset="utf-8" />
                                                         <meta name="viewport" content="width=device-width, initial-scale=1" />
                                                         <meta name="description" content="SwaggerUI" />
                                                         <title>SwaggerUI</title>
                                                         <link rel="stylesheet" href="https://unpkg.com/swagger-ui-dist@5.11.0/swagger-ui.css" />
                                                       </head>
                                                       <body>
                                                       <div id="swagger-ui"></div>
                                                       <script src="https://unpkg.com/swagger-ui-dist@5.11.0/swagger-ui-bundle.js" crossorigin></script>
                                                       <script>
                                                         window.onload = () => {
                                                           window.ui = SwaggerUIBundle({
                                                             url: '/openapi.json',
                                                             dom_id: '#swagger-ui',
                                                           });
                                                         };
                                                       </script>
                                                       </body>
                                                       </html>
                                                       """);
                    }).AllowAnonymous();


#endif
                    server.MapKapyTaskMobileEndpoints();
                    
                    server.UseBlazorWebAssembly(
                        new ZipFileSource(typeof(App).Assembly, "webapp.zip")
                        {
                            PrecompressedEncodings = ["br", "gzip"]
                        }
                    );
                    server.MapOpenApi();
                });
            },
            autoStart: false
        );

#if DEBUG
        LocalNotificationCenter.Current.NotificationActionTapped += OnNotificationActionTapped;
#endif
        // Request notification permissions (critical for Android 13+)
        if (DeviceInfo.Current.Platform == DevicePlatform.Android &&
            DeviceInfo.Current.Version.Major >= 13)
        {
            Permissions.RequestAsync<Permissions.PostNotifications>();
            LocalNotificationCenter.Current.RequestNotificationPermission();
        }
        Permissions.RequestAsync<Permissions.NetworkState>();
        
#if DEBUG
        builder.Logging.AddDebug();
#endif
        var app = builder.Build();
        KAttachmentItemExtensions.DefaultOpener = app.Services.GetRequiredService<IAttachmentOpener>();
        return app;
    }
    
#if DEBUG // Can be used to handle when user taps on a notification
    private static void OnNotificationActionTapped(NotificationActionEventArgs e)
    {
        // Handle what happens when a user taps on a notification
        System.Diagnostics.Debug.WriteLine($"Notification tapped: {e.Request.NotificationId}");
    }
#endif
}
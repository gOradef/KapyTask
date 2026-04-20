using KapyTask.Database;
using Microsoft.Extensions.Logging;
using HorusStudio.Maui.MaterialDesignControls;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui;
using Plugin.LocalNotification;
using Plugin.LocalNotification.EventArgs;

namespace KapyTask;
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
        
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
    
#if DEBUG // Can be used to handle when user taps on a notification
    private static void OnNotificationActionTapped(NotificationActionEventArgs e)
    {
        // Handle what happens when a user taps on a notification
        System.Diagnostics.Debug.WriteLine($"Notification tapped: {e.Request.NotificationId}");
    }
#endif
}
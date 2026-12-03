using HorusStudio.Maui.MaterialDesignControls;
using KapyTask.Mobile.Database;
using Shiny.Net.HttpServer;

namespace KapyTask.Mobile;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MaterialDesignControls.InitializeComponents();
        _ = KapyTaskDatabase.Instance.EnsureInitialized();
        Task.WhenAll(KapyTaskDatabase.Instance.Disciplines.GetDisciplines(), KapyTaskDatabase.Instance.Schedule.GetSchedule());

        var server = Handler?.MauiContext?.Services.GetService<HttpServer>();
        if (server != null && !server.IsRunning)
        {
            server.StartAsync();
        }
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
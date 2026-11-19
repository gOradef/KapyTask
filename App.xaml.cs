using HorusStudio.Maui.MaterialDesignControls;
using KapyTask.Database;

namespace KapyTask;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MaterialDesignControls.InitializeComponents();
        _ = KapyTaskDatabase.Instance.EnsureInitialized();
        Task.WhenAll(KapyTaskDatabase.Instance.Disciplines.GetDisciplines(), KapyTaskDatabase.Instance.Schedule.GetSchedule());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
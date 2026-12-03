using System.Windows.Input;

namespace KapyTask.Mobile.Views.Pages;

public partial class AboutPage : ContentPage
{
    public AboutPage()
    {
        InitializeComponent();
        BindingContext = this;
    }
    
    public ICommand OpenUrl => new Command<string>(async (url) => await Launcher.OpenAsync(url));
}
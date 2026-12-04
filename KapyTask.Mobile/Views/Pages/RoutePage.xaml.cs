using System.Net.NetworkInformation;
using System.Net.Sockets;
using KapyTask.Mobile.ServerApi;
using QRCoder;
using Shiny.Net.HttpServer;
using Uri = System.Uri;

#if ANDROID
using Android.Content;
using Android.Net;
#endif

namespace KapyTask.Mobile.Views.Pages;

public partial class RoutePage : ContentPage
{
    private const int MinPasswordLength = 6;

    private HttpServer? _server;
    private ImageSource? _qrCodeImage;

    public string LanAddress
    {
        get
        {
#if ANDROID
            try
            {
                var context = Android.App.Application.Context;
                var cm = (ConnectivityManager?)context.GetSystemService(Context.ConnectivityService);
                var activeNetwork = cm?.ActiveNetwork;
                if (activeNetwork == null)
                    return "Not on Wi-Fi";

                var linkProperties = cm?.GetLinkProperties(activeNetwork);
                if (linkProperties == null)
                    return "Not on Wi-Fi";

                foreach (var linkAddress in linkProperties.LinkAddresses)
                {
                    if (linkAddress?.Address is Java.Net.Inet4Address inet4)
                    {
                        var host = inet4.HostAddress;
                        if (!string.IsNullOrEmpty(host) && host != "127.0.0.1")
                            return host;
                    }
                }

                return "Not on Wi-Fi";
            }
            catch
            {
                return "Unknown";
            }
#else
            try
            {
                var wifi = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(n => n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211
                                         && n.OperationalStatus == OperationalStatus.Up);

                var ip = wifi?.GetIPProperties().UnicastAddresses
                    .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                    ?.Address.ToString();

                return ip ?? "Not on Wi-Fi";
            }
            catch
            {
                return "Unknown";
            }
#endif
        }
    }

    /// <summary>
    /// Public URL reachable from other devices on the LAN.
    /// Returns null until the server is running and a LAN IP is available.
    /// </summary>
    public string? QrUrl
    {
        get
        {
            if (_server is not { IsRunning: true })
                return null;

            var lan = LanAddress;
            if (lan is "Not on Wi-Fi" or "Unknown" or "127.0.0.1" || string.IsNullOrWhiteSpace(lan))
                return null;

            // Default matches the port configured in MauiProgram
            var port = 8080;
            if (Uri.TryCreate(_server.ListenUrl, UriKind.Absolute, out var uri) && uri.Port > 0)
                port = uri.Port;

            return $"http://{lan}:{port}";
        }
    }

    public ImageSource? QrCodeImage
    {
        get => _qrCodeImage;
        private set
        {
            if (ReferenceEquals(_qrCodeImage, value)) return;
            _qrCodeImage = value;
            OnPropertyChanged(nameof(QrCodeImage));
            OnPropertyChanged(nameof(HasQrCode));
        }
    }

    public bool HasQrCode => _qrCodeImage != null;

    public RoutePage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private HttpServer? Server => _server;

    public bool IsServerLoaded => _server != null;
    public bool IsServerRunning => _server?.IsRunning ?? false;
    public string ServerAddress => Server == null
        ? "Not loaded"
        : $"{Server.ListenUrl} (LAN: {LanAddress})";

    public bool CanLoadServer  => _server == null;
    public bool CanStartServer => _server is { IsRunning: false };
    public bool CanStopServer  => _server is { IsRunning: true };

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_server == null)
        {
            _server = Handler?.MauiContext?.Services.GetService<HttpServer>();
        }

        NotifyServerState();
        RefreshQrCode();
        UpdatePasswordStatus();
    }

    private void NotifyServerState()
    {
        OnPropertyChanged(nameof(IsServerLoaded));
        OnPropertyChanged(nameof(IsServerRunning));
        OnPropertyChanged(nameof(ServerAddress));
        OnPropertyChanged(nameof(LanAddress));
        OnPropertyChanged(nameof(QrUrl));
        OnPropertyChanged(nameof(CanLoadServer));
        OnPropertyChanged(nameof(CanStartServer));
        OnPropertyChanged(nameof(CanStopServer));
    }

    private void RefreshQrCode()
    {
        var url = QrUrl;
        if (string.IsNullOrEmpty(url))
        {
            QrCodeImage = null;
            return;
        }

        try
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            using var png = new PngByteQRCode(data);
            var bytes = png.GetGraphic(20);

            QrCodeImage = ImageSource.FromStream(() => new MemoryStream(bytes));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"QR generation failed: {ex}");
            QrCodeImage = null;
        }
    }

    // ===================== Server buttons =====================

    private void OnLoadClicked(object sender, EventArgs e)
    {
        _server ??= Handler?.MauiContext?.Services.GetService<HttpServer>();
        NotifyServerState();
        RefreshQrCode();
    }

    private async void OnStartClicked(object sender, EventArgs e) => await StartServer();
    private async void OnStopClicked(object sender, EventArgs e) => await StopServer();

    private async Task StartServer()
    {
        if (_server is { IsRunning: false } server)
        {
            try
            {
                await server.StartAsync();
                System.Diagnostics.Debug.WriteLine($"Started: {server.ListenUrl}");

                // First run only: the generated password exists in memory just once
                if (GetAuth()?.InitialPassword != null)
                    await ShowPasswordAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Start failed: {ex}");
                await DisplayAlertAsync("Start failed", ex.Message, "OK");
            }
            finally
            {
                NotifyServerState();
                RefreshQrCode();
            }
        }
    }

    private async Task StopServer()
    {
        if (_server is { IsRunning: true } server)
        {
            try
            {
                await server.StopAsync();
                System.Diagnostics.Debug.WriteLine("Server stopped.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Stop failed: {ex}");
            }
            finally
            {
                NotifyServerState();
                RefreshQrCode();
            }
        }
    }

    // ===================== Password management =====================

    private AuthService? GetAuth() =>
        Handler?.MauiContext?.Services.GetService<AuthService>();

    private void UpdatePasswordStatus()
    {
        var auth = GetAuth();
        PasswordStatusLabel.Text = auth?.InitialPassword != null
            ? "Web password: generated, not yet changed (tap Show password)"
            : "Web password: set (stored as a hash, cannot be shown)";
    }

    private async void OnChangePasswordClicked(object sender, EventArgs e) => await ChangePasswordAsync();

    private async Task ShowPasswordAsync()
    {
        var auth = GetAuth();
        if (auth == null)
        {
            await DisplayAlertAsync("Web access password", "Auth service is not available.", "OK");
            return;
        }

        if (auth.InitialPassword is not { } pwd)
        {
            await DisplayAlertAsync(
                "Web access password",
                "The password is stored only as a hash, so it cannot be shown. " +
                "Use \"Change password\" to set a new one.",
                "OK");
            return;
        }

        var copy = await DisplayAlertAsync("Web access password", pwd, "Copy", "Close");
        if (copy)
            await Clipboard.Default.SetTextAsync(pwd);
    }

    private async Task ChangePasswordAsync()
    {
        var auth = GetAuth();
        if (auth == null)
        {
            await DisplayAlertAsync("Change password", "Auth service is not available.", "OK");
            return;
        }

        var first = await DisplayPromptAsync(
            "Change password",
            $"New web password (at least {MinPasswordLength} characters):",
            accept: "Next",
            cancel: "Cancel",
            placeholder: "New password");

        if (first == null)
            return; // cancelled

        if (first.Length < MinPasswordLength)
        {
            await DisplayAlertAsync("Change password",
                $"Password must be at least {MinPasswordLength} characters.", "OK");
            return;
        }

        var second = await DisplayPromptAsync(
            "Change password",
            "Repeat the new password:",
            accept: "Save",
            cancel: "Cancel",
            placeholder: "Repeat password");

        if (second == null)
            return;

        if (second != first)
        {
            await DisplayAlertAsync("Change password", "Passwords do not match.", "OK");
            return;
        }

        try
        {
            await auth.SetPasswordAsync(first);
            UpdatePasswordStatus();
            await DisplayAlertAsync("Change password", "Password updated.", "OK");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Password change failed: {ex}");
            await DisplayAlertAsync("Change password", $"Failed: {ex.Message}", "OK");
        }
    }
}
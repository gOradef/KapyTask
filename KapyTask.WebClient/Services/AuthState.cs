using System.Net.Http.Headers;
using Microsoft.JSInterop;

namespace KapyTask.WebClient.Services;

public class AuthState(HttpClient http)
{
    private IJSRuntime? _js;

    /// <summary>Значение заголовка Authorization: "Bearer xxx" или "Basic xxx"</summary>
    public string? Header { get; private set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(Header);

    public async Task InitAsync(IJSRuntime js)
    {
        _js = js;
        Apply(await js.InvokeAsync<string?>("kapy.loadToken"));
    }

    public async Task SetAsync(string header)
    {
        Apply(header);
        if (_js != null) await _js.InvokeVoidAsync("kapy.saveToken", header);
    }

    public async Task ClearAsync()
    {
        Apply(null);
        if (_js != null) await _js.InvokeVoidAsync("kapy.clearToken");
    }

    private void Apply(string? header)
    {
        Header = header;
        http.DefaultRequestHeaders.Authorization =
            string.IsNullOrEmpty(header) ? null : AuthenticationHeaderValue.Parse(header);
    }
}
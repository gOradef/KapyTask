using System.Security.Cryptography;
using System.Text;
using Shiny.Net.HttpServer.Jwt;   // если namespace другой, IDE подскажет (JwtSigningKey)

namespace KapyTask.Mobile.ServerApi;

internal sealed class AuthService
{
    public const string Issuer = "kapytask";
    public const string Audience = "kapytask-web";
    public static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(12);

    private const string KeyStore = "kapy_jwt_key";
    private const string HashStore = "kapy_pwd_hash";
    private const string SaltStore = "kapy_pwd_salt";
    private const int Iterations = 100_000;
    private const int MaxFailures = 5;
    private static readonly TimeSpan LockoutTime = TimeSpan.FromMinutes(1);

    private readonly object _lock = new();
    private int _failures;
    private DateTime _lockedUntil = DateTime.MinValue;

    /// <summary>Ключ подписи для AddJwtBearer (HS256, 32 байта).</summary>
    public JwtSigningKey SigningKey { get; }

    /// <summary>Заполнено только пока пароль не менялся. Покажите его пользователю.</summary>
    public string? InitialPassword { get; private set; }

    public AuthService()
    {
        // Ключ нужен синхронно при настройке сервера, а SecureStorage асинхронный
        var keyBytes = Task.Run(LoadOrCreateKeyAsync).GetAwaiter().GetResult();
        SigningKey = JwtSigningKey.FromSecret(keyBytes);
        Task.Run(EnsurePasswordAsync).GetAwaiter().GetResult();
    }

    /// <summary>Проверка пароля с защитой от перебора: 5 ошибок, блокировка на 1 минуту.</summary>
    public async Task<bool> VerifyAsync(string? password)
    {
        lock (_lock)
        {
            if (DateTime.UtcNow < _lockedUntil) return false;
        }

        var ok = await VerifyPasswordAsync(password ?? "");

        lock (_lock)
        {
            if (ok) { _failures = 0; return true; }
            if (++_failures >= MaxFailures)
            {
                _lockedUntil = DateTime.UtcNow + LockoutTime;
                _failures = 0;
            }
            return false;
        }
    }

    /// <summary>Смена пароля (вызывать из интерфейса приложения).</summary>
    public async Task SetPasswordAsync(string newPassword)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Hash(newPassword, salt);
        await SecureStorage.Default.SetAsync(SaltStore, Convert.ToBase64String(salt));
        await SecureStorage.Default.SetAsync(HashStore, Convert.ToBase64String(hash));
        InitialPassword = null;
    }

    private async Task<bool> VerifyPasswordAsync(string password)
    {
        var saltB64 = await SecureStorage.Default.GetAsync(SaltStore);
        var hashB64 = await SecureStorage.Default.GetAsync(HashStore);
        if (saltB64 is null || hashB64 is null) return false;

        var actual = Hash(password, Convert.FromBase64String(saltB64));
        return CryptographicOperations.FixedTimeEquals(actual, Convert.FromBase64String(hashB64));
    }

    private async Task EnsurePasswordAsync()
    {
        if (await SecureStorage.Default.GetAsync(HashStore) is not null) return;
        var pwd = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        await SetPasswordAsync(pwd);
        InitialPassword = pwd;
    }

    private static byte[] Hash(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, Iterations,
            HashAlgorithmName.SHA256, 32);

    private static async Task<byte[]> LoadOrCreateKeyAsync()
    {
        var stored = await SecureStorage.Default.GetAsync(KeyStore);
        if (stored is not null) return Convert.FromBase64String(stored);

        var key = RandomNumberGenerator.GetBytes(32);
        await SecureStorage.Default.SetAsync(KeyStore, Convert.ToBase64String(key));
        return key;
    }
}
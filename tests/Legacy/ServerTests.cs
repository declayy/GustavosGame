using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;
using GustavosGame.Server;
using GustavosGame.Shared;
using Microsoft.Data.Sqlite;
using Xunit;

namespace Legacy.Tests;

public sealed class ServerTests
{
    [Fact]
    public async Task PvpRollsBackBothPlayersIfSecondWriteFails()
    {
        await using var host = await IsolatedServer.Start();
        var attacker = host.AddPlayer("attacker", "legacy", 1000);
        var defender = host.AddPlayer("defender", "legacy", 100);
        var beforeAttacker = host.ReadStateJson("attacker");
        var beforeDefender = host.ReadStateJson("defender");
        host.Sql("CREATE TRIGGER fail_attacker BEFORE UPDATE OF state_json ON players WHEN NEW.id = 'attacker' BEGIN SELECT RAISE(ABORT, 'injected second write failure'); END;");
        host.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", attacker);
        var response = await host.Client.PostAsJsonAsync("/pvp", new { targetName = "defender" });
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(beforeAttacker, host.ReadStateJson("attacker"));
        Assert.Equal(beforeDefender, host.ReadStateJson("defender"));
        Assert.Equal("defender", host.Database.PlayerIdForToken(defender));
    }

    [Fact]
    public async Task PvpCommitsBothPlayersOnSuccess()
    {
        await using var host = await IsolatedServer.Start();
        var token = host.AddPlayer("attacker", "legacy", 1000);
        host.AddPlayer("defender", "legacy", 100);
        var before = host.ReadStateJson("defender");
        host.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await host.Client.PostAsJsonAsync("/pvp", new { targetName = "defender" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotEqual(before, host.ReadStateJson("defender"));
        Assert.True(host.Database.LoadState("attacker")!.Troops[TroopType.Infantry] < 1000);
    }

    [Fact]
    public async Task LoginThrottlesRepeatedFailuresWithRetryAfter()
    {
        await using var host = await IsolatedServer.Start();
        for (var i = 0; i < 10; i++)
        {
            using var failure = await host.Client.PostAsJsonAsync("/login", new { name = "unknown", password = "wrong" });
            Assert.Equal(HttpStatusCode.Unauthorized, failure.StatusCode);
        }
        using var response = await host.Client.PostAsJsonAsync("/login", new { name = "unknown", password = "wrong" });
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.NotNull(response.Headers.RetryAfter);
    }

    [Fact]
    public async Task NewAccountsRejectWeakPasswordsWithoutBreakingLegacyPasswordsOrTokens()
    {
        await using var host = await IsolatedServer.Start();
        var token = host.AddPlayer("legacy", "four", 100);
        var credentials = host.Database.GetCredentials("legacy");
        host.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync("/state")).StatusCode);
        var login = await host.Client.PostAsJsonAsync("/login", new { name = "legacy", password = "four" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var json = await login.Content.ReadFromJsonAsync<JsonElement>();
        host.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", json.GetProperty("token").GetString());
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync("/state")).StatusCode);
        Assert.Equal(credentials, host.Database.GetCredentials("legacy"));
        var register = await host.Client.PostAsJsonAsync("/register", new { name = "newbie", password = "four" });
        Assert.Equal(HttpStatusCode.BadRequest, register.StatusCode);
        Assert.False(host.Database.NameExists("newbie"));
    }

    [Fact]
    public async Task LoginRejectsOversizedPasswordBeforeHashing()
    {
        await using var host = await IsolatedServer.Start();
        host.AddPlayer("legacy", "four", 100);
        var response = await host.Client.PostAsJsonAsync("/login", new { name = "legacy", password = new string('x', 1025) });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public void NativeSqliteIsNotVulnerableToCve20256965()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT sqlite_version()";
        var version = Version.Parse((string)command.ExecuteScalar()!);
        Assert.True(version >= new Version(3, 50, 2), $"SQLite {version} is older than the CVE-2025-6965 fix.");
    }
}

// All database files are created under a fresh OS temporary directory. No checkout DB is opened.
internal sealed class IsolatedServer : IAsyncDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "gustavos-legacy-tests", Guid.NewGuid().ToString("N"));
    private Process? process;
    private readonly System.Text.StringBuilder logs = new();
    public Database Database { get; private set; } = null!;
    public HttpClient Client { get; private set; } = null!;
    private string DbPath => Path.Combine(directory, "synthetic.db");

    public static async Task<IsolatedServer> Start()
    {
        var host = new IsolatedServer();
        Directory.CreateDirectory(host.directory);
        try
        {
            host.Database = new Database(host.DbPath);
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            var info = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = host.directory, UseShellExecute = false,
                CreateNoWindow = true, RedirectStandardError = true, RedirectStandardOutput = true
            };
            info.ArgumentList.Add(typeof(Database).Assembly.Location);
            info.ArgumentList.Add("--urls");
            info.ArgumentList.Add($"http://127.0.0.1:{port}");
            info.Environment["GAME_DB"] = host.DbPath;
            info.Environment["ASPNETCORE_ENVIRONMENT"] = "Production";
            host.process = new Process { StartInfo = info };
            host.process.OutputDataReceived += (_, e) => { lock (host.logs) host.logs.AppendLine(e.Data); };
            host.process.ErrorDataReceived += (_, e) => { lock (host.logs) host.logs.AppendLine(e.Data); };
            host.process.Start();
            host.process.BeginOutputReadLine();
            host.process.BeginErrorReadLine();
            host.Client = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{port}"), Timeout = TimeSpan.FromSeconds(10) };
            for (var i = 0; i < 100; i++)
            {
                if (host.process.HasExited) break;
                try { if ((await host.Client.GetAsync("/")).IsSuccessStatusCode) return host; }
                catch (HttpRequestException) { }
                await Task.Delay(100);
            }
            throw new InvalidOperationException("Isolated server did not start: " + host.logs);
        }
        catch { await host.DisposeAsync(); throw; }
    }

    public string AddPlayer(string id, string password, int troops)
    {
        var state = new GameService().NewPlayer(id, id);
        state.Troops[TroopType.Infantry] = troops;
        state.ShieldUntilUtc = null;
        var (hash, salt) = Database.HashPassword(password);
        var token = Database.NewToken();
        Database.CreatePlayer(id, id, hash, salt, token, state);
        return token;
    }

    public void Sql(string sql)
    {
        using var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = DbPath }.ToString());
        c.Open();
        using var command = c.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public string ReadStateJson(string id)
    {
        using var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = DbPath }.ToString());
        c.Open();
        using var command = c.CreateCommand();
        command.CommandText = "SELECT state_json FROM players WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        return (string)command.ExecuteScalar()!;
    }

    public async ValueTask DisposeAsync()
    {
        Client?.Dispose();
        if (process is { HasExited: false }) { process.Kill(entireProcessTree: true); await process.WaitForExitAsync(); }
        process?.Dispose();
        SqliteConnection.ClearAllPools();
        var root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "gustavos-legacy-tests")) + Path.DirectorySeparatorChar;
        if (!Path.GetFullPath(directory).StartsWith(root, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Unsafe test cleanup path.");
        Directory.Delete(directory, recursive: true);
    }
}

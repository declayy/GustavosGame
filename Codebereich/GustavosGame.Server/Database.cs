using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using GustavosGame.Shared;

namespace GustavosGame.Server;

/// <summary>
/// Dünne SQLite-Schicht. Der komplette Spielzustand wird als JSON-Blob abgelegt –
/// für ein Spiel mit einem Aggregat pro Spieler ist das robust und schemafrei genug,
/// solange Abfragen immer "ganzen Spieler laden / speichern" sind.
/// </summary>
public sealed class Database
{
    private readonly string _connString;
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public Database(string path)
    {
        _connString = new SqliteConnectionStringBuilder { DataSource = path }.ToString();
        Init();
    }

    private SqliteConnection Open()
    {
        var c = new SqliteConnection(_connString);
        c.Open();
        return c;
    }

    private void Init()
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS players (
                id         TEXT PRIMARY KEY,
                name       TEXT UNIQUE NOT NULL COLLATE NOCASE,
                pass_hash  TEXT NOT NULL,
                salt       TEXT NOT NULL,
                token      TEXT,
                state_json TEXT NOT NULL,
                power      INTEGER NOT NULL DEFAULT 0,
                alliance_id TEXT
            );
            CREATE INDEX IF NOT EXISTS idx_players_token ON players(token);
            CREATE INDEX IF NOT EXISTS idx_players_power ON players(power DESC);

            CREATE TABLE IF NOT EXISTS alliances (
                id           TEXT PRIMARY KEY,
                name         TEXT UNIQUE NOT NULL COLLATE NOCASE,
                tag          TEXT NOT NULL,
                leader_id    TEXT NOT NULL,
                members_json TEXT NOT NULL,
                created      REAL NOT NULL
            );

            CREATE TABLE IF NOT EXISTS chat (
                id      INTEGER PRIMARY KEY AUTOINCREMENT,
                channel TEXT NOT NULL,
                name    TEXT NOT NULL,
                text    TEXT NOT NULL,
                ts      REAL NOT NULL
            );
            CREATE INDEX IF NOT EXISTS idx_chat_channel ON chat(channel, id DESC);
        """;
        cmd.ExecuteNonQuery();
    }

    // ── Fremd-Spieler laden/speichern (für PvP) ──────────────────────────────
    public (string id, string name)? FindPlayerByName(string name)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id, name FROM players WHERE name = $n LIMIT 1";
        cmd.Parameters.AddWithValue("$n", name);
        using var r = cmd.ExecuteReader();
        return r.Read() ? (r.GetString(0), r.GetString(1)) : null;
    }

    public string? PlayerNameById(string id)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT name FROM players WHERE id = $id LIMIT 1";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteScalar() as string;
    }

    // ── Allianzen ────────────────────────────────────────────────────────────
    public bool AllianceNameExists(string name)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT 1 FROM alliances WHERE name = $n LIMIT 1";
        cmd.Parameters.AddWithValue("$n", name);
        return cmd.ExecuteScalar() is not null;
    }

    public void CreateAlliance(string id, string name, string tag, string leaderId, string membersJson)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO alliances (id, name, tag, leader_id, members_json, created) VALUES ($id,$n,$t,$l,$m,$c)";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$n", name);
        cmd.Parameters.AddWithValue("$t", tag);
        cmd.Parameters.AddWithValue("$l", leaderId);
        cmd.Parameters.AddWithValue("$m", membersJson);
        cmd.Parameters.AddWithValue("$c", DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        cmd.ExecuteNonQuery();
    }

    /// <summary>Liefert (name, tag, leaderId, membersJson) oder null.</summary>
    public (string name, string tag, string leaderId, string membersJson)? GetAlliance(string id)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT name, tag, leader_id, members_json FROM alliances WHERE id = $id LIMIT 1";
        cmd.Parameters.AddWithValue("$id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? (r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3)) : null;
    }

    public string? AllianceTag(string id)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT tag FROM alliances WHERE id = $id LIMIT 1";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteScalar() as string;
    }

    public void UpdateAllianceMembers(string id, string membersJson)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE alliances SET members_json = $m WHERE id = $id";
        cmd.Parameters.AddWithValue("$m", membersJson);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public void DeleteAlliance(string id)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "DELETE FROM alliances WHERE id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public List<(string id, string name, string tag, string membersJson)> ListAlliances(int limit)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id, name, tag, members_json FROM alliances LIMIT $l";
        cmd.Parameters.AddWithValue("$l", limit);
        using var r = cmd.ExecuteReader();
        var list = new List<(string, string, string, string)>();
        while (r.Read()) list.Add((r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3)));
        return list;
    }

    public long PowerOf(string playerId)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT power FROM players WHERE id = $id LIMIT 1";
        cmd.Parameters.AddWithValue("$id", playerId);
        return cmd.ExecuteScalar() is long p ? p : 0;
    }

    // ── Chat ─────────────────────────────────────────────────────────────────
    public void AddChat(string channel, string name, string text)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "INSERT INTO chat (channel, name, text, ts) VALUES ($ch,$n,$t,$ts)";
        cmd.Parameters.AddWithValue("$ch", channel);
        cmd.Parameters.AddWithValue("$n", name);
        cmd.Parameters.AddWithValue("$t", text);
        cmd.Parameters.AddWithValue("$ts", DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        cmd.ExecuteNonQuery();
    }

    public List<(string name, string text, long ts)> GetChat(string channel, int limit)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT name, text, ts FROM chat WHERE channel = $ch ORDER BY id DESC LIMIT $l";
        cmd.Parameters.AddWithValue("$ch", channel);
        cmd.Parameters.AddWithValue("$l", limit);
        using var r = cmd.ExecuteReader();
        var list = new List<(string, string, long)>();
        while (r.Read()) list.Add((r.GetString(0), r.GetString(1), (long)r.GetDouble(2)));
        list.Reverse();   // chronologisch
        return list;
    }

    // ── Passwort-Hashing (PBKDF2) ────────────────────────────────────────────
    public static (string hash, string salt) HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return (Convert.ToHexString(hash), Convert.ToHexString(salt));
    }

    public static bool VerifyPassword(string password, string hashHex, string saltHex)
    {
        byte[] salt = Convert.FromHexString(saltHex);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(hash, Convert.FromHexString(hashHex));
    }

    public static string NewToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    // ── CRUD ─────────────────────────────────────────────────────────────────

    public bool NameExists(string name)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT 1 FROM players WHERE name = $n LIMIT 1";
        cmd.Parameters.AddWithValue("$n", name);
        return cmd.ExecuteScalar() is not null;
    }

    public void CreatePlayer(string id, string name, string hash, string salt, string token, PlayerState state)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            INSERT INTO players (id, name, pass_hash, salt, token, state_json, power)
            VALUES ($id, $n, $h, $s, $t, $j, 0)
        """;
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$n", name);
        cmd.Parameters.AddWithValue("$h", hash);
        cmd.Parameters.AddWithValue("$s", salt);
        cmd.Parameters.AddWithValue("$t", token);
        cmd.Parameters.AddWithValue("$j", JsonSerializer.Serialize(state, Json));
        cmd.ExecuteNonQuery();
    }

    /// <summary>Liefert (id, hash, salt) für einen Namen oder null.</summary>
    public (string id, string hash, string salt)? GetCredentials(string name)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id, pass_hash, salt FROM players WHERE name = $n LIMIT 1";
        cmd.Parameters.AddWithValue("$n", name);
        using var r = cmd.ExecuteReader();
        return r.Read() ? (r.GetString(0), r.GetString(1), r.GetString(2)) : null;
    }

    public void SetToken(string id, string token)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "UPDATE players SET token = $t WHERE id = $id";
        cmd.Parameters.AddWithValue("$t", token);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Spieler-Id anhand des Tokens (Auth-Middleware).</summary>
    public string? PlayerIdForToken(string token)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT id FROM players WHERE token = $t LIMIT 1";
        cmd.Parameters.AddWithValue("$t", token);
        return cmd.ExecuteScalar() as string;
    }

    public PlayerState? LoadState(string id)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT state_json FROM players WHERE id = $id LIMIT 1";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteScalar() is string j ? JsonSerializer.Deserialize<PlayerState>(j, Json) : null;
    }

    public void SaveState(PlayerState state, long power)
    {
        using var c = Open();
        WriteState(c, null, state, power);
    }

    /// <summary>Both PvP participants commit together; any failed/missing row rolls back all writes.</summary>
    public void SavePvpStates(PlayerState defender, long defenderPower, PlayerState attacker, long attackerPower)
    {
        if (defender.PlayerId == attacker.PlayerId) throw new ArgumentException("PvP requires distinct players.");
        using var c = Open();
        using var transaction = c.BeginTransaction();
        WriteState(c, transaction, defender, defenderPower);
        WriteState(c, transaction, attacker, attackerPower);
        transaction.Commit();
    }

    private static void WriteState(SqliteConnection c, SqliteTransaction? transaction, PlayerState state, long power)
    {
        using var cmd = c.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = "UPDATE players SET state_json = $j, power = $p, alliance_id = $a WHERE id = $id";
        cmd.Parameters.AddWithValue("$j", JsonSerializer.Serialize(state, Json));
        cmd.Parameters.AddWithValue("$p", power);
        cmd.Parameters.AddWithValue("$a", (object?)state.AllianceId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$id", state.PlayerId);
        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Player disappeared while saving state.");
    }

    /// <summary>Top-Spieler fürs Ranking (Leaderboard), inkl. Allianz-Tag.</summary>
    public List<(string name, long power, string? tag)> TopPlayers(int limit)
    {
        using var c = Open();
        using var cmd = c.CreateCommand();
        cmd.CommandText = """
            SELECT p.name, p.power, a.tag
            FROM players p LEFT JOIN alliances a ON p.alliance_id = a.id
            ORDER BY p.power DESC LIMIT $l
        """;
        cmd.Parameters.AddWithValue("$l", limit);
        using var r = cmd.ExecuteReader();
        var list = new List<(string, long, string?)>();
        while (r.Read()) list.Add((r.GetString(0), r.GetInt64(1), r.IsDBNull(2) ? null : r.GetString(2)));
        return list;
    }
}

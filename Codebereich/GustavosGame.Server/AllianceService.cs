using System.Text.Json;
using GustavosGame.Shared;

namespace GustavosGame.Server;

public sealed record AllianceMember(string PlayerId, string Name, AllianceRank Rank);

/// <summary>Allianz-Verwaltung. Mitgliederliste liegt als JSON in der alliances-Tabelle.</summary>
public sealed class AllianceService(Database db)
{
    private static readonly ResourceBundle CreationCost = new(Wood: 1000, Steel: 500, Gold: 50);
    private const int MaxMembers = 50;
    private const long HelpCooldownSeconds = 600;   // 10 Min
    private const double HelpReductionMinutes = 5;

    public (string? error, string? allianceId) Create(PlayerState s, string name, string tag)
    {
        if (s.AllianceId is not null) return ("Du bist bereits in einer Allianz.", null);
        name = name?.Trim() ?? ""; tag = tag?.Trim().ToUpperInvariant() ?? "";
        if (name.Length is < 3 or > 24) return ("Allianzname: 3–24 Zeichen.", null);
        if (tag.Length is < 2 or > 4) return ("Tag: 2–4 Zeichen.", null);
        if (!s.Resources.Covers(CreationCost)) return ("Nicht genug Rohstoffe (1000 Material, 500 Stahl, 50 Gold).", null);
        if (db.AllianceNameExists(name)) return ("Allianzname bereits vergeben.", null);

        s.Resources = s.Resources.Subtract(CreationCost);
        var id = Guid.NewGuid().ToString("N");
        var members = new List<AllianceMember> { new(s.PlayerId, s.Name, AllianceRank.Leader) };
        db.CreateAlliance(id, name, tag, s.PlayerId, Ser(members));
        s.AllianceId = id;
        return (null, id);
    }

    public string? Join(PlayerState s, string allianceId)
    {
        if (s.AllianceId is not null) return "Du bist bereits in einer Allianz.";
        var a = db.GetAlliance(allianceId);
        if (a is null) return "Allianz nicht gefunden.";
        var members = Deser(a.Value.membersJson);
        if (members.Count >= MaxMembers) return "Allianz ist voll.";
        if (members.Any(m => m.PlayerId == s.PlayerId)) return "Bereits Mitglied.";

        members.Add(new AllianceMember(s.PlayerId, s.Name, AllianceRank.Member));
        db.UpdateAllianceMembers(allianceId, Ser(members));
        s.AllianceId = allianceId;
        return null;
    }

    public string? Leave(PlayerState s)
    {
        if (s.AllianceId is null) return "Du bist in keiner Allianz.";
        var a = db.GetAlliance(s.AllianceId);
        if (a is not null)
        {
            var members = Deser(a.Value.membersJson);
            members.RemoveAll(m => m.PlayerId == s.PlayerId);
            if (members.Count == 0)
                db.DeleteAlliance(s.AllianceId);                        // letzte Person raus -> auflösen
            else
            {
                // War Anführer? Ältestes verbleibendes Mitglied nachrücken lassen.
                if (a.Value.leaderId == s.PlayerId)
                    members[0] = members[0] with { Rank = AllianceRank.Leader };
                db.UpdateAllianceMembers(s.AllianceId, Ser(members));
            }
        }
        s.AllianceId = null;
        return null;
    }

    public AllianceView? View(string allianceId)
    {
        var a = db.GetAlliance(allianceId);
        if (a is null) return null;
        var members = Deser(a.Value.membersJson)
            .Select(m => new AllianceMemberView(m.PlayerId, m.Name, m.Rank, db.PowerOf(m.PlayerId)))
            .OrderByDescending(m => m.Power).ToList();
        string leaderName = members.FirstOrDefault(m => m.Rank == AllianceRank.Leader)?.Name ?? "?";
        return new AllianceView(allianceId, a.Value.name, a.Value.tag, leaderName,
            members.Sum(m => m.Power), members.Count, members);
    }

    public List<AllianceSummary> List(int limit)
        => db.ListAlliances(limit).Select(a =>
        {
            var members = Deser(a.membersJson);
            return new AllianceSummary(a.id, a.name, a.tag, members.Count, members.Sum(m => db.PowerOf(m.PlayerId)));
        }).OrderByDescending(x => x.TotalPower).ToList();

    /// <summary>Allianz-Hilfe: verkürzt eigene laufende Bau-/Forschungstimer (Cooldown 10 Min).</summary>
    public string? Help(PlayerState s, DateTime now)
    {
        if (s.AllianceId is null) return "Du bist in keiner Allianz.";
        long nowUnix = new DateTimeOffset(now, TimeSpan.Zero).ToUnixTimeSeconds();
        long last = s.Counter("alliance_help_ts");
        if (nowUnix - last < HelpCooldownSeconds)
            return $"Allianz-Hilfe erst in {HelpCooldownSeconds - (nowUnix - last)} Sekunden wieder verfügbar.";

        bool any = false;
        foreach (var b in s.Buildings)
            if (b.UpgradeFinishUtc is { } f && f > now)
            {
                b.UpgradeFinishUtc = f.AddMinutes(-HelpReductionMinutes); any = true;
            }
        if (s.ActiveResearch is { } r && r.FinishUtc > now)
        {
            s.ActiveResearch.FinishUtc = r.FinishUtc.AddMinutes(-HelpReductionMinutes); any = true;
        }
        if (!any) return "Kein laufender Auftrag, für den geholfen werden könnte.";

        s.Counters["alliance_help_ts"] = nowUnix;
        return null;
    }

    private static string Ser(List<AllianceMember> m) => JsonSerializer.Serialize(m);
    private static List<AllianceMember> Deser(string j) => JsonSerializer.Deserialize<List<AllianceMember>>(j) ?? new();
}

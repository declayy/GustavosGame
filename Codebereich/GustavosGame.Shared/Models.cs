namespace GustavosGame.Shared;

/// <summary>
/// Ein Bündel aller Rohstoffe. Immutable + arithmetisch, damit Kosten-/Ertragsrechnungen
/// (Kosten prüfen, abziehen, Produktion addieren) knapp und fehlerarm bleiben.
/// </summary>
public sealed record ResourceBundle(
    double Food = 0, double Wood = 0, double Steel = 0, double Fuel = 0, double Gold = 0)
{
    public double Get(ResourceType t) => t switch
    {
        ResourceType.Food => Food,
        ResourceType.Wood => Wood,
        ResourceType.Steel => Steel,
        ResourceType.Fuel => Fuel,
        ResourceType.Gold => Gold,
        _ => 0
    };

    public ResourceBundle With(ResourceType t, double value) => t switch
    {
        ResourceType.Food => this with { Food = value },
        ResourceType.Wood => this with { Wood = value },
        ResourceType.Steel => this with { Steel = value },
        ResourceType.Fuel => this with { Fuel = value },
        ResourceType.Gold => this with { Gold = value },
        _ => this
    };

    public ResourceBundle Add(ResourceBundle o) =>
        new(Food + o.Food, Wood + o.Wood, Steel + o.Steel, Fuel + o.Fuel, Gold + o.Gold);

    public ResourceBundle Subtract(ResourceBundle o) =>
        new(Food - o.Food, Wood - o.Wood, Steel - o.Steel, Fuel - o.Fuel, Gold - o.Gold);

    public ResourceBundle Scale(double f) =>
        new(Food * f, Wood * f, Steel * f, Fuel * f, Gold * f);

    /// <summary>True, wenn dieses Bündel jeden Posten von <paramref name="cost"/> deckt.</summary>
    public bool Covers(ResourceBundle cost) =>
        Food >= cost.Food && Wood >= cost.Wood && Steel >= cost.Steel &&
        Fuel >= cost.Fuel && Gold >= cost.Gold;

    public bool IsEmpty => Food == 0 && Wood == 0 && Steel == 0 && Fuel == 0 && Gold == 0;
}

/// <summary>Eine Gebäude-Instanz in der Basis eines Spielers.</summary>
public sealed class Building
{
    public BuildingType Type { get; set; }
    public int Level { get; set; }
    public DateTime? UpgradeFinishUtc { get; set; }
}

/// <summary>Ein laufender Trainings-Auftrag in der Kaserne.</summary>
public sealed class TrainingOrder
{
    public TroopType Troop { get; set; }
    public int Count { get; set; }
    public DateTime FinishUtc { get; set; }
}

/// <summary>Ein laufender Heil-Auftrag im Lazarett.</summary>
public sealed class HealOrder
{
    public Dictionary<TroopType, int> Troops { get; set; } = new();
    public DateTime FinishUtc { get; set; }
}

/// <summary>Ein laufender Forschungs-Auftrag im Labor.</summary>
public sealed class ResearchOrder
{
    public ResearchType Tech { get; set; }
    public DateTime FinishUtc { get; set; }
}

/// <summary>Zustand eines Helden im Besitz des Spielers.</summary>
public sealed class HeroInstance
{
    public int Level { get; set; }        // 0 = noch nicht rekrutiert
    public int Shards { get; set; }        // gesammelte Splitter (rekrutieren/aufsteigen)
}

/// <summary>Aktiver, zeitlich begrenzter Buff.</summary>
public sealed class ActiveBuff
{
    public BuffType Type { get; set; }
    public double Magnitude { get; set; }   // z.B. 0.25 = +25%
    public DateTime FinishUtc { get; set; }
}

/// <summary>VIP-Fortschritt. Punkte NUR über Login/Events – nie über Echtgeld.</summary>
public sealed class VipState
{
    public int Level { get; set; }
    public long Points { get; set; }
}

/// <summary>
/// Fortschritt im Event-/F2P-System – das Herz der Monetarisierung-ohne-Geld.
/// Event-Tokens verdient man durchs Spielen; im Event-Basar tauscht man sie gegen
/// alles, was sonst Echtgeld kosten würde.
/// </summary>
public sealed class EventProgress
{
    public long Tokens { get; set; }                       // Event-Währung
    public string? LastLoginDate { get; set; }             // "yyyy-MM-dd" UTC
    public int LoginStreak { get; set; }                   // fortlaufende Login-Tage
    public string? LastDailyClaimDate { get; set; }        // Daily-Login-Belohnung abgeholt am
    public string? DailyQuestDate { get; set; }            // Datum der aktuellen Daily-Quests
    public List<int> ClaimedDailyQuests { get; set; } = new();   // Indizes heute abgeholt
    public Dictionary<string, long> DailyBaseline { get; set; } = new();  // Zählerstand bei Tagesreset
    public int MainQuestStep { get; set; }                 // nächster offener Haupt-Quest-Schritt

    // Event-Basar: was wurde heute schon gekauft (limitiert), Schlüssel = "yyyy-MM-dd:slotIndex"
    public Dictionary<string, int> BasarPurchases { get; set; } = new();

    // Wochenziel
    public string? WeeklyKey { get; set; }                 // "yyyy-Www"
    public long WeeklyProgress { get; set; }
    public bool WeeklyClaimed { get; set; }
}

/// <summary>Position der Basis auf der Weltkarte (für PvP-Ziele & Nachbarschaft).</summary>
public sealed class Coord
{
    public int X { get; set; }
    public int Y { get; set; }
}

/// <summary>
/// Kompletter serverseitiger Zustand eines Spielers. Der Server ist autoritativ:
/// Zeitabhängiges (Produktion, Timer) wird bei jedem Zugriff aus <see cref="LastTickUtc"/> hochgerechnet.
/// </summary>
public sealed class PlayerState
{
    public required string PlayerId { get; set; }
    public required string Name { get; set; }

    public ResourceBundle Resources { get; set; } = new();
    public DateTime LastTickUtc { get; set; } = DateTime.UtcNow;

    public List<Building> Buildings { get; set; } = new();
    public Dictionary<TroopType, int> Troops { get; set; } = new();
    public Dictionary<TroopType, int> WoundedTroops { get; set; } = new();
    public List<TrainingOrder> TrainingQueue { get; set; } = new();
    public HealOrder? Healing { get; set; }

    public Dictionary<ResearchType, int> Research { get; set; } = new();
    public ResearchOrder? ActiveResearch { get; set; }

    public Dictionary<HeroType, HeroInstance> Heroes { get; set; } = new();
    public Dictionary<ItemType, int> Inventory { get; set; } = new();
    public List<ActiveBuff> Buffs { get; set; } = new();

    public VipState Vip { get; set; } = new();
    public EventProgress Event { get; set; } = new();

    public DateTime? ShieldUntilUtc { get; set; }
    public Coord Coord { get; set; } = new();
    public string? AllianceId { get; set; }

    /// <summary>Lebenslange Zähler für Quests/Events (z.B. "buildings_upgraded").</summary>
    public Dictionary<string, long> Counters { get; set; } = new();

    // ── Helfer ───────────────────────────────────────────────────────────────
    public Building? Building(BuildingType t) => Buildings.FirstOrDefault(b => b.Type == t);
    public int LevelOf(BuildingType t) => Building(t)?.Level ?? 0;
    public int ResearchLevel(ResearchType t) => Research.GetValueOrDefault(t);
    public int HeroLevel(HeroType t) => Heroes.TryGetValue(t, out var h) ? h.Level : 0;
    public bool Shielded(DateTime nowUtc) => ShieldUntilUtc is { } u && u > nowUtc;

    public void Bump(string counter, long by = 1)
        => Counters[counter] = Counters.GetValueOrDefault(counter) + by;
    public long Counter(string counter) => Counters.GetValueOrDefault(counter);
}

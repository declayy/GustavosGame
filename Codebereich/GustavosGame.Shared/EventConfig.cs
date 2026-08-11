namespace GustavosGame.Shared;

/// <summary>Ein Angebot im Event-Basar: Belohnung gegen Event-Tokens, tageslimitiert.</summary>
public sealed record BasarOffer(ItemType Item, int Quantity, long TokenCost, int DailyLimit);

/// <summary>Tagesthema im Wochenzyklus. <see cref="BoostedActivity"/> gibt an, welche Aktion doppelte Tokens bringt.</summary>
public sealed record EventTheme(DayOfWeek Day, string Name, string Description, string BoostedActivity);

/// <summary>Eine Quest-Definition (Haupt- oder Tagesquest).</summary>
public sealed record QuestDef(string CounterKey, long Target, string Description, ItemReward Reward);

/// <summary>Belohnung: Tokens + optional ein Item + optional Rohstoffe.</summary>
public sealed record ItemReward(long Tokens = 0, ItemType? Item = null, int ItemCount = 0, ResourceBundle? Resources = null);

/// <summary>
/// F2P-Herzstück: alles, was sonst Echtgeld kostet, gibt es hier über Event-Tokens,
/// die man durchs Spielen verdient. Rotation ist deterministisch aus dem Datum abgeleitet
/// (kein persistenter Scheduler nötig, voll testbar mit injizierter Zeit).
/// </summary>
public static class EventConfig
{
    // ── Tagesthemen (Mo–So) ──────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<DayOfWeek, EventTheme> Themes =
        new Dictionary<DayOfWeek, EventTheme>
        {
            [DayOfWeek.Monday]    = new(DayOfWeek.Monday,    "Bauwut",       "Gebäude-Ausbau bringt doppelte Event-Tokens.", "build"),
            [DayOfWeek.Tuesday]   = new(DayOfWeek.Tuesday,   "Rüstungstag",  "Truppen-Training bringt doppelte Tokens.",     "train"),
            [DayOfWeek.Wednesday] = new(DayOfWeek.Wednesday, "Denkfabrik",   "Forschung bringt doppelte Tokens.",            "research"),
            [DayOfWeek.Thursday]  = new(DayOfWeek.Thursday,  "Jagdtag",      "Zombie-Horden bringen doppelte Tokens.",       "hunt"),
            [DayOfWeek.Friday]    = new(DayOfWeek.Friday,    "Sammeltag",    "Alle Aktivitäten bringen +50% Tokens.",        "all"),
            [DayOfWeek.Saturday]  = new(DayOfWeek.Saturday,  "Kriegstag",    "PvP-Siege bringen doppelte Tokens.",           "pvp"),
            [DayOfWeek.Sunday]    = new(DayOfWeek.Sunday,    "Heldentag",    "Helden-Aktionen bringen doppelte Tokens.",     "hero"),
        };

    public static EventTheme ThemeFor(DateTime utc) => Themes[utc.DayOfWeek];

    // ── Event-Basar ──────────────────────────────────────────────────────────
    // Immer verfügbare Grundangebote (die "Basis-Versorgung" für F2P-Spieler).
    public static readonly BasarOffer[] BasarStaples =
    {
        new(ItemType.Speedup60m, 1, 40,  20),
        new(ItemType.FoodPack,   1, 25,  20),
        new(ItemType.WoodPack,   1, 25,  20),
        new(ItemType.SteelPack,  1, 30,  20),
    };

    // Rotierender Pool – täglich werden daraus deterministisch 6 Angebote gewählt.
    public static readonly BasarOffer[] BasarPool =
    {
        new(ItemType.Speedup8h,       1, 220, 5),
        new(ItemType.FuelPack,        1, 35,  15),
        new(ItemType.GoldPouch,       1, 150, 5),
        new(ItemType.HeroShard,       5, 260, 4),
        new(ItemType.VipToken,        1, 120, 6),
        new(ItemType.ProductionBoost, 1, 180, 3),
        new(ItemType.TrainingBoost,   1, 180, 3),
        new(ItemType.MarchBoost,      1, 90,  6),
        new(ItemType.Shield8h,        1, 200, 2),
        new(ItemType.Shield24h,       1, 480, 1),
        new(ItemType.CommonChest,     1, 100, 10),
        new(ItemType.RareChest,       1, 320, 3),
    };

    // Wöchentlicher Premium-Slot (ändert sich pro ISO-Woche). Das absolute Top-Angebot.
    public static readonly BasarOffer[] WeeklyPremium =
    {
        new(ItemType.EpicChest,  1, 900, 1),
        new(ItemType.HeroShard, 20, 800, 1),
        new(ItemType.Shield24h,  2, 850, 1),
        new(ItemType.GoldPouch,  5, 700, 1),
    };

    /// <summary>Deterministische Tages-Auswahl (6 rotierende + Staples + 1 Wochen-Premium).</summary>
    public static List<BasarOffer> BasarForDay(DateTime utc)
    {
        var list = new List<BasarOffer>(BasarStaples);
        int daySeed = utc.Year * 1000 + utc.DayOfYear;
        // Pool nach (Seed, Index)-Hash sortieren und die ersten 6 nehmen.
        var rotating = BasarPool
            .Select((o, i) => (o, key: Hash(daySeed * 131 + i)))
            .OrderBy(x => x.key)
            .Take(6)
            .Select(x => x.o);
        list.AddRange(rotating);
        list.Add(WeeklyPremium[WeekOfYear(utc) % WeeklyPremium.Length]);
        return list;
    }

    // ── Daily-Login (7-Tage-Zyklus, danach von vorn) ─────────────────────────
    public static readonly ItemReward[] DailyLogin =
    {
        new(Tokens: 30),
        new(Tokens: 30, Item: ItemType.FoodPack, ItemCount: 1),
        new(Tokens: 40, Item: ItemType.Speedup60m, ItemCount: 1),
        new(Tokens: 40, Item: ItemType.CommonChest, ItemCount: 1),
        new(Tokens: 50, Item: ItemType.HeroShard, ItemCount: 3),
        new(Tokens: 50, Item: ItemType.VipToken, ItemCount: 1),
        new(Tokens: 100, Item: ItemType.RareChest, ItemCount: 1),   // Tag 7 – dickster Batzen
    };

    // ── Tagesquests (Reset um Mitternacht UTC) ───────────────────────────────
    public static readonly QuestDef[] DailyQuests =
    {
        new("upgrades_started", 3,  "Starte 3 Gebäude-Ausbauten", new ItemReward(Tokens: 30)),
        new("troops_trained",   30, "Trainiere 30 Truppen",       new ItemReward(Tokens: 30, Item: ItemType.FoodPack, ItemCount: 1)),
        new("battles_won",      3,  "Gewinne 3 Kämpfe",           new ItemReward(Tokens: 40, Item: ItemType.CommonChest, ItemCount: 1)),
        new("research_started", 1,  "Erforsche 1 Technologie",    new ItemReward(Tokens: 30)),
    };

    // ── Hauptquest-Kette (sequenziell, permanenter Fortschritt) ──────────────
    public static readonly QuestDef[] MainQuests =
    {
        new("hq_level",        2, "Baue die Kommandozentrale auf Stufe 2", new ItemReward(Tokens: 50, Item: ItemType.Speedup60m, ItemCount: 2)),
        new("troops_trained",  50, "Trainiere insgesamt 50 Truppen",       new ItemReward(Tokens: 60, Item: ItemType.HeroShard, ItemCount: 5)),
        new("battles_won",     10, "Gewinne 10 Kämpfe",                     new ItemReward(Tokens: 80, Item: ItemType.RareChest, ItemCount: 1)),
        new("research_started", 5, "Starte 5 Forschungen",                  new ItemReward(Tokens: 80, Item: ItemType.VipToken, ItemCount: 2)),
        new("hq_level",        5, "Baue die Kommandozentrale auf Stufe 5",  new ItemReward(Tokens: 120, Item: ItemType.EpicChest, ItemCount: 1)),
    };

    // ── Wochenziel ───────────────────────────────────────────────────────────
    public const long WeeklyGoalWins = 20;
    public static readonly ItemReward WeeklyGoalReward =
        new(Tokens: 300, Item: ItemType.EpicChest, ItemCount: 1);

    // ── Token-Grundwerte je Aktion ───────────────────────────────────────────
    public const long TokensPerUpgrade = 5;
    public const long TokensPerTroop = 1;
    public const long TokensPerResearch = 6;
    public const long TokensPerPveWin = 8;
    public const long TokensPerPvpWin = 12;
    public const long TokensPerHeroAction = 4;

    // ── Helfer: ISO-Wochenschlüssel & Hash ──────────────────────────────────
    public static string WeekKey(DateTime utc) => $"{ISOYear(utc)}-W{WeekOfYear(utc):00}";
    public static string DayKey(DateTime utc) => utc.ToString("yyyy-MM-dd");

    private static int WeekOfYear(DateTime utc)
        => System.Globalization.ISOWeek.GetWeekOfYear(utc);
    private static int ISOYear(DateTime utc)
        => System.Globalization.ISOWeek.GetYear(utc);

    private static uint Hash(int x)
    {
        unchecked
        {
            uint h = (uint)x * 2654435761u;
            h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
            return h;
        }
    }
}

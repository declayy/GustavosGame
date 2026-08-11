using GustavosGame.Shared;

namespace GustavosGame.Server;

/// <summary>
/// Inventar, Truhen, Buffs/Schilde, Helden-Rekrutierung und VIP.
/// Alle Effekte, die sonst per Echtgeld-Shop kämen – hier rein über verdiente Items.
/// </summary>
public static class ItemService
{
    private static readonly Random Rng = new();

    // Rohstoffmengen der Pakete & Konstanten.
    private const long VipPointsPerToken = 200;
    private const long GoldPerPouch = 100;

    private static readonly IReadOnlyDictionary<ItemType, ResourceBundle> PackAmounts =
        new Dictionary<ItemType, ResourceBundle>
        {
            [ItemType.FoodPack] = new(Food: 2000),
            [ItemType.WoodPack] = new(Wood: 2000),
            [ItemType.SteelPack] = new(Steel: 1000),
            [ItemType.FuelPack] = new(Fuel: 500),
            [ItemType.GoldPouch] = new(Gold: GoldPerPouch),
        };

    // ── Belohnungen & Grundoperationen ───────────────────────────────────────

    public static void AddItem(PlayerState s, ItemType item, int count)
    {
        if (count <= 0) return;
        s.Inventory[item] = s.Inventory.GetValueOrDefault(item) + count;
    }

    public static void GrantReward(PlayerState s, ItemReward r)
    {
        s.Event.Tokens += r.Tokens;
        if (r.Item is { } it) AddItem(s, it, r.ItemCount);
        if (r.Resources is { } res) s.Resources = s.Resources.Add(res);
    }

    public static void AddVipPoints(PlayerState s, long points)
    {
        s.Vip.Points += points;
        s.Vip.Level = Catalogs.VipLevelForPoints(s.Vip.Points);
    }

    // ── Item benutzen ────────────────────────────────────────────────────────

    public static string? UseItem(PlayerState s, ItemType item, int count, DateTime now)
    {
        if (count <= 0) count = 1;
        if (s.Inventory.GetValueOrDefault(item) < count) return "Nicht genug Gegenstände.";

        switch (item)
        {
            case ItemType.FoodPack or ItemType.WoodPack or ItemType.SteelPack or ItemType.FuelPack or ItemType.GoldPouch:
                s.Resources = s.Resources.Add(PackAmounts[item].Scale(count));
                break;

            case ItemType.VipToken:
                AddVipPoints(s, VipPointsPerToken * count);
                break;

            case ItemType.ProductionBoost:
                for (int i = 0; i < count; i++) AddBuff(s, BuffType.Production, 0.25, TimeSpan.FromHours(8), now);
                break;
            case ItemType.TrainingBoost:
                for (int i = 0; i < count; i++) AddBuff(s, BuffType.TrainingSpeed, 0.25, TimeSpan.FromHours(8), now);
                break;
            case ItemType.MarchBoost:
                for (int i = 0; i < count; i++) AddBuff(s, BuffType.MarchSpeed, 0.5, TimeSpan.FromHours(1), now);
                break;

            case ItemType.Shield8h: AddShield(s, TimeSpan.FromHours(8) * count, now); break;
            case ItemType.Shield24h: AddShield(s, TimeSpan.FromHours(24) * count, now); break;

            case ItemType.CommonChest or ItemType.RareChest or ItemType.EpicChest:
                for (int i = 0; i < count; i++) OpenChest(s, item);
                break;

            case ItemType.Speedup5m or ItemType.Speedup60m or ItemType.Speedup8h:
                return "Beschleuniger werden über /speedup auf einen Auftrag angewendet.";
            case ItemType.HeroShard:
                return "Heldensplitter werden über /hero auf einen Helden eingesetzt.";

            default:
                return "Dieser Gegenstand kann nicht direkt benutzt werden.";
        }

        Consume(s, item, count);
        return null;
    }

    private static void Consume(PlayerState s, ItemType item, int count)
    {
        s.Inventory[item] -= count;
        if (s.Inventory[item] <= 0) s.Inventory.Remove(item);
    }

    private static void AddBuff(PlayerState s, BuffType type, double mag, TimeSpan dur, DateTime now)
        => s.Buffs.Add(new ActiveBuff { Type = type, Magnitude = mag, FinishUtc = now + dur });

    private static void AddShield(PlayerState s, TimeSpan dur, DateTime now)
    {
        var start = s.ShieldUntilUtc is { } u && u > now ? u : now;
        s.ShieldUntilUtc = start + dur;
    }

    // ── Truhen ───────────────────────────────────────────────────────────────

    private static void OpenChest(PlayerState s, ItemType chest)
    {
        switch (chest)
        {
            case ItemType.CommonChest:
                s.Event.Tokens += Rng.Next(20, 41);
                AddItem(s, RandomPack(), 1);
                break;
            case ItemType.RareChest:
                s.Event.Tokens += Rng.Next(60, 121);
                AddItem(s, ItemType.HeroShard, Rng.Next(3, 7));
                AddItem(s, ItemType.Speedup60m, 1);
                break;
            case ItemType.EpicChest:
                s.Event.Tokens += Rng.Next(200, 351);
                AddItem(s, ItemType.HeroShard, Rng.Next(8, 16));
                AddItem(s, ItemType.GoldPouch, 2);
                AddItem(s, ItemType.Speedup8h, 1);
                if (Rng.NextDouble() < 0.5) AddItem(s, ItemType.ProductionBoost, 1);
                break;
        }
    }

    private static ItemType RandomPack()
        => new[] { ItemType.FoodPack, ItemType.WoodPack, ItemType.SteelPack, ItemType.FuelPack }[Rng.Next(4)];

    // ── Helden ───────────────────────────────────────────────────────────────

    /// <summary>Setzt vorhandene Heldensplitter auf einen Helden (rekrutieren bzw. aufsteigen).</summary>
    public static string? InvestHero(PlayerState s, HeroType hero)
    {
        var def = Catalogs.Heroes[hero];
        var inst = s.Heroes.GetValueOrDefault(hero) ?? new HeroInstance();
        if (inst.Level >= def.MaxLevel) return "Held ist bereits auf Maximalstufe.";

        int have = s.Inventory.GetValueOrDefault(ItemType.HeroShard);
        if (have <= 0) return "Keine Heldensplitter im Inventar.";

        int needed = inst.Level == 0 ? def.ShardsToRecruit : def.ShardsPerLevel;
        int invest = Math.Min(have, needed - inst.Shards);
        inst.Shards += invest;
        Consume(s, ItemType.HeroShard, invest);

        if (inst.Shards >= needed) { inst.Level++; inst.Shards -= needed; }
        s.Heroes[hero] = inst;
        s.Bump("hero_actions");
        return null;
    }
}

namespace GustavosGame.Shared;

// ── Forschung ────────────────────────────────────────────────────────────────
public sealed record ResearchDef(
    ResearchType Type, string Name, string Branch, int MaxLevel,
    ResourceBundle BaseCost, int BaseSeconds, double BonusPerLevel, int LabLevelRequired);

// ── Helden ───────────────────────────────────────────────────────────────────
public sealed record HeroDef(
    HeroType Type, string Name, string Description, int MaxLevel,
    int ShardsToRecruit, int ShardsPerLevel, double BonusPerLevel);

/// <summary>Kataloge für Forschung, Helden, VIP und Items. Reine Balance-Daten.</summary>
public static class Catalogs
{
    // ── Forschungsbaum ───────────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<ResearchType, ResearchDef> Research =
        new Dictionary<ResearchType, ResearchDef>
        {
            [ResearchType.FoodProduction]  = new(ResearchType.FoodProduction,  "Landwirtschaft",   "Wirtschaft", 20, new ResourceBundle(Wood: 200, Steel: 100), 120, 0.05, 1),
            [ResearchType.WoodProduction]  = new(ResearchType.WoodProduction,  "Forstwirtschaft",  "Wirtschaft", 20, new ResourceBundle(Food: 200, Steel: 100), 120, 0.05, 1),
            [ResearchType.SteelProduction] = new(ResearchType.SteelProduction, "Metallurgie",      "Wirtschaft", 20, new ResourceBundle(Food: 250, Wood: 250), 150, 0.05, 2),
            [ResearchType.FuelProduction]  = new(ResearchType.FuelProduction,  "Raffination",      "Wirtschaft", 20, new ResourceBundle(Wood: 300, Steel: 200), 180, 0.05, 3),
            [ResearchType.StorageCapacity] = new(ResearchType.StorageCapacity, "Lagerlogistik",    "Wirtschaft", 20, new ResourceBundle(Wood: 400, Steel: 200), 200, 0.08, 2),

            [ResearchType.InfantryPower]   = new(ResearchType.InfantryPower,   "Nahkampfdrill",    "Militär",    20, new ResourceBundle(Food: 300, Steel: 200), 180, 0.04, 2),
            [ResearchType.ShooterPower]    = new(ResearchType.ShooterPower,    "Ballistik",        "Militär",    20, new ResourceBundle(Food: 300, Steel: 250), 180, 0.04, 3),
            [ResearchType.VehiclePower]    = new(ResearchType.VehiclePower,    "Fahrzeugtechnik",  "Militär",    20, new ResourceBundle(Steel: 400, Fuel: 200), 220, 0.04, 4),
            [ResearchType.TroopHealth]     = new(ResearchType.TroopHealth,     "Panzerung",        "Militär",    20, new ResourceBundle(Steel: 350, Wood: 200), 200, 0.04, 3),
            [ResearchType.TrainingSpeed]   = new(ResearchType.TrainingSpeed,   "Ausbildung",       "Militär",    20, new ResourceBundle(Food: 400, Wood: 300), 200, 0.05, 2),

            [ResearchType.WallDefense]     = new(ResearchType.WallDefense,     "Befestigung",      "Verteidigung",20, new ResourceBundle(Wood: 400, Steel: 300), 200, 0.05, 2),
            [ResearchType.MarchSpeed]      = new(ResearchType.MarchSpeed,      "Logistik",         "Verteidigung",20, new ResourceBundle(Fuel: 300, Steel: 150), 180, 0.05, 3),
            [ResearchType.HealingSpeed]    = new(ResearchType.HealingSpeed,    "Feldmedizin",      "Verteidigung",20, new ResourceBundle(Food: 350, Wood: 250), 180, 0.06, 2),
            [ResearchType.GatherYield]     = new(ResearchType.GatherYield,     "Sammeleffizienz",  "Verteidigung",20, new ResourceBundle(Food: 300, Wood: 300), 180, 0.05, 1),
        };

    public static ResourceBundle ResearchCost(ResearchType t, int targetLevel)
        => Research[t].BaseCost.Scale(Math.Pow(GameConfig.CostGrowthPerLevel, targetLevel - 1));

    public static int ResearchSeconds(ResearchType t, int targetLevel)
        => (int)Math.Round(Research[t].BaseSeconds * Math.Pow(GameConfig.TimeGrowthPerLevel, targetLevel - 1));

    // ── Helden ───────────────────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<HeroType, HeroDef> Heroes =
        new Dictionary<HeroType, HeroDef>
        {
            [HeroType.Provisioner] = new(HeroType.Provisioner, "Versorger Vera", "Erhöht die Rohstoffproduktion.", 30, 10, 5, 0.03),
            [HeroType.Warlord]     = new(HeroType.Warlord,     "Kriegsherr Kane", "Erhöht den Truppenangriff.",    30, 10, 5, 0.03),
            [HeroType.Medic]       = new(HeroType.Medic,       "Sani Sam",       "Beschleunigt die Heilung.",      30, 10, 5, 0.04),
            [HeroType.Scout]       = new(HeroType.Scout,       "Späher Skarr",   "Beschleunigt Märsche & Sammeln.",30, 10, 5, 0.04),
        };

    // ── VIP (nie kaufbar – Punkte nur über Login/Events) ─────────────────────
    /// <summary>Kumulierte Punkte, die für VIP-Level 1..15 nötig sind.</summary>
    public static readonly long[] VipThresholds =
        { 0, 100, 300, 700, 1500, 3000, 6000, 12000, 24000, 48000, 96000, 180000, 320000, 560000, 1_000_000 };

    public static int MaxVipLevel => VipThresholds.Length - 1;

    public static int VipLevelForPoints(long points)
    {
        int lvl = 0;
        for (int i = 1; i < VipThresholds.Length; i++)
            if (points >= VipThresholds[i]) lvl = i; else break;
        return lvl;
    }

    /// <summary>VIP-Produktionsbonus: +2,5% je Level.</summary>
    public static double VipProductionBonus(int vipLevel) => vipLevel * 0.025;
    /// <summary>VIP-Baubeschleunigung: +2% je Level.</summary>
    public static double VipBuildBonus(int vipLevel) => vipLevel * 0.02;

    // ── Items ────────────────────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<ItemType, string> ItemNames =
        new Dictionary<ItemType, string>
        {
            [ItemType.Speedup5m] = "Beschleuniger 5 Min",
            [ItemType.Speedup60m] = "Beschleuniger 1 Std",
            [ItemType.Speedup8h] = "Beschleuniger 8 Std",
            [ItemType.FoodPack] = "Nahrungspaket",
            [ItemType.WoodPack] = "Materialpaket",
            [ItemType.SteelPack] = "Stahlpaket",
            [ItemType.FuelPack] = "Treibstoffpaket",
            [ItemType.GoldPouch] = "Goldbeutel",
            [ItemType.HeroShard] = "Heldensplitter",
            [ItemType.VipToken] = "VIP-Marke",
            [ItemType.ProductionBoost] = "Produktions-Boost (8 Std, +25%)",
            [ItemType.TrainingBoost] = "Trainings-Boost (8 Std, +25%)",
            [ItemType.MarchBoost] = "Marsch-Boost (1 Std, +50%)",
            [ItemType.Shield8h] = "Schutzschild 8 Std",
            [ItemType.Shield24h] = "Schutzschild 24 Std",
            [ItemType.CommonChest] = "Gewöhnliche Truhe",
            [ItemType.RareChest] = "Seltene Truhe",
            [ItemType.EpicChest] = "Epische Truhe",
        };
}

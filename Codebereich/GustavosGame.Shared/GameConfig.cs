namespace GustavosGame.Shared;

/// <summary>Statische Bauplan-Daten eines Gebäudes.</summary>
public sealed record BuildingDef(
    BuildingType Type,
    string Name,
    int MaxLevel,
    ResourceType? Produces,          // welchen Rohstoff das Gebäude erzeugt (null = kein Produzent)
    double BaseProducePerHour,       // Produktion pro Stunde auf Level 1
    ResourceBundle BaseCost,         // Baukosten Level 1 (skaliert mit Level)
    int BaseBuildSeconds);           // Bauzeit Level 1 in Sekunden (skaliert mit Level)

/// <summary>Statische Kampf-/Kostenwerte einer Truppengattung.</summary>
public sealed record TroopDef(
    TroopType Type,
    string Name,
    TroopType StrongAgainst,
    int Attack,
    int Defense,
    int Health,
    ResourceBundle Cost,             // Kosten pro einzelner Einheit
    int TrainSeconds,                // Trainingszeit pro Einheit
    int Power);                      // Machtpunkte pro Einheit (fürs Ranking)

/// <summary>
/// Zentrale Spielbalance. Alle Zahlen bewusst an einem Ort, damit Tuning trivial ist.
/// Server ist autoritativ – der Client zeigt diese Werte nur an.
/// </summary>
public static class GameConfig
{
    // Wachstumsfaktoren: Kosten/Zeit steigen exponentiell, Produktion linear pro Level.
    public const double CostGrowthPerLevel = 1.45;   // Kosten *1.45 je Level
    public const double TimeGrowthPerLevel = 1.35;   // Bauzeit *1.35 je Level

    /// <summary>Kosten eines Gebäudes für das ANGEPEILTE Level (1-basiert).</summary>
    public static ResourceBundle UpgradeCost(BuildingType type, int targetLevel)
    {
        var def = Buildings[type];
        double factor = Math.Pow(CostGrowthPerLevel, targetLevel - 1);
        return def.BaseCost.Scale(factor);
    }

    /// <summary>Bauzeit in Sekunden für das angepeilte Level.</summary>
    public static int UpgradeSeconds(BuildingType type, int targetLevel)
    {
        var def = Buildings[type];
        return (int)Math.Round(def.BaseBuildSeconds * Math.Pow(TimeGrowthPerLevel, targetLevel - 1));
    }

    /// <summary>Produktion pro Stunde eines Gebäudes auf gegebenem Level.</summary>
    public static double ProductionPerHour(BuildingType type, int level)
    {
        var def = Buildings[type];
        if (def.Produces is null || level <= 0) return 0;
        return def.BaseProducePerHour * level;
    }

    /// <summary>Lagerkapazität pro Rohstoff, abhängig vom Warehouse-Level (Gold ist unbegrenzt).</summary>
    public static double StorageCapacity(int warehouseLevel)
        => 2000 + 3000.0 * warehouseLevel * warehouseLevel;   // quadratischer Ausbau

    // ── Gebäude-Katalog ─────────────────────────────────────────────────────
    public static readonly IReadOnlyDictionary<BuildingType, BuildingDef> Buildings =
        new Dictionary<BuildingType, BuildingDef>
        {
            [BuildingType.Headquarters] = new(BuildingType.Headquarters, "Kommandozentrale", 30, null, 0,
                new ResourceBundle(Food: 500, Wood: 800, Steel: 200), 60),
            [BuildingType.Farm] = new(BuildingType.Farm, "Farm", 30, ResourceType.Food, 120,
                new ResourceBundle(Wood: 100), 30),
            [BuildingType.Sawmill] = new(BuildingType.Sawmill, "Sägewerk", 30, ResourceType.Wood, 100,
                new ResourceBundle(Food: 100), 30),
            [BuildingType.SteelMill] = new(BuildingType.SteelMill, "Stahlwerk", 30, ResourceType.Steel, 60,
                new ResourceBundle(Food: 150, Wood: 150), 45),
            [BuildingType.Refinery] = new(BuildingType.Refinery, "Raffinerie", 30, ResourceType.Fuel, 40,
                new ResourceBundle(Wood: 200, Steel: 100), 60),
            [BuildingType.Warehouse] = new(BuildingType.Warehouse, "Lager", 30, null, 0,
                new ResourceBundle(Wood: 300, Steel: 100), 45),
            [BuildingType.Barracks] = new(BuildingType.Barracks, "Kaserne", 30, null, 0,
                new ResourceBundle(Food: 200, Wood: 300, Steel: 100), 60),
            [BuildingType.Hospital] = new(BuildingType.Hospital, "Lazarett", 30, null, 0,
                new ResourceBundle(Food: 200, Wood: 200, Steel: 150), 60),
            [BuildingType.Wall] = new(BuildingType.Wall, "Mauer", 30, null, 0,
                new ResourceBundle(Wood: 400, Steel: 300), 90),
            [BuildingType.ResearchLab] = new(BuildingType.ResearchLab, "Labor", 30, null, 0,
                new ResourceBundle(Food: 300, Wood: 400, Steel: 250), 90),
            [BuildingType.Embassy] = new(BuildingType.Embassy, "Botschaft", 30, null, 0,
                new ResourceBundle(Food: 250, Wood: 350, Steel: 150), 75),
        };

    // ── Truppen-Katalog (Stein-Schere-Papier) ───────────────────────────────
    public const double CounterBonus = 1.5;   // Schaden *1.5 gegen die gekonterte Gattung

    public static readonly IReadOnlyDictionary<TroopType, TroopDef> Troops =
        new Dictionary<TroopType, TroopDef>
        {
            [TroopType.Infantry] = new(TroopType.Infantry, "Infanterie", TroopType.Shooter,
                Attack: 10, Defense: 12, Health: 20,
                Cost: new ResourceBundle(Food: 50, Wood: 30), TrainSeconds: 20, Power: 4),
            [TroopType.Shooter] = new(TroopType.Shooter, "Schützen", TroopType.Vehicle,
                Attack: 14, Defense: 8, Health: 14,
                Cost: new ResourceBundle(Food: 40, Steel: 40), TrainSeconds: 25, Power: 5),
            [TroopType.Vehicle] = new(TroopType.Vehicle, "Fahrzeuge", TroopType.Infantry,
                Attack: 20, Defense: 18, Health: 40,
                Cost: new ResourceBundle(Food: 60, Steel: 80, Fuel: 40), TrainSeconds: 45, Power: 12),
        };

    /// <summary>Truppen-Kapazität der Kaserne (wie viele gleichzeitig trainierbar).</summary>
    public static int TrainingCapacity(int barracksLevel) => 5 + barracksLevel * 5;

    /// <summary>Ressourcengebäude können mehrfach gebaut werden (hinter der Mauer). Rest ist einmalig.</summary>
    public static bool IsResourceBuilding(BuildingType t) =>
        t is BuildingType.Farm or BuildingType.Sawmill or BuildingType.SteelMill or BuildingType.Refinery;

    /// <summary>Maximale Anzahl je Ressourcengebäude-Typ, abhängig vom HQ-Level (wie in LEWZ).</summary>
    public static int ResourceBuildingLimit(int hqLevel) => Math.Min(6, 1 + hqLevel / 2);
}

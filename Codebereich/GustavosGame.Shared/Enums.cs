namespace GustavosGame.Shared;

/// <summary>Rohstoff-Arten der Endzeit-Basis.</summary>
public enum ResourceType
{
    Food,     // Nahrung  – Truppen am Leben halten
    Wood,     // Material – Bau von Gebäuden
    Steel,    // Stahl    – höhere Ausbaustufen & Fahrzeuge
    Fuel,     // Treibstoff – Fahrzeuge & Marschzeiten
    Gold      // Premium-/Soft-Währung (F2P: NUR über Events verdienbar, nie kaufbar)
}

/// <summary>Gebäude-Typen. HQ bestimmt das maximale Level aller anderen Gebäude.</summary>
public enum BuildingType
{
    Headquarters,  // Kommandozentrale – Kern der Basis
    Farm,          // Nahrungsproduktion
    Sawmill,       // Materialproduktion
    SteelMill,     // Stahlproduktion
    Refinery,      // Treibstoffproduktion
    Warehouse,     // Lager – schützt Rohstoffe vor Plünderung + Kapazität
    Barracks,      // Kaserne – trainiert Truppen
    Hospital,      // Lazarett – heilt verwundete Truppen
    Wall,          // Mauer – Verteidigungsbonus
    ResearchLab,   // Labor – schaltet Forschung frei
    Embassy        // Botschaft – Allianz-Hilfe & -Verstärkung
}

/// <summary>Truppen-Typen mit klassischem Stein-Schere-Papier.</summary>
public enum TroopType
{
    Infantry,  // Nahkämpfer – stark gegen Schützen
    Shooter,   // Schützen   – stark gegen Fahrzeuge
    Vehicle    // Fahrzeuge  – stark gegen Infanterie
}

/// <summary>Forschungs-Knoten (permanente Boni). In drei Zweige gruppiert.</summary>
public enum ResearchType
{
    // Wirtschaft
    FoodProduction, WoodProduction, SteelProduction, FuelProduction, StorageCapacity,
    // Militär
    InfantryPower, ShooterPower, VehiclePower, TroopHealth, TrainingSpeed,
    // Verteidigung / Logistik
    WallDefense, MarchSpeed, HealingSpeed, GatherYield
}

/// <summary>Held-Typen. Helden geben passive Boni und werden über Splitter (Events) rekrutiert.</summary>
public enum HeroType
{
    Provisioner,  // Versorger – Wirtschaftsbonus
    Warlord,      // Kriegsherr – Angriffsbonus
    Medic,        // Sanitäter – Heilungsbonus
    Scout         // Späher – Marsch-/Sammelbonus
}

/// <summary>Zeitlich begrenzte Verstärkungen (aus Items/Events/Helden).</summary>
public enum BuffType
{
    Production,      // Rohstoffproduktion x
    TrainingSpeed,   // Trainingszeit /
    MarchSpeed,      // Marschzeit /
    CombatAttack,    // Angriff x
    CombatDefense    // Verteidigung x
}

/// <summary>Inventar-Gegenstände. Werden über den Event-Basar & Truhen erworben.</summary>
public enum ItemType
{
    // Beschleuniger (Bau/Training/Forschung/Heilung), in Minuten
    Speedup5m, Speedup60m, Speedup8h,
    // Rohstoffpakete
    FoodPack, WoodPack, SteelPack, FuelPack,
    // Währung / Fortschritt
    GoldPouch, HeroShard, VipToken,
    // Aktivierbare Buffs
    ProductionBoost, TrainingBoost, MarchBoost,
    // Schutz
    Shield8h, Shield24h,
    // Truhen (öffnen -> Zufallsbelohnung)
    CommonChest, RareChest, EpicChest
}

/// <summary>Rang innerhalb einer Allianz.</summary>
public enum AllianceRank { Leader, Officer, Member }

/// <summary>Chat-Kanäle.</summary>
public enum ChatChannel { World, Alliance }

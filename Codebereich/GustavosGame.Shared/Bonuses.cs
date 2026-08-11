namespace GustavosGame.Shared;

/// <summary>
/// Aggregiert alle Boni-Quellen (Forschung, Helden, VIP, aktive Buffs) zu Multiplikatoren.
/// Bewusst in Shared, damit Server-Produktion, Kampf und Client-Anzeige exakt dieselbe
/// Mathematik verwenden.
/// </summary>
public static class Bonuses
{
    private static double ActiveBuff(PlayerState s, BuffType type, DateTime now)
        => s.Buffs.Where(b => b.Type == type && b.FinishUtc > now).Sum(b => b.Magnitude);

    private static double Research(PlayerState s, ResearchType t)
        => s.ResearchLevel(t) * Catalogs.Research[t].BonusPerLevel;

    private static double Hero(PlayerState s, HeroType t)
        => s.HeroLevel(t) * Catalogs.Heroes[t].BonusPerLevel;

    /// <summary>Produktions-Multiplikator für einen Rohstoff (1.0 = keine Boni).</summary>
    public static double Production(PlayerState s, ResourceType r, DateTime now)
    {
        double bonus = Catalogs.VipProductionBonus(s.Vip.Level)
                     + Hero(s, HeroType.Provisioner)
                     + ActiveBuff(s, BuffType.Production, now);
        bonus += r switch
        {
            ResourceType.Food => Research(s, ResearchType.FoodProduction),
            ResourceType.Wood => Research(s, ResearchType.WoodProduction),
            ResourceType.Steel => Research(s, ResearchType.SteelProduction),
            ResourceType.Fuel => Research(s, ResearchType.FuelProduction),
            _ => 0
        };
        return 1 + bonus;
    }

    /// <summary>Faktor, durch den Bauzeiten geteilt werden (>= 1).</summary>
    public static double BuildSpeed(PlayerState s)
        => 1 + Catalogs.VipBuildBonus(s.Vip.Level);

    /// <summary>Faktor, durch den Trainingszeiten geteilt werden.</summary>
    public static double TrainingSpeed(PlayerState s, DateTime now)
        => 1 + Research(s, ResearchType.TrainingSpeed) + ActiveBuff(s, BuffType.TrainingSpeed, now);

    /// <summary>Faktor, durch den Heilzeiten geteilt werden.</summary>
    public static double HealingSpeed(PlayerState s)
        => 1 + Research(s, ResearchType.HealingSpeed) + Hero(s, HeroType.Medic);

    /// <summary>Faktor, durch den Marschzeiten geteilt werden.</summary>
    public static double MarchSpeed(PlayerState s, DateTime now)
        => 1 + Research(s, ResearchType.MarchSpeed) + Hero(s, HeroType.Scout) + ActiveBuff(s, BuffType.MarchSpeed, now);

    /// <summary>Multiplikator auf Sammelerträge.</summary>
    public static double Gather(PlayerState s)
        => 1 + Research(s, ResearchType.GatherYield) + Hero(s, HeroType.Scout);

    /// <summary>Lagerkapazitäts-Multiplikator aus Forschung.</summary>
    public static double Storage(PlayerState s)
        => 1 + Research(s, ResearchType.StorageCapacity);

    /// <summary>Angriffs-Multiplikator einer Truppengattung.</summary>
    public static double TroopAttack(PlayerState s, TroopType t, DateTime now)
    {
        double bonus = Hero(s, HeroType.Warlord) + ActiveBuff(s, BuffType.CombatAttack, now);
        bonus += t switch
        {
            TroopType.Infantry => Research(s, ResearchType.InfantryPower),
            TroopType.Shooter => Research(s, ResearchType.ShooterPower),
            TroopType.Vehicle => Research(s, ResearchType.VehiclePower),
            _ => 0
        };
        return 1 + bonus;
    }

    /// <summary>Lebenspunkte-Multiplikator aller Truppen.</summary>
    public static double TroopHealth(PlayerState s, DateTime now)
        => 1 + Research(s, ResearchType.TroopHealth) + ActiveBuff(s, BuffType.CombatDefense, now);

    /// <summary>Verteidigungsbonus der Mauer (Level + Forschung).</summary>
    public static double WallDefense(PlayerState s)
        => s.LevelOf(BuildingType.Wall) * 0.05 + Research(s, ResearchType.WallDefense);
}

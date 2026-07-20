using GustavosGame.Shared;

namespace GustavosGame.Server;

/// <summary>
/// Autoritative Kern-Spiellogik. Kein Zustand hier – alle Methoden nehmen einen
/// <see cref="PlayerState"/> und mutieren ihn. Persistenz macht der Aufrufer.
/// </summary>
public sealed class GameService
{
    private static readonly Random Rng = new();

    /// <summary>Frisch registrierter Spieler: Basis, Startkapital, Startinventar, Kartenposition.</summary>
    public PlayerState NewPlayer(string id, string name)
    {
        var s = new PlayerState
        {
            PlayerId = id,
            Name = name,
            Resources = new ResourceBundle(Food: 1500, Wood: 1500, Steel: 600, Fuel: 300, Gold: 100),
            LastTickUtc = DateTime.UtcNow,
            Buildings = new()
            {
                new Building { Type = BuildingType.Headquarters, Level = 1 },
                new Building { Type = BuildingType.Farm,         Level = 1 },
                new Building { Type = BuildingType.Sawmill,      Level = 1 },
                new Building { Type = BuildingType.SteelMill,    Level = 1 },
                new Building { Type = BuildingType.Refinery,     Level = 1 },
                new Building { Type = BuildingType.Warehouse,    Level = 1 },
                new Building { Type = BuildingType.Barracks,     Level = 1 },
                new Building { Type = BuildingType.Hospital,     Level = 1 },
                new Building { Type = BuildingType.Wall,         Level = 1 },
                new Building { Type = BuildingType.ResearchLab,  Level = 1 },
                new Building { Type = BuildingType.Embassy,      Level = 1 },
            },
            Coord = new Coord { X = Rng.Next(0, 1000), Y = Rng.Next(0, 1000) },
            Inventory = new()
            {
                [ItemType.Speedup60m] = 3,
                [ItemType.FoodPack] = 2,
                [ItemType.CommonChest] = 1,
            },
        };
        s.Counters["hq_level"] = 1;
        return s;
    }

    // ── Zeit-Fortschritt: Kern der Server-Autorität ──────────────────────────

    public void Accrue(PlayerState s, DateTime nowUtc)
    {
        // Abgelaufene Buffs entfernen.
        s.Buffs.RemoveAll(b => b.FinishUtc <= nowUtc);

        // Fertige Gebäude-Upgrades.
        foreach (var b in s.Buildings)
            if (b.UpgradeFinishUtc is { } fin && fin <= nowUtc)
            {
                b.Level++;
                b.UpgradeFinishUtc = null;
            }
        s.Counters["hq_level"] = s.LevelOf(BuildingType.Headquarters);

        // Fertiges Training.
        for (int i = s.TrainingQueue.Count - 1; i >= 0; i--)
            if (s.TrainingQueue[i].FinishUtc <= nowUtc)
            {
                var o = s.TrainingQueue[i];
                s.Troops[o.Troop] = s.Troops.GetValueOrDefault(o.Troop) + o.Count;
                s.TrainingQueue.RemoveAt(i);
            }

        // Fertige Heilung.
        if (s.Healing is { } h && h.FinishUtc <= nowUtc)
        {
            foreach (var (t, c) in h.Troops)
            {
                s.Troops[t] = s.Troops.GetValueOrDefault(t) + c;
                int w = s.WoundedTroops.GetValueOrDefault(t) - c;
                if (w > 0) s.WoundedTroops[t] = w; else s.WoundedTroops.Remove(t);
            }
            s.Healing = null;
        }

        // Fertige Forschung.
        if (s.ActiveResearch is { } r && r.FinishUtc <= nowUtc)
        {
            s.Research[r.Tech] = s.ResearchLevel(r.Tech) + 1;
            s.ActiveResearch = null;
        }

        // Rohstoffproduktion (nach Upgrades/Forschung, damit neue Boni sofort zählen).
        double hours = (nowUtc - s.LastTickUtc).TotalHours;
        if (hours > 0)
        {
            double cap = GameConfig.StorageCapacity(s.LevelOf(BuildingType.Warehouse)) * Bonuses.Storage(s);
            var res = s.Resources;
            foreach (var b in s.Buildings)
            {
                double perHour = GameConfig.ProductionPerHour(b.Type, b.Level);
                if (perHour <= 0) continue;
                var rt = GameConfig.Buildings[b.Type].Produces!.Value;
                perHour *= Bonuses.Production(s, rt, nowUtc);
                double current = res.Get(rt);
                double next = current >= cap ? current : Math.Min(cap, current + perHour * hours);
                res = res.With(rt, next);
            }
            s.Resources = res;
        }

        // VIP-Level konsistent aus Punkten ableiten.
        s.Vip.Level = Catalogs.VipLevelForPoints(s.Vip.Points);

        s.LastTickUtc = nowUtc;
    }

    // ── Bau / Training / Heilung / Forschung ─────────────────────────────────

    /// <summary>Baut ein Gebäude aus – adressiert über seinen Index in der Gebäudeliste (mehrere gleicher Art möglich).</summary>
    public string? StartUpgrade(PlayerState s, int id)
    {
        if (id < 0 || id >= s.Buildings.Count) return "Gebäude existiert nicht.";
        var b = s.Buildings[id];
        if (b.UpgradeFinishUtc is not null) return "Dieses Gebäude baut bereits aus.";

        var type = b.Type;
        var def = GameConfig.Buildings[type];
        if (b.Level >= def.MaxLevel) return "Maximales Level erreicht.";
        if (type != BuildingType.Headquarters && b.Level >= s.LevelOf(BuildingType.Headquarters))
            return "Kommandozentrale muss zuerst ausgebaut werden.";

        int target = b.Level + 1;
        var cost = GameConfig.UpgradeCost(type, target);
        if (!s.Resources.Covers(cost)) return "Nicht genug Rohstoffe.";

        s.Resources = s.Resources.Subtract(cost);
        int seconds = (int)Math.Round(GameConfig.UpgradeSeconds(type, target) / Bonuses.BuildSpeed(s));
        b.UpgradeFinishUtc = s.LastTickUtc.AddSeconds(seconds);
        s.Bump("upgrades_started");
        return null;
    }

    /// <summary>Errichtet ein WEITERES Ressourcengebäude (hinter der Mauer), begrenzt durchs HQ-Level.</summary>
    public string? Construct(PlayerState s, BuildingType type)
    {
        if (!GameConfig.IsResourceBuilding(type)) return "Nur Ressourcengebäude sind mehrfach baubar.";
        int count = s.Buildings.Count(b => b.Type == type);
        int limit = GameConfig.ResourceBuildingLimit(s.LevelOf(BuildingType.Headquarters));
        if (count >= limit) return $"Limit erreicht ({count}/{limit}). Baue zuerst die Kommandozentrale aus.";

        var cost = GameConfig.UpgradeCost(type, 1);
        if (!s.Resources.Covers(cost)) return "Nicht genug Rohstoffe.";

        s.Resources = s.Resources.Subtract(cost);
        int seconds = (int)Math.Round(GameConfig.UpgradeSeconds(type, 1) / Bonuses.BuildSpeed(s));
        // Neubau startet auf Level 0 und wird beim Fertigwerden auf Level 1 gehoben.
        s.Buildings.Add(new Building { Type = type, Level = 0, UpgradeFinishUtc = s.LastTickUtc.AddSeconds(seconds) });
        s.Bump("upgrades_started");
        return null;
    }

    public (string? error, int trained) StartTraining(PlayerState s, TroopType troop, int count)
    {
        if (count <= 0) return ("Ungültige Anzahl.", 0);
        int barracks = s.LevelOf(BuildingType.Barracks);
        if (barracks <= 0) return ("Keine Kaserne.", 0);

        int inQueue = s.TrainingQueue.Sum(o => o.Count);
        int free = GameConfig.TrainingCapacity(barracks) - inQueue;
        if (free <= 0) return ("Kaserne ausgelastet.", 0);
        if (count > free) count = free;

        var def = GameConfig.Troops[troop];
        var totalCost = def.Cost.Scale(count);
        if (!s.Resources.Covers(totalCost)) return ("Nicht genug Rohstoffe.", 0);

        s.Resources = s.Resources.Subtract(totalCost);
        int seconds = (int)Math.Round((long)def.TrainSeconds * count / Bonuses.TrainingSpeed(s, s.LastTickUtc));
        s.TrainingQueue.Add(new TrainingOrder { Troop = troop, Count = count, FinishUtc = s.LastTickUtc.AddSeconds(seconds) });
        s.Bump("troops_trained", count);
        return (null, count);
    }

    /// <summary>Heilt (einen Teil der) verwundeten Truppen im Lazarett gegen Nahrung + Zeit.</summary>
    public string? StartHealing(PlayerState s, Dictionary<TroopType, int>? request)
    {
        if (s.Healing is not null) return "Lazarett ist bereits belegt.";
        if (s.WoundedTroops.Count == 0) return "Keine verwundeten Truppen.";
        if (s.LevelOf(BuildingType.Hospital) <= 0) return "Kein Lazarett.";

        // Zu heilende Menge bestimmen (leer = alle).
        var toHeal = new Dictionary<TroopType, int>();
        foreach (var (t, wounded) in s.WoundedTroops)
        {
            int want = request is null || request.Count == 0 ? wounded : Math.Min(wounded, request.GetValueOrDefault(t));
            if (want > 0) toHeal[t] = want;
        }
        if (toHeal.Count == 0) return "Nichts zu heilen.";

        // Kosten: 30% der Ausbildungs-Nahrung, Zeit: 40% der Trainingszeit.
        double foodCost = 0; double seconds = 0;
        foreach (var (t, c) in toHeal)
        {
            var def = GameConfig.Troops[t];
            foodCost += def.Cost.Food * 0.3 * c;
            seconds += def.TrainSeconds * 0.4 * c;
        }
        var cost = new ResourceBundle(Food: Math.Round(foodCost));
        if (!s.Resources.Covers(cost)) return "Nicht genug Nahrung für die Heilung.";

        s.Resources = s.Resources.Subtract(cost);
        seconds /= Bonuses.HealingSpeed(s);
        s.Healing = new HealOrder { Troops = toHeal, FinishUtc = s.LastTickUtc.AddSeconds(seconds) };
        return null;
    }

    public string? StartResearch(PlayerState s, ResearchType tech)
    {
        if (s.ActiveResearch is not null) return "Es läuft bereits eine Forschung.";
        var def = Catalogs.Research[tech];
        if (s.LevelOf(BuildingType.ResearchLab) < def.LabLevelRequired)
            return $"Labor muss mindestens Stufe {def.LabLevelRequired} sein.";

        int level = s.ResearchLevel(tech);
        if (level >= def.MaxLevel) return "Maximale Forschungsstufe erreicht.";

        int target = level + 1;
        var cost = Catalogs.ResearchCost(tech, target);
        if (!s.Resources.Covers(cost)) return "Nicht genug Rohstoffe.";

        s.Resources = s.Resources.Subtract(cost);
        int seconds = (int)Math.Round(Catalogs.ResearchSeconds(tech, target) / Bonuses.BuildSpeed(s));
        s.ActiveResearch = new ResearchOrder { Tech = tech, FinishUtc = s.LastTickUtc.AddSeconds(seconds) };
        s.Bump("research_started");
        return null;
    }

    /// <summary>Beschleuniger aus dem Inventar auf einen laufenden Timer anwenden.</summary>
    public string? ApplySpeedup(PlayerState s, string kind)
    {
        DateTime now = s.LastTickUtc;
        Action<int> reduce;
        DateTime? finish;

        if (kind.StartsWith("build:", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(kind["build:".Length..], out var bid) && bid >= 0 && bid < s.Buildings.Count
            && s.Buildings[bid].UpgradeFinishUtc is not null)
        {
            var bld = s.Buildings[bid];
            finish = bld.UpgradeFinishUtc;
            reduce = min => bld.UpgradeFinishUtc = bld.UpgradeFinishUtc!.Value.AddMinutes(-min);
        }
        else if (kind.Equals("research", StringComparison.OrdinalIgnoreCase) && s.ActiveResearch is { } ar)
        {
            finish = ar.FinishUtc; reduce = min => ar.FinishUtc = ar.FinishUtc.AddMinutes(-min);
        }
        else if (kind.Equals("heal", StringComparison.OrdinalIgnoreCase) && s.Healing is { } hl)
        {
            finish = hl.FinishUtc; reduce = min => hl.FinishUtc = hl.FinishUtc.AddMinutes(-min);
        }
        else if (kind.Equals("train", StringComparison.OrdinalIgnoreCase) && s.TrainingQueue.Count > 0)
        {
            var o = s.TrainingQueue[0]; finish = o.FinishUtc; reduce = min => o.FinishUtc = o.FinishUtc.AddMinutes(-min);
        }
        else return "Kein passender laufender Auftrag.";

        double remaining = (finish!.Value - now).TotalMinutes;
        if (remaining <= 0) return "Auftrag ist praktisch fertig.";

        // Günstigsten passenden Beschleuniger wählen und anwenden.
        int minutes = PickSpeedup(s, remaining);
        if (minutes == 0) return "Keine Beschleuniger im Inventar.";
        reduce(minutes);
        return null;
    }

    private static int PickSpeedup(PlayerState s, double remainingMinutes)
    {
        (ItemType item, int min)[] tiers =
        {
            (ItemType.Speedup5m, 5), (ItemType.Speedup60m, 60), (ItemType.Speedup8h, 480)
        };
        var owned = tiers.Where(t => s.Inventory.GetValueOrDefault(t.item) > 0).OrderBy(t => t.min).ToList();
        if (owned.Count == 0) return 0;

        // Kleinster Beschleuniger, der den Auftrag komplett abschließt; sonst der größte (Teilfortschritt).
        var finisher = owned.Where(t => t.min >= remainingMinutes).ToList();
        var chosen = finisher.Count > 0 ? finisher[0] : owned[^1];

        s.Inventory[chosen.item]--;
        if (s.Inventory[chosen.item] <= 0) s.Inventory.Remove(chosen.item);
        return chosen.min;
    }

    // ── Kampf ────────────────────────────────────────────────────────────────

    public BattleResponse Battle(PlayerState s, int hordeLevel, DateTime now)
    {
        hordeLevel = Math.Clamp(hordeLevel, 1, 50);
        if (s.Troops.Values.Sum() <= 0)
            return new BattleResponse(false, new Dictionary<TroopType, int>(), new Dictionary<TroopType, int>(), new ResourceBundle(), "Keine Truppen für einen Angriff.");

        double atk = PlayerAttack(s, now);
        double hp = PlayerEffectiveHp(s, now);
        double hordeHp = 200.0 * hordeLevel;
        double hordeAtk = 30.0 * hordeLevel;

        bool victory = hordeHp / Math.Max(1, atk) <= hp / Math.Max(1, hordeAtk);
        var loot = victory
            ? new ResourceBundle(Food: 200 * hordeLevel, Wood: 150 * hordeLevel, Steel: 80 * hordeLevel, Fuel: 40 * hordeLevel, Gold: 2 * hordeLevel)
            : new ResourceBundle();
        var (losses, wounded) = ApplyCasualties(s, hordeHp, hordeAtk, atk, hp, victory);
        if (victory) s.Resources = s.Resources.Add(loot);

        string log = victory
            ? $"Sieg gegen Horde Stufe {hordeLevel}! Beute gesichert."
            : $"Niederlage gegen Horde Stufe {hordeLevel}. Rückzug in die Basis.";
        return new BattleResponse(victory, losses, wounded, loot, log);
    }

    /// <summary>PvP: Angreifer gegen Verteidiger. Mutiert beide Zustände; gibt (Ergebnis, geplünderte Rohstoffe).</summary>
    public (BattleResponse result, ResourceBundle plunder) PvpBattle(PlayerState atkP, PlayerState defP, DateTime now)
    {
        double aAtk = PlayerAttack(atkP, now);
        double aHp = PlayerEffectiveHp(atkP, now);
        double dAtk = PlayerAttack(defP, now);
        double dHp = PlayerEffectiveHp(defP, now) * (1 + Bonuses.WallDefense(defP)); // Heimvorteil Mauer

        bool victory = dHp / Math.Max(1, aAtk) <= aHp / Math.Max(1, dAtk);

        // Verluste auf beiden Seiten.
        ApplyCasualties(atkP, dHp, dAtk, aAtk, aHp, victory);
        ApplyCasualties(defP, aHp, aAtk, dAtk, dHp, !victory);

        var plunder = new ResourceBundle();
        if (victory)
        {
            // Ungeschützten Anteil plündern: alles über der Lagerkapazität ist frei Haus,
            // plus bis zu 20% des geschützten Rests.
            double cap = GameConfig.StorageCapacity(defP.LevelOf(BuildingType.Warehouse)) * Bonuses.Storage(defP);
            foreach (var rt in new[] { ResourceType.Food, ResourceType.Wood, ResourceType.Steel, ResourceType.Fuel })
            {
                double have = defP.Resources.Get(rt);
                double unprotected = Math.Max(0, have - cap);
                double take = unprotected + Math.Min(have, cap) * 0.2;
                take = Math.Min(have, take);
                plunder = plunder.With(rt, take);
                defP.Resources = defP.Resources.With(rt, have - take);
            }
            atkP.Resources = atkP.Resources.Add(plunder);
        }

        string log = victory
            ? $"Sieg gegen {defP.Name}! {plunder.Food + plunder.Wood + plunder.Steel + plunder.Fuel:0} Rohstoffe geplündert."
            : $"Angriff auf {defP.Name} abgewehrt.";
        return (new BattleResponse(victory, new Dictionary<TroopType, int>(), new Dictionary<TroopType, int>(), plunder, log), plunder);
    }

    private static double PlayerAttack(PlayerState s, DateTime now)
        => s.Troops.Sum(kv => GameConfig.Troops[kv.Key].Attack * kv.Value * Bonuses.TroopAttack(s, kv.Key, now));

    private static double PlayerEffectiveHp(PlayerState s, DateTime now)
        => s.Troops.Sum(kv => GameConfig.Troops[kv.Key].Health * kv.Value)
           * Bonuses.TroopHealth(s, now) * (1 + Bonuses.WallDefense(s));

    /// <summary>Verteilt Verluste proportional; bei Sieg mehr Verwundete (heilbar), bei Niederlage mehr Tote.</summary>
    private static (Dictionary<TroopType, int> losses, Dictionary<TroopType, int> wounded)
        ApplyCasualties(PlayerState s, double enemyHp, double enemyAtk, double ownAtk, double ownHp, bool victory)
    {
        double dmgTaken = enemyAtk * Math.Min(enemyHp / Math.Max(1, ownAtk), ownHp / Math.Max(1, enemyAtk));
        double lossFrac = Math.Clamp(dmgTaken / Math.Max(1, ownHp), 0, victory ? 0.35 : 0.75);
        double woundedShare = victory ? 0.7 : 0.3;

        var losses = new Dictionary<TroopType, int>();
        var wounded = new Dictionary<TroopType, int>();
        foreach (var (type, cnt) in s.Troops.ToList())
        {
            int lost = (int)Math.Round(cnt * lossFrac);
            if (lost <= 0) continue;
            int wnd = (int)Math.Round(lost * woundedShare);
            int dead = lost - wnd;
            s.Troops[type] = cnt - lost;
            if (s.Troops[type] <= 0) s.Troops.Remove(type);
            if (wnd > 0) s.WoundedTroops[type] = s.WoundedTroops.GetValueOrDefault(type) + wnd;
            losses[type] = dead; wounded[type] = wnd;
        }
        return (losses, wounded);
    }

    // ── Ableitungen / Snapshot ───────────────────────────────────────────────

    public long ComputePower(PlayerState s)
    {
        long p = s.Buildings.Sum(b => (long)b.Level * 10);
        p += s.Troops.Sum(kv => (long)GameConfig.Troops[kv.Key].Power * kv.Value);
        p += s.Research.Sum(kv => (long)kv.Value * 8);
        p += s.Heroes.Sum(kv => (long)kv.Value.Level * 15);
        p += s.Vip.Level * 20L;
        return p;
    }

    public StateResponse BuildResponse(PlayerState s, DateTime now, string? allianceTag)
    {
        double cap = GameConfig.StorageCapacity(s.LevelOf(BuildingType.Warehouse)) * Bonuses.Storage(s);

        var buildings = s.Buildings.Select((b, id) =>
        {
            var def = GameConfig.Buildings[b.Type];
            int target = b.Level + 1;
            bool maxed = b.Level >= def.MaxLevel;
            var nextCost = maxed ? new ResourceBundle() : GameConfig.UpgradeCost(b.Type, target);
            return new BuildingView(id, b.Type, def.Name, b.Level, def.MaxLevel,
                GameConfig.ProductionPerHour(b.Type, b.Level) * (def.Produces is { } rt ? Bonuses.Production(s, rt, now) : 1),
                b.UpgradeFinishUtc is { } f ? ToUnix(f) : null,
                nextCost, maxed ? 0 : (int)Math.Round(GameConfig.UpgradeSeconds(b.Type, target) / Bonuses.BuildSpeed(s)),
                !maxed && s.Resources.Covers(nextCost),
                GameConfig.IsResourceBuilding(b.Type));
        }).ToList();

        var research = Catalogs.Research.Values.Select(def =>
        {
            int lvl = s.ResearchLevel(def.Type);
            bool maxed = lvl >= def.MaxLevel;
            var nextCost = maxed ? new ResourceBundle() : Catalogs.ResearchCost(def.Type, lvl + 1);
            bool unlocked = s.LevelOf(BuildingType.ResearchLab) >= def.LabLevelRequired;
            return new ResearchView(def.Type, def.Name, def.Branch, lvl, def.MaxLevel, nextCost,
                maxed ? 0 : (int)Math.Round(Catalogs.ResearchSeconds(def.Type, lvl + 1) / Bonuses.BuildSpeed(s)),
                !maxed && unlocked && s.Resources.Covers(nextCost), unlocked,
                s.ActiveResearch is { } ar && ar.Tech == def.Type ? ToUnix(ar.FinishUtc) : null);
        }).ToList();

        var heroes = Catalogs.Heroes.Values.Select(def =>
        {
            var inst = s.Heroes.GetValueOrDefault(def.Type) ?? new HeroInstance();
            int shardsToNext = inst.Level == 0 ? def.ShardsToRecruit : def.ShardsPerLevel;
            return new HeroView(def.Type, def.Name, def.Description, inst.Level, def.MaxLevel,
                inst.Shards, shardsToNext, inst.Level * def.BonusPerLevel);
        }).ToList();

        var inventory = s.Inventory.Where(kv => kv.Value > 0)
            .Select(kv => new InventoryView(kv.Key, Catalogs.ItemNames[kv.Key], kv.Value)).ToList();

        var buffs = s.Buffs.Select(b => new BuffView(b.Type, b.Magnitude, ToUnix(b.FinishUtc))).ToList();

        long? nextVip = s.Vip.Level < Catalogs.MaxVipLevel ? Catalogs.VipThresholds[s.Vip.Level + 1] : null;
        var vip = new VipView(s.Vip.Level, s.Vip.Points, Catalogs.MaxVipLevel, nextVip, Catalogs.VipProductionBonus(s.Vip.Level));

        return new StateResponse(
            s.PlayerId, s.Name, s.Resources, cap, buildings,
            new Dictionary<TroopType, int>(s.Troops), new Dictionary<TroopType, int>(s.WoundedTroops),
            s.TrainingQueue.Select(o => new TrainingView(o.Troop, o.Count, ToUnix(o.FinishUtc))).ToList(),
            s.Healing is { } hl ? new HealingView(new Dictionary<TroopType, int>(hl.Troops), ToUnix(hl.FinishUtc)) : null,
            research, heroes, inventory, buffs, vip,
            EventService.BuildView(s, now),
            s.ShieldUntilUtc is { } su ? ToUnix(su) : null,
            s.Coord.X, s.Coord.Y, s.AllianceId, allianceTag,
            GameConfig.ResourceBuildingLimit(s.LevelOf(BuildingType.Headquarters)),
            ComputePower(s), ToUnix(now));
    }

    public static long ToUnix(DateTime utc) => new DateTimeOffset(utc, TimeSpan.Zero).ToUnixTimeSeconds();
}

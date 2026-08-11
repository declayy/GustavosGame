namespace GustavosGame.Shared;

// ── Auth ─────────────────────────────────────────────────────────────────────
public sealed record RegisterRequest(string Name, string Password);
public sealed record LoginRequest(string Name, string Password);
public sealed record AuthResponse(string PlayerId, string Token, string Name);

// ── Aktions-Requests ─────────────────────────────────────────────────────────
public sealed record UpgradeRequest(int BuildingId);
public sealed record ConstructRequest(BuildingType Building);
public sealed record TrainRequest(TroopType Troop, int Count);
public sealed record HealRequest(Dictionary<TroopType, int>? Troops);   // null/leer = alle heilen
public sealed record ResearchRequest(ResearchType Tech);
public sealed record UseItemRequest(ItemType Item, int Count = 1);
public sealed record HeroRequest(HeroType Hero);
public sealed record AttackRequest(int HordeLevel);
public sealed record PvpAttackRequest(string TargetName);
public sealed record BasarBuyRequest(int SlotIndex);
public sealed record ClaimQuestRequest(string Scope, int Index);        // Scope: "daily" | "main"
public sealed record SpeedupRequest(string Kind);                       // "build:<Building>" | "research" | "heal" | "train"

public sealed record AllianceCreateRequest(string Name, string Tag);
public sealed record AllianceJoinRequest(string AllianceId);
public sealed record ChatSendRequest(ChatChannel Channel, string Text);

// ── Zustands-Views ───────────────────────────────────────────────────────────
public sealed record BuildingView(
    int Id, BuildingType Type, string Name, int Level, int MaxLevel,
    double ProductionPerHour, long? UpgradeFinishUnix,
    ResourceBundle NextUpgradeCost, int NextUpgradeSeconds, bool CanAffordUpgrade,
    bool IsResource);

public sealed record TrainingView(TroopType Troop, int Count, long FinishUnix);
public sealed record HealingView(IReadOnlyDictionary<TroopType, int> Troops, long FinishUnix);

public sealed record ResearchView(
    ResearchType Type, string Name, string Branch, int Level, int MaxLevel,
    ResourceBundle NextCost, int NextSeconds, bool CanAfford, bool Unlocked, long? ActiveFinishUnix);

public sealed record HeroView(
    HeroType Type, string Name, string Description, int Level, int MaxLevel,
    int Shards, int ShardsToNext, double TotalBonus);

public sealed record InventoryView(ItemType Item, string Name, int Count);
public sealed record BuffView(BuffType Type, double Magnitude, long FinishUnix);

public sealed record VipView(int Level, long Points, int MaxLevel, long? NextThreshold, double ProductionBonus);

public sealed record EventView(
    string ThemeName, string ThemeDescription, long Tokens,
    int LoginStreak, bool DailyLoginAvailable, int DailyLoginDay,
    long WeeklyProgress, long WeeklyGoal, bool WeeklyGoalReached, bool WeeklyClaimed);

public sealed record BasarOfferView(
    int SlotIndex, ItemType Item, string Name, int Quantity,
    long TokenCost, int DailyLimit, int BoughtToday, bool CanAfford);

public sealed record QuestView(int Index, string Description, long Progress, long Target, bool Claimed, string RewardText);

public sealed record LeaderboardEntry(int Rank, string Name, long Power, string? AllianceTag);

/// <summary>Vollständiger Basis-Snapshot für den Client.</summary>
public sealed record StateResponse(
    string PlayerId, string Name,
    ResourceBundle Resources, double StorageCapacity,
    IReadOnlyList<BuildingView> Buildings,
    IReadOnlyDictionary<TroopType, int> Troops,
    IReadOnlyDictionary<TroopType, int> WoundedTroops,
    IReadOnlyList<TrainingView> TrainingQueue,
    HealingView? Healing,
    IReadOnlyList<ResearchView> Research,
    IReadOnlyList<HeroView> Heroes,
    IReadOnlyList<InventoryView> Inventory,
    IReadOnlyList<BuffView> Buffs,
    VipView Vip,
    EventView Event,
    long? ShieldUntilUnix,
    int CoordX, int CoordY,
    string? AllianceId, string? AllianceTag,
    int ResourceBuildingLimit,
    long Power, long ServerTimeUnix);

// ── Kampf ────────────────────────────────────────────────────────────────────
public sealed record BattleResponse(
    bool Victory,
    IReadOnlyDictionary<TroopType, int> Losses,
    IReadOnlyDictionary<TroopType, int> Wounded,
    ResourceBundle Loot,
    string Log);

// ── Allianz ──────────────────────────────────────────────────────────────────
public sealed record AllianceMemberView(string PlayerId, string Name, AllianceRank Rank, long Power);
public sealed record AllianceView(
    string Id, string Name, string Tag, string LeaderName,
    long TotalPower, int MemberCount, IReadOnlyList<AllianceMemberView> Members);
public sealed record AllianceSummary(string Id, string Name, string Tag, int MemberCount, long TotalPower);

public sealed record ChatMessageView(string PlayerName, string Text, long TimeUnix);

public sealed record ErrorResponse(string Error);
public sealed record RewardResponse(string Message, ItemReward Reward);

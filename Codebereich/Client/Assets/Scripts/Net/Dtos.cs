using System.Collections.Generic;

// Schlanke Client-Modelle, die das JSON des Servers spiegeln.
// Bewusst einfache Klassen (keine records / kein "required"), damit sie in
// jeder Unity-C#-Version ohne Zusatz-Pakete kompilieren. Newtonsoft matcht
// die camelCase-Felder des Servers case-insensitiv auf diese Properties.
namespace GustavosGame.Client
{
    public class AuthResponse
    {
        public string PlayerId;
        public string Token;
        public string Name;
    }

    public class ErrorResponse
    {
        public string Error;
    }

    public class Resources
    {
        public double Food, Wood, Steel, Fuel, Gold;
    }

    public class BuildingView
    {
        public int Id;
        public string Type;
        public string Name;
        public int Level;
        public int MaxLevel;
        public double ProductionPerHour;
        public long? UpgradeFinishUnix;
        public Resources NextUpgradeCost;
        public int NextUpgradeSeconds;
        public bool CanAffordUpgrade;
        public bool IsResource;
    }

    public class VipView
    {
        public int Level;
        public long Points;
        public int MaxLevel;
        public long? NextThreshold;
        public double ProductionBonus;
    }

    public class EventView
    {
        public string ThemeName;
        public string ThemeDescription;
        public long Tokens;
        public int LoginStreak;
        public bool DailyLoginAvailable;
        public int DailyLoginDay;
        public long WeeklyProgress;
        public long WeeklyGoal;
        public bool WeeklyGoalReached;
        public bool WeeklyClaimed;
    }

    public class StateResponse
    {
        public string PlayerId;
        public string Name;
        public Resources Resources;
        public double StorageCapacity;
        public List<BuildingView> Buildings;
        public Dictionary<string, int> Troops;
        public Dictionary<string, int> WoundedTroops;
        public List<ResearchView> Research;
        public List<HeroView> Heroes;
        public List<InventoryView> Inventory;
        public VipView Vip;
        public EventView Event;
        public long Power;
        public long ServerTimeUnix;
        public int CoordX, CoordY;
        public string AllianceId;
        public string AllianceTag;
        public int ResourceBuildingLimit;
    }

    public class ResearchView
    {
        public string Type;
        public string Name;
        public string Branch;
        public int Level;
        public int MaxLevel;
        public Resources NextCost;
        public int NextSeconds;
        public bool CanAfford;
        public bool Unlocked;
        public long? ActiveFinishUnix;
    }

    public class HeroView
    {
        public string Type;
        public string Name;
        public string Description;
        public int Level;
        public int MaxLevel;
        public int Shards;
        public int ShardsToNext;
        public double TotalBonus;
    }

    public class InventoryView
    {
        public string Item;
        public string Name;
        public int Count;
    }

    public class QuestView
    {
        public int Index;
        public string Description;
        public long Progress;
        public long Target;
        public bool Claimed;
        public string RewardText;
    }

    public class QuestsResponse
    {
        public List<QuestView> Daily;
        public List<QuestView> Main;
        public long WeeklyProgress;
        public long WeeklyGoal;
        public bool WeeklyClaimed;
    }

    public class AllianceSummary
    {
        public string Id;
        public string Name;
        public string Tag;
        public int MemberCount;
        public long TotalPower;
    }

    public class AllianceMemberView
    {
        public string PlayerId;
        public string Name;
        public string Rank;
        public long Power;
    }

    public class AllianceView
    {
        public string Id;
        public string Name;
        public string Tag;
        public string LeaderName;
        public long TotalPower;
        public int MemberCount;
        public List<AllianceMemberView> Members;
    }

    public class BattleResponse
    {
        public bool Victory;
        public Dictionary<string, int> Wounded;
        public Resources Loot;
        public string Log;
    }

    public class AttackResult
    {
        public BattleResponse Battle;
        public StateResponse State;
    }

    public class BasarOffer
    {
        public int SlotIndex;
        public string Item;
        public string Name;
        public int Quantity;
        public long TokenCost;
        public int DailyLimit;
        public int BoughtToday;
        public bool CanAfford;
    }

    public class RewardResponse
    {
        public string Message;
    }
}

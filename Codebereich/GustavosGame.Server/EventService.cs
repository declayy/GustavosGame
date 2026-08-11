using GustavosGame.Shared;

namespace GustavosGame.Server;

/// <summary>
/// Das F2P-System: Event-Tokens verdienen und im rotierenden Event-Basar gegen alles
/// eintauschen, was sonst Echtgeld kosten würde. Tagesthemen rotieren im Wochenzyklus,
/// dazu Daily-Login, Tages-/Hauptquests und ein Wochenziel.
/// </summary>
public static class EventService
{
    // ── Täglicher/wöchentlicher Rollover + Login-Streak ──────────────────────
    /// <summary>Bei jedem authentifizierten Zugriff aufrufen (nach Accrue).</summary>
    public static void Touch(PlayerState s, DateTime now)
    {
        string today = EventConfig.DayKey(now);
        var e = s.Event;

        // Login-Streak.
        if (e.LastLoginDate != today)
        {
            string yesterday = EventConfig.DayKey(now.AddDays(-1));
            e.LoginStreak = e.LastLoginDate == yesterday ? e.LoginStreak + 1 : 1;
            e.LastLoginDate = today;
        }

        // Tagesquests zurücksetzen (Basislinie der Zähler festhalten).
        if (e.DailyQuestDate != today)
        {
            e.DailyQuestDate = today;
            e.ClaimedDailyQuests.Clear();
            e.DailyBaseline.Clear();
            foreach (var q in EventConfig.DailyQuests)
                e.DailyBaseline[q.CounterKey] = s.Counter(q.CounterKey);
            // Alte Basar-Käufe (Vortage) aufräumen.
            foreach (var k in e.BasarPurchases.Keys.Where(k => !k.StartsWith(today)).ToList())
                e.BasarPurchases.Remove(k);
        }

        // Wochenziel zurücksetzen.
        string week = EventConfig.WeekKey(now);
        if (e.WeeklyKey != week)
        {
            e.WeeklyKey = week;
            e.WeeklyProgress = 0;
            e.WeeklyClaimed = false;
        }
    }

    // ── Token-Vergabe mit Tagesthema ─────────────────────────────────────────
    /// <summary>Vergibt Event-Tokens für eine Aktion; wendet den Tagesthema-Multiplikator an.</summary>
    public static long Award(PlayerState s, string activity, long baseTokens, DateTime now)
    {
        var theme = EventConfig.ThemeFor(now);
        double mult = theme.BoostedActivity == activity ? 2.0
                    : theme.BoostedActivity == "all" ? 1.5 : 1.0;
        long tokens = (long)Math.Round(baseTokens * mult);
        s.Event.Tokens += tokens;
        return tokens;
    }

    /// <summary>Sieg registrieren: Zähler, Wochenziel-Fortschritt und Tokens.</summary>
    public static void OnWin(PlayerState s, bool pvp, DateTime now)
    {
        s.Bump("battles_won");
        if (pvp) s.Bump("pvp_wins");
        s.Event.WeeklyProgress++;
        Award(s, pvp ? "pvp" : "hunt", pvp ? EventConfig.TokensPerPvpWin : EventConfig.TokensPerPveWin, now);
    }

    // ── Daily-Login-Belohnung ────────────────────────────────────────────────
    public static (string? error, ItemReward? reward) ClaimDailyLogin(PlayerState s, DateTime now)
    {
        string today = EventConfig.DayKey(now);
        if (s.Event.LastDailyClaimDate == today) return ("Heute bereits abgeholt.", null);

        int idx = (s.Event.LoginStreak - 1) % EventConfig.DailyLogin.Length;
        var reward = EventConfig.DailyLogin[idx];
        ItemService.GrantReward(s, reward);
        s.Event.LastDailyClaimDate = today;
        return (null, reward);
    }

    // ── Quests ───────────────────────────────────────────────────────────────
    private static long DailyProgress(PlayerState s, string key)
        => Math.Max(0, s.Counter(key) - s.Event.DailyBaseline.GetValueOrDefault(key));

    public static List<QuestView> DailyQuestViews(PlayerState s)
        => EventConfig.DailyQuests.Select((q, i) => new QuestView(
            i, q.Description, Math.Min(DailyProgress(s, q.CounterKey), q.Target), q.Target,
            s.Event.ClaimedDailyQuests.Contains(i), RewardText(q.Reward))).ToList();

    public static List<QuestView> MainQuestViews(PlayerState s)
        => EventConfig.MainQuests.Select((q, i) => new QuestView(
            i, q.Description, Math.Min(s.Counter(q.CounterKey), q.Target), q.Target,
            i < s.Event.MainQuestStep, RewardText(q.Reward))).ToList();

    public static (string? error, ItemReward? reward) ClaimQuest(PlayerState s, string scope, int index, DateTime now)
    {
        if (scope == "daily")
        {
            if (index < 0 || index >= EventConfig.DailyQuests.Length) return ("Unbekannte Quest.", null);
            if (s.Event.ClaimedDailyQuests.Contains(index)) return ("Bereits abgeholt.", null);
            var q = EventConfig.DailyQuests[index];
            if (DailyProgress(s, q.CounterKey) < q.Target) return ("Ziel noch nicht erreicht.", null);
            ItemService.GrantReward(s, q.Reward);
            s.Event.ClaimedDailyQuests.Add(index);
            return (null, q.Reward);
        }
        if (scope == "main")
        {
            int step = s.Event.MainQuestStep;
            if (step >= EventConfig.MainQuests.Length) return ("Alle Hauptquests abgeschlossen.", null);
            if (index != step) return ("Diese Quest ist noch nicht an der Reihe.", null);
            var q = EventConfig.MainQuests[step];
            if (s.Counter(q.CounterKey) < q.Target) return ("Ziel noch nicht erreicht.", null);
            ItemService.GrantReward(s, q.Reward);
            s.Event.MainQuestStep++;
            return (null, q.Reward);
        }
        return ("Unbekannter Quest-Bereich.", null);
    }

    // ── Wochenziel ───────────────────────────────────────────────────────────
    public static (string? error, ItemReward? reward) ClaimWeeklyGoal(PlayerState s, DateTime now)
    {
        if (s.Event.WeeklyClaimed) return ("Wochenziel bereits abgeholt.", null);
        if (s.Event.WeeklyProgress < EventConfig.WeeklyGoalWins) return ("Wochenziel noch nicht erreicht.", null);
        ItemService.GrantReward(s, EventConfig.WeeklyGoalReward);
        s.Event.WeeklyClaimed = true;
        return (null, EventConfig.WeeklyGoalReward);
    }

    // ── Event-Basar ──────────────────────────────────────────────────────────
    public static List<BasarOfferView> BasarViews(PlayerState s, DateTime now)
    {
        string day = EventConfig.DayKey(now);
        var offers = EventConfig.BasarForDay(now);
        return offers.Select((o, i) =>
        {
            int bought = s.Event.BasarPurchases.GetValueOrDefault($"{day}:{i}");
            return new BasarOfferView(i, o.Item, Catalogs.ItemNames[o.Item], o.Quantity,
                o.TokenCost, o.DailyLimit, bought, s.Event.Tokens >= o.TokenCost && bought < o.DailyLimit);
        }).ToList();
    }

    public static (string? error, BasarOffer? bought) BuyBasar(PlayerState s, int slot, DateTime now)
    {
        string day = EventConfig.DayKey(now);
        var offers = EventConfig.BasarForDay(now);
        if (slot < 0 || slot >= offers.Count) return ("Unbekanntes Angebot.", null);

        var offer = offers[slot];
        string key = $"{day}:{slot}";
        int bought = s.Event.BasarPurchases.GetValueOrDefault(key);
        if (bought >= offer.DailyLimit) return ("Tageslimit erreicht.", null);
        if (s.Event.Tokens < offer.TokenCost) return ("Nicht genug Event-Tokens.", null);

        s.Event.Tokens -= offer.TokenCost;
        ItemService.AddItem(s, offer.Item, offer.Quantity);
        s.Event.BasarPurchases[key] = bought + 1;
        return (null, offer);
    }

    // ── Client-View ──────────────────────────────────────────────────────────
    public static EventView BuildView(PlayerState s, DateTime now)
    {
        var theme = EventConfig.ThemeFor(now);
        bool loginAvailable = s.Event.LastDailyClaimDate != EventConfig.DayKey(now);
        int loginDay = (s.Event.LoginStreak - 1) % EventConfig.DailyLogin.Length + 1;
        return new EventView(
            theme.Name, theme.Description, s.Event.Tokens,
            s.Event.LoginStreak, loginAvailable, loginDay,
            s.Event.WeeklyProgress, EventConfig.WeeklyGoalWins,
            s.Event.WeeklyProgress >= EventConfig.WeeklyGoalWins, s.Event.WeeklyClaimed);
    }

    private static string RewardText(ItemReward r)
    {
        var parts = new List<string>();
        if (r.Tokens > 0) parts.Add($"{r.Tokens} Tokens");
        if (r.Item is { } it) parts.Add($"{r.ItemCount}× {Catalogs.ItemNames[it]}");
        if (r.Resources is { IsEmpty: false }) parts.Add("Rohstoffe");
        return string.Join(", ", parts);
    }
}

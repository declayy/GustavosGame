using System.Text.Json;
using System.Text.Json.Serialization;
using GustavosGame.Server;
using GustavosGame.Shared;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    // Dictionary<Enum,_> mit String-Schlüsseln serialisieren ("Infantry": 5).
    o.SerializerOptions.DictionaryKeyPolicy = null;
});

var app = builder.Build();

string dbPath = Environment.GetEnvironmentVariable("GAME_DB") ?? "gustavosgame.db";
var db = new Database(dbPath);
var game = new GameService();
var alliances = new AllianceService(db);

// Read-modify-write pro Spieler serialisieren. MVP: globales Lock.
var mutateLock = new object();

// ── Helfer ───────────────────────────────────────────────────────────────────
static string? BearerToken(HttpContext ctx)
{
    var h = ctx.Request.Headers.Authorization.ToString();
    return h.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? h["Bearer ".Length..].Trim() : null;
}

StateResponse Snapshot(PlayerState s)
    => game.BuildResponse(s, DateTime.UtcNow, s.AllianceId is { } a ? db.AllianceTag(a) : null);

// Löst Spieler auf, rechnet hoch, führt Event-Rollover aus, mutiert, speichert.
IResult WithPlayer(HttpContext ctx, Func<PlayerState, DateTime, IResult> action)
{
    var token = BearerToken(ctx);
    if (token is null) return Results.Json(new ErrorResponse("Nicht angemeldet."), statusCode: 401);

    lock (mutateLock)
    {
        var id = db.PlayerIdForToken(token);
        if (id is null) return Results.Json(new ErrorResponse("Ungültiges Token."), statusCode: 401);
        var state = db.LoadState(id);
        if (state is null) return Results.Json(new ErrorResponse("Spieler nicht gefunden."), statusCode: 404);

        var now = DateTime.UtcNow;
        game.Accrue(state, now);
        EventService.Touch(state, now);
        var result = action(state, now);
        db.SaveState(state, game.ComputePower(state));
        return result;
    }
}

static IResult Fail(string msg) => Results.Json(new ErrorResponse(msg), statusCode: 400);
IResult OkState(PlayerState s) => Results.Ok(Snapshot(s));

// ── Auth ─────────────────────────────────────────────────────────────────────
app.MapPost("/register", (RegisterRequest req) =>
{
    var name = req.Name?.Trim() ?? "";
    if (name.Length is < 3 or > 20) return Fail("Name: 3–20 Zeichen.");
    if ((req.Password?.Length ?? 0) < 4) return Fail("Passwort: min. 4 Zeichen.");
    lock (mutateLock)
    {
        if (db.NameExists(name)) return Results.Json(new ErrorResponse("Name bereits vergeben."), statusCode: 409);
        var id = Guid.NewGuid().ToString("N");
        var (hash, salt) = Database.HashPassword(req.Password!);
        var token = Database.NewToken();
        var state = game.NewPlayer(id, name);
        db.CreatePlayer(id, name, hash, salt, token, state);
        return Results.Ok(new AuthResponse(id, token, name));
    }
});

app.MapPost("/login", (LoginRequest req) =>
{
    lock (mutateLock)
    {
        var cred = db.GetCredentials(req.Name?.Trim() ?? "");
        if (cred is null || !Database.VerifyPassword(req.Password ?? "", cred.Value.hash, cred.Value.salt))
            return Results.Json(new ErrorResponse("Name oder Passwort falsch."), statusCode: 401);
        var token = Database.NewToken();
        db.SetToken(cred.Value.id, token);
        return Results.Ok(new AuthResponse(cred.Value.id, token, req.Name!.Trim()));
    }
});

// ── Basis / Wirtschaft / Militär ─────────────────────────────────────────────
app.MapGet("/state", (HttpContext ctx) => WithPlayer(ctx, (s, _) => OkState(s)));

app.MapPost("/upgrade", (HttpContext ctx, UpgradeRequest req) => WithPlayer(ctx, (s, now) =>
{
    var err = game.StartUpgrade(s, req.BuildingId);
    if (err is not null) return Fail(err);
    EventService.Award(s, "build", EventConfig.TokensPerUpgrade, now);
    return OkState(s);
}));

app.MapPost("/construct", (HttpContext ctx, ConstructRequest req) => WithPlayer(ctx, (s, now) =>
{
    var err = game.Construct(s, req.Building);
    if (err is not null) return Fail(err);
    EventService.Award(s, "build", EventConfig.TokensPerUpgrade, now);
    return OkState(s);
}));

app.MapPost("/train", (HttpContext ctx, TrainRequest req) => WithPlayer(ctx, (s, now) =>
{
    var (err, trained) = game.StartTraining(s, req.Troop, req.Count);
    if (err is not null) return Fail(err);
    EventService.Award(s, "train", EventConfig.TokensPerTroop * trained, now);
    return OkState(s);
}));

app.MapPost("/heal", (HttpContext ctx, HealRequest req) => WithPlayer(ctx, (s, _) =>
{
    var err = game.StartHealing(s, req.Troops);
    return err is null ? OkState(s) : Fail(err);
}));

app.MapPost("/research", (HttpContext ctx, ResearchRequest req) => WithPlayer(ctx, (s, now) =>
{
    var err = game.StartResearch(s, req.Tech);
    if (err is not null) return Fail(err);
    EventService.Award(s, "research", EventConfig.TokensPerResearch, now);
    return OkState(s);
}));

app.MapPost("/speedup", (HttpContext ctx, SpeedupRequest req) => WithPlayer(ctx, (s, _) =>
{
    var err = game.ApplySpeedup(s, req.Kind);
    return err is null ? OkState(s) : Fail(err);
}));

// ── Inventar / Helden ────────────────────────────────────────────────────────
app.MapPost("/useitem", (HttpContext ctx, UseItemRequest req) => WithPlayer(ctx, (s, now) =>
{
    var err = ItemService.UseItem(s, req.Item, req.Count, now);
    return err is null ? OkState(s) : Fail(err);
}));

app.MapPost("/hero", (HttpContext ctx, HeroRequest req) => WithPlayer(ctx, (s, now) =>
{
    var err = ItemService.InvestHero(s, req.Hero);
    if (err is not null) return Fail(err);
    EventService.Award(s, "hero", EventConfig.TokensPerHeroAction, now);
    return OkState(s);
}));

// ── Kampf ────────────────────────────────────────────────────────────────────
app.MapPost("/attack", (HttpContext ctx, AttackRequest req) => WithPlayer(ctx, (s, now) =>
{
    var battle = game.Battle(s, req.HordeLevel, now);
    if (battle.Victory) EventService.OnWin(s, pvp: false, now);
    return Results.Ok(new { battle, state = Snapshot(s) });
}));

// PvP braucht zwei Spieler – eigener Handler mit doppeltem Speichern.
app.MapPost("/pvp", (HttpContext ctx, PvpAttackRequest req) =>
{
    var token = BearerToken(ctx);
    if (token is null) return Results.Json(new ErrorResponse("Nicht angemeldet."), statusCode: 401);
    lock (mutateLock)
    {
        var id = db.PlayerIdForToken(token);
        if (id is null) return Results.Json(new ErrorResponse("Ungültiges Token."), statusCode: 401);
        var atk = db.LoadState(id);
        if (atk is null) return Results.Json(new ErrorResponse("Spieler nicht gefunden."), statusCode: 404);

        var target = db.FindPlayerByName(req.TargetName?.Trim() ?? "");
        if (target is null) return Fail("Ziel nicht gefunden.");
        if (target.Value.id == id) return Fail("Du kannst dich nicht selbst angreifen.");
        var def = db.LoadState(target.Value.id);
        if (def is null) return Fail("Ziel nicht gefunden.");

        var now = DateTime.UtcNow;
        game.Accrue(atk, now); EventService.Touch(atk, now);
        game.Accrue(def, now);
        if (def.Shielded(now)) return Fail($"{def.Name} steht unter Schutzschild.");
        if (atk.Troops.Values.Sum() <= 0) return Fail("Keine Truppen für einen Angriff.");

        var (result, _) = game.PvpBattle(atk, def, now);
        if (result.Victory) EventService.OnWin(atk, pvp: true, now);

        db.SaveState(def, game.ComputePower(def));
        db.SaveState(atk, game.ComputePower(atk));
        return Results.Ok(new { battle = result, state = Snapshot(atk) });
    }
});

// ── Event-System (F2P) ───────────────────────────────────────────────────────
app.MapPost("/dailylogin", (HttpContext ctx) => WithPlayer(ctx, (s, now) =>
{
    var (err, reward) = EventService.ClaimDailyLogin(s, now);
    return err is null ? Results.Ok(new RewardResponse("Daily-Login abgeholt!", reward!)) : Fail(err);
}));

app.MapGet("/basar", (HttpContext ctx) => WithPlayer(ctx, (s, now) => Results.Ok(EventService.BasarViews(s, now))));

app.MapPost("/basar/buy", (HttpContext ctx, BasarBuyRequest req) => WithPlayer(ctx, (s, now) =>
{
    var (err, offer) = EventService.BuyBasar(s, req.SlotIndex, now);
    return err is null
        ? Results.Ok(new { message = $"{offer!.Quantity}× {Catalogs.ItemNames[offer.Item]} gekauft.", state = Snapshot(s) })
        : Fail(err);
}));

app.MapGet("/quests", (HttpContext ctx) => WithPlayer(ctx, (s, _) => Results.Ok(new
{
    daily = EventService.DailyQuestViews(s),
    main = EventService.MainQuestViews(s),
    weeklyProgress = s.Event.WeeklyProgress,
    weeklyGoal = EventConfig.WeeklyGoalWins,
    weeklyClaimed = s.Event.WeeklyClaimed
})));

app.MapPost("/quests/claim", (HttpContext ctx, ClaimQuestRequest req) => WithPlayer(ctx, (s, now) =>
{
    var (err, reward) = EventService.ClaimQuest(s, req.Scope, req.Index, now);
    return err is null ? Results.Ok(new RewardResponse("Quest-Belohnung erhalten!", reward!)) : Fail(err);
}));

app.MapPost("/quests/weekly", (HttpContext ctx) => WithPlayer(ctx, (s, now) =>
{
    var (err, reward) = EventService.ClaimWeeklyGoal(s, now);
    return err is null ? Results.Ok(new RewardResponse("Wochenziel-Belohnung erhalten!", reward!)) : Fail(err);
}));

// ── Allianz ──────────────────────────────────────────────────────────────────
app.MapGet("/alliance", (HttpContext ctx) => WithPlayer(ctx, (s, _) =>
    s.AllianceId is { } a && alliances.View(a) is { } v ? Results.Ok(v) : Fail("Du bist in keiner Allianz.")));

app.MapGet("/alliance/list", () => { lock (mutateLock) return Results.Ok(alliances.List(50)); });

app.MapPost("/alliance/create", (HttpContext ctx, AllianceCreateRequest req) => WithPlayer(ctx, (s, _) =>
{
    var (err, aid) = alliances.Create(s, req.Name, req.Tag);
    return err is null ? Results.Ok(new { message = "Allianz gegründet!", allianceId = aid, state = Snapshot(s) }) : Fail(err);
}));

app.MapPost("/alliance/join", (HttpContext ctx, AllianceJoinRequest req) => WithPlayer(ctx, (s, _) =>
{
    var err = alliances.Join(s, req.AllianceId);
    return err is null ? OkState(s) : Fail(err);
}));

app.MapPost("/alliance/leave", (HttpContext ctx) => WithPlayer(ctx, (s, _) =>
{
    var err = alliances.Leave(s);
    return err is null ? OkState(s) : Fail(err);
}));

app.MapPost("/alliance/help", (HttpContext ctx) => WithPlayer(ctx, (s, now) =>
{
    var err = alliances.Help(s, now);
    return err is null ? OkState(s) : Fail(err);
}));

// ── Chat ─────────────────────────────────────────────────────────────────────
app.MapGet("/chat", (HttpContext ctx, string? channel) => WithPlayer(ctx, (s, _) =>
{
    string ch = channel == "alliance"
        ? (s.AllianceId is { } a ? $"alliance:{a}" : "")
        : "world";
    if (ch.Length == 0) return Fail("Du bist in keiner Allianz.");
    return Results.Ok(db.GetChat(ch, 50).Select(m => new ChatMessageView(m.name, m.text, m.ts)));
}));

app.MapPost("/chat/send", (HttpContext ctx, ChatSendRequest req) => WithPlayer(ctx, (s, _) =>
{
    var text = req.Text?.Trim() ?? "";
    if (text.Length is 0 or > 200) return Fail("Nachricht: 1–200 Zeichen.");
    string ch = req.Channel == ChatChannel.Alliance
        ? (s.AllianceId is { } a ? $"alliance:{a}" : "")
        : "world";
    if (ch.Length == 0) return Fail("Du bist in keiner Allianz.");
    db.AddChat(ch, s.Name, text);
    return Results.Ok(new { ok = true });
}));

// ── Ranglisten ───────────────────────────────────────────────────────────────
app.MapGet("/leaderboard", () =>
{
    lock (mutateLock)
        return Results.Ok(db.TopPlayers(50).Select((p, i) => new LeaderboardEntry(i + 1, p.name, p.power, p.tag)));
});

app.MapGet("/", () => Results.Ok(new { game = "Apocalypse Rising", status = "online", version = "0.3.0" }));

app.Run();

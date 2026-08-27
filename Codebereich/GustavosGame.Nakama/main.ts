// Apocalypse Rising – Nakama Server-Module (TypeScript).
// Erste Version: Health-Check-RPC, um die Pipeline (Build -> Docker -> RPC) zu verifizieren.
// Danach folgen: Spieler-State (Storage), Bauen/Ausbauen/Produktion (RPCs), portiert aus dem .NET-Backend.

function InitModule(
    ctx: nkruntime.Context,
    logger: nkruntime.Logger,
    nk: nkruntime.Nakama,
    initializer: nkruntime.Initializer
): void {
    // Alliances are deliberately exposed through the durable RPCs below. Block
    // client calls to Nakama's generic group endpoints so they cannot bypass
    // the one-alliance invariant and its persisted operation intent. Calls
    // made through nk.group* inside this module do not pass through these hooks.
    const groupHooks: any = initializer as any;
    const denyDirectGroupMutation = function (hookCtx: nkruntime.Context): any {
        if (hookCtx.userId) throw { code: 7, message: "Allianzaktionen bitte über das Spielmenü ausführen." };
        return undefined;
    };
    ["registerBeforeCreateGroup", "registerBeforeUpdateGroup", "registerBeforeDeleteGroup",
        "registerBeforeJoinGroup", "registerBeforeLeaveGroup", "registerBeforeAddGroupUsers",
        "registerBeforeBanGroupUsers", "registerBeforeKickGroupUsers", "registerBeforePromoteGroupUsers",
        "registerBeforeDemoteGroupUsers"].forEach(function (hookName) {
            if (typeof groupHooks[hookName] === "function") groupHooks[hookName](denyDirectGroupMutation);
        });
    initializer.registerRpc("healthcheck", transactionalRpc("healthcheck", rpcHealthcheck));
    initializer.registerRpc("get_state", transactionalRpc("get_state", rpcGetState));
    initializer.registerRpc("world_map", transactionalRpc("world_map", rpcWorldMap));
    initializer.registerRpc("upgrade", transactionalRpc("upgrade", rpcUpgrade));
    initializer.registerRpc("upgrade_wall", transactionalRpc("upgrade_wall", rpcUpgradeWall));
    initializer.registerRpc("construct", transactionalRpc("construct", rpcConstruct));
    initializer.registerRpc("train", transactionalRpc("train", rpcTrain));
    initializer.registerRpc("attack_zombie", transactionalRpc("attack_zombie", rpcAttack));
    initializer.registerRpc("heal", transactionalRpc("heal", rpcHeal));
    initializer.registerRpc("bazaar_buy", transactionalRpc("bazaar_buy", rpcBazaarBuy));
    initializer.registerRpc("research", transactionalRpc("research", rpcResearch));
    initializer.registerRpc("alliance_create", transactionalRpc("alliance_create", rpcAllianceCreate));
    initializer.registerRpc("alliance_list", transactionalRpc("alliance_list", rpcAllianceList));
    initializer.registerRpc("alliance_join", transactionalRpc("alliance_join", rpcAllianceJoin));
    initializer.registerRpc("alliance_leave", transactionalRpc("alliance_leave", rpcAllianceLeave));
    initializer.registerRpc("alliance_info", transactionalRpc("alliance_info", rpcAllianceInfo));
    initializer.registerRpc("alliance_help", transactionalRpc("alliance_help", rpcAllianceHelp));
    initializer.registerRpc("alliance_donate", transactionalRpc("alliance_donate", rpcAllianceDonate));
    initializer.registerRpc("claim_daily", transactionalRpc("claim_daily", rpcClaimDaily));
    initializer.registerRpc("move", transactionalRpc("move", rpcMove));
    initializer.registerRpc("speedup", transactionalRpc("speedup", rpcSpeedup));
    initializer.registerRpc("hero_recruit", transactionalRpc("hero_recruit", rpcHeroRecruit));
    initializer.registerRpc("hero_ability", transactionalRpc("hero_ability", rpcHeroAbility));
    initializer.registerRpc("hero_upgrade", transactionalRpc("hero_upgrade", rpcHeroUpgrade));
    initializer.registerRpc("gather_resource", transactionalRpc("gather_resource", rpcGather));
    initializer.registerRpc("quest_claim", transactionalRpc("quest_claim", rpcQuestClaim));
    initializer.registerRpc("daily_quest_claim", transactionalRpc("daily_quest_claim", rpcDailyQuestClaim));
    initializer.registerRpc("leaderboard", transactionalRpc("leaderboard", rpcLeaderboard));
    initializer.registerRpc("set_name", transactionalRpc("set_name", rpcSetName));
    initializer.registerRpc("use_item", transactionalRpc("use_item", rpcUseItem));
    initializer.registerRpc("scout_player", transactionalRpc("scout_player", rpcScout));
    initializer.registerRpc("attack_player", transactionalRpc("attack_player", rpcAttackPlayer));
    initializer.registerRpc("activate_shield", transactionalRpc("activate_shield", rpcActivateShield));
    initializer.registerRpc("promote_troops", transactionalRpc("promote_troops", rpcPromoteTroops));
    initializer.registerRpc("boss_info", transactionalRpc("boss_info", rpcBossInfo));
    initializer.registerRpc("boss_attack", transactionalRpc("boss_attack", rpcBossAttack));
    initializer.registerRpc("campaign_attack", transactionalRpc("campaign_attack", rpcCampaignAttack));
    initializer.registerRpc("story_claim", transactionalRpc("story_claim", rpcStoryClaim));
    initializer.registerRpc("city_event_choose", transactionalRpc("city_event_choose", rpcCityEventChoose));
    initializer.registerRpc("explore_claim", transactionalRpc("explore_claim", rpcExploreClaim));
    initializer.registerRpc("hero_equip", transactionalRpc("hero_equip", rpcHeroEquip));
    initializer.registerRpc("hero_skill", transactionalRpc("hero_skill", rpcHeroSkill));
    initializer.registerRpc("dialogue_get", transactionalRpc("dialogue_get", rpcDialogueGet));
    initializer.registerRpc("dialogue_choose", transactionalRpc("dialogue_choose", rpcDialogueChoose));
    initializer.registerRpc("reinforce", transactionalRpc("reinforce", rpcReinforce));
    initializer.registerRpc("recall_reinforcement", transactionalRpc("recall_reinforcement", rpcRecallReinforcement));
    initializer.registerRpc("build_traps", transactionalRpc("build_traps", rpcBuildTraps));
    initializer.registerRpc("claim_vip_chest", transactionalRpc("claim_vip_chest", rpcClaimVipChest));
    initializer.registerRpc("alliance_help_all", transactionalRpc("alliance_help_all", rpcAllianceHelpAll));
    try { nk.leaderboardCreate("power", true, nkruntime.SortOrder.DESCENDING, nkruntime.Operator.BEST, null, {}); } catch (e) { /* existiert schon */ }
    try { nk.leaderboardCreate("kills", true, nkruntime.SortOrder.DESCENDING, nkruntime.Operator.BEST, null, {}); } catch (e) { /* existiert schon */ }
    logger.info("Apocalypse Rising: Server-Module geladen (state/build/train/attack/heal/bazaar/research/alliance).");
}

function rpcHealthcheck(
    ctx: nkruntime.Context,
    logger: nkruntime.Logger,
    nk: nkruntime.Nakama,
    payload: string
): string {
    return JSON.stringify({ success: true, game: "Apocalypse Rising", version: "0.1.0" });
}

// Referenz halten, damit InitModule beim Bundlen nicht entfernt wird.
!InitModule && InitModule.bind(null);

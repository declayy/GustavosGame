// Apocalypse Rising – Nakama Server-Module (TypeScript).
// Erste Version: Health-Check-RPC, um die Pipeline (Build -> Docker -> RPC) zu verifizieren.
// Danach folgen: Spieler-State (Storage), Bauen/Ausbauen/Produktion (RPCs), portiert aus dem .NET-Backend.

function InitModule(
    ctx: nkruntime.Context,
    logger: nkruntime.Logger,
    nk: nkruntime.Nakama,
    initializer: nkruntime.Initializer
): void {
    initializer.registerRpc("healthcheck", rpcHealthcheck);
    initializer.registerRpc("get_state", rpcGetState);
    initializer.registerRpc("upgrade", rpcUpgrade);
    initializer.registerRpc("upgrade_wall", rpcUpgradeWall);
    initializer.registerRpc("construct", rpcConstruct);
    initializer.registerRpc("train", rpcTrain);
    initializer.registerRpc("attack_zombie", rpcAttack);
    initializer.registerRpc("heal", rpcHeal);
    initializer.registerRpc("bazaar_buy", rpcBazaarBuy);
    initializer.registerRpc("research", rpcResearch);
    initializer.registerRpc("alliance_create", rpcAllianceCreate);
    initializer.registerRpc("alliance_list", rpcAllianceList);
    initializer.registerRpc("alliance_join", rpcAllianceJoin);
    initializer.registerRpc("alliance_leave", rpcAllianceLeave);
    initializer.registerRpc("alliance_info", rpcAllianceInfo);
    initializer.registerRpc("alliance_help", rpcAllianceHelp);
    initializer.registerRpc("alliance_donate", rpcAllianceDonate);
    initializer.registerRpc("claim_daily", rpcClaimDaily);
    initializer.registerRpc("move", rpcMove);
    initializer.registerRpc("speedup", rpcSpeedup);
    initializer.registerRpc("hero_recruit", rpcHeroRecruit);
    initializer.registerRpc("hero_ability", rpcHeroAbility);
    initializer.registerRpc("hero_upgrade", rpcHeroUpgrade);
    initializer.registerRpc("gather_resource", rpcGather);
    initializer.registerRpc("quest_claim", rpcQuestClaim);
    initializer.registerRpc("daily_quest_claim", rpcDailyQuestClaim);
    initializer.registerRpc("leaderboard", rpcLeaderboard);
    initializer.registerRpc("set_name", rpcSetName);
    initializer.registerRpc("use_item", rpcUseItem);
    initializer.registerRpc("scout_player", rpcScout);
    initializer.registerRpc("attack_player", rpcAttackPlayer);
    initializer.registerRpc("activate_shield", rpcActivateShield);
    initializer.registerRpc("promote_troops", rpcPromoteTroops);
    initializer.registerRpc("boss_info", rpcBossInfo);
    initializer.registerRpc("boss_attack", rpcBossAttack);
    initializer.registerRpc("campaign_attack", rpcCampaignAttack);
    initializer.registerRpc("story_claim", rpcStoryClaim);
    initializer.registerRpc("city_event_choose", rpcCityEventChoose);
    initializer.registerRpc("explore_claim", rpcExploreClaim);
    initializer.registerRpc("hero_equip", rpcHeroEquip);
    initializer.registerRpc("hero_skill", rpcHeroSkill);
    initializer.registerRpc("dialogue_get", rpcDialogueGet);
    initializer.registerRpc("dialogue_choose", rpcDialogueChoose);
    initializer.registerRpc("reinforce", rpcReinforce);
    initializer.registerRpc("recall_reinforcement", rpcRecallReinforcement);
    initializer.registerRpc("build_traps", rpcBuildTraps);
    initializer.registerRpc("claim_vip_chest", rpcClaimVipChest);
    initializer.registerRpc("alliance_help_all", rpcAllianceHelpAll);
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

using System;

namespace GustavosGame.Client
{
    // Pure rules shared by production imports, loaders and executable core tests.
    // Unit/zombie tiers are direct; building levels advance every three levels.
    public static class VisualAssetRules
    {
        public const float PixelsPerUnit = 112f;
        public const float PivotY = .25f;
        public const float Pitch = 30f;
        public const float FixedYaw = -45f;

        public static int ClampTier(int tier) => Math.Max(1, Math.Min(10, tier));
        public static int BuildingTier(int level) => (Math.Max(1, Math.Min(30, level)) - 1) / 3 + 1;
        public static string BuildingPath(string type, int level) => "Apocalypse/Buildings/" + type + "_t" + BuildingTier(level);
        public static string UnitPath(string cls, int tier) => "Apocalypse/Units/unit_" + cls + "_t" + ClampTier(tier).ToString("00");
        public static string EnemyPath(int level, bool isBase) => isBase
            ? BaseExteriorPath(level, 0, 0)
            : "Apocalypse/Zombies/zombie_t" + ClampTier(level).ToString("00");
        public static string BaseExteriorPath(int level, int gridX, int gridZ)
        {
            // Deterministic across refreshes and machines; no gameplay RNG and
            // no rotation of a sprite away from its baked orthographic camera.
            uint hash = unchecked((uint)gridX * 73856093u ^ (uint)gridZ * 19349663u);
            string view = hash % 3u == 0 ? "front_gate" : hash % 3u == 1 ? "left_flank" : "rear_service";
            return "Apocalypse/Bases/BaseExterior_" + view + "_t" + BuildingTier(level);
        }
        public static float CameraYaw(float requested, bool fixedSprites) => fixedSprites ? FixedYaw : requested;
    }
}

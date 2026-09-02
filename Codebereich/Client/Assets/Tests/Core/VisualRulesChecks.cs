#if CLIENT_CORE_TESTS
using System;
using System.Reflection;

internal static class VisualRulesChecks
{
    static void Check(bool valid, string message)
    {
        if (!valid) throw new Exception("Visual asset regression: " + message);
        Console.WriteLine("PASS " + message);
    }

    public static void Run()
    {
        var type = typeof(Program).Assembly.GetType("GustavosGame.Client.VisualAssetRules");
        Check(type != null, "visual asset policy exists independently of Unity");
        object Call(string method, params object[] values) => type.GetMethod(method, BindingFlags.Public | BindingFlags.Static).Invoke(null, values);
        foreach (var pair in new[] { (-3, 1), (1, 1), (3, 1), (4, 2), (27, 9), (28, 10), (30, 10), (int.MaxValue, 10) })
            Check((int)Call("BuildingTier", pair.Item1) == pair.Item2, "building level " + pair.Item1 + " maps to tier " + pair.Item2);
        Check((string)Call("BuildingPath", "Headquarters", 4) == "Apocalypse/Buildings/Headquarters_t2", "building namespace and three-level progression");
        Check((string)Call("UnitPath", "Shooter", 9) == "Apocalypse/Units/unit_Shooter_t09", "unit tier is used directly, not divided by three");
        Check((string)Call("EnemyPath", 10, false) == "Apocalypse/Zombies/zombie_t10", "zombie tier ten has a distinct resource");
        Check((string)Call("EnemyPath", -1, false) == "Apocalypse/Zombies/zombie_t01", "zombie tiers clamp to the supported range");
        Check((string)Call("EnemyPath", 30, true) == "Apocalypse/Bases/BaseExterior_front_gate_t10", "enemy base level maps to visual tier");
        Check(type.GetMethod("BaseExteriorPath", BindingFlags.Public | BindingFlags.Static) != null,
            "world base variant selection exists");
        Check((string)Call("BaseExteriorPath", 4, 0, 0) == "Apocalypse/Bases/BaseExterior_front_gate_t2",
            "base variant preserves three-level progression");
        var variants = new System.Collections.Generic.HashSet<string>();
        bool stable = true;
        for (int x = -3; x <= 3; x++)
            for (int z = -3; z <= 3; z++)
            {
                string path = (string)Call("BaseExteriorPath", 30, x, z);
                variants.Add(path);
                stable &= path == (string)Call("BaseExteriorPath", 30, x, z);
            }
        Check(stable, "base views remain stable when the map refreshes");
        Check(variants.SetEquals(new[] { "Apocalypse/Bases/BaseExterior_front_gate_t10",
            "Apocalypse/Bases/BaseExterior_left_flank_t10", "Apocalypse/Bases/BaseExterior_rear_service_t10" }),
            "world grid uses all three baked views, including negative coordinates");
        Check(((string)Call("BaseExteriorPath", int.MaxValue, int.MinValue, int.MaxValue)).EndsWith("_t10"),
            "base variant hash handles integer limits without changing tier");
        Check((float)Call("CameraYaw", 47f, true) == -45f, "fixed-angle sprites prohibit arbitrary camera yaw");
        Check((float)Call("CameraYaw", 47f, false) == 47f, "3D mode retains camera rotation");
        Check((float)type.GetField("PixelsPerUnit").GetRawConstantValue() == 112f, "production sprites use shared world scale");
        Check((float)type.GetField("PivotY").GetRawConstantValue() == .25f, "production sprites retain ground-origin pivot");
    }
}
#endif

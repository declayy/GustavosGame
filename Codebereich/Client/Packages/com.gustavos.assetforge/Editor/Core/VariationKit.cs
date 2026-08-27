namespace Gustavos.AssetForge
{
    /// <summary>
    /// Antwort auf die Kritik "jedes Mal kommt ungefaehr dasselbe raus": bisher nutzten Rezepte AssetJob.Seed nur
    /// fuer kosmetischen Jitter (Streifen-Position, Beugewinkel) — nie fuer STRUKTURELLE Entscheidungen
    /// (Dachform, Fenstermuster, Proportionen). VariationKit macht seed-basierte Entscheidungen so einfach wie
    /// eine feste Zuweisung, damit Rezepte aus Optionsraeumen wuerfeln statt einen einzigen festen Pfad zu bauen.
    ///
    /// WICHTIG: bleibt deterministisch pro (Seed, Salt) — dieselbe Kachel-ID liefert IMMER dasselbe Ergebnis
    /// (fuer ein Spiel-Asset-Katalog richtig: ein Headquarters Tier 5 darf nicht bei jedem Neu-Backen anders
    /// aussehen). "Variation" heisst hier: jede der bereits eindeutigen Katalog-IDs bekommt einen REICHHALTIGEN,
    /// nicht nur einen groesser/kleiner skalierten Look — nicht "zufaellig bei jedem Aufruf".
    /// </summary>
    public static class VariationKit
    {
        /// <summary>Eigener Sub-Seed pro Entscheidungspunkt (Salt) — sonst wuerden alle Pick()-Aufrufe mit
        /// gleichem Job-Seed denselben Index liefern (z. B. Dachform UND Fenstermuster immer synchron).</summary>
        static int SubSeed(int seed, string salt) => Util.StableHash(seed + "_" + salt);

        public static T Pick<T>(int seed, string salt, params T[] options)
        {
            if (options == null || options.Length == 0) return default;
            var rng = new System.Random(SubSeed(seed, salt));
            return options[rng.Next(options.Length)];
        }

        /// <summary>Gewichtete Auswahl — z. B. haeufig Standarddach, selten ein Sonderfall.</summary>
        public static T PickWeighted<T>(int seed, string salt, params (T value, float weight)[] options)
        {
            if (options == null || options.Length == 0) return default;
            var rng = new System.Random(SubSeed(seed, salt));
            float total = 0f;
            foreach (var o in options) total += o.weight;
            float r = (float)rng.NextDouble() * total, acc = 0f;
            foreach (var o in options) { acc += o.weight; if (r <= acc) return o.value; }
            return options[options.Length - 1].value;
        }

        public static float Range(int seed, string salt, float min, float max)
        {
            var rng = new System.Random(SubSeed(seed, salt));
            return min + (float)rng.NextDouble() * (max - min);
        }

        public static int RangeInt(int seed, string salt, int minInclusive, int maxInclusive)
        {
            var rng = new System.Random(SubSeed(seed, salt));
            return rng.Next(minInclusive, maxInclusive + 1);
        }

        public static bool Chance(int seed, string salt, float probability)
        {
            var rng = new System.Random(SubSeed(seed, salt));
            return rng.NextDouble() < probability;
        }
    }
}

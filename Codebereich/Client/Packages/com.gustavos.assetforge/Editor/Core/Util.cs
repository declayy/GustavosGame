namespace Gustavos.AssetForge
{
    public static class Util
    {
        /// <summary>FNV-1a: stabiler Hash unabhaengig von der .NET-Prozess-Randomisierung — string.GetHashCode()
        /// ist NICHT ueber Prozess-Neustarts hinweg stabil (Hash-Flooding-Schutz), waere also fuer Seeds ungeeignet.</summary>
        public static int StableHash(string s)
        {
            unchecked
            {
                uint h = 2166136261;
                foreach (char c in s) { h ^= c; h *= 16777619; }
                return (int)h;
            }
        }
    }
}

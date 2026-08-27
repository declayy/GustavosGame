#if CLIENT_CORE_TESTS
using System;
using System.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

internal static class SyntaxChecks
{
    public static void Run()
    {
        string root = Path.Combine(Directory.GetCurrentDirectory(), "Codebereich", "Client", "Assets", "Scripts");
        if (!Directory.Exists(root)) throw new Exception("Run client core checks from the repository root.");
        int count = 0;
        foreach (var path in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            var tree = CSharpSyntaxTree.ParseText(File.ReadAllText(path), path: path);
            foreach (var diagnostic in tree.GetDiagnostics())
                if (diagnostic.Severity == DiagnosticSeverity.Error) throw new Exception(diagnostic.ToString());
            count++;
        }
        Console.WriteLine("PASS syntax parse: " + count + " client C# files (not Unity compilation)");
    }
}
#endif

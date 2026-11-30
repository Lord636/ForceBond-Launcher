using System.Text.RegularExpressions;

namespace ForceBond.Launcher;

// KOTOR 1 for Roleplay (Daniel, 30 Nov 2026: Force Bond Roleplay requires ownership of KOTOR).
// Roleplay reads KOTOR 1's areas from the player's own copy, so the engine is started with --k1game <folder>.
// This file has no Windows Forms or registry code, so tests/Kotor1InstallCheck can compile it on its own.
internal static class Kotor1Install
{
    internal const string SteamAppId = "32370";

    internal const string MissingMessage =
        "Roleplay needs the original Star Wars: Knights of the Old Republic (the first game) installed. " +
        "Roleplay uses its worlds. Install it from Steam, or choose its folder when asked, then press Play again. " +
        "Story and Story+ do not need it.";

    internal const string WrongFolderMessage =
        "That folder is not Knights of the Old Republic (the first game). Choose the folder that contains swkotor.exe and chitin.key.";

    // The same test the engine makes (resource::isK1Install): chitin.key and swkotor.exe.
    internal static bool IsInstall(string? path) =>
        !string.IsNullOrWhiteSpace(path) && File.Exists(Path.Combine(path, "chitin.key")) && File.Exists(Path.Combine(path, "swkotor.exe"));

    // The remembered folder if it still holds KOTOR 1, otherwise the first Steam library that has app 32370.
    internal static string? Find(string? remembered, IEnumerable<string> steamRoots)
    {
        if (IsInstall(remembered)) return Path.GetFullPath(remembered!);
        foreach (string library in SteamLibraries(steamRoots))
        {
            string manifest = Path.Combine(library, "steamapps", "appmanifest_" + SteamAppId + ".acf");
            if (!File.Exists(manifest)) continue;
            var match = Regex.Match(ReadText(manifest), "\"installdir\"\\s*\"([^\"]+)\"");
            string folder = match.Success ? match.Groups[1].Value : "swkotor";
            string candidate = Path.Combine(library, "steamapps", "common", folder);
            if (IsInstall(candidate)) return Path.GetFullPath(candidate);
        }
        return null;
    }

    // The Steam folders given, plus every library their libraryfolders.vdf lists.
    internal static List<string> SteamLibraries(IEnumerable<string> steamRoots)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var libraries = new List<string>();
        void Add(string path) { if (seen.Add(Path.TrimEndingDirectorySeparator(path))) libraries.Add(path); }
        var roots = steamRoots.Where(r => !string.IsNullOrWhiteSpace(r)).ToList();
        foreach (string root in roots) Add(root);
        foreach (string root in roots)
        {
            string vdf = Path.Combine(root, "steamapps", "libraryfolders.vdf");
            if (!File.Exists(vdf)) continue;
            foreach (Match match in Regex.Matches(ReadText(vdf), "\"path\"\\s*\"((?:\\\\.|[^\"])*?)\""))
            {
                string path = match.Groups[1].Value.Replace("\\\\", "\\");
                if (Directory.Exists(path)) Add(path);
            }
        }
        return libraries;
    }

    internal static string? ReadRemembered(string settingsFile)
    {
        string text = ReadText(settingsFile).Trim();
        return text.Length == 0 ? null : text;
    }

    internal static void Remember(string settingsFile, string folder)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(settingsFile)!);
        File.WriteAllText(settingsFile, Path.GetFullPath(folder));
    }

    // What the engine is given: nothing outside Roleplay, so Story and Story+ start as before.
    internal static IEnumerable<string> EngineArguments(bool roleplay, string? folder)
    {
        if (!roleplay) return [];
        if (!IsInstall(folder)) throw new InvalidOperationException(MissingMessage);
        return ["--k1game", folder!];
    }

    private static string ReadText(string path)
    {
        try { return File.Exists(path) ? File.ReadAllText(path) : string.Empty; }
        catch (IOException) { return string.Empty; }
        catch (UnauthorizedAccessException) { return string.Empty; }
    }
}

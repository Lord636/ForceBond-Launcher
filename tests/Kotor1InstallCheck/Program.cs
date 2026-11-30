using ForceBond.Launcher;

int failed = 0;
void Check(string name, bool passed)
{
    Console.WriteLine((passed ? "ok    " : "FAIL  ") + name);
    if (!passed) failed++;
}

string root = Path.Combine(Path.GetTempPath(), "fb-kotor1-check-" + Guid.NewGuid().ToString("N"));
try
{
    string Install(string folder, bool exe = true)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "chitin.key"), "");
        if (exe) File.WriteAllText(Path.Combine(folder, "swkotor.exe"), "");
        return folder;
    }

    // Steam in one folder, a second library elsewhere, KOTOR 1 in the second.
    string steam = Path.Combine(root, "Steam");
    string library = Path.Combine(root, "Library Two");
    Directory.CreateDirectory(Path.Combine(steam, "steamapps"));
    Directory.CreateDirectory(Path.Combine(library, "steamapps", "common"));
    string Vdf(string path) => "\"path\" \"" + path.Replace("\\", "\\\\") + "\"";
    File.WriteAllText(Path.Combine(steam, "steamapps", "libraryfolders.vdf"),
        "\"libraryfolders\"\n{\n \"0\" { " + Vdf(steam) + " }\n \"1\" { " + Vdf(library) + " }\n}\n");

    Check("nothing installed finds nothing", Kotor1Install.Find(null, [steam]) is null);
    string game = Install(Path.Combine(library, "steamapps", "common", "swkotor"));
    Check("a folder with no manifest for app 32370 is not found", Kotor1Install.Find(null, [steam]) is null);
    File.WriteAllText(Path.Combine(library, "steamapps", "appmanifest_32370.acf"),
        "\"AppState\"\n{\n \"appid\" \"32370\"\n \"installdir\" \"swkotor\"\n}\n");
    Check("app 32370 is found in a second library", Kotor1Install.Find(null, [steam]) == Path.GetFullPath(game));
    Check("both libraries are listed once", Kotor1Install.SteamLibraries([steam, steam]).Count == 2);

    string chosen = Install(Path.Combine(root, "Chosen"));
    Check("the remembered folder wins", Kotor1Install.Find(chosen, [steam]) == Path.GetFullPath(chosen));
    Check("a remembered folder that is gone falls back to Steam",
        Kotor1Install.Find(Path.Combine(root, "gone"), [steam]) == Path.GetFullPath(game));

    string settings = Path.Combine(root, "settings", "kotor1.ini");
    Check("nothing is remembered at first", Kotor1Install.ReadRemembered(settings) is null);
    Kotor1Install.Remember(settings, chosen);
    Check("a chosen folder is remembered", Kotor1Install.ReadRemembered(settings) == Path.GetFullPath(chosen));

    Check("a folder without swkotor.exe (KOTOR II's) is not KOTOR 1", !Kotor1Install.IsInstall(Install(Path.Combine(root, "k2"), exe: false)));
    Check("an empty path is not an install", !Kotor1Install.IsInstall("") && !Kotor1Install.IsInstall(null));

    Check("Story and Story+ get no switch", !Kotor1Install.EngineArguments(false, null).Any());
    Check("Roleplay gets --k1game and the folder", Kotor1Install.EngineArguments(true, game).SequenceEqual(["--k1game", game]));
    string message = "";
    try { _ = Kotor1Install.EngineArguments(true, null); }
    catch (InvalidOperationException ex) { message = ex.Message; }
    Check("Roleplay without KOTOR 1 is refused with the reason", message == Kotor1Install.MissingMessage);
}
finally
{
    if (Directory.Exists(root)) Directory.Delete(root, true);
}
Console.WriteLine(failed == 0 ? "All checks passed." : failed + " check(s) failed.");
return failed == 0 ? 0 : 1;

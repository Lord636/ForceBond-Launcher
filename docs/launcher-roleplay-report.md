# Roleplay in the Force Bond launcher: report

Branch `feat/roleplay-tab`, from the team's `main` (launcher 0.4.38). Written 7 Dec 2026.

## What was built

The launcher now has a third tab, **Roleplay**, beside Story and Story+. Roleplay is its own product. It does not share an engine, install folder, settings, version, patch history or update feed with Co-op.

- **Install and update.** Roleplay installs from its own signed feed. The launcher downloads the package, checks its signature, size and SHA-256, extracts it into a new folder beside the current one, switches over, checks the result, and rolls back if anything fails. An update cut short (for example by a power cut) is undone the next time the launcher starts. The previous version is kept for roll-back. The launcher does this itself, without the Updater program, because the Updater exists only to replace the running launcher.
- **Separation from Co-op.** Roleplay lives in `%LOCALAPPDATA%\ForceBond-Roleplay`. Co-op lives in `%LOCALAPPDATA%\KOTOR2_Coop`. The two never share a folder, a lock file, a pointer file or a cache. A Roleplay package may not contain launcher or Co-op files. The Co-op update check now refuses any manifest that names another product, and the Roleplay check refuses any manifest that does not say `"Product":"roleplay"`.
- **Both games.** Roleplay needs KOTOR I (Steam app 32370, folder `swkotor`) and KOTOR II (app 208580). Both are found across all Steam libraries. Each game has its own error, and either folder can be corrected from Change Game Folders. A game is accepted only if its folder has its executable, `chitin.key` and `dialog.tlk`.
- **Play.** Play starts `OdysseyMP.exe` from the installed Roleplay version with `--game`, `--k1game`, `--forcebond-mod-root <install>\modroot` and `--rp-server 137.23.12.47:28100`, plus the window size and mode. The working directory is Roleplay's own user-data folder. No Co-op switch is passed.
- **Settings.** The Roleplay settings screen has the language, borderless fullscreen and a file check. The Co-op Russian game translation, the Workshop mod manager and the Discord and debug options are not on it, and the Mod Manager and Beta Access buttons are hidden on the Roleplay tab. The choice of tab, the game folders and borderless mode are saved in Roleplay's own file. The launcher language is shared by every tab, so it is still saved in the existing launcher settings.
- **Patch log.** The Roleplay tab shows the notes of the Roleplay releases that have been installed. The Co-op patch log is unchanged.
- **Co-op fixes that came with this.** The old Roleplay preview flag (`RoleplayAccess`) no longer switches off Co-op update checks, update recovery or the update acknowledgement. The old Roleplay preview launch path in Co-op was removed.
- **Languages.** All Roleplay text is in English, Ukrainian and Russian. **The Ukrainian and Russian text was not checked by a native speaker.**
- **Games first.** Install Roleplay is dimmed, like Play, while either game is missing, and the status line says which one. Repair and Update are not dimmed.
- **Stop-loss.** The feed's public key is empty until rp-official publishes it. While it is empty, Install and Play are disabled and the tab says "The Roleplay download is not available yet. Check back soon." Once a key is set but the feed cannot be read (for example no release is published yet), and nothing is installed, the tab shows the same message and keeps Install disabled. The launcher asks the feed again every 10 minutes.
- **Running games.** While a co-op game (KOTOR II or the co-op engine) runs, Play Roleplay is disabled with "Close the co-op game before starting Roleplay." While Roleplay runs or installs, Story and Story+ cannot be chosen, so Roleplay's status can never appear on the co-op tab. Starting the co-op engine while Roleplay runs is refused by the launcher's existing check, which refuses while any OdysseyMP.exe runs.

## Agreed with rp-official (contract, 7 Dec 2026)

- The feed is one JSON file, `roleplay-manifest.json`, with `Payload` (base64 manifest) and `Signature` (base64 RSA SHA-256, PKCS#1 v1.5). There is no separate signature file.
- The manifest has `Schema` 1, `Version`, `Notes`, `PackageUrl` (https), `PackageSize`, `PackageSha256`, `Files` (every file in the zip) and `"Product":"roleplay"`.
- The zip holds the engine files at its root (`OdysseyMP.exe`, DLLs, `shaderpack.erf`) and the mod root under `modroot/`. The launcher requires `OdysseyMP.exe`, `shaderpack.erf` and at least one file under `modroot/`.
- Limits in the launcher: package up to 4 GB, expanded up to 8 GB, at most 20,000 files, signed manifest up to 8 MB. The last package scan was about 1,614 files and 1.15 GB (coordinator, 7 Dec 2026). `PackageUrl` should be a versioned release asset address, not a `latest/` one. rp-official has been told.
- rp-official told me the engine finds `shaderpack.erf` in the working folder and then the exe folder, keeps its identity secret in `%LOCALAPPDATA%\OdysseyMP\roleplay-identity.key`, and wants `--game` always passed. The launcher does all three.
- Architecture of `OdysseyMP.exe`: **inferred 64-bit** from `steam_api64.dll` and from the Co-op package. I did not read the executable's header (no engine runs or is searched for on this PC). The launcher itself is 32-bit (x86), which can start a 64-bit program.

## Files

New:
- `Updates/RoleplayRelease.cs`: feed settings, manifest rules, staged install, roll-back, recovery, patch history, download.
- `Updates/roleplay-source.json`: the feed address, key (empty for now) and official server. Embedded in the launcher.
- `Launcher/RoleplayCore.cs`: Roleplay settings, Steam game detection and checks, launch arguments.
- `Launcher/RoleplayTab.cs`: the tab's behaviour (a part of `LauncherForm`), the settings window, developer switches.
- `Launcher/RoleplayStrings.cs`: Ukrainian and Russian text.
- `Tests/Roleplay.Tests/`: a test program (`Program.cs`, `TestFeed.cs`, project file).
- `tools/roleplay-preview.ps1`: the offscreen screenshot script.
- `.gitignore`: ignores `bin/`, `obj/` and `local-tests/`.

Changed:
- `Launcher/Program.cs`: removed the preview gating, added the hooks into the tab, the screenshot switches.
- `Launcher/SessionProgress.cs`: Roleplay is now a real selected product, saved in Roleplay's settings.
- `Launcher/PatchLogPanel.cs`, `Launcher/Localization.cs`, `Launcher/OdysseyEngine.cs` (find the Roleplay engine by its folder), `Launcher/LauncherDialogs.cs`, `Launcher/LauncherSettings.cs`, `Launcher/ForceBond.Launcher.csproj`.
- `Updates/UpdateFiles.cs`: an optional `Product` field on the manifest, a signature check that takes the product's own rules, extraction that takes the product's own path rule, the Co-op product check. Co-op behaviour is otherwise the same.
- `README.md`: one paragraph about the third tab.

## Tests and how they were run

All of these were built with the .NET 10 SDK installed on E: (the PC had only SDK 9), at idle priority on 6 cores.

**Automated: 43 checks pass** (`Tests/Roleplay.Tests`, run as an x64 program). They cover:
- a first install, an update, history order, the previous version kept;
- a signature from another key, a tampered manifest, a damaged package, a manifest with no product, a Co-op product manifest, a package holding launcher files, a package with no mod root, a path that escapes the folder, a non-HTTPS address, the same version, an older version;
- the Co-op checks rejecting a Roleplay manifest;
- an interrupted update being undone, a changed engine file being caught, a damaged install being replaced;
- Co-op's folder and settings being byte-for-byte unchanged by all of the above;
- launch arguments, server address validation, a feed with no key staying disabled;
- both games missing, wrong folder, missing data files, found through a second library's `libraryfolders.vdf`.

**Builds:** the launcher, the Updater and the test project all build with 0 errors and 0 warnings. (Tested.)

**Screenshots (looked at, tested):** the launcher drew itself to a bitmap while placed off screen and without taking focus, in a scratch profile. The script is `tools/roleplay-preview.ps1`. Files are in `local-tests/results/` (ignored by git):
- `01-story.png`, `02-story-plus.png`: the Co-op tabs. That they are unchanged is inferred: there is no screenshot from `main` to compare with.
- `03-roleplay-no-feed-yet.png`: no key yet (Install and Play disabled).
- `04-roleplay-install.png`: not installed.
- `05-roleplay-no-kotor1.png`, `06-roleplay-no-kotor2.png`, `07-roleplay-no-games.png`: missing games.
- `08-roleplay-installing.png`: installing (a faked busy state).
- `09-roleplay-ready.png`: installed, ready to play.
- `10-roleplay-ready-ukrainian.png`, `11-roleplay-ready-russian.png`: the same in the other languages.
- `12-roleplay-settings.png`: the Roleplay settings window.

## By-hand checks for Daniel

1. With an existing Co-op install, open the launcher, switch Story, Story+ and Roleplay and back. Co-op's tab, settings, game folder and Launch button should behave as before.
2. Close the launcher on the Roleplay tab and reopen it. It should open on Roleplay. Pick Story. It should open on Story.
3. Try Install and Play before any release exists, using a test feed. Make a folder with `OdysseyMP.exe`, `shaderpack.erf` and `modroot\anything.json` (any content). Run `dotnet run --project Tests/Roleplay.Tests -- make-feed <that folder> C:\scratch\feed 0.1.0`. Save a file `C:\scratch\source.json` holding `{"Product":"roleplay","ManifestUrl":"https://example.invalid/m.json","PublicKeyPem":"<the text of C:\scratch\feed\test-public-key.pem, with line breaks as \\n>","Server":"137.23.12.47:28100"}`. Then set `FORCEBOND_RP_SOURCE=C:\scratch\source.json`, `FORCEBOND_RP_LOCAL_FEED=C:\scratch\feed` and `FORCEBOND_RP_ROOT=C:\scratch\rp` in a PowerShell window and start `ForceBond.exe` from it. Press Install Roleplay. Play will start whatever engine is in the folder, so use a harmless stand-in `OdysseyMP.exe` unless you mean to run the real one. Once rp-official has published the first release and key, repeat with the real feed: Install, then Play, and confirm the engine reaches the character screen on the official server.
4. Rename the KOTOR I folder in Steam's library temporarily (or use a second PC), and confirm the "KOTOR I was not found" message and that Play is disabled. Repeat for KOTOR II.
5. Publish a second release, reopen the launcher, and confirm "Update Roleplay" appears and installs. Confirm the Co-op install is untouched.
6. Pull the network cable during a download and confirm the message and that the installed version still plays.

## Tests for the integration build (not run here: no engine runs on this PC)

- Start the installed engine with the exact arguments the launcher builds, and confirm it accepts them. In particular `--rp-server` is **not in `optionsparser.cpp` as I read it on 7 Dec 2026**. rp-official has been told. Without it, the engine may refuse to start.
- Confirm the engine writes its settings and logs into the launcher's working folder (`%LOCALAPPDATA%\ForceBond-Roleplay\UserData`).
- Confirm the identity secret survives an update.

## What was not verified

- **The first two screenshot runs read real data.** They ran before the scratch-folder switch existed, so the launcher read Daniel's real Co-op settings. It also ran its normal start-up tidy of old update and session files in the real Co-op folder, which it does at every start. Nothing was written by the Roleplay code. Every later run used scratch folders. All the screenshots listed above come from the later runs.
- **A real download over HTTPS from GitHub.** No release exists yet. The download code path (`FetchManifestAsync`, `DownloadAsync`) was read but not run. The install step was tested with local files.
- **Clicking Install and Play in the real window.** The screenshots draw the window but nobody pressed the buttons. The "update ready" state has no screenshot.
- **Starting the engine**, and the `--rp-server` switch (see above).
- **That a corrected game folder is a Steam edition.** A folder you pick is accepted if it has the right executable and data files. Folders found automatically must have the Steam app manifest. I did not find a reliable way to prove a hand-picked folder is the Steam edition.
- **Ukrainian and Russian wording.** Not reviewed by a native speaker.
- **Windows Defender or SmartScreen behaviour** on the new code.
- Running two launchers at once was not tested.

## Helpers

- `tools/roleplay-preview.ps1`: offscreen screenshots of the launcher in every Roleplay state, with no visible window, no focus theft and no real settings read or written.
- `dotnet run --project Tests/Roleplay.Tests -- make-feed <package folder> <output folder> [version] [product]`: builds a signed manifest, a package and a throw-away test key from a folder, so an update can be tested without publishing.
- `Roleplay.Tests install <Roleplay root> <feed folder> <public key file>`: installs a test feed into a scratch folder.
- Developer switches, read only from the environment: `FORCEBOND_RP_ROOT` (move Roleplay's folder), `FORCEBOND_DATA_DIR` (move Co-op's data folder), `FORCEBOND_RP_SOURCE` (another feed file), `FORCEBOND_RP_LOCAL_FEED` (read the feed and package from a folder), `FORCEBOND_RP_TEST_GAMES` (fake game folders), `FORCEBOND_RP_PREVIEW_STATE` (a busy state for screenshots). A signature is still checked against the key in use. `FORCEBOND_RP_SOURCE` can swap the signing key, but only for someone who can already change the launcher's own folder and environment, so it gives them nothing new.
- Pitfall found: setting an environment variable to an empty string removes it in PowerShell, so "no games" is written as `none`. Also, `LOCALAPPDATA` set in the environment does not move .NET's local app data folder, which is why `FORCEBOND_DATA_DIR` exists.

## Open questions for Daniel

1. **First run.** A new player's launcher opens on Story, so they must find the Roleplay tab. Should a first run open on Roleplay? This is one line to change.

2. **Should Roleplay force an update before Play?** Today, when a newer release exists, the main button becomes Update Roleplay and Play is not offered until it is installed. This avoids a player on an old version meeting a newer server. The alternative is to let them play the old version. I recommend leaving it as it is.
3. **Beta Access button.** It is hidden on the Roleplay tab, because Roleplay has no beta gate. Say if Roleplay should be gated after all.

## Release inputs still missing

- The Roleplay public signing key, to put in `Updates/roleplay-source.json` (`PublicKeyPem`). Until it is there, the launcher keeps Install and Play disabled.
- The published repository `Lord636/ForceBond-Roleplay-Releases` with the first release (`roleplay-manifest.json` plus the package zip and the source archive).
- `--rp-server` in the engine.
- A decision on whether the Roleplay feed address stays under `Lord636/` or moves to the team's account (it is one line in `roleplay-source.json`).
- Daniel's decision on the 574 game resources that are byte-for-byte copies inside the Force Bond modules (ship them, or strip them and load from the player's installs). The first release waits on it. Until a release exists the launcher keeps Install disabled.

## Known gaps (P2)

1. The Roleplay patch log shows each release's notes exactly as written, in one language, whichever language the player has chosen.
2. There is no cancel button during a Roleplay download. Closing the launcher cancels it.
3. If a player moves a game folder after choosing it by hand, the launcher falls back to Steam detection and then shows the missing-game message.
4. Two launcher windows open at once are not coordinated. Each checks for a running game on its own, so a quick double start from two windows could slip past the checks.

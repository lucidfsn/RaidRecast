# Working on RaidRecast

## Where to start

- [Plugin.cs](RaidRecast/Plugin.cs) connects to Dalamud, observes actions and manages party changes.
- [Engine.cs](RaidRecast/Engine.cs) handles recasts, duplicate actions, layout and the sample party.
- [UI.cs](RaidRecast/UI.cs) draws the icons and settings.
- [Actions.json](RaidRecast/Actions.json) contains the runtime action rules. The base registry and generator live in [tools](tools). To regenerate, supply an English Action.csv with the columns used by the generator in the repository root and run `python tools/generate.py`. Review changes to action IDs, level ranges, icons and recasts before committing. The CSV is unnecessary for a normal build.

## Build and verify

Use the .NET 10 SDK. Run `dotnet run --project Tests -c Release` for the offline checks. They use the real engine and action data without loading the game.

To build the plugin, open RaidRecast.sln or run `dotnet build RaidRecast.sln -c Release`. The project looks for Dalamud assemblies in `%APPDATA%/XIVLauncher/addon/Hooks/dev` by default. Set `DALAMUD_HOME` to override that directory. The [build workflow](.github/workflows/build.yml) shows how to use stable Dalamud references.

For UI changes, include the icon size, fill and wrap settings, and whether the issue occurs in layout preview or live play. Separate offline results from in-game observations. Remove player names and personal details from screenshots and logs.

## Release checklist

1. Update Version in RaidRecast.csproj and AssemblyVersion in RaidRecast.json together. Commit the source on main and confirm the build passes.
2. In **Actions → Build RaidRecast → Run workflow**, select main and enable the draft option. Review the attached package and edit the notes to describe player-visible changes.
3. Publish the draft. Verify the public download and its four files against the workflow artifact before changing the feed.
4. Copy the new plugin metadata into the existing repo.json entry. Set both DownloadLinkInstall and DownloadLinkUpdate to the versioned release asset. Update LastUpdate (Unix seconds) and Changelog. Preserve the feed URL and icon path.
5. Confirm the public feed resolves to the intended release. If distribution fails, restore the previous feed entry while investigating. Keep published assets intact.

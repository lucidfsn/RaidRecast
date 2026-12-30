# RaidRecast

Experimental FFXIV PvE party cooldown tracker for Dalamud API 15. This testing feed distributes version 0.1.1.0. The build passed offline checks. In-game operation and stability are unverified. Third-party tools are prohibited by Square Enix.

## Install through Dalamud

1. Open `/xlsettings` and select **Experimental**.
2. Under **Custom Plugin Repositories**, paste the following URL, press **+**, enable the entry and save.

```text
https://raw.githubusercontent.com/lucidfsn/RaidRecast/main/repo.json
```

3. Open `/xlplugins`, search for **RaidRecast** and install. Leave API compatibility checks enabled.
4. Run `/raidrecast`. Join a party of two or more outside PvP. Drag unlocked icons to position the grids, then lock them.

## Solo testing and layout

- `/raidrecast preview` displays eight example players using your grid settings. Drag an icon to reposition its entire grid even if locked. Right-click an icon to start its sample recast. **Simulate cooldowns** shows staggered timers with 1–30 seconds remaining. **Reset examples** clears only sample timers. **Done** or closing settings restores normal display. Enable **Show** on any hidden grids.
- `/raidrecast solo` shows your own tracked actions while alone. Real casts drive these timers. Hide self is temporarily ignored. Joining a party ends solo debug.
- `/raidrecast off` exits testing and closes settings. Both modes end on zone change. Grid changes persist, testing modes do not.

## First checks

- A question mark means the tracker has no observation yet. Use a tracked action and compare the clockwise reveal and seconds against your hotbar. Disable **Hide self** under Party Mitigation to see your own mitigation.
- Test two players using the same action. Check job and party slot labels, independent timers and hover tooltips.
- Confirm settings persist across a reload. Check that cancelling a pull countdown leaves action timers intact.
- Cooldowns are estimates. Missed events, conditional reductions, transformed actions and resource requirements can affect readiness.

If capture fails or the client becomes unstable, disable RaidRecast in `/xlplugins`. Check `/xllog` and redact identifying details before sharing errors.

## Build integrity

SHA-256 for `dist/RaidRecast-0.1.1.0.zip`

```
20044d8e0f64de6f3af1e6c0c1efb3f712c68a6b1a162d93fa154d26966efeb8
```

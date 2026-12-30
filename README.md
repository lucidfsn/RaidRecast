# RaidRecast

Experimental FFXIV PvE party cooldown tracker for Dalamud API 15. This testing feed distributes version 0.1.3.0. The build passed offline checks. In-game operation and stability are unverified. Third-party tools are prohibited by Square Enix.

Arcane Crest now appears under Party Mitigation for each eligible Reaper.

## Install through Dalamud

1. Open `/xlsettings` and select **Experimental**.
2. Under **Custom Plugin Repositories**, paste the following URL, press **+**, enable the entry and save.

```text
https://raw.githubusercontent.com/lucidfsn/RaidRecast/main/repo.json
```

3. Open `/xlplugins`, search for **RaidRecast** and install. Leave API compatibility checks enabled.
4. Run `/raidrecast`. Join a party of two or more outside PvP. Drag unlocked icons to position the grids, then lock them.

## Layout and testing

Open the menu with `/rr` or `/raidrecast`. If another plugin has claimed the short command, use the long one. All controls are in the menu.

- Each segment has its own **Direction**. Left to right and right to left use one row. Top to bottom and bottom to top use one column. Turn on wrapping to restore a multi-line grid or fit a long list on a smaller screen.
- **Layout preview** shows a sample party. Drag an icon to position its segment, even when locked. Right-click an icon to simulate one cast, or use **Simulate cooldowns**. Close settings or select **Done** to exit preview.
- **Click through all icons** disables tooltips, dragging and icon clicks, including in preview. Turn it off temporarily to move a segment.
- **Solo debug** tracks your own real actions until disabled, zoning or joining a party. Hide self is temporarily ignored.
- An icon without a number can mean no cast has been observed or the timer has ended. Hover with tooltips enabled and click-through off to distinguish them.

## First checks

- Use a tracked action and compare the clockwise reveal and seconds against your hotbar. Disable **Hide self** under Party Mitigation to see your own mitigation.
- Test two players using the same action. Check job and party slot labels, independent timers and hover tooltips.
- Confirm settings persist across a reload. Check that cancelling a pull countdown leaves action timers intact.
- Cooldowns are estimates. Missed events, conditional reductions, transformed actions and resource requirements can affect readiness.

If capture fails or the client becomes unstable, disable RaidRecast in `/xlplugins`. Check `/xllog` and redact identifying details before sharing errors.

## Build integrity

SHA-256 for `dist/RaidRecast-0.1.3.0.zip`

```
9303ec472ada33b5c52187cf0d9d697d244d7bfe62fc26593b619c48bd82a259
```

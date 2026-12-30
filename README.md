# RaidRecast

Experimental FFXIV PvE party cooldown tracker for Dalamud API 15. This testing feed distributes version 0.1.4.0. The build passed offline checks. In-game operation and stability are unverified. Third-party tools are prohibited by Square Enix.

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

- Choose **Fill first** (Rows or Columns), **Horizontal**, and **Vertical** for each segment. Enable wrapping and set the number per row or column. With Rows and Bottom to top the next row appears above. With Columns and Right to left the next column appears to the left. Without wrapping the segment stays on one line.
- **Lock** blocks dragging in every mode. Tooltips and preview right-click simulation remain available unless click-through is on.
- **Layout preview** shows a sample party. Drag an unlocked icon to position its segment. Right-click an icon to simulate one cast, or use **Simulate cooldowns**. Close settings or select **Done** to exit preview.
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

SHA-256 for `dist/RaidRecast-0.1.4.0.zip`

```
c04cbff46a668c68ba95f7c2d7c9f164cbd2ee94d12300a87a797e48fc94d0e5
```

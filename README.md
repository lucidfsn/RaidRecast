<p align="center"><img src="assets/raidrecast.png" width="104" height="104" alt="RaidRecast party roles: blue shield, green cross and red sword"></p>

# RaidRecast

**RaidRecast is a Dalamud plugin for Final Fantasy XIV that tracks cooldowns solo and in a party.** Arrange three independent groups of action icons around your hotbars to see when your next burst window starts, who has mitigation available, and which healing cooldowns are coming back.

[Install or update](#install-or-update) · [Release notes](https://github.com/lucidfsn/RaidRecast/releases) · [Report an issue](https://github.com/lucidfsn/RaidRecast/issues/new/choose) · [Developer guide](CONTRIBUTING.md)

| Group | What you can track |
| --- | --- |
| Raid Buff | Burst windows from Battle Litany, Chain Stratagem, Divination and other raid buffs |
| Party Mitigation | Damage reduction, tank utility and shields including Reprisal, Feint, Divine Veil and Shake It Off |
| Healing & Shields | Recovery and healer defensive cooldowns including Kerachole, Sacred Soil, Temperance and Improvisation |

RaidRecast automatically follows your job when you’re alone and adapts to your party when you group up. Two Dragoons using Battle Litany get separate timers marked **DRG 5** and **DRG 6** if they occupy those slots. Shared role actions work the same way. With tooltips enabled, hover over an icon for the player’s name and remaining time.

## Install or update

1. Open `/xlsettings` and find **Custom Plugin Repositories**.
2. Add this URL with **+**, enable the entry and save.

```text
https://raw.githubusercontent.com/lucidfsn/RaidRecast/main/repo.json
```

3. Open `/xlplugins`, search for **RaidRecast**, and choose **Install** or **Update**.
4. Open `/rr` or `/raidrecast`. Select **Layout preview** for a sample party, then **Simulate cooldowns** to see the timers in motion.

## Make the timers easy to read

In **Cooldown appearance**, choose large centered numbers or small numbers in the bottom-left corner. Adjust timer size, outline and background, then tune the job and slot labels separately. Icon opacity leaves text brightness unchanged. Highlight the last few seconds in gold, show tenths below ten seconds, or use the clockwise sweep on its own.

## Fit the layout around your hotbars

- **Fill first** sets whether rows or columns fill first. Set horizontal and vertical directions independently. To grow upward from the bottom of your screen, select **Rows**, **Bottom to top**, and **Wrap into rows**.
- Drag an unlocked icon to move its whole group. **Lock** prevents dragging even in preview. **Click through all icons** also turns off tooltips and mouse input.
- **Hide self in party** filters your own icons while grouped. Choose individual abilities under **Actions**. Closing preview keeps your layout and returns to live tracking.

## Reading the display

Timers estimate recast from observed PvE actions. A blank icon can mean the timer elapsed or no cast was observed. A tilde marks an estimate for Tempera Coat because shield absorption can shorten the recast. Resources, prerequisites and missed actions can affect actual availability.

RaidRecast runs through Dalamud without ACT. Square Enix prohibits third-party tools. If you encounter a problem, disable the plugin in `/xlplugins` and check `/xllog`. Remove player names and other personal details before sharing logs.

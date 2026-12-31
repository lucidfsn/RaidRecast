<p align="center"><img src="assets/raidrecast.png" width="104" height="104" alt="RaidRecast"></p>

# RaidRecast

Track cooldowns in Final Fantasy XIV with three movable groups of native action icons. RaidRecast follows your job when solo and updates as party members join or leave. It runs through Dalamud without ACT.

[Install or update](#install-or-update) · [Release notes](https://github.com/lucidfsn/RaidRecast/releases)

| Group | Examples |
| --- | --- |
| Raid Buff | Battle Litany, Chain Stratagem, Divination |
| Party Mitigation | Reprisal, Feint, Divine Veil, Shake It Off |
| Healing & Shields | Kerachole, Sacred Soil, Temperance, Improvisation |

## Install or update

1. Open `/xlsettings` and find **Custom Plugin Repositories**.
2. Paste this URL, click **+**, enable the entry and save.

   ```text
   https://raw.githubusercontent.com/lucidfsn/RaidRecast/main/repo.json
   ```

3. Open `/xlplugins`, search for **RaidRecast** and choose **Install** or **Update**.

## Set up your display

Open `/rr` or `/raidrecast`. Use **Layout preview** and **Simulate cooldowns** to arrange a sample party. **Done** keeps your layout and resumes live tracking.

- Drag an unlocked icon to move its group. **Lock** prevents dragging even in preview. **Click through all icons** disables mouse input and tooltips.
- Choose rows or columns and set both directions independently. For rows that grow upward, select **Rows**, **Bottom to top** and **Wrap into rows**.
- Pick abilities under **Actions** or enable **Hide self in party**.
- In **Cooldown appearance**, choose large centered or small bottom-left numbers. Adjust outlines, labels, final-second highlights, tenths and the clockwise sweep.

## Read the timers

Two Dragoons in slots 5 and 6 get separate Battle Litany timers labeled **DRG 5** and **DRG 6**. Hover for the player’s name and remaining time.

Timers estimate recast from observed PvE actions. A blank icon means the timer elapsed or no cast was observed. A **~** marks Tempera Coat because absorption can shorten its recast. Job resources and prerequisites still affect availability.

Square Enix prohibits third-party tools.

# Testing and validation

## Observed evidence

Physical-device demonstration: Samsung Galaxy S22 Ultra, Android. The following evidence was retained from the December 2026 recovery and demonstration workflow.

| Area | Evidence | Status |
|---|---|---|
| Main menu | [Device capture](../../Screenshots/Interface/Main_Menu.webp) | Observed |
| Difficulty settings | [Device capture](../../Screenshots/Interface/Difficulty_Settings.webp) | UI observed; behavioural comparisons not measured |
| Campaign progression | [Mission selection](../../Screenshots/Interface/Mission_Selection.webp) and developer-reported persistence check | Observed / manually reported |
| Exit confirmation | [Device capture](../../Screenshots/Interface/Exit_Confirmation.webp) | UI observed |
| Weapon inventory | [Device capture](../../Screenshots/Gameplay/Weapon_Inventory.webp) | UI observed |
| Gameplay HUD | [Mission 03 capture](../../Screenshots/Gameplay/Mission_03_Gameplay.webp) | Observed |
| Pause menu | [Device capture](../../Screenshots/Interface/Pause_Menu.webp) | UI observed |
| Timer and navigation | Developer-reported manual checks during modernization | Manually reported |
| Collision correction | Developer-reported checks and published Editor correction tool | Manually reported; no exhaustive level coverage |

## Limitations and recommended regression checks

The evidence is not a formal automated test suite. A complete uninterrupted five-mission playthrough, every weapon interaction, quantitative difficulty comparisons, long-duration stability and cross-device Android compatibility have not been established by these captures. Recommended future checks include cold-start persistence, sequential unlocking, pause/resume, ammo depletion, all mission endings, collision traversal and device performance. No unperformed check is labelled passed.

See the [technical report](../DARK_Operation_Redemption_Technical_Project_Report.pdf) and [official trailer](../../Media/Video_Links.md).

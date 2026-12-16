# Selected C# implementation

29 scripts in seven modules: 16 modernization-oriented components and 13 recovered legacy or extended components. The classification describes the collection, not exclusive authorship of every line. Recovered files may be unused, superseded or dependent on scene wiring.

## Campaign

| File | Responsibility | Classification |
|---|---|---|
| [DarkCampaignProgress.cs](Campaign/DarkCampaignProgress.cs) | Sequential completion, unlock state and PlayerPrefs persistence | Modernization |

## Difficulty

| File | Responsibility | Classification |
|---|---|---|
| [DarkDifficultyManager.cs](Difficulty/DarkDifficultyManager.cs) | Persistent difficulty selection and NPC parameter configuration | Modernization |

## Editor

| File | Responsibility | Classification |
|---|---|---|
| [DarkHUDBuilder.cs](Editor/DarkHUDBuilder.cs) | Generate and restore HUD elements | Modernization |
| [DarkHUDVisualUpgrade.cs](Editor/DarkHUDVisualUpgrade.cs) | Generate and apply HUD graphics and icons | Modernization |
| [DarkMainMenuBuilder.cs](Editor/DarkMainMenuBuilder.cs) | Construct main menu UI | Modernization |
| [DarkMissionSelectionBuilder.cs](Editor/DarkMissionSelectionBuilder.cs) | Construct mission selection and import thumbnails | Modernization |
| [DarkTacticalHUDUpgrade.cs](Editor/DarkTacticalHUDUpgrade.cs) | Reskin tactical controls and HUD elements | Modernization |
| [DarkWeaponIconGenerator.cs](Editor/DarkWeaponIconGenerator.cs) | Generate weapon previews and apply icon layout | Modernization |
| [Stage2FoliageColliderFix.cs](Editor/Stage2FoliageColliderFix.cs) | Preview and selectively disable oversized foliage colliders with Undo | Modernization |

## Gameplay

| File | Responsibility | Classification |
|---|---|---|
| [DarkElapsedTimer.cs](Gameplay/DarkElapsedTimer.cs) | Elapsed mission time display | Modernization |
| [DarkMissionScreenshotCapture.cs](Gameplay/DarkMissionScreenshotCapture.cs) | Capture mission environment images | Modernization |
| [TimeCounter.cs](Gameplay/TimeCounter.cs) | Legacy countdown timer; retained for historical context | Recovered / legacy |

## Interface

| File | Responsibility | Classification |
|---|---|---|
| [DarkHUDController.cs](Interface/DarkHUDController.cs) | Health, inventory and weapon display coordination | Modernization |
| [DarkHUDFinalRefinement.cs](Interface/DarkHUDFinalRefinement.cs) | Objective banner, ammo limits, pause and HUD refinement | Modernization |
| [DarkHUDTacticalFrames.cs](Interface/DarkHUDTacticalFrames.cs) | Tactical UI styling and generated graphics | Modernization |
| [DarkMainMenuUI.cs](Interface/DarkMainMenuUI.cs) | Menu, difficulty, audio and exit interaction | Modernization |
| [DarkMissionSelectionUI.cs](Interface/DarkMissionSelectionUI.cs) | Mission tiles, responsive layout and selection interaction | Modernization |
| [HealthBar.cs](Interface/HealthBar.cs) | Legacy player-facing health-bar orientation; fill logic incomplete | Recovered / legacy |
| [MenuController.cs](Interface/MenuController.cs) | Recovered menu navigation and audio settings | Recovered / legacy |

## MissionControllers

| File | Responsibility | Classification |
|---|---|---|
| [Level1Controller.cs](MissionControllers/Level1Controller.cs) | Shared five-mission coordination, dialogue, objectives and transitions | Recovered / legacy |
| [LevelSelectionController.cs](MissionControllers/LevelSelectionController.cs) | Mission selection, unlock checks and gameplay scene loading | Recovered / legacy |

## Triggers

| File | Responsibility | Classification |
|---|---|---|
| [EndingTrigger.cs](Triggers/EndingTrigger.cs) | Player entry sets mission completion-related flag | Recovered / legacy |
| [l4trigger.cs](Triggers/l4trigger.cs) | Recovered mission event trigger | Recovered / legacy |
| [level1pickup.cs](Triggers/level1pickup.cs) | Mission-specific pickup trigger | Recovered / legacy |
| [Level1Trigger.cs](Triggers/Level1Trigger.cs) | Mission event and camera trigger | Recovered / legacy |
| [trigger5.cs](Triggers/trigger5.cs) | Recovered mission 5 trigger | Recovered / legacy |
| [TriggerL2.cs](Triggers/TriggerL2.cs) | Recovered mission 2 trigger | Recovered / legacy |
| [triggerl3.cs](Triggers/triggerl3.cs) | Recovered mission 3 trigger | Recovered / legacy |
| [TriggerL4.cs](Triggers/TriggerL4.cs) | Recovered mission 4 trigger | Recovered / legacy |

## Integration and limitations

Runtime scripts depend on Unity 2017.4.38f1, scene objects, prefabs and inherited RFPSP, Control Freak 2 and related components. Editor scripts require UnityEditor and the original project context. This folder is a technical sample, not an independently buildable Unity project. Scene attachment and activation of every recovered component have not been verified. See [architecture](../Documentation/Architecture/README.md), [AI integration](../Documentation/Architecture/AI_Integration.md) and [third-party notices](../THIRD_PARTY_NOTICES.md).

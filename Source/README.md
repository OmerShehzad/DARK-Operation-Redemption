# DARK: Operation Redemption — Source Code

## Overview

This directory contains selected custom C# components developed for the recovery and modernization of DARK: Operation Redemption using Unity 2017.4.38f1.

The implementation demonstrates component-based software architecture, persistent state management, configurable gameplay behaviour, mobile interface development and automated Unity Editor tooling.

## Source Code Organization

| Directory | Scripts | Responsibility |
|---|---:|---|
| Campaign | 1 | Campaign progression and persistence |
| Difficulty | 1 | Difficulty configuration |
| Interface | 5 | Runtime interface management |
| Gameplay | 2 | Gameplay utilities |
| Editor | 6 | Automated interface construction and development tools |
| Total | 15 | Selected custom implementation |

## Campaign Management

| Script | Responsibility |
|---|---|
| DarkCampaignProgress.cs | Mission completion, unlocking and persistent campaign progression |

## Difficulty Management

| Script | Responsibility |
|---|---|
| DarkDifficultyManager.cs | Easy, Normal and Expert difficulty configuration and persistence |

## User Interface

| Script | Responsibility |
|---|---|
| DarkHUDController.cs | Gameplay HUD management |
| DarkHUDFinalRefinement.cs | Final interface refinements |
| DarkHUDTacticalFrames.cs | Tactical HUD presentation |
| DarkMainMenuUI.cs | Main menu and settings interaction |
| DarkMissionSelectionUI.cs | Mission selection and campaign presentation |

## Gameplay Utilities

| Script | Responsibility |
|---|---|
| DarkElapsedTimer.cs | Mission elapsed-time tracking |
| DarkMissionScreenshotCapture.cs | Mission environment screenshot capture |

## Unity Editor Tools

| Script | Responsibility |
|---|---|
| DarkHUDBuilder.cs | Automated HUD construction |
| DarkHUDVisualUpgrade.cs | HUD visual modernization |
| DarkMainMenuBuilder.cs | Automated main menu construction |
| DarkMissionSelectionBuilder.cs | Automated campaign interface construction |
| DarkTacticalHUDUpgrade.cs | Tactical interface improvements |
| DarkWeaponIconGenerator.cs | Weapon icon generation |

## Architecture

The selected components integrate with Unity's GameObject and MonoBehaviour architecture, existing gameplay controllers, UI components and PlayerPrefs-based persistent storage.

The Editor tools automate interface construction and reduce the amount of repetitive manual configuration required during development.

## Dependencies

- Unity 2017.4.38f1
- C#
- Unity UI
- UnityEditor API for development tools
- Existing gameplay controllers
- RFPSP framework
- Control Freak 2

## Implementation Scope

This directory provides selected implementation files for technical examination. It is not a complete standalone Unity project and cannot independently reproduce the entire game.

Inherited frameworks, proprietary assets, scenes and other dependencies are not included.

## Technical Documentation

For comprehensive architectural analysis, implementation details, requirements, algorithms and testing information, refer to the [Technical Project Report](../Documentation/DARK_Operation_Redemption_Technical_Project_Report.pdf).

## Developer

Umar Shehzad

DARK: Operation Redemption — December 2026 Modernization
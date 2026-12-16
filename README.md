# DARK: Operation Redemption

![Unity](https://img.shields.io/badge/Unity-2017.4.38f1-black) ![C Sharp](https://img.shields.io/badge/Language-C%23-512BD4) ![Android](https://img.shields.io/badge/Platform-Android-3DDC84) ![Genre](https://img.shields.io/badge/Genre-Tactical%20FPS-orange) ![Campaign](https://img.shields.io/badge/Campaign-5%20Missions-blue) ![Release](https://img.shields.io/badge/Release-v1.0.0-green)

**A tactical first-person shooter for Android developed using Unity and C#, recovered and modernized in December 2026.**

Developed by **Umar Shehzad**

---

## Official Cinematic Gameplay Trailer

[![DARK Operation Redemption — Watch Official Trailer](Media/Trailer_Preview.jpg)](https://github.com/OmerShehzad/DARK-Operation-Redemption/releases/download/v1.0.0/DARK_Operation_Redemption_Trailer_Pro.mp4)

**[▶ Watch or Download the Official Cinematic Trailer](https://github.com/OmerShehzad/DARK-Operation-Redemption/releases/download/v1.0.0/DARK_Operation_Redemption_Trailer_Pro.mp4)**

[Official Project Release v1.0.0](https://github.com/OmerShehzad/DARK-Operation-Redemption/releases/tag/v1.0.0)

---

## Project Overview

DARK is a single-player tactical FPS with a five-mission campaign, nine selectable weapons and configurable enemy behaviour. The recovery and modernization focused on gameplay functionality, mobile interfaces, persistent progression and technical documentation.

## Key Features

- Five interconnected missions and nine selectable weapons.
- Rule-based enemy AI with Easy, Normal and Expert settings.
- Persistent mission completion and unlocking.
- Tactical HUD, mobile touch controls, inventory, health, ammo and elapsed timer.
- Mission objectives, pause and exit interfaces.
- Seven custom Unity Editor tools and physical Android device demonstration.

## Gameplay Showcase

| Weapon Inventory | Mission 03 Gameplay |
|---|---|
| ![Weapon Inventory](Screenshots/Gameplay/Weapon_Inventory.webp) | ![Mission 03](Screenshots/Gameplay/Mission_03_Gameplay.webp) |

## User Interface Showcase

| Main Menu | Difficulty Settings |
|---|---|
| ![Main Menu](Screenshots/Interface/Main_Menu.webp) | ![Difficulty Settings](Screenshots/Interface/Difficulty_Settings.webp) |

| Mission Selection | Pause Menu |
|---|---|
| ![Mission Selection](Screenshots/Interface/Mission_Selection.webp) | ![Pause Menu](Screenshots/Interface/Pause_Menu.webp) |

### Exit Confirmation

![Exit Confirmation](Screenshots/Interface/Exit_Confirmation.webp)

All seven interface and gameplay images are actual Android device captures.

## Campaign Missions

| Mission | Environment | Objective |
|---|---|---|
| 01 — The Mysterious Man | ![Mission 01](Screenshots/Missions/Mission01.png) | Locate the mysterious man and follow instructions. |
| 02 — Enemy Territory | ![Mission 02](Screenshots/Missions/Mission02.png) | Eliminate enemies and meet the contact. |
| 03 — Finding Father | ![Mission 03](Screenshots/Missions/Mission03.png) | Eliminate enemies and locate the father. |
| 04 — Eliminate the Threat | ![Mission 04](Screenshots/Missions/Mission04.png) | Eliminate designated enemies. |
| 05 — The Civilian | ![Mission 05](Screenshots/Missions/Mission05.png) | Eliminate enemies and locate the civilian. |

Mission environment thumbnails are presentation artwork derived from gameplay environments, distinct from actual device captures.

## Weapon System

| Category | In-game weapons |
|---|---|
| Assault rifles | AK47, M4 |
| Submachine gun | MP5 |
| Sidearm | Pistol |
| Close-range | Shotgun |
| Precision | Sniper rifle |
| Archery | Bow |
| Melee | Knife, Katana |

## Software Architecture

The project combines Unity's component-based architecture, custom C# components and inherited gameplay frameworks. The following conceptual views are not complete runtime call graphs.

```mermaid
flowchart TD
    UI[Main menu and mission UI] --> SEL[LevelSelectionController]
    SEL --> M[Level1Controller]
    T[Mission triggers] --> M
    M --> C[DarkCampaignProgress]
    C --> P[PlayerPrefs]
    P --> UI
    M --> H[HUD and objective display]
    D[DarkDifficultyManager] --> F[Inherited NPC systems]
    F --> M
    W[Inherited weapon and player systems] --> H
    E[Unity Editor tools] -. development time .-> UI
    E -. development time .-> H
```

```mermaid
flowchart LR
    S[Select unlocked mission] --> L[Load gameplay scene]
    L --> O[Mission objectives and events]
    O --> C[Completion signal]
    C --> V{Sequential completion valid?}
    V -->|Yes| P[Save highest completed and unlock next]
    V -->|No| R[Reject out-of-order completion]
    P --> S
```

```mermaid
flowchart TD
    U[Difficulty selection] --> D[DarkDifficultyManager]
    D --> P[PlayerPrefs]
    D --> A[Inherited NPC decision logic]
    D --> B[Inherited NPC attack logic]
    A --> B
    B --> H[Player status and HUD]
```

[Detailed architecture](Documentation/Architecture/README.md) · [AI and combat integration](Documentation/Architecture/AI_Integration.md)

## Technology Stack

| Technology | Application |
|---|---|
| Unity 2017.4.38f1 / C# | Game engine and implementation |
| Unity UI / UnityEditor API | Interface and development automation |
| RFPSP | Inherited FPS framework |
| Control Freak 2 | Mobile touch input |
| PlayerPrefs | Persistent application state |
| Android SDK / ADB | Android deployment |
| Git / GitHub | Version control and publication |

## Software Engineering Contributions

- Recovered central mission coordination, mission events and original menu components.
- Implemented sequential campaign persistence and difficulty settings integration.
- Modernized tactical HUD, weapon inventory, timer and mission selection.
- Built interface generation, weapon icon and environmental collision correction tools.
- Recovered Android build and deployment workflow and collected demonstration evidence.

## Selected C# Implementation

The main branch contains **29 selected C# scripts across seven modules**, including **seven Unity Editor tools**. The collection combines recovered legacy implementation and modernization work.

| Module | Scripts | Responsibility |
|---|---:|---|
| [Campaign](Source/Campaign/) | 1 | Campaign persistence |
| [Difficulty](Source/Difficulty/) | 1 | Difficulty configuration |
| [Editor](Source/Editor/) | 7 | Development automation |
| [Gameplay](Source/Gameplay/) | 3 | Gameplay utilities |
| [Interface](Source/Interface/) | 7 | Runtime UI |
| [MissionControllers](Source/MissionControllers/) | 2 | Mission coordination and selection |
| [Triggers](Source/Triggers/) | 8 | Mission event handling |
| **Total** | **29** | Selected implementation |

**[Explore all 29 scripts and their responsibilities](Source/README.md)**

Some legacy components are superseded or incomplete. This selection is not an independently buildable Unity project; it omits inherited frameworks, assets and scene dependencies.

## Technical Documentation

| Document | Scope |
|---|---|
| [Technical Project Report (PDF)](Documentation/DARK_Operation_Redemption_Technical_Project_Report.pdf) | Requirements, architecture, implementation, recovery and validation |
| [System Architecture](Documentation/Architecture/README.md) | Conceptual subsystem and campaign diagrams |
| [AI Integration](Documentation/Architecture/AI_Integration.md) | Rule-based NPC and difficulty integration |
| [Testing Summary](Documentation/Testing/Testing_Summary.md) | Device evidence and limitations |
| [Android Build Notes](Builds/README.md) | Environment and distribution scope |
| [Trailer Links](Media/Video_Links.md) | Original high-quality video |
| [Changelog](CHANGELOG.md) | Recovery and publication history |

## Testing and Validation

The Android demonstration was captured on a Samsung Galaxy S22 Ultra. Evidence includes menu, settings, campaign progression, inventory, gameplay HUD and pause interface. These observations do not establish exhaustive regression coverage, comparative AI performance or compatibility across all Android devices.

## Repository Structure

```text
DARK-Operation-Redemption/
├── Builds/
├── Documentation/
│   ├── Architecture/
│   ├── Testing/
│   └── DARK_Operation_Redemption_Technical_Project_Report.pdf
├── Media/
├── Screenshots/
│   ├── Gameplay/
│   ├── Interface/
│   └── Missions/
├── Source/
│   ├── Campaign/
│   ├── Difficulty/
│   ├── Editor/
│   ├── Gameplay/
│   ├── Interface/
│   ├── MissionControllers/
│   ├── Triggers/
│   └── README.md
├── CHANGELOG.md
├── THIRD_PARTY_NOTICES.md
└── README.md
```

## Third-Party Acknowledgements

The original project incorporates RFPSP, Control Freak 2 and other third-party assets. Their respective ownership and licensing terms remain applicable. Complete proprietary frameworks, game assets and executable builds are not distributed. See [Third-Party Notices](THIRD_PARTY_NOTICES.md).

The v1.0.0 portfolio release contains the original trailer and report; the main branch includes subsequent source and documentation additions.

---

## Developer

**Umar Shehzad** — Software Engineering · Game Development · C# · Unity · Android

- **GitHub:** [OmerShehzad](https://github.com/OmerShehzad)
- **Professional Portfolio:** [Software Engineering & Data Science Portfolio](https://omershehzad.github.io/)

---

*Original Project Recovery and Modernization — December 2026*

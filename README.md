# DARK: Operation Redemption

![Unity](https://img.shields.io/badge/Unity-2017.4.38f1-black)
![C Sharp](https://img.shields.io/badge/Language-C%23-512BD4)
![Android](https://img.shields.io/badge/Platform-Android-3DDC84)
![Genre](https://img.shields.io/badge/Genre-Tactical%20FPS-orange)
![Campaign](https://img.shields.io/badge/Campaign-5%20Missions-blue)
![Release](https://img.shields.io/badge/Release-v1.0.0-green)

**A tactical first-person shooter for Android developed using Unity and C#, recovered and modernized in December 2026.**

Developed by **Umar Shehzad**

---

## Official Cinematic Gameplay Trailer

[![DARK Operation Redemption — Watch Official Trailer](Media/Trailer_Preview.jpg)](https://github.com/OmerShehzad/DARK-Operation-Redemption/releases/download/v1.0.0/DARK_Operation_Redemption_Trailer_Pro.mp4)

**[▶ Watch or Download the Official Cinematic Trailer](https://github.com/OmerShehzad/DARK-Operation-Redemption/releases/download/v1.0.0/DARK_Operation_Redemption_Trailer_Pro.mp4)**

[Official Project Release v1.0.0](https://github.com/OmerShehzad/DARK-Operation-Redemption/releases/tag/v1.0.0)

---

## Project Overview

DARK: Operation Redemption is a single-player tactical first-person shooter featuring a five-mission campaign, multiple combat environments, configurable enemy behaviour and a diverse weapon inventory.

The December 2026 modernization focused on recovering the original Unity project, improving gameplay functionality, redesigning the mobile user interface, introducing persistent campaign progression and documenting the underlying software engineering implementation.

## Key Features

- Five interconnected campaign missions.
- Nine selectable weapons.
- Rule-based enemy artificial intelligence.
- Easy, Normal and Expert difficulty modes.
- Persistent mission completion and unlocking.
- Modernized tactical gameplay HUD.
- Mobile joystick and touch controls.
- Weapon inventory and ammunition indicators.
- Dynamic mission objectives.
- Mission elapsed-time tracking.
- Pause and exit confirmation interfaces.
- Custom Unity Editor automation tools.
- Physical Android device demonstration.

---

## Gameplay Showcase

| Weapon Inventory | Mission 03 Gameplay |
|---|---|
| ![Weapon Inventory](Screenshots/Gameplay/Weapon_Inventory.webp) | ![Mission 03](Screenshots/Gameplay/Mission_03_Gameplay.webp) |

The gameplay interface combines mission objectives, radar, elapsed time, ammunition information, health indicators and mobile touch controls.

## User Interface Showcase

| Main Menu | Difficulty Settings |
|---|---|
| ![Main Menu](Screenshots/Interface/Main_Menu.webp) | ![Difficulty Settings](Screenshots/Interface/Difficulty_Settings.webp) |

| Mission Selection | Pause Menu |
|---|---|
| ![Mission Selection](Screenshots/Interface/Mission_Selection.webp) | ![Pause Menu](Screenshots/Interface/Pause_Menu.webp) |

### Exit Confirmation

![Exit Confirmation](Screenshots/Interface/Exit_Confirmation.webp)

The redesigned interface uses a charcoal-and-orange tactical visual system, consistent information hierarchy and visible campaign progression indicators.

All seven interface and gameplay images are actual Android device captures.

---

## Campaign Missions

| Mission | Environment | Objective |
|---|---|---|
| 01 — The Mysterious Man | ![Mission 01](Screenshots/Missions/Mission01.png) | Locate the mysterious man and follow mission instructions. |
| 02 — Enemy Territory | ![Mission 02](Screenshots/Missions/Mission02.png) | Eliminate hostile enemies and meet the contact. |
| 03 — Finding Father | ![Mission 03](Screenshots/Missions/Mission03.png) | Eliminate hostile enemies and locate the father. |
| 04 — Eliminate the Threat | ![Mission 04](Screenshots/Missions/Mission04.png) | Eliminate all designated enemies. |
| 05 — The Civilian | ![Mission 05](Screenshots/Missions/Mission05.png) | Eliminate hostile enemies and locate the civilian. |

Mission environment thumbnails are presentation artwork derived from gameplay environments and are distinct from the actual Android device captures.

## Weapon System

| Weapon | Category |
|---|---|
| AK47 | Assault rifle |
| M4 | Assault rifle |
| MP5 | Submachine gun |
| Pistol | Sidearm |
| Shotgun | Close-range firearm |
| Sniper Rifle | Precision firearm |
| Bow | Archery |
| Knife | Melee |
| Katana | Melee |

---

## Software Architecture

The project uses Unity's component-based architecture, combining custom C# components with inherited gameplay frameworks and Unity engine services.

### Conceptual System Architecture

```mermaid
flowchart TD
    P[Player] --> UI[Mobile User Interface]
    UI --> MM[Main Menu]
    MM --> MS[Mission Selection]
    MS --> GC[Gameplay Controllers]
    GC --> HUD[Gameplay HUD]
    GC --> AI[Rule-Based NPC AI]
    GC --> WS[Weapon System]
    GC --> OBJ[Mission Objectives]
    DM[Difficulty Manager] --> AI
    OBJ --> CP[Campaign Progress Manager]
    CP --> PP[PlayerPrefs Storage]
    PP --> MS
    ET[Unity Editor Automation] -. Development Tools .-> UI
```

### Campaign Progression

```mermaid
flowchart LR
    M1[Mission 01] --> M2[Mission 02]
    M2 --> M3[Mission 03]
    M3 --> M4[Mission 04]
    M4 --> M5[Mission 05]
    M5 --> C[Campaign Completed]
```

Mission completion is stored through persistent campaign state, allowing previously completed missions and unlocked stages to remain accessible.

### Difficulty Management

```mermaid
flowchart TD
    S[Settings Interface] --> D[DarkDifficultyManager]
    D --> E[Easy]
    D --> N[Normal]
    D --> X[Expert]
    E --> B[NPC Behaviour Configuration]
    N --> B
    X --> B
    D --> P[Persistent Preferences]
```

The difficulty system defines configurable gameplay parameters. The enemy behaviour system is rule-based rather than machine-learning-based.

These diagrams represent conceptual subsystem relationships. Detailed architectural analysis is available in the technical project report.

---

## Technology Stack

| Technology | Application |
|---|---|
| Unity 2017.4.38f1 | Game engine |
| C# | Runtime components and development tools |
| Unity UI | Mobile interface development |
| UnityEditor API | Custom development automation |
| RFPSP | Inherited FPS gameplay framework |
| Control Freak 2 | Mobile touch input |
| PlayerPrefs | Persistent application state |
| Android SDK | Android development and deployment |
| ADB | Physical device deployment and diagnostics |
| Git and GitHub | Version control and publication |

## Software Engineering Contributions

The modernization addressed several areas of the recovered project:

- Campaign state management and mission unlocking.
- Persistent progression and settings.
- Automated construction of Unity user interfaces.
- Tactical HUD modernization.
- Configurable difficulty management.
- Gameplay timer implementation.
- Mission environment screenshot capture.
- Collision and environmental corrections.
- Android build recovery and signing.
- Technical documentation and evidence collection.

## Custom C# Implementation

This repository contains 15 selected custom C# scripts, including six Unity Editor tools.

| Module | Scripts | Responsibility |
|---|---:|---|
| [Campaign](Source/Campaign/) | 1 | Persistent campaign progression |
| [Difficulty](Source/Difficulty/) | 1 | Configurable difficulty settings |
| [Interface](Source/Interface/) | 5 | Runtime interface management |
| [Gameplay](Source/Gameplay/) | 2 | Gameplay utilities |
| [Editor](Source/Editor/) | 6 | Automated interface development |
| **Total** | **15** | **Selected custom implementation** |

[Explore the Complete Source Code Documentation](Source/README.md)

The selected source files demonstrate the modernization implementation. They do not constitute a complete independently buildable Unity project.

---

## Technical Project Report

The comprehensive technical report documents the design, architecture, development, recovery, implementation and testing of DARK: Operation Redemption.

Topics include:

- Software requirements specification.
- Development methodology.
- System architecture.
- Campaign and gameplay design.
- Technical implementation.
- Enemy behaviour and difficulty management.
- User interface and experience design.
- Legacy project recovery.
- Android deployment.
- Testing evidence and limitations.
- Technical challenges and conclusions.

**[Download the Full Technical Project Report (PDF)](Documentation/DARK_Operation_Redemption_Technical_Project_Report.pdf)**

## Testing and Validation

| Item | Details |
|---|---|
| Physical device | Samsung Galaxy S22 Ultra |
| Target platform | Android |
| Development environment | Windows |
| Engine | Unity 2017.4.38f1 |
| Deployment | Android SDK and ADB |
| Available evidence | Gameplay recording, device screenshots and development transcripts |

Device captures demonstrate the main menu, difficulty selection, campaign progression, weapon inventory, gameplay HUD and pause interface.

These observations do not establish exhaustive regression coverage, comparative AI performance or compatibility across all Android devices.

## Repository Structure

```text
DARK-Operation-Redemption/
├── Documentation/
│   └── DARK_Operation_Redemption_Technical_Project_Report.pdf
├── Media/
│   └── Trailer_Preview.jpg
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
│   └── README.md
├── THIRD_PARTY_NOTICES.md
└── README.md
```

## Project Status

| Component | Status |
|---|---|
| Legacy project recovery | Completed |
| Mobile interface modernization | Implemented |
| Campaign progression | Implemented |
| Difficulty management | Implemented |
| Android device demonstration | Completed |
| Technical documentation | Published |
| Selected custom source code | Published |
| Cinematic gameplay trailer | Published |
| Official project release | v1.0.0 |

## Third-Party Acknowledgements

The original project incorporates third-party frameworks and assets, including RFPSP and Control Freak 2.

Their respective intellectual property rights and licensing terms remain applicable.

Complete proprietary frameworks, game assets and executable builds are not distributed through this repository.

[View Third-Party Notices](THIRD_PARTY_NOTICES.md)

---

## Developer

**Umar Shehzad**

Software Engineering · Game Development · C# · Unity · Android

[GitHub Profile](https://github.com/OmerShehzad)

**DARK: Operation Redemption**

Original Project Recovery and Modernization — December 2026
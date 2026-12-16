# DARK: Operation Redemption

### Tactical First-Person Shooter for Android

![Unity](https://img.shields.io/badge/Unity-2017.4.38f1-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-Programming-512BD4)
![Android](https://img.shields.io/badge/Platform-Android-3DDC84?logo=android)
![Genre](https://img.shields.io/badge/Genre-Tactical%20FPS-orange)
![Campaign](https://img.shields.io/badge/Campaign-5%20Missions-blue)
![Status](https://img.shields.io/badge/Status-Playable-success)

**Software Engineering Portfolio Series | Umar Shehzad**

## Project Overview

DARK: Operation Redemption is a single-player tactical first-person shooter developed using Unity and C# for Android devices.

The project combines mission-based gameplay, multiple combat systems, rule-based enemy artificial intelligence, mobile touch controls and persistent campaign progression.

The December 2026 modernization focused on legacy software recovery, gameplay improvements, interface redesign, difficulty management and Android deployment.

## Key Features

- Five interconnected campaign missions.
- Nine weapon options, including ranged and melee weapons.
- Rule-based enemy artificial intelligence.
- Enemy detection and burst-firing behaviour.
- Easy, Normal and Expert difficulty modes.
- Persistent campaign progression.
- Dynamic mission objectives and radar guidance.
- Limited ammunition and weapon reloading.
- Tactical mobile gameplay HUD.
- Visual weapon inventory.
- Touch-based movement and combat controls.
- Persistent volume and difficulty settings.

## Official Gameplay Trailer

The professional cinematic trailer showcases actual gameplay, weapon variety, combat mechanics, mission environments and the modernized interface.

The trailer will be available through the repository's Releases section.

## Campaign Missions

| Mission | Environment | Objective |
|---|---|---|
| 01 — The Mysterious Man | ![Mission 01](Screenshots/Missions/Mission01.png) | Explore the jungle and locate the mysterious man. |
| 02 — Enemy Territory | ![Mission 02](Screenshots/Missions/Mission02.png) | Eliminate hostile NPCs and meet your contact. |
| 03 — Finding Father | ![Mission 03](Screenshots/Missions/Mission03.png) | Complete the combat objectives and locate your father. |
| 04 — Eliminate the Threat | ![Mission 04](Screenshots/Missions/Mission04.png) | Clear the battlefield of hostile NPCs. |
| 05 — The Civilian | ![Mission 05](Screenshots/Missions/Mission05.png) | Secure the village and reach the civilian. |

*Mission environment illustrations were prepared from game captures for the mission selection interface.*

## Weapon System

| Category | Weapons |
|---|---|
| Assault rifles | AK47, M4 |
| Submachine gun | MP5 |
| Sidearm | Pistol |
| Close-range firearm | Shotgun |
| Precision weapon | Sniper rifle |
| Archery | Bow |
| Melee weapons | Knife, Katana |

The weapon system supports selection, switching, ammunition management and weapon-specific gameplay mechanics.

## Technology Stack

| Technology | Application |
|---|---|
| Unity 2017.4.38f1 | Game development engine |
| C# | Application and gameplay programming |
| RFPSP | Inherited FPS framework |
| Control Freak 2 | Mobile input controls |
| Unity UI | Interface development |
| Unity Physics | Collision and gameplay interactions |
| PlayerPrefs | Persistent settings and campaign data |
| IL2CPP | Android compilation |
| Android SDK | Application deployment |
| ADB | Physical device testing |
| APK Signer | Package signing and verification |

## System Architecture

The application uses Unity's component-based architecture to integrate the following major subsystems:

```mermaid
flowchart TD
    A[Main Menu] --> B[Mission Selection]
    A --> C[Difficulty and Settings]
    B --> D[Gameplay Controller]
    D --> E[Player Controller]
    D --> F[Weapon System]
    D --> G[Enemy AI]
    D --> H[Mission Objectives]
    D --> I[Gameplay HUD]
    H --> J[Campaign Progression]
    C --> K[PlayerPrefs]
    J --> K
    C --> G
```

This diagram presents a conceptual overview of the main application components. Detailed implementation analysis is available in the technical report.

## Enemy Artificial Intelligence

The game implements rule-based NPC behaviour, including target detection, visibility checks, movement, engagement and attacks.

The modernization introduced improved enemy responsiveness, configurable combat behaviour and reduced damage according to the selected difficulty.

### Difficulty Modes

| Easy | Normal | Expert |
|---|---|---|
| Forgiving combat | Balanced gameplay | More aggressive enemies |
| Reduced damage | Moderate damage | Increased damage |
| Slower attacks | Standard attacks | Faster attacks |

Difficulty selection is stored between application sessions.

## Software Engineering Contributions

The modernization involved:

- Legacy Unity project recovery.
- Script and asset integration.
- Environment collision debugging.
- Enemy AI improvements.
- Weapon and ammunition balancing.
- Custom tactical interface development.
- Persistent campaign progression.
- Difficulty management integration.
- Android compilation and deployment.
- APK signing and verification.
- Physical device validation.
- Technical documentation and architectural analysis.

## Technical Documentation

The comprehensive 63-page technical project report documents the design, implementation, architecture and modernization of DARK: Operation Redemption.

**[Read the Complete Technical Project Report (PDF)](Documentation/DARK_Operation_Redemption_Technical_Project_Report.pdf)**

The report covers:

- Software requirements specification.
- Development methodology.
- System architecture.
- Campaign design.
- Technical implementation.
- Enemy AI and difficulty management.
- User interface design.
- Legacy software modernization.
- Android deployment.
- Software testing and validation.
- Engineering challenges and solutions.
- Conclusions and recommendations.

## Testing and Deployment

| Attribute | Details |
|---|---|
| Target platform | Android |
| Physical testing device | Samsung Galaxy S22 Ultra |
| Application launch | Demonstrated |
| Interface functionality | Demonstrated |
| Campaign progression | Observed |
| Digital signature verification | Passed |
| Comprehensive performance benchmarking | Not completed |
| Controlled difficulty evaluation | Further validation required |

## Project Status

The application has been recovered, modernized, compiled and demonstrated on a physical Android device.

This repository serves as a technical portfolio and documentation showcase. Full redistribution of inherited frameworks, third-party assets and Android builds is subject to applicable licensing permissions.

## Developer

**Umar Shehzad**

Software Engineering | Game Development | Mobile Application Development

## Acknowledgements

This project incorporates Unity technology and inherited third-party frameworks, including RFPSP and Control Freak 2.

Third-party assets and framework components remain subject to their respective ownership and licensing terms.
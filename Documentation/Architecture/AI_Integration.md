# Enemy AI and combat integration

The recovered game uses rule-based NPC logic from RFPSP, not machine learning. The public [difficulty manager](../../Source/Difficulty/DarkDifficultyManager.cs) exposes settings used by the inherited NPC components. Full RFPSP and weapon implementations are intentionally not reproduced.

| Integration area | Source observation from the private review archive |
|---|---|
| Difficulty persistence | A clamped three-mode setting is saved using PlayerPrefs. |
| NPC decisions | The inherited AI component references difficulty-dependent detection, engagement range, think interval and preparation delay. |
| Combat | The inherited NPC attack component references burst count, spread and damage settings for qualifying engagement paths. |
| Recovery | The AI component references burst duration and configurable recovery. |
| HUD | Custom HUD components display player status, weapon selection and ammunition using inherited gameplay state. |

```mermaid
flowchart LR
    M[Menu settings] --> D[Difficulty manager]
    D --> A[Inherited AI]
    D --> B[Inherited NPC attack]
    A --> B
    B --> P[Inherited player status]
    P --> H[Custom HUD]
```

This is an integration summary, not a replacement for the third-party implementation. Source references establish that the settings are consumed by selected branches, but do not demonstrate that every NPC prefab uses those branches or that difficulty differences have been quantitatively validated. No performance benchmark or AI accuracy claim is made. See [third-party notices](../../THIRD_PARTY_NOTICES.md).

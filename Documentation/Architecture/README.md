# System architecture

Conceptual views based on the recovered C# sources. Arrows indicate logical relationships, not a complete runtime call graph or verified scene hierarchy.

## Runtime and development boundaries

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

## Campaign state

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

The campaign manager validates mission numbers 1–5, rejects skipped progression and persists the highest completed stage. The recovered mission controller also invokes completion on relevant navigation paths. The completion monitor observes the completion dialog.

## Difficulty and combat

```mermaid
flowchart TD
    U[Difficulty selection] --> D[DarkDifficultyManager]
    D --> P[PlayerPrefs]
    D --> A[Inherited NPC decision logic]
    D --> B[Inherited NPC attack logic]
    A --> B
    B --> H[Player status and HUD]
```

See [AI integration](AI_Integration.md) for source-level observations and [source index](../../Source/README.md) for implementation files. The [technical report](../DARK_Operation_Redemption_Technical_Project_Report.pdf) provides more extensive context.

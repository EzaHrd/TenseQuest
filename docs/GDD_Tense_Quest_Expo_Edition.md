# TENSE QUEST

## Game Concept Document — Expo Edition (v2.0)

> **Catatan branch `full-version`:** ada usulan versi penuh (4 dunia, 16 tense, sistem mantra) di [rencana-full-build.md](rencana-full-build.md). Dokumen ini tetap acuan resmi sampai tim menyetujuinya.

**Tagline:** Restore Time. Master English.  
**Genre:** 2D Top-Down Educational Adventure / Linguistic Puzzle RPG  
**Visual Style:** 2D Pixel Art (Vibrant Restored vs. Desaturated Glitch Aesthetics)  
**Camera:** 2D Top-Down, Orthographic  
**Engine:** Unity 6 (`6000.6.7f1`, 2D URP)  
**Platform:** Windows PC (Offline Single-Player)  
**Target Audience:** Junior and Senior High School Students (SMP & SMA)  
**English Level:** CEFR A1–B1 (with Indonesian Scaffolding for Perfect Continuous Forms)  
**Language:** Bilingual Support — English Gameplay & Prompts + Bahasa Indonesia Explanations & Optional Dialogue Toggle  
**Expo Scope:** 2 Complete Playable Worlds (including 2 End-of-World Wizard Boss Trials) + 2 Visibly Locked Worlds  
**Development Target:** 21 Days · 2-Person Team (La Ode Julfikar & Bunga Ira Widiastuti)  

---

## 1. High Concept

**TENSE QUEST** is a 2D pixel-art time-restoration adventure where broken English timelines have literally fractured reality. Across damaged eras, fountains freeze mid-splash, bakeries show the aftermath of unseen events, and townspeople lose track of *when* things happened.

Instead of presenting grammar as a static textbook quiz, **TENSE QUEST** turns grammar into **temporal investigation and spellcraft**:
1. **Investigate Anomalies:** Players inspect environmental clues around glitching scenes to deduce the sequence and timing of events.
2. **Tune the Timeline:** Using **Professor Oliver’s Chronos Tuner**, players align events on an interactive visual timeline bar and slot word crystals into place—visibly restoring color and motion to the world.
3. **Defeat the Time Wizards ("Move & Change" Boss Trials):** At the climax of each playable world, a **Time Wizard** challenges the player to a dynamic **Move & Change** spell duel—rapidly shifting a single sentence across tenses (*Move*) and flipping it between affirmative, negative, and interrogative patterns (*Change*) to earn the world’s **Time Crystal**.

The **Expo Edition** delivers a complete, polished adventure across the **Present World** and **Past World**, culminating in stabilizing the first half of the **Chronos Core**, while showcasing the **Future World** and **Lost Timeline** as locked chapters on the World Map.

---

## 2. Dual Entry Modes (Expo vs. Classroom)

Live expo visitors and academic evaluators have very different time budgets. The Main Menu provides two tailored entry flows built on the exact same scenes and systems:

```mermaid
flowchart LR
    Menu["Main Menu"] --> Expo["Expo Showcase Mode (5-7 Min)"]
    Menu --> Full["Full Campaign Mode (25-35 Min)"]

    Expo --> Intro1["20s Chronos Shatter Intro"]
    Intro1 --> Curated["2 Featured Missions (1 Present + 1 Past)"]
    Curated --> MiniBoss["Wizard Move & Change Duel (5 Steps)"]
    MiniBoss --> Ending["Core Stabilization & Locked-World Tease"]

    Full --> Pre["Chronos Calibration (8-Q Pre-Test)"]
    Pre --> W1["Present World (4 Missions + Present Wizard Boss)"]
    W1 --> W2["Past World (4 Missions + Chronos Archmage Boss)"]
    W2 --> Post["Final Calibration (8-Q Post-Test)"]
    Post --> Report["Mastery Report Card & Ending"]
```

| Feature | Expo Showcase Mode | Full Campaign & Study Mode |
| :--- | :--- | :--- |
| **Target Context** | Walk-up Expo booth visitors & live demos | Course grading, classroom playtesting & pre/post study |
| **Session Length** | 5–7 minutes | 25–35 minutes |
| **Pre-Test / Post-Test** | Skipped (jumps straight into gameplay in <30s) | Included (framed in-story as *Chronos Calibration*) |
| **Playable Content** | Curated slice + instant access to Wizard Duel | All 8 Missions + Both Wizard Boss Trials |
| **Booth Utility** | `F5` Quick-Reset shortcut to Title Screen | Saves local progress + exports JSON/CSV score summary |

---

## 3. Story and World Structure

### The Shattering of the Chronos Core
The world’s flow of time is anchored by an ancient relic called the **Chronos Core**. When a temporal surge shatters the Core into **four Time Crystals**, timelines collide:
* Ongoing actions freeze mid-motion in town squares.
* Causes and effects appear out of order.
* Residents lose the ability to express *what happens regularly*, *what is happening now*, *what just happened*, and *what had already happened before*.

Guided by **Professor Oliver**, the player becomes a **Time Traveler** equipped with the **Chronos Tuner** and **Chronos Codex**, venturing into broken eras to repair local anomalies, pass the **Time Wizards’ Trials**, and recover the scattered crystals.

### Four-World Overview

| World | Expo Status | Grammar Content (4 Forms per Era) | Boss Trial & Main Reward |
| :--- | :--- | :--- | :--- |
| **1. Present World** | **Playable** | Simple Present · Present Continuous · Present Perfect · Present Perfect Continuous | **Lyra, Wizard of the Present** → *Present Crystal* |
| **2. Past World** | **Playable** | Simple Past · Past Continuous · Past Perfect · Past Perfect Continuous | **Malakor, Chronos Archmage** → *Past Crystal* |
| **3. Future World** | **Locked** | Simple Future · Future Continuous · Future Perfect · Future Perfect Continuous | *Future Wizard (Planned)* → *Future Crystal* |
| **4. Lost Timeline** | **Locked** | Simple Past Future · Past Future Continuous · Past Future Perfect · Past Future Perfect Continuous | *Paradox Sovereign (Planned)* → *Lost Crystal* |

### Intentional Locked-World Presentation
On the **Time Map**, the **Future World** (neon-clockwork silhouette) and **Lost Timeline** (fractured purple void silhouette) are displayed with animated lock chains and an interactive tooltip:

> *"This timeline has not been stabilized yet. Restore the Present and Past Crystals in the Expo Edition—your journey into the Future and Lost Timelines continues in the next chapter!"*

---

## 4. Core Gameplay Loop & World Design

### Anomaly-to-Restoration Loop
Each of the 8 missions transforms a visibly broken micro-zone on the map rather than opening an isolated quiz menu:

```mermaid
flowchart TD
    A["1. Enter Glitching Micro-Zone (Grey/Purple Tint, Frozen Sprite)"] --> B["2. Inspect 2 Environmental Clues (Timestamps / Visual Evidence)"]
    B --> C["3. Talk to Confused NPC & Open Diegetic Chronos Tuner"]
    C --> D["4. View Visual Timeline Bar + Concise Indonesian Tip"]
    D --> E["5. Solve 3 Contextual Challenges (Multiple Choice & Word-Crystal Slots)"]
    E --> F["6. World Reacts! Color Blooms, Glitch Clears, Stability +25%, Unlock Codex Card"]
    F --> G["7. At 100% World Stability: Crystal Altar Opens for Wizard Boss Trial"]
```

### Multi-District Single-Scene Map Layout & Cinemachine Follow
Each playable world is built inside **one seamless Unity Tilemap scene** (expanded to **`112 × 84` tiles** in *Present World — Clockwork Town* with 6 interconnected districts, canal bridges, cottages, marketplace, academy, gardens, directional signposts, `Shift` sprint, circular minimap HUD, and **Cinemachine** dynamic camera following) surrounding a central **Crystal Altar**. This gives players rich elevated 3/4 top-down exploration from the character's perspective without extra scene-loading screens.

#### World 1: Present World — *Clockwork Town*
| Mission | Tense | Micro-Zone | Visible Time Anomaly & Clues |
| :--- | :--- | :--- | :--- |
| **M1** | **Simple Present** | Clockmaker’s Workshop | Town schedule board is scrambled; clues show daily opening hours (`every morning at 7 AM`) and repeating habits. |
| **M2** | **Present Continuous** | Town Square Fountain | Water droplets and pigeons hang frozen mid-air (`right now!`); NPCs are stuck mid-action. |
| **M3** | **Present Perfect** | Village Bakery | Flour covers the floor and warm trays sit empty; clues show a *completed recent action with a visible present result* (`just` / `already`). |
| **M4** | **Present Perfect Continuous** | Steam Train Platform | Steaming tracks and tired passengers holding tickets stamped `since 8:00 AM` (`for two hours`—started in past, still continuing now). |

#### World 2: Past World — *Ancient Stone Citadel*
| Mission | Tense | Micro-Zone | Visible Time Anomaly & Clues |
| :--- | :--- | :--- | :--- |
| **M5** | **Simple Past** | Stone Market Ruins | Scattered merchant ledger from `yesterday` and `last night`; reconstructing finished past actions (`V2`). |
| **M6** | **Past Continuous** | Watchtower Bridge | Guard’s lantern is frozen mid-swing `while` a meteor streak hangs overhead (ongoing past action interrupted `when` another occurred). |
| **M7** | **Past Perfect** | Royal Archive Vault | Collapsed bookshelf (`8:00 PM`) vs. apprentice sign-out log (`7:30 PM`); proving which past action **had happened first**. |
| **M8** | **Past Perfect Continuous** | Old Harbor Lighthouse | Overheated gears and storm log showing the keeper **had been tending** the lamp for hours *before* the storm hit. |

---

## 5. Signature Boss Mechanic: Wizard "Move & Change" Trials

After reaching **100% Timeline Stability** (completing all 4 missions in a world), the central **Crystal Altar** awakens and summons that era’s **Time Wizard**.

### How "Move & Change" Works
Inspired by the proven *Move and Change* drill from Indonesian English learning (*English Cafe*), the Wizard places **one core action-verb sentence** onto the spell board and fires rapid transformation commands:

* ⚡ **MOVE (Timeline Shift):** Transform the **same sentence** into a new target tense while keeping its current pattern (`[+]` / `[-]` / `[?]`).
* 🔄 **CHANGE (Polarity Shift):** Keep the current tense, but flip the sentence into **Positive `[+]`**, **Negative `[-]`**, or **Interrogative `[?]`**.
* 🌟 **OVERDRIVE — MOVE + CHANGE (Archmage Climax):** Shift both tense and polarity in a single turn!

### Example Chain (World 1 — Lyra, Wizard of the Present)
> **Base Orb on Board:** `I speak English.` — *Simple Present `[+]`*
>
> 1. ⚡ **Wizard Casts:** `MOVE → Present Continuous [+]`  
>    **Player Builds:** `[ I ] [ am ] [ speaking ] [ English ] [ . ]`
> 2. 🔄 **Wizard Casts:** `CHANGE → Negative [-]`  
>    **Player Builds:** `[ I ] [ am ] [ not ] [ speaking ] [ English ] [ . ]`
> 3. 🔄 **Wizard Casts:** `CHANGE → Interrogative [?]`  
>    **Player Builds:** `[ Am ] [ I ] [ speaking ] [ English ] [ ? ]`
> 4. ⚡ **Wizard Casts:** `MOVE → Present Perfect [?]`  
>    **Player Builds:** `[ Have ] [ I ] [ spoken ] [ English ] [ ? ]`
> 5. 🌟 **Wizard Casts:** `MOVE + CHANGE → Present Perfect Continuous [+]`  
>    **Player Builds:** `[ I ] [ have ] [ been ] [ speaking ] [ English ] [ . ]`

### 3 Design Safeguards for 10/10 Game Feel

1. **Clickable Word-Rune Assembly (Zero Keyboard Typing):**
   * Players click (or press `1–9` hotkeys on) **7–9 Word Runes** at the bottom of the screen to assemble their counter-spell, then click **CAST**.
   * Eliminates frustrating false-negative bugs from contractions (`I'm` vs. `I am`), capitalization, typos, or missing punctuation, while **visually teaching word-order inversion** (moving `Am` / `Have` / `Had` before the subject for `[?]`).
2. **Chain-Safe "Auto-Stabilize" + Combo Meter:**
   * Players get **2 attempts** per step (plus access to their unlocked **Chronos Codex** via `Tab`).
   * Consecutive first-try hits build a **Spell Combo (`2x`, `3x`, `4x`, `5x`)** with escalating VFX and bonus XP.
   * If a player misses twice on Step 2, **Professor Oliver stabilizes the spell**, reveals the correct sentence with a 1-line Bahasa Indonesia explanation, **locks that corrected sentence onto the board**, and lets Step 3 proceed smoothly. **A player can never get soft-locked.**
3. **Action-Verb Curation Rule:**
   * All Wizard sentences strictly use **dynamic action verbs** (*speak, repair, build, study, guard, sail*) and never stative verbs (*know, like, want, own*), ensuring every *Move* into Continuous tenses is 100% natural, idiomatic English.

---

## 6. Learning Design & Bilingual UX

* **Diegetic "Chronos Tuner" Lesson Card:** Displays a glowing **Visual Timeline Bar** (`PAST ──●──► NOW ──► FUTURE`), concise Bahasa Indonesia meaning, color-coded `[+]` `[-]` `[?]` pattern chips, and 1 contextual anomaly example.
* **1-Click `[ EN / ID ]` Dialogue Scaffolding:** NPC story dialogue defaults to A2–B1 English with a **`[ ID ]`** translation toggle button so story vocabulary never blocks grammar comprehension.

---

## 7. Assessment Plan

In **Full Campaign & Study Mode**, player learning is measured across a structured **53-item sequence**:

| Stage | Format | Item Count | Pedagogical Purpose |
| :--- | :--- | :---: | :--- |
| **1. Pre-Test (*Chronos Calibration*)** | Multiple Choice (1 per tense) | **8** | Baseline diagnostic across all 8 Present & Past tenses |
| **2. World Missions (8 × 3 items)** | Multiple Choice + Word-Crystal Slots | **24** | Scaffolded contextual practice immediately after each lesson |
| **3. World 1 Wizard Trial** | Chained *Move & Change* (Word Runes) | **5** | Active structural transformation across 4 Present tenses |
| **4. World 2 Archmage Finale** | Chained *Move & Change* (Past + Cross-Time) | **8** | Cumulative synthesis across Past & Present timelines |
| **5. Post-Test (*Final Calibration*)** | Multiple Choice (parallel difficulty) | **8** | Measures individual tense improvement vs. Pre-Test |
| **Total Structured Items** | | **53** | |

---

## 8. Characters & Progression Systems

* **Characters:** **The Time Traveler** (Player), **Professor Oliver** (Mentor), **Lyra, Wizard of the Present** (World 1 Boss), **Malakor, The Chronos Archmage** (World 2 Boss), and **8 Anomaly Residents**.
* **Progression Trackers:**
  1. **Timeline Stability (`0% → 100%` per World):** `+25%` per solved anomaly; `100%` unlocks the Crystal Altar.
  2. **Chronos Codex (`0/8` Collectible Tense Cards):** Permanent reference cards accessible via `Tab`.
  3. **Time Crystals (`2/4` in Expo Edition):** Present Crystal & Past Crystal slotted into the Chronos Core.
  4. **Chronos Rank & XP (`Rank C → B → A → S`):** Earned from first-try accuracy and Wizard Spell Combos.

---

## 9. Technical Architecture (Unity 6 MVP + CSV)

The project uses **Model-View-Presenter (MVP)** across two Assembly Definitions (`TenseQuest.Core` and `TenseQuest.View`) with spreadsheet-driven UTF-8 CSV files in `Assets/StreamingAssets/`:

* **`TenseQuest.Core` (Pure C# — Unit-Testable):**
  * `Model/`: World state, Anomaly Missions, Questions, Wizard *Move & Change* steps, Progress & Scores.
  * `Data/`: UTF-8 CSV loaders & validators (`dunia.csv`, `misi.csv`, `soal.csv`, `wizard_boss.csv`, `kalibrasi_tes.csv`) + JSON Save / CSV Report exporter.
  * `Presenter/`: `MissionPresenter`, `WizardDuelPresenter`, `CalibrationPresenter`, and `I*View` interfaces.
* **`TenseQuest.View` (Unity `MonoBehaviour` & TextMeshPro UI):**
  * `TopDownPlayerView`, `AnomalyZoneView`, `ChronosTunerView`, `WizardDuelView`, `TimeMapView`, and `SceneBootstrap`.

---

## 10. Expo Readiness Checklist (Definition of Done)

- [ ] A walk-up visitor can click **Expo Showcase Mode** and start moving top-down in **Present World** within 30 seconds (`F5` resets cleanly).
- [ ] All 8 Micro-Zones across **Present World** and **Past World** visibly shift from glitched to restored upon completion.
- [ ] All 8 **Chronos Codex** cards unlock and can be viewed with `Tab` during missions and Wizard duels.
- [ ] Both **Lyra (World 1)** and **Malakor (World 2)** *Move & Change* Word-Rune duels run bug-free, including Professor Oliver’s 2-miss rescue fallback.
- [ ] **Full Campaign Mode** records Pre-Test and Post-Test scores accurately and displays the **Mastery Report Card**.
- [ ] **Future World** and **Lost Timeline** appear intentionally locked with clear teaser feedback on the Time Map.
- [ ] Standalone Windows `.exe` runs offline at 60 FPS on a second test PC.

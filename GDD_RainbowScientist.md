# Game Design Document: Rainbow Scientist 🌈🧪

An educational, interactive, and visually stunning color-learning game where players bring a gray landscape to life by mastering primary color mixing to build the VIBGYOR rainbow.

---

## 1. Executive Summary & Design Pillars

### 1.1 Concept Statement
*Rainbow Scientist* is an interactive learning game designed for mobile and web platforms that teaches the principles of color theory (Primary Colors vs. Secondary Colors) through the magical framing of coloring a VIBGYOR rainbow. Starting in a grayscale, colorless sketch-world, players fill the primary colors (Red, Yellow, Blue) and mix them in a magical bubbling bucket to discover and fill secondary and tertiary colors (Orange, Green, Indigo, Violet), ultimately breathing vibrant life into the entire landscape.

### 1.2 Core Design Pillars
*   **Tactile Juiciness (Visual & Auditory Feedback):** Every color click, mix, and fill feels rewarding. Squashing UI panels, bubbling mixing buckets, particle splashes, and chiming notes make the simple act of clicking feel deeply satisfying.
*   **Educational Clarity:** Distinct division between primary colors and mixed colors. The UI visually bridges the formula (e.g., `Red + Yellow = Orange`) to build intuitive color logic in children and learners.
*   **Smooth State Transitions:** The game flows dynamically like a living storybook. Panels slide, buckets bounce, and elements zoom organically without harsh cuts or sudden changes.
*   **Wow-Factor Aesthetics:** A premium, modern cartoon style with smooth gradients, soft shadows, glassmorphic UI, glowing pulses, and clean, readable typography.

---

## 2. Core Gameplay Loop

```mermaid
graph TD
    A[Phase 1: Intro Scene] -->|Auto-Play / Transition| B[Phase 2: Info Scene]
    B -->|Sequence Completed| C[Phase 3: Primary Color Phase]
    C -->|R, Y, B Filled| D[Phase 4: Secondary Color Mixing]
    D -->|V, I, G, O Filled| E[Phase 5: Outro & Victory]
    E -->|Interact/Replay| A
```

1.  **Intro Scene:** Player is introduced to a grayscale, uncolored dreamscape with an outlined VIBGYOR rainbow, sleeping sun, floating clouds, and flower outlines.
2.  **Info Scene:** The game guides the player by sequentially pulsing each of the 7 bands from bottom (Violet) to top (Red) to showcase the VIBGYOR composition.
3.  **Primary Color Phase:** The right-hand **Color Panel** pops in showing **Red, Yellow, Blue**. The player fills these three primary bands directly.
4.  **Secondary Color & Tertiary Mixing Phase:** The **Mixing Bucket** pops up from below. The player selects pairs of colors on the panel to mix Orange, Green, and Violet. Once **Violet** is painted, it is added to the panel, allowing the player to select **Blue + Violet** to mix **Indigo** (the tertiary color), using the bucket's visual formulas to paint the remaining bands.
5.  **Outro & Victory:** Panels and buckets slide out. The background and scene elements burst into beautiful colored states. The sun wakes up, flowers bloom, and particle confetti celebrates completion.

---

## 3. Detailed Scene-by-Scene Breakdown

| Phase | Scene / Action | Visual & UI Behavior | Interaction Mechanics | Audio & FX |
| :--- | :--- | :--- | :--- | :--- |
| **1** | **Intro Scene** | • Screen starts in a beautiful grayscale sketch style.<br>• Camera performs a gentle zoom-out to establish the scene. | • No user interaction yet; auto-pans to frame the rainbow outline. | • Soft, ambient woodwind or bell background music starts. |
| **2** | **Info Scene** | • The 7 bands of the rainbow pulse white one by one from bottom to top.<br>• Floating text labels (e.g., *"Red"*, *"Orange"*) fade in/out near each band. | • Auto-plays to teach the VIBGYOR order. | • Upward scale of musical notes (chimes) plays matching the pulses. |
| **3** | **Primary Color Phase** | • Right-side **Color Panel** pops up with a bouncing animation containing Red (R), Yellow (Y), and Blue (B).<br>• The R, Y, and B bands on the rainbow pulse with a soft glow. | • Player taps R, Y, or B from the panel, then taps the corresponding rainbow band.<br>• Band fills with a liquid-pour effect. | • Splat/fill sound effect.<br>• Cheering bell chime on successful band coloring. |
| **4** | **Secondary & Tertiary Mixing** | • **Mixing Bucket** pops up from the bottom.<br>• The Color Panel adapts to support **Multiple Selection** (toggles).<br>• Selected colors pulse in the panel. When secondary colors are colored, they unlock on the panel. | • Player selects primary colors to mix Orange (R+Y), Green (Y+B), and Violet (R+B).<br>• Once Violet is colored, the panel unlocks **Violet**.<br>• Player selects Blue + Violet to mix Indigo.<br>• Bucket shows mixing animation and displays the formula (e.g., `🔵 + 🟣 = 🔵🟣`). | • Satisfying "plop" sounds on color selection.<br>• Bubbling, washing machine-like mix sound.<br>• Epic splash sound when filling secondary/tertiary bands. |
| **5** | **Outro & Victory** | • Color Panel slides out to the right.<br>• Mixing Bucket slides down out of view.<br>• The entire background, sun, clouds, and flowers blend smoothly into full, vibrant color. | • Camera gently rotates/zooms out.<br>• Replay button fades in. | • Uplifting orchestration plays.<br>• Burst of star particles and confetti across the screen. |

---

## 4. Mechanics & Interaction Rules

### 4.1 Color Mixing Combinations (VIBGYOR Recipes & Palette Expansion)
To make the color-mixing educational and logical, the game operates on a distinct set of recipes using a **Progressive Palette Expansion** model. As players successfully color secondary colors, those colors unlock on their right-hand Color Panel, enabling them to mix tertiary colors:

*   🔴 **Red** (Primary) -> Filled directly in Phase 3.
*   🟡 **Yellow** (Primary) -> Filled directly in Phase 3.
*   🔵 **Blue** (Primary) -> Filled directly in Phase 3.
*   🔴 + 🟡 = 🟠 **Orange** (Secondary) -> Mixed in Bucket. Unlocks 🟠 **Orange** on the Color Panel once painted.
*   🟡 + 🔵 = 🟢 **Green** (Secondary) -> Mixed in Bucket. Unlocks 🟢 **Green** on the Color Panel once painted.
*   🔴 + 🔵 = 🟣 **Violet** (Secondary) -> Mixed in Bucket. Unlocks 🟣 **Violet** on the Color Panel once painted.
*   🔵 + 🟣 = 🔵🟣 **Indigo** (Tertiary Mix) -> Mixed in Bucket by selecting the primary 🔵 **Blue** and the newly unlocked secondary 🟣 **Violet** on the expanded Color Panel.

### 4.2 The Mixing Bucket Mechanics
The Mixing Bucket is a central visual hero of Phase 4:
1.  **State - Idle:** Stands empty at the bottom, bouncing slightly as a idle micro-animation.
2.  **State - Pouring:** When two colors are selected in the panel, colored paint droplets float from the panel and drop into the bucket.
3.  **State - Mixing:** The liquid in the bucket bubbles and swirls. The bucket itself pulses.
4.  **State - Formula Display:** A stylized formula panel floats above or is printed on the bucket (e.g., `🔴 + 🔵 = 🟣`).
5.  **State - Ready:** The final color fills the bucket. Clicking the bucket or the color bubble on the panel equips the paint brush to fill the target rainbow band.

---

## 5. UI/UX Design System & Aesthetics

### 5.1 Harmonious Color Palette
Generic, saturated colors can look cheap. We use a custom, high-end design palette for maximum premium feel:

| Role | Color Name | Hex Code | Visual Style |
| :--- | :--- | :--- | :--- |
| **Primary Red** | Sunset Coral | `#FF4E50` | Rich warm red, avoiding harsh primary red. |
| **Primary Yellow**| Sunny Gold | `#F9D423` | Bright, warm, golden yellow. |
| **Primary Blue** | Ocean Azure | `#0072FF` | Deep, majestic royal blue. |
| **Secondary Orange**| Juicy Mandarin| `#F07800` | Smooth, vibrant orange. |
| **Secondary Green** | Meadow Mint | `#00C9FF` -> `#92FE9D`| Fresh, lush green gradient. |
| **Secondary Indigo**| Twilight Sky | `#2A0845` | Mystical, deep violet-blue. |
| **Secondary Violet**| Neon Plum | `#B06AB3` | Luxurious orchid-purple. |
| **UI Glass Base** | Clear Ice | `rgba(255,255,255,0.75)`| Glassmorphic translucent panel overlay. |

### 5.2 Micro-Animations & "Juice"
*   **UI Wobble:** Buttons squash down slightly on hover/tap, stretching upward on release.
*   **Rainbow Band Glow:** When a band is active or waiting for color, it displays a gentle, scrolling neon-outline glow.
*   **Splash Particles:** Filling a band emits 15-20 colored stars/circle particles that spray outwards and settle on the screen.
*   **Background Transition:** Instead of a sudden hard swap, a radial wave of color sweeps out from the rainbow's center across the screen during the Outro, coloring the world dynamically.

---

## 6. Technical Architecture (Unity C# Spec)

To ensure high performance, maintainability, and clean decoupling, the game will be structured using a **State Machine** pattern for the game loop, and an **Event-Driven** system (using C# `System.Action` or UnityEvents) for UI and coloring logic.

### 6.1 State Machine Diagram
```mermaid
stateDiagram-v2
    [*] --> IntroState
    IntroState --> InfoState : OnCameraZoomComplete
    InfoState --> PrimaryColorState : OnVIBGYORGuideComplete
    PrimaryColorState --> SecondaryColorState : OnPrimaryBandsFilled
    SecondaryColorState --> OutroState : OnAllBandsFilled
    OutroState --> [*] : OnReplayTriggered
```

### 6.2 Class Architecture Diagram
```mermaid
classDiagram
    class GameManager {
        +GameState CurrentState
        +OnStateChanged(GameState newState)
        +TransitionTo(GameState newState)
        -InitializeScene()
    }
    
    class RainbowController {
        +List~RainbowBand~ bands
        +HighlightBand(VIBGYORColor color)
        +FillBand(VIBGYORColor color, Color renderColor)
        +bool ArePrimaryBandsFilled()
        +bool AreAllBandsFilled()
        -PlayFillParticles(Vector3 position)
    }

    class ColorPanelController {
        +List~ColorButton~ colorButtons
        +SetPanelState(PanelState state)
        +ToggleColorSelection(VIBGYORColor color)
        +List~VIBGYORColor~ GetSelectedColors()
        +ClearSelection()
        -AnimatePanelIn()
        -AnimatePanelOut()
    }

    class MixingBucketController {
        +Transform pourPoint
        +Animator bucketAnimator
        +MixingFormulaDisplay formulaDisplay
        +ShowMix(VIBGYORColor c1, VIBGYORColor c2, VIBGYORColor result)
        +ClearBucket()
        -AnimateIn()
        -AnimateOut()
    }

    class AudioManager {
        +PlaySFX(SFXClip clip)
        +PlayBGM(BGMClip clip)
        +SetBGMPitch(float pitch)
    }

    GameManager --> RainbowController
    GameManager --> ColorPanelController
    GameManager --> MixingBucketController
    GameManager --> AudioManager
```

---

## 7. Implementation File Structure & Class Outlines

### 7.1 Proposed Directory Structure in Assets:
```
Assets/
├── Scenes/
│   └── SampleScene.unity (Main game scene)
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs (Central loop control)
│   │   └── GameStates.cs (Enum declarations)
│   ├── Rainbow/
│   │   ├── RainbowController.cs (Manages rainbow bands & fills)
│   │   └── RainbowBand.cs (Individual band logic)
│   ├── UI/
│   │   ├── ColorPanelController.cs (Primary/Secondary selection panel)
│   │   ├── ColorButton.cs (Individual color toggles/buttons)
│   │   └── UIElementsSquash.cs (Juicy UI animations)
│   ├── Mixing/
│   │   └── MixingBucketController.cs (Handles bucket animations & mixing math)
│   └── Audio/
│       └── AudioManager.cs (Sounds & chimes)
├── Materials/ (URP materials, sprite shaders)
├── Prefabs/ (Rainbow parts, splash particles, UI prefabs)
└── Sounds/ (Audio clips)
```

### 7.2 Enum Definition (`GameStates.cs`)
```csharp
namespace RainbowScientist.Core
{
    public enum GameState
    {
        Intro,
        InfoGuide,
        PrimaryColoring,
        SecondaryMixing,
        OutroVictory
    }

    public enum VIBGYORColor
    {
        Violet,
        Indigo,
        Blue,
        Green,
        Yellow,
        Orange,
        Red,
        None
    }
}
```

---

## 8. Immediate Action Items (Next Steps)

1.  **Scene Preparation:**
    *   Set up a clean 2D Orthographic camera viewport in URP.
    *   Create 7 distinct overlapping curved sprites or mesh renderers for the rainbow bands.
    *   Set up ambient background sketch vectors for the sun, clouds, and flowers in grayscale.
2.  **Core Game Manager Setup:**
    *   Implement `GameManager.cs` to orchestrate states.
    *   Define UnityEvents for when states change, so the UI and Rainbow automatically listen and respond.
3.  **UI & Mixing Implementation:**
    *   Design the Glassmorphic right panel with nice toggle buttons.
    *   Implement the Mixing Bucket with a beautiful layout, bubbling animations, and formula overlay text.
4.  **Polishing:**
    *   Add DOTween or coordinate-based lerping scripts for bouncy panels.
    *   Create a simple particle burst prefab for color splashes.

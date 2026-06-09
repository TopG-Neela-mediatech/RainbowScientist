# Rainbow Scientist 🌈🧪

`Rainbow Scientist` is a responsive, visually stunning educational color-learning game designed for mobile platforms (Android/iOS). Players are introduced to a grayscale, sleeping sketch-world and must color a VIBGYOR rainbow by filling in primary colors (Red, Yellow, Blue) and mixing secondary and tertiary colors in a magical bubbling bucket. When the rainbow is fully painted, the landscape bursts into vibrant color, the sun wakes up, and the flowers bloom.

This README serves as the technical documentation and developer handover guide for the repository.

---

## 🎮 1. Project Overview

*   **Educational Goal**: Teaches the concepts of color theory (Primary vs. Secondary & Tertiary colors) and the VIBGYOR order through an interactive coloring experience.
*   **Target Platforms**: Mobile (Android / iOS) and WebGL.
*   **Unity Version**: `6000.0.62f1` (Unity 6).
*   **Render Pipeline**: **Universal Render Pipeline (URP)** configured with a **2D Renderer** (`UniversalRP.asset` and `Renderer2D.asset`) to support sprite-lit lighting and dynamic screen-space particle effects.

---

## 🗺️ 2. Codebase Map & Key Entry Points

The codebase is organized under a modular design system inside the `Assets/_RainbowScientist/` directory.

| Component / File Path | Role in Architecture |
| :--- | :--- |
| [RainbowScientist.unity](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scene/RainbowScientist.unity) | The primary game scene containing the Main Canvas, the 7 curved rainbow UI image bands, environment decoration sprites, UI panels, and game controllers. |
| [GameManager.cs](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scripts/Core/GameManager.cs) | The central state machine singleton that orchestrates state transitions between Intro, InfoGuide, PrimaryColoring, SecondaryMixing, and OutroVictory. |
| [InteractionHandler.cs](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scripts/Core/InteractionHandler.cs) | Capture-taps anywhere on the screen using a transparent full-screen Canvas image. Resolves clicking screen points to camera world points to spawn splash particles. |
| [GameStates.cs](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scripts/Core/GameStates.cs) | Contains the global enum declarations for `GameState` (game stages) and `VIBGYORColor` (the 7 color types and `None`). |
| [RainbowController.cs](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scripts/Rainbow/RainbowController.cs) | Coordinates the rainbow bands, manages target color sequences, checks phase completion, and drives the initial Red-to-Violet guide highlight sequence. |
| [RainbowBand.cs](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scripts/Rainbow/RainbowBand.cs) | Handles a single rainbow band's transparency layer. Synchronizes other visual elements on its layer (e.g. grass and sun rays) to color in unison, and drives glow highlights. |
| [MixingBucketController.cs](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scripts/Mixing/MixingBucketController.cs) | Drives the bottom mixing bucket. Automatically determines mixing recipe dependencies, animates splat assets, executes liquid mixing delays, and triggers color unlocks. |
| [ColorPanelController.cs](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scripts/UI/ColorPanelController.cs) | Controls the right-side color selection panel. Handles off-screen transitions, single-selection button logic, and smooth ScrollRect scrolling to bottom on color unlocks. |
| [ColorButton.cs](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scripts/UI/ColorButton.cs) | Handles individual button interactions. Controls locked/unlocked visual overlays, active selection halos, and smooth sinusoidal pulsing to guide the player. |
| [UIResolutionAdjuster.cs](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/Scripts/UI/UIResolutionAdjuster.cs) | Pads horizontal margins on wide screens (tablets/iPads) using physical screen diagonal and aspect ratio calculations, keeping the game container centered. |
| [RainbowScientist_VO_Sheet.csv](file:///d:/Unity_Projects/RainbowScientist/Assets/_RainbowScientist/RainbowScientist_VO_Sheet.csv) | The master voiceover spreadsheet specifying the audio clips, text lines, emotional tones, and audio keys used by the game during gameplay guide prompts. |

---

## 🌿 3. Class Inheritance & Dependency Warning

### Inheritance Mapping
The minigame scripts utilize a flat, modular structure where all core C# controllers inherit directly from Unity's base class. This avoids deep object structures:
```
UnityEngine.MonoBehaviour
 ├── GameManager (Singleton)
 ├── InteractionHandler (Singleton, IPointerClickHandler)
 ├── RainbowController (Singleton)
 ├── RainbowBand
 ├── MixingBucketController (Singleton)
 ├── ColorPanelController (Singleton)
 ├── ColorButton
 └── UIResolutionAdjuster
```

> [!WARNING]
> ### ⚠️ Cascading Changes Warning (Multi-Scene Projects)
> When integrating this minigame into larger projects (e.g., the 'Identification' minigame which spans 9-11 scenes), parent applications often rely on a shared class framework (such as a shared `BaseGameManager` or custom namespace helpers). 
> 
> *   **Risk of Cascading Breaks**: Modifying shared scripts, common models, or global enums can cause immediate compile errors or runtime script breakdown across all other minigame scenes in the project.
> *   **Safe-Checking Modifications**: 
>     1. Never modify shared framework classes directly inside a minigame branch. If custom behavior is required, extend the base class (`class RainbowGameManager : BaseGameManager`) or override virtual methods.
>     2. Ensure that assembly definition files (`.asmdef`) are used to isolate minigame scripts, preventing compilation dependencies from leaking out.
>     3. Run a recursive scene verification test in the Editor to ensure other scenes still load, bind, and operate without throwing reference exceptions.

---

## 🔌 4. Event Bindings & Inspector Connections

### Inspector-Wired Events
To maximize runtime stability, UI responsiveness, and ease of scene management, the game **does not use Inspector-wired UnityEvents** (no `m_MethodName` fields in persistent calls). There are no button actions or canvas tap calls wired up directly inside the Unity Editor inspector.

| Scene/Prefab Path | Target GameObject | Component Event | Targeted C# Method |
| :--- | :--- | :--- | :--- |
| *None* | *All buttons/panels operate on runtime C# listeners* | *onClick / Event Trigger* | *Programmatic callback registration* |

### Programmatic Events
UI interaction and game transitions are registered programmatically at runtime:

*   **Button Taps**: `ColorButton.cs` grabs its own `Button` component in `Awake` and adds a listener:
    ```csharp
    buttonComponent.onClick.AddListener(HandleClick);
    ```
    Tapping a color button invokes `OnButtonClicked?.Invoke(this)`.
*   **Color Panel Handlers**: `ColorPanelController.cs` subscribes to each button's event on `Start`:
    ```csharp
    btn.OnButtonClicked += HandleButtonClicked;
    ```
    This validates sequence choices, applies single-selection visual highlights, and broadcasts a global event:
    ```csharp
    OnColorClicked?.Invoke(activeSingleSelection);
    ```
*   **Bucket Ingredients Listener**: `MixingBucketController.cs` listens to `ColorPanelController.OnColorClicked`. Clicking an active color button drops it as a splat ingredient into the bucket.
*   **State Machine Handlers**: The static event `GameManager.OnStateChanged` allows modules to transition layouts instantly:
    - `RainbowController` resets color highlights, starts the VIBGYOR guide cascade on `GameState.InfoGuide`, and paints all bands on `GameState.OutroVictory`.
    - `ColorPanelController` and `MixingBucketController` slide panels on/off screen based on the new active state.
*   **Target Mixing Notification**: `RainbowController.OnTargetColorChanged` triggers a recipe update in `MixingBucketController` whenever a new secondary or tertiary color needs to be mixed.

---

## 📦 5. Scene AssetBundle Configuration

To keep the parent mobile app size small, this minigame is built as an AssetBundle and loaded dynamically.

### Mapping Table
| Scene Name | Source Project Path | AssetBundle Name | Output Directory |
| :--- | :--- | :--- | :--- |
| `RainbowScientist` | `Assets/_RainbowScientist/Scene/RainbowScientist.unity` | `rainbowscientistscene` | `StreamingAssets/android` / `StreamingAssets/ios` |

### Bundle Loading System
The main shell application utilizes an asset loader script (such as `BundleTestandLoad.cs`) to manage the bundle's lifecycle.
```mermaid
graph TD
    A[Shell Application Launches] -->|Request Minigame Scene| B[Resolve Platform Path]
    B -->|StreamingAssets/Platform/rainbowscientistscene| C[AssetBundle.LoadFromFileAsync]
    C -->|Wait for complete| D[SceneManager.LoadSceneAsync]
    D -->|Game Loop Executing| E[Unload AssetBundle Metadata but keep Assets in Memory]
    E -->|Exit Tapped / Victory| F[Load Shell Main Menu]
    F -->|Clean Up memory| G[AssetBundle.Unload true]
```

### Build Pipeline Script
Create an editor script under `Assets/Editor/BuildAssetBundles.cs` to compile the bundles. 

```csharp
using UnityEditor;
using System.IO;
using UnityEngine;

public class BuildAssetBundles
{
    [MenuItem("PlaySchool/Build AssetBundles")]
    public static void BuildAllAssetBundles()
    {
        string androidDir = Path.Combine(Application.streamingAssetsPath, "android");
        string iosDir = Path.Combine(Application.streamingAssetsPath, "ios");

        if (!Directory.Exists(androidDir)) Directory.CreateDirectory(androidDir);
        if (!Directory.Exists(iosDir)) Directory.CreateDirectory(iosDir);

        // Build Android Bundles
        BuildPipeline.BuildAssetBundles(androidDir, BuildAssetBundleOptions.None, BuildTarget.Android);
        Debug.Log("[AssetBundles] Android bundles compiled successfully in: " + androidDir);

        // Build iOS Bundles
        BuildPipeline.BuildAssetBundles(iosDir, BuildAssetBundleOptions.None, BuildTarget.iOS);
        Debug.Log("[AssetBundles] iOS bundles compiled successfully in: " + iosDir);
    }
}
```

---

## 🛠️ 6. Main Gameplay Mechanics & Event Flow

### Event-Driven Lifecycle
```mermaid
sequenceDiagram
    autonumber
    participant GM as GameManager
    participant RC as RainbowController
    participant CPC as ColorPanelController
    participant MBC as MixingBucketController
    participant IH as InteractionHandler

    Note over GM: Game Boot / Scene Loaded
    GM->>GM: TransitionTo(GameState.Intro)
    Note over GM: Camera zooms out (1.5s delay)
    GM->>GM: TransitionTo(GameState.InfoGuide)
    GM->>RC: StateChanged Event (InfoGuide)
    RC->>RC: PlayInfoGuideSequence() (Red to Violet outline cascade)
    Note over RC: Highlights finish
    RC->>GM: TransitionTo(GameState.PrimaryColoring)
    GM->>CPC: StateChanged Event (PrimaryColoring)
    Note over CPC: Color panel slides on-screen (Red, Yellow, Blue)
    
    loop Paint Primaries (Red, Yellow, Blue)
        Note over CPC: Player taps color button
        CPC->>RC: IsCorrectNextColor()
        Note over IH: Player taps Play Area (Tap Zone)
        IH->>RC: TryColorBand()
        RC->>RC: Set band alpha to 1.0f
        RC->>IH: SpawnSplashParticles()
    end
    
    RC->>GM: TransitionTo(GameState.SecondaryMixing)
    GM->>CPC: StateChanged Event (SecondaryMixing)
    GM->>MBC: StateChanged Event (SecondaryMixing)
    Note over CPC: Panel expands showing secondary/tertiary colors locked
    Note over MBC: Mixing bucket slides on-screen
    
    loop Mix & Paint (Orange, Green, Indigo, Violet)
        Note over MBC: Receives target mix requirement
        CPC->>MBC: Select Ingredient 1 (taps button)
        CPC->>MBC: Select Ingredient 2 (taps button)
        MBC->>MBC: MixColorsCoroutine() (bubbling mix delay)
        MBC->>CPC: UnlockColor() (resulting color becomes available on panel)
        Note over IH: Player taps Play Area (Tap Zone)
        IH->>RC: TryColorBand()
        RC->>RC: Set band & environment layers alpha to 1.0f
        RC->>IH: SpawnSplashParticles()
    end
    
    RC->>GM: TransitionTo(GameState.OutroVictory)
    GM->>CPC: StateChanged Event (OutroVictory)
    GM->>MBC: StateChanged Event (OutroVictory)
    Note over CPC,MBC: Panels and bucket slide off-screen
    Note over GM: Background elements blend into full color, Confetti plays
```

### Gameplay Logic inside the Scenes
*   **Play Area Click (Tap-Anywhere)**: The scene uses a transparent full-screen `PlayAreaTapZone` image equipped with `InteractionHandler.cs` implementing `IPointerClickHandler`. Players do not need to click individual curved bands. Selecting a color on the panel equips the "brush", and tapping anywhere on the screen paints the currently eligible band.
*   **Layer Synchronization**: The `RainbowBand.cs` contains a `Target Visual Elements` list. Dragging both the rainbow arch image and the grayscale background elements (like grass, flowers, and sky details) into this list allows them to fade in color synchronously when painted.
*   **Color Recipes**:
    *   🔴 Red (Primary) / 🟡 Yellow (Primary) / 🔵 Blue (Primary) -> Direct fill
    *   🔴 Red + 🟡 Yellow = 🟠 Orange (Secondary)
    *   🟡 Yellow + 🔵 Blue = 🟢 Green (Secondary)
    *   🔴 Red + 🔵 Blue = 🟣 Violet (Secondary)
    *   🔵 Blue + 🟣 Violet = 🔵🟣 Indigo (Tertiary Mix) -> Requires unlocking Violet first.

### Mobile Optimizations
1.  **Bypass of Physics calculations**: The game avoids using 2D BoxColliders/CircleColliders, Rigidbodies, and frame-rate dependent `Physics2DRaycaster` checks. Instead, it utilizes standard UGUI `IPointerClickHandler` on a single screen-space Canvas element. This reduces overhead and prevents physics performance drops on low-end mobile CPUs.
2.  **Sinusoidal lerps (No Animator overhead)**: Panel sliding and bucket bouncing use mathematical lerping formulas inside coroutines (`Mathf.Lerp` styled with sine wave functions). This bypasses the memory and CPU overhead of Unity Animator State Machines running continuously in the background.
3.  **Splash Particle system lifecycle**: `SplashParticles` are instantiated at runtime and immediately scheduled for destruction using a timer parameter:
    ```csharp
    Destroy(ps.gameObject, ps.main.duration + 0.5f);
    ```
    This prevents memory leaks, rendering draw-call bloat, and garbage collection spikes.

---

## 🔗 7. Submodule & API Integration

To keep this codebase completely decoupled, modular, and reusable in other launch shells, the API layer is not stored directly inside the minigame assets.

*   **Wrapper Subscription**: When compiled into the main platform app, the wrapper listens to the minigame's static events (`GameManager.OnStateChanged` and `RainbowController.OnTargetColorChanged`).
*   **Data Saving**: Upon completion (transitioning to `OutroVictory`), the parent app gathers:
    1.  **Attempts**: Tracked by counting clicked colors or mixing attempts.
    2.  **Time spent**: Measured by a timer started when the game enters the `PrimaryColoring` state.
    3.  **Score**: Saved based on total successful colored bands (7/7).
*   **Metric Helpers**: The wrapper passes this data to the database using class helpers like `HelperGameCategoryDataSaver` or `UpdateCategoryApiManager`:
    ```csharp
    // Wrapper implementation example:
    UpdateCategoryApiManager.Instance.SaveMetrics(
        gameId: "rainbow_scientist",
        levelCompleted: 1,
        attempts: totalClicks,
        timeSpent: totalTime,
        score: 100
    );
    ```

---

## ⚙️ 8. Setup & Troubleshooting Guide

### Quick Setup Steps
1.  **Clone the Repository**: Clone the repository recursively to fetch parent/submodule dependencies:
    ```bash
    git clone --recursive <repository-url>
    ```
2.  **Unity Configuration**: Open the project folder in Unity Hub using editor version `6000.0.62f1`.
3.  **Build AssetBundles**: In the Unity toolbar, navigate to **`PlaySchool` -> `Build AssetBundles`** to compile the bundle files.
4.  **Launch Scene**: Open `Assets/_RainbowScientist/Scene/RainbowScientist.unity` and click Play.

### Troubleshooting Pink / Missing Materials
Since this is a Universal Render Pipeline (URP) project, standard default Unity shaders will render as bright pink/magenta in the viewport.

*   **Run URP Converter**: Open **`Window` -> `Rendering` -> `Render Pipeline Converter`**. Select **`Built-in to URP`**, check all conversion boxes, and click **`Initialize & Convert Assets`**.
*   **Manual Shader Fix**: If individual UI sprites or materials still appear pink, select the material in the Inspector, click the shader dropdown list, and set it to **`Universal Render Pipeline/2D/Sprite-Lit`** (or `Sprite-Unlit`).

---

## 🤖 9. Instructions for AI Maintainers

When using an AI coding assistant to implement changes in this repository, strictly adhere to the following procedures:

### A. How to Add a New Level or Scene
1.  **Duplicate the Scene**: Always duplicate `Assets/_RainbowScientist/Scene/RainbowScientist.unity` instead of creating one from scratch, maintaining all Main Canvas, Camera settings, and RectTransform anchors.
2.  **Configure Grayscale Layers**: Place new background element images under the Canvas, set their base shader to `Sprite-Lit`, and add their image components to the `Target Visual Elements` list on the appropriate `RainbowBand` component.
3.  **Register the Scene**: Include the new scene file path in the `BuildAssetBundles.cs` list to ensure it compiles into the AssetBundle directory.

### B. Updating Audio & Voiceover Files
1.  **Update the VO Sheet**: Add the new lines, titles, and emotional tones to `RainbowScientist_VO_Sheet.csv` using the matching CSV format.
2.  **Naming Convention**: Save new voiceover files using the `vo_<state_or_action>_<descriptor>` naming pattern (e.g. `vo_mix_recipe_indigo`).
3.  **Integration**: Add the audio clips to the wrapper's local streaming resources directory, or publish them to the CDN host, and update the audio locator maps inside the wrapper's `RuntimeAudioLoader` system.

### C. Regression Testing Rules
*   **Inspection Gate**: If any modifications are made to `GameManager.cs`, `RainbowController.cs`, `RainbowBand.cs`, or `UIResolutionAdjuster.cs`, you **must** compile and test the main scene.
*   **Testing Checklist**:
    1.  Ensure the 7 `RainbowBand` children in the `Rainbow` GameObject hierarchy remain ordered exactly from index 0 (`Violet`) at the bottom to index 6 (`Red`) at the top.
    2.  Verify the transparent `PlayAreaTapZone` registers Pointer clicks and spawns star particle splash effects at the touch location.
    3.  Toggle the game resolution in the Device Simulator (e.g. switching between iPad Pro and iPhone 15) to check that `UIResolutionAdjuster.cs` applies the tablet margin padding (`-150`) vs phone margin (`0`) correctly.

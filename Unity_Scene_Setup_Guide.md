# Unity Canvas Scene Setup Guide: Rainbow Scientist 🌈🧪

This guide provides step-by-step instructions to set up a static, responsive, and visually stunning pure **Canvas-based** scene in Unity. 

It is **100% aligned** with the updated codebase, detailing the **Inclusive Tap-Anywhere Play Area**, the **Red-to-Violet Color Cascade intro guide**, the **Multi-Image Layer Sync**, and the **UI Resolution Adjuster**.

---

## 1. Main Canvas & Camera Setup

Since our game operates in Canvas Space, we use **Screen Space - Camera** so that standard Particle Systems (for splashes) render seamlessly on top of UI elements.

1. **Aspect Ratio Setup:** In the Game View window, lock the resolution to a **16:9** aspect ratio (e.g., `1920x1080` or `1280x720`).
2. **Main Camera Setup:**
   - **Projection:** Set to `Orthographic`.
   - **Size:** `5.0`.
   - **Clear Flags:** `Solid Color`.
   - **Background Color:** Select a smooth, neutral charcoal `#2D2F34` (ideal for high-end dark mode contrasting with glowing rainbow colors) or a soft cream paper tone `#F6F5F2`.
3. **UI Canvas Setup:**
   - Right-click in the Hierarchy -> **UI** -> **Canvas**. Name it `VIBGYOR_Canvas`.
   - **Render Mode:** Select **`Screen Space - Camera`**.
   - **Render Camera:** Drag-and-drop your **`Main Camera`** into this slot.
   - **Plane Distance:** Set to `10` (particles will spawn at distance `5` to render on top of the UI).
4. **Canvas Scaler Setup:**
   - **UI Scale Mode:** Select **`Scale With Screen Size`**.
   - **Reference Resolution:** `X: 1920, Y: 1080`.
   - **Screen Match Mode:** `Match Width Or Height`.
   - **Match:** `0.5` (Balances scaling across tablets and tall mobile screens).

---

## 2. Inclusive Play Area (Tap Zone) Setup

Instead of forcing players to precisely click thin curved bands, we use a broad transparent hit zone. Tapping anywhere on the landscape/rainbow colors the currently active band.

1. Inside `VIBGYOR_Canvas`, create an empty child UI GameObject named `PlayAreaTapZone`.
2. Add an **`Image`** component to it:
   - Set **Color** to fully transparent: `RGBA(0, 0, 0, 0)`.
   - **Raycast Target:** **Checked** (Enabled).
3. Set the **RectTransform** to fill the screen or the left-center landscape:
   - **Anchor:** Hold `Alt + Shift` and select **Stretch-Stretch** (bottom-right square in the anchor grid) so it fills the screen.
4. Attach the **`InteractionHandler`** script to this `PlayAreaTapZone` GameObject.
   - **`Rainbow Controller`**: Leave empty (it will automatically find the controller in the scene).
   - **`Splash Particles Prefab`**: Drag and drop your custom star splash prefab (see Section 6).

---

## 3. Rainbow UI Bands & Multi-Image Layer Setup

The rainbow bands are UI Image components placed inside the Canvas. Because you have separated your environment layers (e.g. green grass/bushes are separate images from the green arch), we map them to color in perfect unison.

### 3.1 Object Hierarchy
Create a parent empty UI RectTransform under the Canvas named `Rainbow` and attach the **`RainbowController`** script. Create 7 child UI Images matching the VIBGYOR layout from **bottom (Violet) to top (Red)**.

> [!IMPORTANT]
> Because `RainbowController` loops through the list sequentially during the VIBGYOR guide cascade and active coloring, the child GameObjects **MUST** be arranged in this exact order in the hierarchy:

```
[GameObject] Rainbow (with RainbowController.cs)
 ├── [Child 0] Band_0_Violet
 ├── [Child 1] Band_1_Indigo
 ├── [Child 2] Band_2_Blue
 ├── [Child 3] Band_3_Green
 ├── [Child 4] Band_4_Yellow
 ├── [Child 5] Band_5_Orange
 └── [Child 6] Band_6_Red
```

### 3.2 Band Component Setup
On **each** individual Band GameObject, configure the following:

1. **UI Image:**
   - Set **Source Image** to your matching curved band sprite (e.g., `Green Rainbow` arch sprite).
   - Set **Raycast Target** to **Unchecked** (Disabled) so clicks pass through to your transparent `PlayAreaTapZone`.
2. **Rainbow Band Script:** Attach the **`RainbowBand`** script.
   - **`Color Type`**: Assign the matching enum color (e.g., `Red` on Red, `Green` on Green).
   - **`Target Color`**: Input the high-fidelity color values from our premium palette below:

| Band Name | VIBGYOR Color | Hex Code | Inspector RGB (0-1) |
| :--- | :--- | :--- | :--- |
| **Band_6_Red** | `Red` | `#FF4E50` | `R: 1.00`, `G: 0.31`, `B: 0.31` |
| **Band_5_Orange**| `Orange` | `#F07800` | `R: 1.00`, `G: 0.47`, `B: 0.00` |
| **Band_4_Yellow**| `Yellow` | `#F9D423` | `R: 0.98`, `G: 0.83`, `B: 0.14` |
| **Band_3_Green** | `Green` | `#12CC70` | `R: 0.07`, `G: 0.80`, `B: 0.44` |
| **Band_2_Blue** | `Blue` | `#0072FF` | `R: 0.00`, `G: 0.45`, `B: 1.00` |
| **Band_1_Indigo**| `Indigo` | `#2A0845` | `R: 0.16`, `G: 0.03`, `B: 0.27` |
| **Band_0_Violet**| `Violet` | `#B06AB3` | `R: 0.69`, `G: 0.40`, `B: 0.70` |

- **`Grayscale Color`**: `#B3B3B3` (RGB: `0.70, 0.70, 0.70`).
- **`Highlight Outline Renderer`**: 
  - Create a child UI Image named `GlowOutline` under the band. Set its sprite to the same texture, set its **Color** to white, **Alpha** to `0`, and disable **Raycast Target**.
  - Drag this child UI `Image` component into the parent's `Highlight Outline Renderer` field.

### 3.3 Mapping the Environment Layers (Multi-Image Sync)
To make your separated environment images (like the grass, bushes, or sun details belonging to that color) light up at the same time:
1. Locate the **`Target Visual Elements`** list on the `RainbowBand` component.
2. Drag your **Rainbow Band Image** (the arch itself) into this list.
3. Drag your **Environment Image(s)** (e.g. the grass/hills layer) into the list as well.

> [!TIP]
> Both images will now automatically start out as gray, color in unison during the introductory cascade sequence, and color together during active gameplay taps!

---

## 4. UI Resolution Adjuster Setup

The **`UIResolutionAdjuster`** dynamically fits your entire game viewport container to the screen, ensuring a perfect aspect ratio on square-ish tablets (like an iPad) and tall phones. 

Instead of using fixed heights/widths, it allows you to dynamically set the **Left and Right margins** when using a **Stretch-Stretch** RectTransform pivot. This keeps the rainbow centered and perfectly proportioned on wider screens (like iPads) rather than stretching out of bounds, while expanding completely on narrow screens (like mobile phones)!

1. Select the **main gameplay container** RectTransform (e.g., the GameObject wrapping your 7 VIBGYOR bands) which uses a **Stretch-Stretch** horizontal/vertical layout.
2. Attach the **`UIResolutionAdjuster`** component.
3. Configure the settings in the Inspector:
   - **`Target Rect`**: Drag and drop the viewport container's own `RectTransform` (or leave empty to default to itself).
   - **`Adjust Margins`**: Toggle **Checked** (Enabled) to adjust Left and Right margins.
     - **Phone Left / Right:** Set to `0` (the game viewport expands completely to the screen bounds on mobile phones).
     - **Tablet Left / Right:** Set to `-150` (or your preferred margin to pad the viewport inwards on wider tablet screens).
4. The adjuster will run automatically on startup via `OnEnable()` using our bulletproof, physical screen-inch calculations!

---

## 5. Right Color Panel & Mixing Bucket Setup

### 5.1 Right Color Panel
1. Create a child UI Panel under the Canvas named `ColorPanel` with the `ColorPanelController` script attached.
2. **Anchors:** Set to `Middle-Right` (Pivot `X: 1.0, Y: 0.5`).
3. **Slide Positions:**
   - **`On Screen Position`**: `X: 0, Y: 0`.
   - **`Off Screen Position`**: `X: 300, Y: 0` (pushed off to the right).
4. Add your color buttons inside, attach `ColorButton` to each, and map them to the controller.

### 5.2 Bottom Mixing Bucket
1. Create a child UI Panel under the Canvas named `MixingBucketPanel` with the `MixingBucketController` script attached.
2. **Anchors:** Set to `Bottom-Center` (Pivot `X: 0.5, Y: 0.0`).
3. **Slide Positions:**
   - **`On Screen Position`**: `X: 0, Y: 0`.
   - **`Off Screen Position`**: `X: 0, Y: -350` (slid down out of view).
4. Connect the child `FormulaText`, `ResultColorImage`, and `PaintEquipButton` to the script slots.

---

## 6. Star Splash Particle Prefab Setup

Because the canvas is in **Screen Space - Camera** at distance `10`, standard particle systems instantiated at distance `5` render directly in front of the UI.

1. Right-click in the Hierarchy -> **Effects** -> **Particle System**. Name it `SplashParticles`.
2. Configure these modules:
   - **Duration:** `0.5` seconds.
   - **Looping:** `Unchecked`.
   - **Start Lifetime:** `0.4 - 0.6` seconds (use *Random Between Two Constants*).
   - **Start Speed:** `6 - 10`.
   - **Start Size:** `0.25 - 0.5`.
   - **Gravity Modifier:** `1.5` (creates a nice splash arc).
   - **Emission:** Set **Rate over Time** to `0`, and add a single **Burst** with count `15 - 20`.
   - **Shape:** `Cone`, Angle: `25`, Radius: `0.1` (pointing upwards).
   - **Size over Lifetime:** Enable with a descending curve (particles shrink before disappearing).
3. Save it as a **Prefab** by dragging it from the Hierarchy into your `Assets` folders, then delete the instance from the scene.
4. Drag this prefab asset into the `Splash Particles Prefab` slot on your **`InteractionHandler`**!

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RainbowScientist.Core;
using RainbowScientist.Mixing;
using RainbowScientist.UI;

namespace RainbowScientist.Rainbow
{
    /// <summary>
    /// Coordinates the VIBGYOR rainbow system.
    /// Handles color verification, cascading guides, and game state transitions.
    /// </summary>
    public class RainbowController : MonoBehaviour
    {
        public static RainbowController Instance { get; private set; }

        [Header("Rainbow Bands")]
        [Tooltip("The VIBGYOR bands ordered from index 0 (Violet) to index 6 (Red).")]
        [SerializeField] private List<RainbowBand> bands = new List<RainbowBand>();

        [Header("Audio Guide Sync")]
        [SerializeField] private float defaultHighlightDuration = 2.0f;
        [SerializeField] private float pauseBetweenHighlights = 0.2f;

        /// <summary>
        /// Triggered when the current secondary mixing target changes.
        /// </summary>
        public static event System.Action<VIBGYORColor> OnTargetColorChanged;

        private VIBGYORColor lastLoggedTarget = VIBGYORColor.None;
        private VIBGYORColor cachedTargetColor = VIBGYORColor.None;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            // Automatically gather bands from children if not populated in the inspector
            if (bands.Count == 0)
            {
                bands.AddRange(GetComponentsInChildren<RainbowBand>());
                Debug.Log($"[RainbowController] Automatically gathered {bands.Count} RainbowBand children components.");
            }

            GameManager.OnStateChanged += HandleStateChanged;
            Debug.Log("[RainbowController] Subscribed to GameManager state transitions.");

            // FIX: Direct query of current state at startup to prevent script execution race conditions!
            if (GameManager.Instance != null)
            {
                Debug.Log($"[RainbowController] Startup check: Current GameManager state is {GameManager.Instance.CurrentState}. Initializing sequence.");
                RecalculateNextTargetColor();
                HandleStateChanged(GameState.Intro, GameManager.Instance.CurrentState);
            }
            else
            {
                Debug.LogWarning("[RainbowController] GameManager.Instance is null during Start!");
            }
        }

        private void OnDestroy()
        {
            GameManager.OnStateChanged -= HandleStateChanged;
        }

        private void Update()
        {
            if (GameManager.Instance != null)
            {
                GameState state = GameManager.Instance.CurrentState;
                if (state == GameState.PrimaryColoring || state == GameState.SecondaryMixing)
                {
                    UpdateTutorialHighlights();
                }
            }
        }

        /// <summary>
        /// Attempts to paint a band of a specific color.
        /// </summary>
        public bool TryColorBand(VIBGYORColor color)
        {
            Debug.Log($"[RainbowController] TryColorBand requested for: {color}");

            RainbowBand targetBand = FindBand(color);
            if (targetBand == null)
            {
                Debug.LogWarning($"[RainbowController] No RainbowBand found matching color {color}!");
                return false;
            }

            if (targetBand.IsColored)
            {
                Debug.Log($"[RainbowController] Band {color} is already colored. Click ignored.");
                return false;
            }

            // Validate sequence: Must match the current target color
            VIBGYORColor targetColor = DetermineNextTargetColor();
            if (color != targetColor)
            {
                Debug.LogWarning($"[RainbowController] Incorrect paint attempt! Target is {targetColor}, but player tried to paint {color}.");
                PlayIncorrectFeedback(color);
                return false;
            }

            // Validate that we can color this in the current game state
            GameState activeState = GameManager.Instance.CurrentState;

            // Paint the band
            targetBand.SetColored(true);
            Debug.Log($"[RainbowController] Successfully colored band: {color}");

            // Recalculate target color immediately after painting
            RecalculateNextTargetColor();

            // Clear selection from the panel since this color is now completed
            if (activeState == GameState.PrimaryColoring)
            {
                if (ColorPanelController.Instance != null)
                {
                    ColorPanelController.Instance.DisableAndHideButton(color);
                }
            }
            else if (activeState == GameState.SecondaryMixing)
            {
                if (ColorPanelController.Instance != null)
                {
                    ColorPanelController.Instance.ClearAllSelections();
                }
            }

            // Validate if we have colored everything in the current phase
            CheckPhaseCompletion();

            // If still in secondary mixing, update target!
            if (GameManager.Instance.CurrentState == GameState.SecondaryMixing)
            {
                OnTargetColorChanged?.Invoke(cachedTargetColor);
            }

            return true;
        }

        /// <summary>
        /// Validates if a color is the correct next interaction choice in the current state.
        /// </summary>
        public bool IsCorrectNextColor(VIBGYORColor color)
        {
            GameState state = GameManager.Instance.CurrentState;
            if (state == GameState.PrimaryColoring)
            {
                return color == DetermineNextTargetColor();
            }
            else if (state == GameState.SecondaryMixing)
            {
                if (MixingBucketController.Instance != null)
                {
                    VIBGYORColor waitingFor = MixingBucketController.Instance.CurrentWaitingIngredient;
                    if (waitingFor != VIBGYORColor.None)
                    {
                        return color == waitingFor;
                    }
                    
                    VIBGYORColor mixed = MixingBucketController.Instance.CurrentMixedColor;
                    if (mixed != VIBGYORColor.None)
                    {
                        return color == mixed;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Plays incorrect audio / visual feedback when an out-of-sequence action is taken.
        /// </summary>
        public void PlayIncorrectFeedback(VIBGYORColor color)
        {
            Debug.Log($"[RainbowController] PlayIncorrectFeedback triggered for: {color}");

            // =========================================================================
            // INTEGRATION HOOK FOR YOUR RUNTIME AUDIO LOADER:
            // Since you have a persistent runtimeAudioLoader, you can call it here.
            // e.g., RuntimeAudioLoader.Instance.PlaySFX("incorrect");
            // =========================================================================
        }

        private void HandleStateChanged(GameState oldState, GameState newState)
        {
            Debug.Log($"[RainbowController] Reacting to state transition: {oldState} -> {newState}");

            // Clear highlights and active routines first
            StopAllCoroutines();
            ClearAllHighlights();

            // Recalculate target color for the new state
            RecalculateNextTargetColor();

            switch (newState)
            {
                case GameState.InfoGuide:
                    Debug.Log("[RainbowController] InfoGuide state entered. Starting VIBGYOR cascade coroutine.");
                    StartCoroutine(PlayInfoGuideSequence());
                    break;

                case GameState.PrimaryColoring:
                    Debug.Log("[RainbowController] PrimaryColoring state entered. Keeping bands gray until painted by the player.");
                    break;

                case GameState.SecondaryMixing:
                    Debug.Log("[RainbowController] SecondaryMixing state entered. Keeping remaining bands gray until mixed and painted.");
                    OnTargetColorChanged?.Invoke(cachedTargetColor);
                    break;

                case GameState.OutroVictory:
                    Debug.Log("[RainbowController] OutroVictory state entered. Forcing all bands to full color.");
                    foreach (var band in bands)
                    {
                        if (band != null) band.SetColored(true);
                    }
                    break;
            }
        }

        private IEnumerator PlayInfoGuideSequence()
        {
            Debug.Log("[RainbowController] Starting VIBGYOR Info Guide sequential color cascade (Red to Violet)...");
            
            // 1. Flash the bands sequentially from Red to Violet (top to bottom, index 6 down to 0)
            for (int i = bands.Count - 1; i >= 0; i--)
            {
                if (i >= 0 && i < bands.Count)
                {
                    VIBGYORColor color = bands[i].ColorType;
                    
                    // Trigger the voiceover clip for this specific color band and get its duration
                    float voDuration = PlayColorVoiceover(color);
                    
                    Debug.Log($"[RainbowController] Cascading guide: Showing band index {i} ({color}) for {voDuration:F2} seconds.");
                    bands[i].FadeInOutline(0.5f); // Fade in outline over 0.5s completely
                    
                    // Wait for the duration of the voiceover (or the default fallback)
                    yield return new WaitForSeconds(voDuration);
                    
                    bands[i].FadeOutOutline(0.5f); // Fade out outline over 0.5s completely
                }
                
                yield return new WaitForSeconds(pauseBetweenHighlights);
            }

            // Pause before starting the actual game
            yield return new WaitForSeconds(0.5f);

            Debug.Log("[RainbowController] Cascade guide complete. Transitioning to PrimaryColoring state.");
            GameManager.Instance.TransitionTo(GameState.PrimaryColoring);
        }

        /// <summary>
        /// Interface hook to play the voiceover audio for each color band at level start.
        /// Returns the duration of the audio clip to synchronize the visual highlights perfectly.
        /// </summary>
        private float PlayColorVoiceover(VIBGYORColor color)
        {
            float duration = defaultHighlightDuration;

            // =========================================================================
            // INTEGRATION HOOK FOR YOUR RUNTIME AUDIO LOADER:
            // Since you have a persistent runtimeAudioLoader, you can call it here.
            // =========================================================================

            return duration;
        }

        private void ClearAllHighlights()
        {
            foreach (var band in bands)
            {
                if (band != null) band.StopHighlight();
            }
        }

        private void UpdateTutorialHighlights()
        {
            VIBGYORColor target = DetermineNextTargetColor();
            if (target != lastLoggedTarget)
            {
                Debug.Log($"[RainbowController] Tutorial Target Updated: Next color to paint is {target}");
                lastLoggedTarget = target;
            }

            // 1. We no longer pulse the band images themselves! 
            // Since the images are full-screen, pulsing their alpha makes them look like they are 
            // slowly turning on/fading in, which confuses players. We just stop all highlights.
            foreach (var band in bands)
            {
                if (band != null) band.StopHighlight();
            }

            // 2. Pulse corresponding panel button(s) to guide the player
            if (ColorPanelController.Instance != null)
            {
                List<VIBGYORColor> buttonsToPulse = new List<VIBGYORColor>();
                
                if (GameManager.Instance.CurrentState == GameState.PrimaryColoring)
                {
                    // Primary phase: pulse the single target button
                    if (target != VIBGYORColor.None)
                    {
                        buttonsToPulse.Add(target);
                    }
                }
                else if (GameManager.Instance.CurrentState == GameState.SecondaryMixing)
                {
                    // Mixing phase: ask the bucket what it is currently waiting for, 
                    // or if it's done mixing, pulse the mixed target color itself!
                    if (MixingBucketController.Instance != null)
                    {
                        VIBGYORColor waitingFor = MixingBucketController.Instance.CurrentWaitingIngredient;
                        if (waitingFor != VIBGYORColor.None)
                        {
                            buttonsToPulse.Add(waitingFor);
                        }
                        else if (MixingBucketController.Instance.CurrentMixedColor == target)
                        {
                            buttonsToPulse.Add(target);
                        }
                    }
                }

                ColorPanelController.Instance.SetButtonPulses(buttonsToPulse);
            }
        }

        public VIBGYORColor DetermineNextTargetColor()
        {
            return cachedTargetColor;
        }

        private void RecalculateNextTargetColor()
        {
            GameState state = GameManager.Instance.CurrentState;
            if (state == GameState.PrimaryColoring)
            {
                // In Primary Coloring, we go Red -> Yellow -> Blue
                VIBGYORColor[] primaries = { VIBGYORColor.Red, VIBGYORColor.Yellow, VIBGYORColor.Blue };
                foreach (var c in primaries)
                {
                    RainbowBand band = FindBand(c);
                    if (band != null && !band.IsColored)
                    {
                        cachedTargetColor = c;
                        return;
                    }
                }
            }
            else if (state == GameState.SecondaryMixing)
            {
                // In Mixing, we go Orange -> Green -> Indigo -> Violet
                VIBGYORColor[] mixSequence = { VIBGYORColor.Orange, VIBGYORColor.Green, VIBGYORColor.Indigo, VIBGYORColor.Violet };
                foreach (var c in mixSequence)
                {
                    RainbowBand band = FindBand(c);
                    if (band != null && !band.IsColored)
                    {
                        cachedTargetColor = c;
                        return;
                    }
                }
            }
            cachedTargetColor = VIBGYORColor.None;
        }

        private List<VIBGYORColor> GetIngredientsFor(VIBGYORColor target)
        {
            switch (target)
            {
                case VIBGYORColor.Orange: return new List<VIBGYORColor> { VIBGYORColor.Red, VIBGYORColor.Yellow };
                case VIBGYORColor.Green: return new List<VIBGYORColor> { VIBGYORColor.Yellow, VIBGYORColor.Blue };
                case VIBGYORColor.Violet: return new List<VIBGYORColor> { VIBGYORColor.Red, VIBGYORColor.Blue };
                case VIBGYORColor.Indigo: return new List<VIBGYORColor> { VIBGYORColor.Blue, VIBGYORColor.Violet };
                default: return null;
            }
        }

        private void CheckPhaseCompletion()
        {
            GameState activeState = GameManager.Instance.CurrentState;

            if (activeState == GameState.PrimaryColoring)
            {
                if (ArePrimaryBandsFilled())
                {
                    Debug.Log("[RainbowController] SUCCESS: All primary color bands colored! Advancing state.");
                    GameManager.Instance.TransitionTo(GameState.SecondaryMixing);
                }
            }
            else if (activeState == GameState.SecondaryMixing)
            {
                if (AreAllBandsFilled())
                {
                    Debug.Log("[RainbowController] SUCCESS: All VIBGYOR bands colored! Advancing to Outro Victory.");
                    GameManager.Instance.TransitionTo(GameState.OutroVictory);
                }
            }
        }

        private bool ArePrimaryBandsFilled()
        {
            foreach (var band in bands)
            {
                if (IsPrimaryColor(band.ColorType) && !band.IsColored)
                {
                    return false;
                }
            }
            return true;
        }

        private bool AreAllBandsFilled()
        {
            foreach (var band in bands)
            {
                if (!band.IsColored) return false;
            }
            return true;
        }

        private bool IsPrimaryColor(VIBGYORColor color)
        {
            return color == VIBGYORColor.Red || color == VIBGYORColor.Yellow || color == VIBGYORColor.Blue;
        }

        private RainbowBand FindBand(VIBGYORColor color)
        {
            return bands.Find(b => b.ColorType == color);
        }
    }
}

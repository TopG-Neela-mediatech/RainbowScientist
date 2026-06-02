using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RainbowScientist.Rainbow
{
    using RainbowScientist.Core;

    /// <summary>
    /// Controls the VIBGYOR bands as a unified rainbow structure.
    /// Handles the guide-sequence highlights and validates coloring state transitions.
    /// </summary>
    public class RainbowController : MonoBehaviour
    {
        [Header("Rainbow Elements")]
        [SerializeField] private List<RainbowBand> bands = new List<RainbowBand>();

        [Header("Guide Highlight Settings")]
        [SerializeField] private float highlightDurationPerBand = 1.0f;
        [SerializeField] private float pauseBetweenHighlights = 0.2f;

        private void Start()
        {
            // Gather any children bands automatically if none are serialized
            if (bands.Count == 0)
            {
                bands.AddRange(GetComponentsInChildren<RainbowBand>());
            }

            // Register state transitions
            GameManager.OnStateChanged += HandleStateChanged;
        }

        private void OnDestroy()
        {
            GameManager.OnStateChanged -= HandleStateChanged;
        }

        /// <summary>
        /// Attempts to paint a band of a specific color.
        /// </summary>
        public bool TryColorBand(VIBGYORColor color)
        {
            RainbowBand targetBand = FindBand(color);
            if (targetBand == null || targetBand.IsColored) return false;

            // Validate that we can color this in the current game state
            GameState activeState = GameManager.Instance.CurrentState;
            
            if (activeState == GameState.PrimaryColoring && !IsPrimaryColor(color))
            {
                Debug.LogWarning($"[RainbowController] Cannot paint {color} in PrimaryColoring state.");
                return false;
            }
            if (activeState == GameState.SecondaryMixing && IsPrimaryColor(color))
            {
                Debug.LogWarning($"[RainbowController] Primary colors should already be colored.");
                return false;
            }

            // Paint the band
            targetBand.SetColored(true);
            Debug.Log($"[RainbowController] Painted band: {color}");

            // Validate if we have colored everything in the current phase
            CheckPhaseCompletion();
            return true;
        }

        private void HandleStateChanged(GameState oldState, GameState newState)
        {
            // Clear highlights first
            StopAllCoroutines();
            ClearAllHighlights();

            switch (newState)
            {
                case GameState.InfoGuide:
                    StartCoroutine(PlayInfoGuideSequence());
                    break;

                case GameState.PrimaryColoring:
                    HighlightPrimaryBands();
                    break;

                case GameState.SecondaryMixing:
                    HighlightRemainingBands();
                    break;

                case GameState.OutroVictory:
                    // Color everything just to be safe
                    foreach (var band in bands)
                    {
                        band.SetColored(true);
                    }
                    break;
            }
        }

        private IEnumerator PlayInfoGuideSequence()
        {
            Debug.Log("[RainbowController] Starting VIBGYOR Info Guide sequential color cascade (Red to Violet)...");
            
            // 1. Color the bands sequentially from Red to Violet (top to bottom, index 6 down to 0)
            for (int i = bands.Count - 1; i >= 0; i--)
            {
                bands[i].SetColored(true);
                yield return new WaitForSeconds(highlightDurationPerBand);
            }

            // 2. Pause on the fully colored, vibrant rainbow
            yield return new WaitForSeconds(1.5f);

            // 3. Reset all bands smoothly back to grayscale to start the colorless canvas
            for (int i = 0; i < bands.Count; i++)
            {
                bands[i].SetColored(false);
            }

            // Wait for the grayscale transition to complete
            yield return new WaitForSeconds(0.8f);

            // 4. Start the game scene by transitioning to the Primary Coloring phase (slides panel in)
            GameManager.Instance.TransitionTo(GameState.PrimaryColoring);
        }

        private void HighlightPrimaryBands()
        {
            foreach (var band in bands)
            {
                if (IsPrimaryColor(band.ColorType) && !band.IsColored)
                {
                    band.StartHighlight();
                }
            }
        }

        private void HighlightRemainingBands()
        {
            foreach (var band in bands)
            {
                if (!IsPrimaryColor(band.ColorType) && !band.IsColored)
                {
                    band.StartHighlight();
                }
            }
        }

        private void ClearAllHighlights()
        {
            foreach (var band in bands)
            {
                band.StopHighlight();
            }
        }

        private void CheckPhaseCompletion()
        {
            GameState activeState = GameManager.Instance.CurrentState;

            if (activeState == GameState.PrimaryColoring)
            {
                if (ArePrimaryBandsFilled())
                {
                    Debug.Log("[RainbowController] All primary bands filled! Advancing to Mixing state.");
                    GameManager.Instance.TransitionTo(GameState.SecondaryMixing);
                }
            }
            else if (activeState == GameState.SecondaryMixing)
            {
                if (AreAllBandsFilled())
                {
                    Debug.Log("[RainbowController] All VIBGYOR bands filled! Advancing to Victory Outro.");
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

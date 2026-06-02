using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace RainbowScientist.Mixing
{
    using RainbowScientist.Core;
    using RainbowScientist.UI;

    /// <summary>
    /// Controls the bottom mixing bucket.
    /// Drives slide transitions, computes color-mixing recipes, and manages the visual formula display.
    /// </summary>
    public class MixingBucketController : MonoBehaviour
    {
        public static MixingBucketController Instance { get; private set; }

        [Header("UI Structure")]
        [SerializeField] private RectTransform bucketRect;
        [SerializeField] private Text formulaText;
        [SerializeField] private Image resultColorImage;
        [SerializeField] private Button paintEquipButton;

        [Header("Slide Transition Settings")]
        [SerializeField] private Vector2 onScreenPosition = Vector2.zero;
        [SerializeField] private Vector2 offScreenPosition = new Vector2(0f, -400f);
        [SerializeField] private float slideDuration = 0.6f;

        [Header("Mixing Animation Settings")]
        [SerializeField] private float mixDelay = 0.8f;
        [SerializeField] private Animator bucketAnimator; // Optional

        private VIBGYORColor currentMixedColor = VIBGYORColor.None;
        private bool isMixing = false;
        private Coroutine mixCoroutine;

        /// <summary>
        /// Gets the currently prepared mixed color ready for painting.
        /// </summary>
        public VIBGYORColor CurrentMixedColor => currentMixedColor;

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

            // Set initial position off-screen
            if (bucketRect != null)
            {
                bucketRect.anchoredPosition = offScreenPosition;
            }

            if (paintEquipButton != null)
            {
                paintEquipButton.gameObject.SetActive(false);
            }

            if (resultColorImage != null)
            {
                resultColorImage.color = Color.clear;
            }

            if (formulaText != null)
            {
                formulaText.text = "Select two colors to mix!";
            }
        }

        private void Start()
        {
            GameManager.OnStateChanged += HandleStateChanged;
            ColorPanelController.OnMixingSelectionChanged += HandleMixingSelectionChanged;
        }

        private void OnDestroy()
        {
            GameManager.OnStateChanged -= HandleStateChanged;
            ColorPanelController.OnMixingSelectionChanged -= HandleMixingSelectionChanged;
        }

        private void HandleStateChanged(GameState oldState, GameState newState)
        {
            ClearBucket();

            switch (newState)
            {
                case GameState.Intro:
                case GameState.InfoGuide:
                case GameState.PrimaryColoring:
                    StartCoroutine(SlideBucket(offScreenPosition));
                    break;

                case GameState.SecondaryMixing:
                    StartCoroutine(SlideBucket(onScreenPosition));
                    break;

                case GameState.OutroVictory:
                    StartCoroutine(SlideBucket(offScreenPosition));
                    break;
            }
        }

        private void HandleMixingSelectionChanged(VIBGYORColor c1, VIBGYORColor c2)
        {
            if (mixCoroutine != null)
            {
                StopCoroutine(mixCoroutine);
                mixCoroutine = null;
            }

            if (c1 == VIBGYORColor.None || c2 == VIBGYORColor.None || c1 == c2)
            {
                ClearBucket();
                return;
            }

            // Start the bubbling mix animation and formula calculation
            mixCoroutine = StartCoroutine(MixColorsCoroutine(c1, c2));
        }

        private IEnumerator MixColorsCoroutine(VIBGYORColor c1, VIBGYORColor c2)
        {
            isMixing = true;
            currentMixedColor = VIBGYORColor.None;

            if (paintEquipButton != null)
            {
                paintEquipButton.gameObject.SetActive(false);
            }

            if (resultColorImage != null)
            {
                resultColorImage.color = Color.clear;
            }

            // Calculate recipe result
            VIBGYORColor result = CalculateMixResult(c1, c2);

            if (result == VIBGYORColor.None)
            {
                if (formulaText != null)
                {
                    formulaText.text = $"{c1} + {c2} = ❌ No Mix!";
                }
                isMixing = false;
                yield break;
            }

            if (formulaText != null)
            {
                formulaText.text = $"Mixing {c1} + {c2}... 🧪";
            }

            // Trigger animator if hookup exists
            if (bucketAnimator != null)
            {
                bucketAnimator.SetTrigger("Mix");
            }

            // Wait for satisfying mix delay (bubbling sounds/droplet animations)
            yield return new WaitForSeconds(mixDelay);

            // Mix completed!
            currentMixedColor = result;
            isMixing = false;

            if (formulaText != null)
            {
                formulaText.text = $"{c1} + {c2} = {result}! 🎉";
            }

            if (resultColorImage != null)
            {
                resultColorImage.color = GetPaletteColor(result);
            }

            if (paintEquipButton != null)
            {
                paintEquipButton.gameObject.SetActive(true);
            }

            Debug.Log($"[MixingBucketController] Successfully mixed {c1} + {c2} -> {result}");
        }

        private VIBGYORColor CalculateMixResult(VIBGYORColor c1, VIBGYORColor c2)
        {
            // Normalize order for simpler pairing
            VIBGYORColor first = c1 < c2 ? c1 : c2;
            VIBGYORColor second = c1 < c2 ? c2 : c1;

            // Recipes:
            // 🔴 Red (6) + 🟡 Yellow (4) = 🟠 Orange (5)
            if (first == VIBGYORColor.Yellow && second == VIBGYORColor.Red)
            {
                return VIBGYORColor.Orange;
            }
            // 🟡 Yellow (4) + 🔵 Blue (2) = 🟢 Green (3)
            if (first == VIBGYORColor.Blue && second == VIBGYORColor.Yellow)
            {
                return VIBGYORColor.Green;
            }
            // 🔴 Red (6) + 🔵 Blue (2) = 🟣 Violet (0)
            if (first == VIBGYORColor.Violet && second == VIBGYORColor.Red) // Violet < Red
            {
                return VIBGYORColor.Violet;
            }
            // Wait, let's normalize check based on literal value
            if ((first == VIBGYORColor.Blue && second == VIBGYORColor.Red) || (first == VIBGYORColor.Red && second == VIBGYORColor.Blue))
            {
                return VIBGYORColor.Violet;
            }

            // Progressive Palette Expansion Mixing (Indigo Tertiary mix)
            // 🔵 Blue (2) + 🟣 Violet (0) = 🔵🟣 Indigo (1)
            if (first == VIBGYORColor.Violet && second == VIBGYORColor.Blue)
            {
                return VIBGYORColor.Indigo;
            }

            return VIBGYORColor.None;
        }

        private Color GetPaletteColor(VIBGYORColor color)
        {
            switch (color)
            {
                case VIBGYORColor.Orange: return new Color(1.0f, 0.47f, 0.0f); // Sunset Coral Mandarin
                case VIBGYORColor.Green:  return new Color(0.12f, 0.8f, 0.44f); // Meadow Mint Green
                case VIBGYORColor.Violet: return new Color(0.69f, 0.4f, 0.7f);  // Neon Plum Purple
                case VIBGYORColor.Indigo: return new Color(0.16f, 0.03f, 0.27f); // Twilight Sky Indigo
                default: return Color.white;
            }
        }

        private void ClearBucket()
        {
            currentMixedColor = VIBGYORColor.None;
            isMixing = false;
            
            if (formulaText != null)
            {
                formulaText.text = "Select two colors to mix!";
            }

            if (resultColorImage != null)
            {
                resultColorImage.color = Color.clear;
            }

            if (paintEquipButton != null)
            {
                paintEquipButton.gameObject.SetActive(false);
            }
        }

        private IEnumerator SlideBucket(Vector2 targetPos)
        {
            if (bucketRect == null) yield break;

            Vector2 startPos = bucketRect.anchoredPosition;
            float elapsed = 0f;

            while (elapsed < slideDuration)
            {
                elapsed += Time.deltaTime;
                // Sinusoidal deceleration slide
                float t = Mathf.Sin((elapsed / slideDuration) * (Mathf.PI * 0.5f));
                bucketRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                yield return null;
            }

            bucketRect.anchoredPosition = targetPos;
        }
    }
}

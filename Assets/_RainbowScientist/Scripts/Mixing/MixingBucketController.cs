using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RainbowScientist.Mixing
{
    using RainbowScientist.Core;
    using RainbowScientist.UI;
    using RainbowScientist.Rainbow;

    /// <summary>
    /// Controls the bottom mixing bucket.
    /// Drives slide transitions, asks for ingredients sequentially, and unlocks the resulting color.
    /// </summary>
    public class MixingBucketController : MonoBehaviour
    {
        public static MixingBucketController Instance { get; private set; }

        private enum MixingState
        {
            Idle,
            WaitingForFirst,
            WaitingForSecond,
            Mixing,
            Done
        }

        [Header("UI Structure")]
        [SerializeField] private RectTransform bucketRect;
        [SerializeField] private Text formulaText;
        [SerializeField] private Image resultColorImage;
        [SerializeField] private Button paintEquipButton;

        [Header("Color Splat Swapping")]
        [SerializeField] private Image leftColorImage;
        [SerializeField] private Image rightColorImage;
        [SerializeField] private Image finalColorImage;

        [Header("Color Splat Sprites")]
        [SerializeField] private Sprite redSplat;
        [SerializeField] private Sprite orangeSplat;
        [SerializeField] private Sprite yellowSplat;
        [SerializeField] private Sprite greenSplat;
        [SerializeField] private Sprite blueSplat;
        [SerializeField] private Sprite indigoSplat;
        [SerializeField] private Sprite violetSplat;

        [Header("Slide Transition Settings")]
        [SerializeField] private bool useOffsetsForSlide = true;
        [SerializeField] private float onScreenTop = 650f;
        [SerializeField] private float onScreenBottom = -850f;
        [SerializeField] private float offScreenTop = 850f;
        [SerializeField] private float offScreenBottom = -1050f;
        [SerializeField] private Vector2 onScreenPosition = Vector2.zero;
        [SerializeField] private Vector2 offScreenPosition = new Vector2(0f, -400f);
        [SerializeField] private float slideDuration = 0.6f;

        [Header("Mixing Animation Settings")]
        [SerializeField] private float mixDelay = 0.8f;
        [SerializeField] private Animator bucketAnimator; // Optional

        private MixingState mixState = MixingState.Idle;
        private VIBGYORColor currentTargetColor = VIBGYORColor.None;
        private VIBGYORColor firstIngredient = VIBGYORColor.None;
        private VIBGYORColor secondIngredient = VIBGYORColor.None;

        private VIBGYORColor currentMixedColor = VIBGYORColor.None;
        private Coroutine mixCoroutine;
        private Coroutine slideCoroutine;

        /// <summary>
        /// Gets the currently prepared mixed color ready for painting.
        /// </summary>
        public VIBGYORColor CurrentMixedColor => currentMixedColor;

        /// <summary>
        /// The ingredient the bucket is currently waiting for the player to click.
        /// </summary>
        public VIBGYORColor CurrentWaitingIngredient 
        {
            get 
            {
                if (mixState == MixingState.WaitingForFirst) return firstIngredient;
                if (mixState == MixingState.WaitingForSecond) return secondIngredient;
                return VIBGYORColor.None;
            }
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                Debug.Log("[MixingBucketController] Instance initialized.");
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // Set initial position off-screen
            if (bucketRect != null)
            {
                if (useOffsetsForSlide)
                {
                    bucketRect.offsetMax = new Vector2(bucketRect.offsetMax.x, -offScreenTop);
                    bucketRect.offsetMin = new Vector2(bucketRect.offsetMin.x, offScreenBottom);
                }
                else
                {
                    bucketRect.anchoredPosition = offScreenPosition;
                }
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

            // Initial hide of splats
            if (leftColorImage != null) leftColorImage.gameObject.SetActive(false);
            if (rightColorImage != null) rightColorImage.gameObject.SetActive(false);
            if (finalColorImage != null) finalColorImage.gameObject.SetActive(false);
        }

        private void Start()
        {
            GameManager.OnStateChanged += HandleStateChanged;
            RainbowController.OnTargetColorChanged += HandleTargetColorChanged;
            ColorPanelController.OnColorClicked += HandleColorClicked;
            Debug.Log("[MixingBucketController] Subscribed to GameManager and Rainbow/ColorPanel events.");

            // FIX: Direct query of current state at startup to prevent script execution race conditions!
            if (GameManager.Instance != null)
            {
                Debug.Log($"[MixingBucketController] Startup check: Current GameManager state is {GameManager.Instance.CurrentState}. Setting initial positions.");
                HandleStateChanged(GameState.Intro, GameManager.Instance.CurrentState);
            }
        }

        private void OnDestroy()
        {
            GameManager.OnStateChanged -= HandleStateChanged;
            RainbowController.OnTargetColorChanged -= HandleTargetColorChanged;
            ColorPanelController.OnColorClicked -= HandleColorClicked;
        }

        private void Update()
        {
            // Sync pulsing scale with the global clock (matching ColorButton.cs)
            float wave = 1f + Mathf.Sin(Time.time * 6f) * 0.08f;
            Vector3 pulseScale = new Vector3(wave, wave, wave);

            if (leftColorImage != null && leftColorImage.gameObject.activeSelf)
            {
                leftColorImage.transform.localScale = (mixState == MixingState.WaitingForFirst) ? pulseScale : Vector3.one;
            }
            if (rightColorImage != null && rightColorImage.gameObject.activeSelf)
            {
                rightColorImage.transform.localScale = (mixState == MixingState.WaitingForSecond) ? pulseScale : Vector3.one;
            }
            if (finalColorImage != null && finalColorImage.gameObject.activeSelf)
            {
                finalColorImage.transform.localScale = Vector3.one;
            }
        }

        private void HandleStateChanged(GameState oldState, GameState newState)
        {
            Debug.Log($"[MixingBucketController] Reacting to state transition: {oldState} -> {newState}");

            ClearBucket();

            if (slideCoroutine != null)
            {
                StopCoroutine(slideCoroutine);
                slideCoroutine = null;
            }

            switch (newState)
            {
                case GameState.Intro:
                case GameState.InfoGuide:
                case GameState.PrimaryColoring:
                    Debug.Log("[MixingBucketController] Sliding bucket Off-Screen.");
                    slideCoroutine = StartCoroutine(SlideBucket(false));
                    break;

                case GameState.SecondaryMixing:
                    Debug.Log("[MixingBucketController] Sliding bucket On-Screen.");
                    slideCoroutine = StartCoroutine(SlideBucket(true));
                    break;

                case GameState.OutroVictory:
                    Debug.Log("[MixingBucketController] Sliding bucket Off-Screen.");
                    slideCoroutine = StartCoroutine(SlideBucket(false));
                    break;
            }
        }

        private void HandleTargetColorChanged(VIBGYORColor target)
        {
            if (target == VIBGYORColor.None) return;

            Debug.Log($"[MixingBucketController] New Target Color for Mixing: {target}");
            currentTargetColor = target;

            // If target color is already unlocked in the panel, we don't need to mix it!
            if (ColorPanelController.Instance != null)
            {
                var targetBtn = ColorPanelController.Instance.FindButton(target);
                if (targetBtn != null && targetBtn.IsUnlocked)
                {
                    Debug.Log($"[MixingBucketController] Target {target} is already unlocked. Skipping mixing phase.");
                    ClearBucket(keepIngredients: false);
                    
                    // Mark as done so that validation (IsCorrectNextColor) and panel pulsing work correctly
                    currentMixedColor = target;
                    mixState = MixingState.Done;

                    if (formulaText != null)
                    {
                        formulaText.text = $"{target} is unlocked! Tap it on the panel to paint.";
                    }
                    if (resultColorImage != null)
                    {
                        resultColorImage.color = GetPaletteColor(target);
                    }
                    if (finalColorImage != null)
                    {
                        Sprite s = GetSplatSprite(target);
                        finalColorImage.sprite = s;
                        finalColorImage.color = Color.white;
                        finalColorImage.gameObject.SetActive(s != null);
                    }
                    return;
                }
            }

            VIBGYORColor colorToMix = target;

            // If target is Indigo but Violet is still locked, we must mix Violet first!
            if (target == VIBGYORColor.Indigo)
            {
                if (ColorPanelController.Instance != null)
                {
                    var violetBtn = ColorPanelController.Instance.FindButton(VIBGYORColor.Violet);
                    if (violetBtn != null && !violetBtn.IsUnlocked)
                    {
                        Debug.Log("[MixingBucketController] Target is Indigo but Violet is locked! Redirecting bucket to mix Violet first.");
                        colorToMix = VIBGYORColor.Violet;
                    }
                }
            }

            // Get required ingredients for colorToMix
            List<VIBGYORColor> ingredients = GetIngredientsFor(colorToMix);
            if (ingredients != null && ingredients.Count == 2)
            {
                firstIngredient = ingredients[0];
                secondIngredient = ingredients[1];
                
                ClearBucket(keepIngredients: false);
                mixState = MixingState.WaitingForFirst;

                if (leftColorImage != null)
                {
                    Sprite s = GetSplatSprite(firstIngredient);
                    leftColorImage.sprite = s;
                    leftColorImage.color = new Color(1f, 1f, 1f, 0.75f); // 75% opaque
                    leftColorImage.gameObject.SetActive(s != null);
                }

                if (rightColorImage != null)
                {
                    Sprite s = GetSplatSprite(secondIngredient);
                    rightColorImage.sprite = s;
                    rightColorImage.color = new Color(1f, 1f, 1f, 0.75f); // 75% opaque
                    rightColorImage.gameObject.SetActive(s != null);
                }

                if (finalColorImage != null)
                {
                    Sprite s = GetSplatSprite(colorToMix);
                    finalColorImage.sprite = s;
                    finalColorImage.color = new Color(1f, 1f, 1f, 0.75f); // 75% opaque
                    finalColorImage.gameObject.SetActive(s != null);
                }

                if (formulaText != null)
                {
                    formulaText.text = $"We need to mix {colorToMix}! Tap the pulsing color.";
                }
            }
        }

        private void HandleColorClicked(VIBGYORColor clickedColor)
        {
            if (GameManager.Instance.CurrentState != GameState.SecondaryMixing) return;

            if (mixState == MixingState.WaitingForFirst && clickedColor == firstIngredient)
            {
                Debug.Log($"[MixingBucketController] First ingredient '{firstIngredient}' tapped and added.");
                if (leftColorImage != null)
                {
                    leftColorImage.color = new Color(1f, 1f, 1f, 1f); // 100% opaque
                }
                mixState = MixingState.WaitingForSecond;
                
                if (formulaText != null)
                {
                    formulaText.text = "Great! Now tap the next color.";
                }
            }
            else if (mixState == MixingState.WaitingForSecond && clickedColor == secondIngredient)
            {
                Debug.Log($"[MixingBucketController] Second ingredient '{secondIngredient}' tapped and added. Starting mix!");
                if (rightColorImage != null)
                {
                    rightColorImage.color = new Color(1f, 1f, 1f, 1f); // 100% opaque
                }
                mixState = MixingState.Mixing;

                if (mixCoroutine != null) StopCoroutine(mixCoroutine);
                mixCoroutine = StartCoroutine(MixColorsCoroutine(firstIngredient, secondIngredient));
            }
        }

        private IEnumerator MixColorsCoroutine(VIBGYORColor c1, VIBGYORColor c2)
        {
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
                Debug.Log($"[MixingBucketController] Invalid recipe selection: {c1} + {c2} = No Mix.");
                if (formulaText != null)
                {
                    formulaText.text = $"{c1} + {c2} = ❌ No Mix!";
                }
                mixState = MixingState.Idle;
                yield break;
            }

            Debug.Log($"[MixingBucketController] Valid recipe detected. Mixing: {c1} + {c2} -> {result}");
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
            mixState = MixingState.Done;

            if (formulaText != null)
            {
                formulaText.text = $"Unlocked {result}! Tap it on the right to equip it.";
            }

            if (resultColorImage != null)
            {
                resultColorImage.color = GetPaletteColor(result);
            }

            if (finalColorImage != null)
            {
                Sprite s = GetSplatSprite(result);
                finalColorImage.sprite = s;
                finalColorImage.color = new Color(1f, 1f, 1f, 1f); // 100% opaque
                finalColorImage.gameObject.SetActive(s != null);
            }

            if (ColorPanelController.Instance != null)
            {
                ColorPanelController.Instance.UnlockColor(result);
            }

            Debug.Log($"[MixingBucketController] Mixing complete. Unlocked color is: {currentMixedColor}");

            // If we just mixed Violet as a dependency for Indigo, automatically transition the bucket to mix Indigo!
            if (result == VIBGYORColor.Violet && currentTargetColor == VIBGYORColor.Indigo)
            {
                Debug.Log("[MixingBucketController] Violet dependency mixed! Automatically resetting bucket to mix Indigo.");
                yield return new WaitForSeconds(1.5f); // Let the player see the Violet unlock briefly
                HandleTargetColorChanged(VIBGYORColor.Indigo);
                yield break;
            }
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

        private VIBGYORColor CalculateMixResult(VIBGYORColor c1, VIBGYORColor c2)
        {
            // Normalize order for simpler pairing
            VIBGYORColor first = c1 < c2 ? c1 : c2;
            VIBGYORColor second = c1 < c2 ? c2 : c1;

            // Recipes:
            // 🔴 Red + 🟡 Yellow = 🟠 Orange
            if (first == VIBGYORColor.Yellow && second == VIBGYORColor.Red) return VIBGYORColor.Orange;
            // 🟡 Yellow + 🔵 Blue = 🟢 Green
            if (first == VIBGYORColor.Blue && second == VIBGYORColor.Yellow) return VIBGYORColor.Green;
            // 🔴 Red + 🔵 Blue = 🟣 Violet
            if ((first == VIBGYORColor.Blue && second == VIBGYORColor.Red) || (first == VIBGYORColor.Red && second == VIBGYORColor.Blue)) return VIBGYORColor.Violet;
            if (first == VIBGYORColor.Violet && second == VIBGYORColor.Red) return VIBGYORColor.Violet;
            // 🔵 Blue + 🟣 Violet = 🔵🟣 Indigo
            if (first == VIBGYORColor.Violet && second == VIBGYORColor.Blue) return VIBGYORColor.Indigo;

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

        private Sprite GetSplatSprite(VIBGYORColor color)
        {
            switch (color)
            {
                case VIBGYORColor.Red: return redSplat;
                case VIBGYORColor.Orange: return orangeSplat;
                case VIBGYORColor.Yellow: return yellowSplat;
                case VIBGYORColor.Green: return greenSplat;
                case VIBGYORColor.Blue: return blueSplat;
                case VIBGYORColor.Indigo: return indigoSplat;
                case VIBGYORColor.Violet: return violetSplat;
                default: return null;
            }
        }

        private void ClearBucket(bool keepIngredients = false)
        {
            currentMixedColor = VIBGYORColor.None;
            mixState = MixingState.Idle;
            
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

            if (!keepIngredients)
            {
                if (leftColorImage != null)
                {
                    leftColorImage.sprite = null;
                    leftColorImage.gameObject.SetActive(false);
                }
                if (rightColorImage != null)
                {
                    rightColorImage.sprite = null;
                    rightColorImage.gameObject.SetActive(false);
                }
            }

            if (finalColorImage != null)
            {
                finalColorImage.sprite = null;
                finalColorImage.gameObject.SetActive(false);
            }
        }

        private IEnumerator SlideBucket(bool isOnScreen)
        {
            if (bucketRect == null) yield break;

            float elapsed = 0f;

            if (useOffsetsForSlide)
            {
                float startTop = -bucketRect.offsetMax.y;
                float startBottom = bucketRect.offsetMin.y;
                float targetTop = isOnScreen ? onScreenTop : offScreenTop;
                float targetBottom = isOnScreen ? onScreenBottom : offScreenBottom;

                Debug.Log($"[MixingBucketController] Sliding bucket Offsets: Top {startTop}->{targetTop}, Bottom {startBottom}->{targetBottom}");

                while (elapsed < slideDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.Sin((elapsed / slideDuration) * (Mathf.PI * 0.5f));
                    float currentTop = Mathf.Lerp(startTop, targetTop, t);
                    float currentBottom = Mathf.Lerp(startBottom, targetBottom, t);

                    bucketRect.offsetMax = new Vector2(bucketRect.offsetMax.x, -currentTop);
                    bucketRect.offsetMin = new Vector2(bucketRect.offsetMin.x, currentBottom);
                    yield return null;
                }

                bucketRect.offsetMax = new Vector2(bucketRect.offsetMax.x, -targetTop);
                bucketRect.offsetMin = new Vector2(bucketRect.offsetMin.x, targetBottom);
            }
            else
            {
                Vector2 startPos = bucketRect.anchoredPosition;
                Vector2 targetPos = isOnScreen ? onScreenPosition : offScreenPosition;

                Debug.Log($"[MixingBucketController] Sliding bucket RectTransform: {startPos} -> {targetPos}");

                while (elapsed < slideDuration)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.Sin((elapsed / slideDuration) * (Mathf.PI * 0.5f));
                    bucketRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                    yield return null;
                }

                bucketRect.anchoredPosition = targetPos;
            }

            slideCoroutine = null;
            Debug.Log($"[MixingBucketController] Slide completed. AnchoredPosition: {bucketRect.anchoredPosition}");
        }
    }
}

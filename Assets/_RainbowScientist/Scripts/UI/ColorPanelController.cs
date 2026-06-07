using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RainbowScientist.UI
{
    using RainbowScientist.Core;
    using RainbowScientist.Rainbow;

    /// <summary>
    /// Controls the right-side color panel.
    /// Handles pop-in/out transitions, single/multiple color selections, and progressive color unlocking.
    /// </summary>
    public class ColorPanelController : MonoBehaviour
    {
        public static ColorPanelController Instance { get; private set; }

        [Header("UI Structure")]
        [SerializeField] private RectTransform panelRect;
        [SerializeField] private List<ColorButton> colorButtons = new List<ColorButton>();

        [Header("Slide Transition Settings")]
        [SerializeField] private Vector2 onScreenPosition = Vector2.zero;
        [SerializeField] private Vector2 offScreenPosition = new Vector2(400f, 0f);
        [SerializeField] private float slideDuration = 0.6f;

        private VIBGYORColor activeSingleSelection = VIBGYORColor.None;
        private string lastPulsedColorsLog = "";
        private Coroutine scrollCoroutine;
        private ScrollRect scrollRect;

        /// <summary>
        /// Gets the active paint color in Single-Selection mode.
        /// </summary>
        public VIBGYORColor ActiveSingleSelection => activeSingleSelection;

        /// <summary>
        /// Triggered when a color button is clicked.
        /// </summary>
        public static event Action<VIBGYORColor> OnColorClicked;

        private Coroutine slideCoroutine;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                Debug.Log("[ColorPanelController] Instance initialized.");
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            scrollRect = GetComponent<ScrollRect>();
            
            // Set initial position off-screen
            if (panelRect != null)
            {
                panelRect.anchoredPosition = offScreenPosition;
            }
        }

        private void Start()
        {
            // Gather children buttons if none are serialized
            if (colorButtons.Count == 0)
            {
                colorButtons.AddRange(GetComponentsInChildren<ColorButton>());
                Debug.Log($"[ColorPanelController] Automatically gathered {colorButtons.Count} ColorButtons in children.");
            }

            // Register button clicks and lock secondary buttons initially
            foreach (var btn in colorButtons)
            {
                btn.OnButtonClicked += HandleButtonClicked;
                
                // Red, Yellow, Blue are primary (start unlocked)
                bool isPrimary = btn.ColorType == VIBGYORColor.Red || 
                                 btn.ColorType == VIBGYORColor.Yellow || 
                                 btn.ColorType == VIBGYORColor.Blue;
                btn.SetUnlockState(isPrimary);
            }

            UpdateButtonVisibilities();

            GameManager.OnStateChanged += HandleStateChanged;
            Debug.Log("[ColorPanelController] Subscribed to GameManager state transitions.");

            // FIX: Direct query of current state at startup to prevent script execution race conditions!
            if (GameManager.Instance != null)
            {
                Debug.Log($"[ColorPanelController] Startup check: Current GameManager state is {GameManager.Instance.CurrentState}. Initializing panel position.");
                HandleStateChanged(GameState.Intro, GameManager.Instance.CurrentState);
            }
        }

        private void OnDestroy()
        {
            foreach (var btn in colorButtons)
            {
                if (btn != null) btn.OnButtonClicked -= HandleButtonClicked;
            }
            GameManager.OnStateChanged -= HandleStateChanged;
        }

        /// <summary>
        /// Unlocks a secondary color on the panel so it can be used for tertiary mixing.
        /// Call this when a secondary band is successfully filled!
        /// </summary>
        public void UnlockColor(VIBGYORColor color)
        {
            ColorButton btn = FindButton(color);
            if (btn != null && !btn.IsUnlocked)
            {
                btn.SetUnlockState(true);
                btn.gameObject.SetActive(true);
                Debug.Log($"[ColorPanelController] UNLOCKED: Color button {color} is now active on the panel.");
                
                // Smoothly scroll to bottom to reveal the new button
                ScrollToBottom(0.8f);
            }
        }

        /// <summary>
        /// Sets which buttons on the panel should be pulsing to guide the player.
        /// </summary>
        public void SetButtonPulses(List<VIBGYORColor> colorsToPulse)
        {
            string currentLog = colorsToPulse == null || colorsToPulse.Count == 0 ? "None" : string.Join(", ", colorsToPulse);
            if (currentLog != lastPulsedColorsLog)
            {
                Debug.Log($"[ColorPanelController] Active tutorial button pulse guide changed to: {currentLog}");
                lastPulsedColorsLog = currentLog;
            }

            foreach (var btn in colorButtons)
            {
                if (btn != null)
                {
                    bool shouldPulse = colorsToPulse != null && colorsToPulse.Contains(btn.ColorType);
                    btn.SetPulseState(shouldPulse);
                }
            }
        }

        private void UpdateButtonVisibilities()
        {
            foreach (var btn in colorButtons)
            {
                if (btn != null)
                {
                    btn.gameObject.SetActive(btn.IsUnlocked);
                }
            }
        }

        private void HandleStateChanged(GameState oldState, GameState newState)
        {
            Debug.Log($"[ColorPanelController] Reacting to state transition: {oldState} -> {newState}");

            // Clear current selections
            ClearAllSelections();

            // Reset visual pulsing
            SetButtonPulses(null);

            // Stop any ongoing slide operations
            if (slideCoroutine != null)
            {
                StopCoroutine(slideCoroutine);
                slideCoroutine = null;
            }

            // Sync visibilities according to unlock state when state shifts
            UpdateButtonVisibilities();

            switch (newState)
            {
                case GameState.Intro:
                case GameState.InfoGuide:
                    Debug.Log("[ColorPanelController] Sliding panel Off-Screen.");
                    slideCoroutine = StartCoroutine(SlidePanel(offScreenPosition));
                    break;

                case GameState.PrimaryColoring:
                case GameState.SecondaryMixing:
                    Debug.Log("[ColorPanelController] Sliding panel On-Screen.");
                    slideCoroutine = StartCoroutine(SlidePanel(onScreenPosition));
                    break;

                case GameState.OutroVictory:
                    Debug.Log("[ColorPanelController] Sliding panel Off-Screen.");
                    slideCoroutine = StartCoroutine(SlidePanel(offScreenPosition));
                    break;
            }
        }

        private void HandleButtonClicked(ColorButton clickedButton)
        {
            GameState state = GameManager.Instance.CurrentState;
            Debug.Log($"[ColorPanelController] Color Button Clicked: {clickedButton.ColorType} while in state {state}");

            // Validate sequence: reject click if not the correct next color/ingredient
            if (state == GameState.PrimaryColoring || state == GameState.SecondaryMixing)
            {
                if (RainbowController.Instance != null && !RainbowController.Instance.IsCorrectNextColor(clickedButton.ColorType))
                {
                    Debug.LogWarning($"[ColorPanelController] Incorrect selection: {clickedButton.ColorType} is not the correct next color/ingredient.");
                    RainbowController.Instance.PlayIncorrectFeedback(clickedButton.ColorType);
                    return; // Rejects the click
                }
            }

            // Always use single-selection visual logic on the panel
            foreach (var btn in colorButtons)
            {
                btn.SetSelection(btn == clickedButton);
            }
            activeSingleSelection = clickedButton.ColorType;
            Debug.Log($"[ColorPanelController] Active Single Selection is now: {activeSingleSelection}");

            // Broadcast the click event so the bucket can listen to it during mixing
            OnColorClicked?.Invoke(activeSingleSelection);
        }

        public void ClearAllSelections()
        {
            Debug.Log("[ColorPanelController] Clearing all selections and paint cache.");
            activeSingleSelection = VIBGYORColor.None;
            foreach (var btn in colorButtons)
            {
                if (btn != null) btn.SetSelection(false);
            }
        }

        /// <summary>
        /// Disables and hides a color button once it has been successfully used/colored.
        /// </summary>
        public void DisableAndHideButton(VIBGYORColor color)
        {
            ColorButton btn = FindButton(color);
            if (btn != null)
            {
                btn.SetSelection(false);
                btn.gameObject.SetActive(false);
                if (activeSingleSelection == color)
                {
                    activeSingleSelection = VIBGYORColor.None;
                }
                Debug.Log($"[ColorPanelController] Disabled and hid completed color button: {color}");
            }
        }

        public ColorButton FindButton(VIBGYORColor color)
        {
            return colorButtons.Find(b => b.ColorType == color);
        }

        /// <summary>
        /// Smoothly scrolls the side panel ScrollRect content to the very bottom.
        /// </summary>
        public void ScrollToBottom(float duration)
        {
            if (scrollCoroutine != null)
            {
                StopCoroutine(scrollCoroutine);
            }
            scrollCoroutine = StartCoroutine(ScrollToBottomCoroutine(duration));
        }

        private IEnumerator ScrollToBottomCoroutine(float duration)
        {
            if (scrollRect == null) yield break;

            // Wait until the end of the frame so Unity's ContentSizeFitter 
            // has finished recalculating the new container height!
            yield return new WaitForEndOfFrame();

            float elapsed = 0f;
            float startPos = scrollRect.verticalNormalizedPosition;
            float targetPos = 0f; // 0f is the bottom in Unity ScrollRect

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float tEase = Mathf.Sin(t * Mathf.PI * 0.5f); // Smooth deceleration
                scrollRect.verticalNormalizedPosition = Mathf.Lerp(startPos, targetPos, tEase);
                yield return null;
            }

            scrollRect.verticalNormalizedPosition = targetPos;
            scrollCoroutine = null;
        }

        private IEnumerator SlidePanel(Vector2 targetPos)
        {
            if (panelRect == null)
            {
                Debug.LogWarning("[ColorPanelController] PanelRect is null! Cannot slide.");
                yield break;
            }

            Vector2 startPos = panelRect.anchoredPosition;
            float elapsed = 0f;

            Debug.Log($"[ColorPanelController] Sliding panel RectTransform: {startPos} -> {targetPos}");

            while (elapsed < slideDuration)
            {
                elapsed += Time.deltaTime;
                // Sinusoidal deceleration lerp
                float t = Mathf.Sin((elapsed / slideDuration) * (Mathf.PI * 0.5f));
                panelRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                yield return null;
            }

            panelRect.anchoredPosition = targetPos;
            slideCoroutine = null;
            Debug.Log($"[ColorPanelController] Slide completed. AnchoredPosition: {panelRect.anchoredPosition}");
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RainbowScientist.UI
{
    using RainbowScientist.Core;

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

        private List<ColorButton> selectedButtons = new List<ColorButton>();
        private VIBGYORColor activeSingleSelection = VIBGYORColor.None;

        /// <summary>
        /// Gets the active paint color in Single-Selection mode.
        /// </summary>
        public VIBGYORColor ActiveSingleSelection => activeSingleSelection;

        /// <summary>
        /// Triggered when the selected colors for mixing change.
        /// Passes (selectedColor1, selectedColor2).
        /// </summary>
        public static event Action<VIBGYORColor, VIBGYORColor> OnMixingSelectionChanged;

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

            GameManager.OnStateChanged += HandleStateChanged;
        }

        private void OnDestroy()
        {
            foreach (var btn in colorButtons)
            {
                btn.OnButtonClicked -= HandleButtonClicked;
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
                Debug.Log($"[ColorPanelController] Unlocked color: {color} on panel.");
            }
        }

        private void HandleStateChanged(GameState oldState, GameState newState)
        {
            // Clear current selections
            ClearAllSelections();

            switch (newState)
            {
                case GameState.Intro:
                case GameState.InfoGuide:
                    StartCoroutine(SlidePanel(offScreenPosition));
                    break;

                case GameState.PrimaryColoring:
                    StartCoroutine(SlidePanel(onScreenPosition));
                    break;

                case GameState.SecondaryMixing:
                    StartCoroutine(SlidePanel(onScreenPosition));
                    break;

                case GameState.OutroVictory:
                    StartCoroutine(SlidePanel(offScreenPosition));
                    break;
            }
        }

        private void HandleButtonClicked(ColorButton clickedButton)
        {
            GameState state = GameManager.Instance.CurrentState;

            if (state == GameState.PrimaryColoring)
            {
                // Single-selection logic
                foreach (var btn in colorButtons)
                {
                    btn.SetSelection(btn == clickedButton);
                }
                activeSingleSelection = clickedButton.ColorType;
                Debug.Log($"[ColorPanelController] Selected primary color: {activeSingleSelection}");
            }
            else if (state == GameState.SecondaryMixing)
            {
                // Multiple-selection logic (max 2 colors)
                if (clickedButton.IsSelected)
                {
                    clickedButton.SetSelection(false);
                    selectedButtons.Remove(clickedButton);
                }
                else
                {
                    if (selectedButtons.Count >= 2)
                    {
                        // Remove the oldest selection to keep it capped at 2
                        ColorButton oldest = selectedButtons[0];
                        oldest.SetSelection(false);
                        selectedButtons.RemoveAt(0);
                    }

                    clickedButton.SetSelection(true);
                    selectedButtons.Add(clickedButton);
                }

                // Alert the Mixing Bucket of the new selection
                VIBGYORColor c1 = selectedButtons.Count > 0 ? selectedButtons[0].ColorType : VIBGYORColor.None;
                VIBGYORColor c2 = selectedButtons.Count > 1 ? selectedButtons[1].ColorType : VIBGYORColor.None;
                
                OnMixingSelectionChanged?.Invoke(c1, c2);
            }
        }

        private void ClearAllSelections()
        {
            selectedButtons.Clear();
            activeSingleSelection = VIBGYORColor.None;
            foreach (var btn in colorButtons)
            {
                btn.SetSelection(false);
            }
            
            // Clear mixing bucket representation
            OnMixingSelectionChanged?.Invoke(VIBGYORColor.None, VIBGYORColor.None);
        }

        private ColorButton FindButton(VIBGYORColor color)
        {
            return colorButtons.Find(b => b.ColorType == color);
        }

        private IEnumerator SlidePanel(Vector2 targetPos)
        {
            if (panelRect == null) yield break;

            Vector2 startPos = panelRect.anchoredPosition;
            float elapsed = 0f;

            while (elapsed < slideDuration)
            {
                elapsed += Time.deltaTime;
                // Sinusoidal deceleration lerp
                float t = Mathf.Sin((elapsed / slideDuration) * (Mathf.PI * 0.5f));
                panelRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
                yield return null;
            }

            panelRect.anchoredPosition = targetPos;
        }
    }
}

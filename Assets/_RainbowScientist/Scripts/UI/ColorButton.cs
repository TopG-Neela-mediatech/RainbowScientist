using System;
using UnityEngine;
using UnityEngine.UI;

namespace RainbowScientist.UI
{
    using RainbowScientist.Core;

    /// <summary>
    /// Represents an individual color button in the UI Color Panel.
    /// Manages its locked/unlocked state, visual active states, and custom design palette colors.
    /// </summary>
    public class ColorButton : MonoBehaviour
    {
        [Header("Button Configuration")]
        [SerializeField] private VIBGYORColor colorType = VIBGYORColor.None;
        [SerializeField] private Color buttonColor = Color.white;
        [SerializeField] private Image fillImage;
        [SerializeField] private GameObject lockOverlay;
        [SerializeField] private GameObject selectionGlow;

        [Header("Juicy Animations (Scale)")]
        [SerializeField] private float selectScale = 1.15f;
        [SerializeField] private float transitionSpeed = 10f;

        private Button buttonComponent;
        private bool isUnlocked = false;
        private bool isSelected = false;
        private Vector3 targetScale = Vector3.one;

        public VIBGYORColor ColorType => colorType;
        public bool IsUnlocked => isUnlocked;
        public bool IsSelected => isSelected;

        public event Action<ColorButton> OnButtonClicked;

        private void Awake()
        {
            buttonComponent = GetComponent<Button>();
            
            if (buttonComponent != null)
            {
                buttonComponent.onClick.AddListener(HandleClick);
            }

            if (fillImage != null)
            {
                fillImage.color = buttonColor;
            }

            SetSelection(false);
        }

        private void Update()
        {
            // Smoothly lerp scale for nice bouncing selection feel
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * transitionSpeed);
        }

        /// <summary>
        /// Unlocks the button, removing the lock overlay and enabling interaction.
        /// </summary>
        public void SetUnlockState(bool unlocked)
        {
            isUnlocked = unlocked;
            
            if (lockOverlay != null)
            {
                lockOverlay.SetActive(!isUnlocked);
            }

            if (buttonComponent != null)
            {
                buttonComponent.interactable = isUnlocked;
            }
        }

        /// <summary>
        /// Toggles or sets the button's selection highlight state.
        /// </summary>
        public void SetSelection(bool selected)
        {
            isSelected = selected;
            
            if (selectionGlow != null)
            {
                selectionGlow.SetActive(isSelected);
            }

            targetScale = isSelected ? (Vector3.one * selectScale) : Vector3.one;
        }

        private void HandleClick()
        {
            if (!isUnlocked) return;
            OnButtonClicked?.Invoke(this);
        }
    }
}

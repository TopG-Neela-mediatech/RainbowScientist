using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RainbowScientist.Rainbow
{
    using RainbowScientist.Core;

    /// <summary>
    /// Represents an individual band of the UI VIBGYOR rainbow.
    /// Handles coloring states, defaults, and glows for the band AND any mapped environment images
    /// on its corresponding layer, allowing them to color smoothly in unison.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class RainbowBand : MonoBehaviour
    {
        [Header("Band Identity")]
        [SerializeField] private VIBGYORColor colorType = VIBGYORColor.None;

        [Header("Target Visual Elements")]
        [Tooltip("Add the band image and any associated environment images (like grass, sun, clouds) on this layer that should color together.")]
        [SerializeField] private List<Image> targetImages = new List<Image>();

        [Header("Visual Properties")]
        [SerializeField] private Color targetColor = Color.white;
        [SerializeField] private Color grayscaleColor = new Color(0.7f, 0.7f, 0.7f, 1.0f);
        [SerializeField] private float colorTransitionDuration = 0.8f;

        [Header("Highlight Settings")]
        [SerializeField] private Image highlightOutlineRenderer;
        [SerializeField] private float pulseSpeed = 4f;
        [SerializeField] private float maxPulseAlpha = 0.8f;

        private bool isColored = false;
        private Coroutine pulseCoroutine;
        private Coroutine transitionCoroutine;

        public VIBGYORColor ColorType => colorType;
        public bool IsColored => isColored;

        private void Awake()
        {
            // Fallback: If no target images are explicitly assigned in the inspector,
            // automatically register the Image component on this GameObject
            if (targetImages.Count == 0)
            {
                Image mainImage = GetComponent<Image>();
                if (mainImage != null)
                {
                    targetImages.Add(mainImage);
                }
            }
            
            // Set all target visual layers to grayscale initially
            foreach (var img in targetImages)
            {
                if (img != null)
                {
                    img.color = grayscaleColor;
                }
            }

            if (highlightOutlineRenderer != null)
            {
                // Ensure highlight outline is invisible initially
                Color oColor = highlightOutlineRenderer.color;
                oColor.a = 0f;
                highlightOutlineRenderer.color = oColor;
            }
        }

        /// <summary>
        /// Instantly or smoothly transition the band and all mapped environment elements on its layer into their colored states.
        /// </summary>
        public void SetColored(bool colored)
        {
            if (isColored == colored) return;

            isColored = colored;
            
            // Stop any active color transition coroutines
            if (transitionCoroutine != null)
            {
                StopCoroutine(transitionCoroutine);
                transitionCoroutine = null;
            }

            Color destinationColor = isColored ? targetColor : grayscaleColor;

            if (gameObject.activeInHierarchy)
            {
                transitionCoroutine = StartCoroutine(TransitionColorCoroutine(destinationColor));
            }
            else
            {
                foreach (var img in targetImages)
                {
                    if (img != null)
                    {
                        img.color = destinationColor;
                    }
                }
            }

            // Always turn off highlight outlines once filled
            if (isColored)
            {
                StopHighlight();
            }
        }

        /// <summary>
        /// Starts the white pulsing outline/glow highlight.
        /// </summary>
        public void StartHighlight()
        {
            if (highlightOutlineRenderer == null || isColored) return;

            StopHighlight();
            pulseCoroutine = StartCoroutine(PulseCoroutine());
        }

        /// <summary>
        /// Stops the pulsing outline/glow highlight.
        /// </summary>
        public void StopHighlight()
        {
            if (pulseCoroutine != null)
            {
                StopCoroutine(pulseCoroutine);
                pulseCoroutine = null;
            }

            if (highlightOutlineRenderer != null)
            {
                Color c = highlightOutlineRenderer.color;
                c.a = 0f;
                highlightOutlineRenderer.color = c;
            }
        }

        private IEnumerator TransitionColorCoroutine(Color destinationColor)
        {
            int count = targetImages.Count;
            Color[] startColors = new Color[count];
            
            // Capture starting color of each image in the layer
            for (int i = 0; i < count; i++)
            {
                if (targetImages[i] != null)
                {
                    startColors[i] = targetImages[i].color;
                }
            }

            float elapsed = 0f;

            while (elapsed < colorTransitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / colorTransitionDuration;

                // Smoothly lerp all images in unison
                for (int i = 0; i < count; i++)
                {
                    if (targetImages[i] != null)
                    {
                        targetImages[i].color = Color.Lerp(startColors[i], destinationColor, t);
                    }
                }
                yield return null;
            }

            // Lock in final colors
            for (int i = 0; i < count; i++)
            {
                if (targetImages[i] != null)
                {
                    targetImages[i].color = destinationColor;
                }
            }
            
            transitionCoroutine = null;
        }

        private IEnumerator PulseCoroutine()
        {
            Color baseColor = highlightOutlineRenderer.color;
            
            while (true)
            {
                // Smooth sinusoidal alpha pulse
                float alpha = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f * maxPulseAlpha;
                baseColor.a = alpha;
                highlightOutlineRenderer.color = baseColor;
                yield return null;
            }
        }
    }
}

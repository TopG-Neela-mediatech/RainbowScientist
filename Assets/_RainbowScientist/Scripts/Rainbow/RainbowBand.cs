using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using RainbowScientist.Core;

namespace RainbowScientist.Rainbow
{
    /// <summary>
    /// Represents an individual band of the UI VIBGYOR rainbow.
    /// Handles coloring states by setting the alpha of UI Image components in unison,
    /// and manages outline glows.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class RainbowBand : MonoBehaviour
    {
        [Header("Band Identity")]
        [SerializeField] private VIBGYORColor colorType = VIBGYORColor.None;

        [Header("Target Visual Elements")]
        [Tooltip("Add the band image and any associated environment images (like grass, sun, clouds) on this layer that should color together.")]
        [SerializeField] private List<Image> targetImages = new List<Image>();

        [Header("Highlight Settings")]
        [SerializeField] private Image highlightOutlineRenderer;
        [SerializeField] private float pulseSpeed = 4f;
        [SerializeField] private float maxPulseAlpha = 0.8f;

        private bool isColored = false;
        private Coroutine pulseCoroutine;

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
            
            // Set all target visual layers to transparent initially (Grayscale background shows underneath)
            foreach (var img in targetImages)
            {
                if (img != null)
                {
                    Color c = img.color;
                    c.a = 0f;
                    img.color = c;
                }
            }
            Debug.Log($"[RainbowBand-{colorType}] Initialized. Mapped target images count: {targetImages.Count}. Set alpha to 0 to show grayscale.");

            if (highlightOutlineRenderer != null)
            {
                Color c = highlightOutlineRenderer.color;
                c.a = 0f;
                highlightOutlineRenderer.color = c;
            }
        }

        private Coroutine fadeCoroutine;
        private Coroutine outlineFadeCoroutine;

        /// <summary>
        /// Instantly changes target UI images' alpha to reveal/hide the colorful layer.
        /// </summary>
        public void SetColored(bool colored)
        {
            if (isColored == colored) return;

            isColored = colored;
            Debug.Log($"[RainbowBand-{colorType}] Setting colored: {isColored} (Setting target alpha to {(isColored ? 1f : 0f)})");

            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
                fadeCoroutine = null;
            }

            // Set alpha on target image renderers
            foreach (var img in targetImages)
            {
                if (img != null)
                {
                    Color c = img.color;
                    c.a = isColored ? 1f : 0f;
                    img.color = c;
                }
            }

            // Always turn off highlight outlines once filled
            if (isColored)
            {
                StopHighlight();
            }
        }

        /// <summary>
        /// Smoothly fades the target images' alpha to 1.0f.
        /// </summary>
        public void FadeIn(float duration)
        {
            if (isColored) return;

            isColored = true;
            Debug.Log($"[RainbowBand-{colorType}] Setting colored: True (Fading target alpha to 1.0f over {duration}s)");

            StopHighlight();

            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            fadeCoroutine = StartCoroutine(FadeInCoroutine(duration));
        }

        private IEnumerator FadeInCoroutine(float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Clamp01(elapsed / duration);
                foreach (var img in targetImages)
                {
                    if (img != null)
                    {
                        Color c = img.color;
                        c.a = alpha;
                        img.color = c;
                    }
                }
                yield return null;
            }

            foreach (var img in targetImages)
            {
                if (img != null)
                {
                    Color c = img.color;
                    c.a = 1f;
                    img.color = c;
                }
            }
            fadeCoroutine = null;
        }

        /// <summary>
        /// Smoothly fades the outline renderer's alpha to maxPulseAlpha.
        /// </summary>
        public void FadeInOutline(float duration)
        {
            if (isColored) return;

            Debug.Log($"[RainbowBand-{colorType}] Fading outline alpha to {maxPulseAlpha} over {duration}s");

            StopCoroutines();

            outlineFadeCoroutine = StartCoroutine(FadeOutlineCoroutine(maxPulseAlpha, duration));
        }

        /// <summary>
        /// Smoothly fades the outline renderer's alpha to 0.0f.
        /// </summary>
        public void FadeOutOutline(float duration)
        {
            Debug.Log($"[RainbowBand-{colorType}] Fading outline alpha to 0.0f over {duration}s");

            StopCoroutines();

            outlineFadeCoroutine = StartCoroutine(FadeOutlineCoroutine(0f, duration));
        }

        private IEnumerator FadeOutlineCoroutine(float targetAlpha, float duration)
        {
            if (highlightOutlineRenderer == null)
            {
                outlineFadeCoroutine = null;
                yield break;
            }

            Color baseColor = highlightOutlineRenderer.color;
            float startAlpha = baseColor.a;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                baseColor.a = Mathf.Lerp(startAlpha, targetAlpha, t);
                highlightOutlineRenderer.color = baseColor;
                yield return null;
            }

            baseColor.a = targetAlpha;
            highlightOutlineRenderer.color = baseColor;
            outlineFadeCoroutine = null;
        }

        /// <summary>
        /// Starts the white pulsing outline/glow highlight.
        /// </summary>
        public void StartHighlight()
        {
            if (isColored) return;

            // Don't restart the highlight if it's already running
            if (pulseCoroutine != null) return;

            Debug.Log($"[RainbowBand-{colorType}] StartHighlight outline pulse guide.");

            pulseCoroutine = StartCoroutine(PulseCoroutine());
        }

        private void StopCoroutines()
        {
            if (pulseCoroutine != null)
            {
                StopCoroutine(pulseCoroutine);
                pulseCoroutine = null;
            }
            if (outlineFadeCoroutine != null)
            {
                StopCoroutine(outlineFadeCoroutine);
                outlineFadeCoroutine = null;
            }
        }

        /// <summary>
        /// Stops the pulsing outline/glow highlight and restores original state.
        /// </summary>
        public void StopHighlight()
        {
            StopCoroutines();

            Debug.Log($"[RainbowBand-{colorType}] StopHighlight setting alpha to 0.");

            if (highlightOutlineRenderer != null)
            {
                Color c = highlightOutlineRenderer.color;
                c.a = 0f;
                highlightOutlineRenderer.color = c;
            }
        }

        private IEnumerator PulseCoroutine()
        {
            Color baseColor = highlightOutlineRenderer != null ? highlightOutlineRenderer.color : Color.white;
            
            while (true)
            {
                float wave = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;

                // Smooth sinusoidal alpha pulse (for outline glow overlay)
                if (highlightOutlineRenderer != null)
                {
                    baseColor.a = wave * maxPulseAlpha;
                    highlightOutlineRenderer.color = baseColor;
                }

                yield return null;
            }
        }
    }
}

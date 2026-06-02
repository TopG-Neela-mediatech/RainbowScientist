using UnityEngine;

namespace RainbowScientist.UI
{
    /// <summary>
    /// Adjusts RectTransform margins dynamically based on whether the device is a phone or a tablet.
    /// Primarily used for adjusting Left/Right margins under stretch-stretch anchors to optimize
    /// game viewport aspect ratios across devices.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class UIResolutionAdjuster : MonoBehaviour
    {
        [Header("Target Element")]
        [SerializeField] private RectTransform targetRect;

        [Header("Margin Adjustments (Stretch-Stretch)")]
        [SerializeField] private bool adjustMargins = true;
        [SerializeField] private float phoneLeft = 0f;
        [SerializeField] private float phoneRight = 0f;
        [SerializeField] private float tabletLeft = -150f;
        [SerializeField] private float tabletRight = -150f;

        [Header("Size Adjustments (Optional)")]
        [SerializeField] private bool adjustHeight = false;
        [SerializeField] private float phoneHeight = 300f;
        [SerializeField] private float tabletHeight = 450f;

        [Header("Width Adjustments (Optional)")]
        [SerializeField] private bool adjustWidth = false;
        [SerializeField] private float phoneWidth = 600f;
        [SerializeField] private float tabletWidth = 800f;

        private void OnEnable()
        {
            if (targetRect == null)
            {
                targetRect = GetComponent<RectTransform>();
            }

            ApplySize();
        }

        /// <summary>
        /// Applies target dimensions and margins to the RectTransform based on device classification.
        /// </summary>
        public void ApplySize()
        {
            if (targetRect == null)
            {
                Debug.LogWarning("[UIResolutionAdjuster] TargetRect is not assigned!");
                return;
            }

            bool isTablet = IsTablet();
            Debug.Log($"[UIResolutionAdjuster] Device classified as Tablet: {isTablet}");

            if (adjustMargins)
            {
                float leftValue = isTablet ? tabletLeft : phoneLeft;
                float rightValue = isTablet ? tabletRight : phoneRight;

                // In Unity RectTransform with horizontal stretch anchors:
                // offsetMin.x represents Left margin
                // offsetMax.x represents -Right margin
                targetRect.offsetMin = new Vector2(leftValue, targetRect.offsetMin.y);
                targetRect.offsetMax = new Vector2(-rightValue, targetRect.offsetMax.y);
            }

            if (adjustHeight)
            {
                float targetHeight = isTablet ? tabletHeight : phoneHeight;
                targetRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, targetHeight);
            }

            if (adjustWidth)
            {
                float targetWidth = isTablet ? tabletWidth : phoneWidth;
                targetRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
            }
        }

        /// <summary>
        /// Classifies the active device as a tablet or a phone using physical screen diagonal,
        /// aspect ratio thresholds, and platform-specific checks.
        /// </summary>
        public static bool IsTablet()
        {
            #if UNITY_IOS && !UNITY_EDITOR
            // Direct iOS model check is 100% reliable for iPads
            if (SystemInfo.deviceModel.Contains("iPad"))
            {
                return true;
            }
            #endif

            // Stage 1: Physical screen diagonal calculation in inches (Tablet if >= 6.8 inches)
            if (Screen.dpi > 0)
            {
                float wInches = Screen.width / Screen.dpi;
                float hInches = Screen.height / Screen.dpi;
                float diagonalInches = Mathf.Sqrt(wInches * wInches + hInches * hInches);

                Debug.Log($"[UIResolutionAdjuster] Physical Screen Diagonal: {diagonalInches:F2} inches");

                if (diagonalInches >= 6.8f)
                {
                    return true;
                }
            }

            // Stage 2: Aspect Ratio & Minimum Resolution Fallback
            // Tablets typically have square-ish ratios (closer to 4:3 [1.33] or 16:10 [1.60]),
            // whereas modern phones are significantly taller/wider (16:9 [1.77], 19.5:9 [2.16], etc.).
            float width = Screen.width;
            float height = Screen.height;
            float aspectRatio = Mathf.Max(width, height) / Mathf.Min(width, height);
            int minSide = Mathf.Min((int)width, (int)height);

            Debug.Log($"[UIResolutionAdjuster] Aspect Ratio: {aspectRatio:F2}, Min Screen Side: {minSide}px");

            // Aspect ratio < 1.65f separates tablets (like iPads and Galaxy Tabs) from tall phones
            if (aspectRatio < 1.65f && minSide >= 768)
            {
                return true;
            }

            return false;
        }
    }
}

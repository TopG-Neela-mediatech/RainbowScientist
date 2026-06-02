using UnityEngine;
using UnityEngine.EventSystems;

namespace RainbowScientist.Core
{
    using RainbowScientist.Rainbow;
    using RainbowScientist.UI;
    using RainbowScientist.Mixing;

    /// <summary>
    /// Handles player mouse/touch click events inside Canvas Space.
    /// Implements IPointerClickHandler to natively capture taps anywhere inside the play area
    /// without relying on 2D physics colliders, rigidbodies, or manual raycast loops.
    /// </summary>
    public class InteractionHandler : MonoBehaviour, IPointerClickHandler
    {
        public static InteractionHandler Instance { get; private set; }

        [Header("Rainbow Setup")]
        [SerializeField] private RainbowController rainbowController;

        [Header("Effects")]
        [SerializeField] private ParticleSystem splashParticlesPrefab;

        private Camera mainCamera;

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
            mainCamera = Camera.main;
            
            if (rainbowController == null)
            {
                rainbowController = FindObjectOfType<RainbowController>();
            }
        }

        /// <summary>
        /// Natively triggered by Unity's EventSystem when the player taps inside the transparent Play Area Image.
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            // Capture click position in screen coordinates
            Vector2 clickScreenPosition = eventData.position;

            // Convert to World coordinates for particle system placement
            Vector3 clickWorldPosition = Vector3.zero;
            if (mainCamera != null)
            {
                // Push forward slightly past the camera clipping plane so it renders on top
                clickWorldPosition = mainCamera.ScreenToWorldPoint(new Vector3(clickScreenPosition.x, clickScreenPosition.y, 5f));
            }
            else
            {
                clickWorldPosition = clickScreenPosition;
            }

            HandlePlayAreaClick(clickWorldPosition);
        }

        private void HandlePlayAreaClick(Vector3 clickWorldPosition)
        {
            GameState state = GameManager.Instance.CurrentState;
            VIBGYORColor colorToPaint = VIBGYORColor.None;

            if (state == GameState.PrimaryColoring)
            {
                // Must paint using the active selection on the Color Panel
                colorToPaint = ColorPanelController.Instance.ActiveSingleSelection;
            }
            else if (state == GameState.SecondaryMixing)
            {
                // Must paint using the mixed color ready in the Mixing Bucket
                colorToPaint = MixingBucketController.Instance.CurrentMixedColor;
            }

            if (colorToPaint == VIBGYORColor.None)
            {
                Debug.Log("[InteractionHandler] No color active to paint with. Click ignored.");
                return;
            }

            // Attempt to color the corresponding band (handles sequential color validation internally)
            bool success = rainbowController.TryColorBand(colorToPaint);
            
            if (success)
            {
                // Trigger dynamic splash particles at the tap position
                SpawnSplashParticles(clickWorldPosition, colorToPaint);

                // Under sequential mixing rules, if we painted a secondary color, unlock it on the panel for tertiary mixing!
                if (state == GameState.SecondaryMixing)
                {
                    bool isSecondary = colorToPaint == VIBGYORColor.Orange || 
                                       colorToPaint == VIBGYORColor.Green || 
                                       colorToPaint == VIBGYORColor.Violet;
                    
                    if (isSecondary)
                    {
                        ColorPanelController.Instance.UnlockColor(colorToPaint);
                    }
                }
            }
            else
            {
                Debug.Log($"[InteractionHandler] Band for color {colorToPaint} is either already colored or not ready.");
            }
        }

        private void SpawnSplashParticles(Vector3 pos, VIBGYORColor color)
        {
            if (splashParticlesPrefab == null) return;

            ParticleSystem ps = Instantiate(splashParticlesPrefab, pos, Quaternion.identity);
            
            // Apply custom palette color to particles
            var mainModule = ps.main;
            mainModule.startColor = GetParticleColor(color);

            Destroy(ps.gameObject, ps.main.duration + 0.5f);
        }

        private Color GetParticleColor(VIBGYORColor color)
        {
            switch (color)
            {
                case VIBGYORColor.Red:    return new Color(1.0f, 0.31f, 0.31f); // Sunset Coral Red
                case VIBGYORColor.Orange: return new Color(1.0f, 0.47f, 0.0f);  // Sunset Coral Mandarin
                case VIBGYORColor.Yellow: return new Color(0.98f, 0.83f, 0.14f); // Sunny Gold Yellow
                case VIBGYORColor.Green:  return new Color(0.12f, 0.8f, 0.44f);  // Meadow Mint Green
                case VIBGYORColor.Blue:   return new Color(0.0f, 0.45f, 1.0f);   // Ocean Azure Blue
                case VIBGYORColor.Indigo: return new Color(0.16f, 0.03f, 0.27f);  // Twilight Sky Indigo
                case VIBGYORColor.Violet: return new Color(0.69f, 0.4f, 0.7f);   // Neon Plum Violet
                default: return Color.white;
            }
        }
    }
}

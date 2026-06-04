using System;
using UnityEngine;

namespace RainbowScientist.Core
{
    /// <summary>
    /// Coordinates the overall game flow, state machine, and phase transitions.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("State Settings")]
        [SerializeField] private GameState initialState = GameState.Intro;
        
        private GameState currentState = (GameState)(-1);

        /// <summary>
        /// Gets the currently active state of the game.
        /// </summary>
        public GameState CurrentState => currentState;

        /// <summary>
        /// Triggered when the game transitions to a new state.
        /// Passes (oldState, newState).
        /// </summary>
        public static event Action<GameState, GameState> OnStateChanged;

        private void Awake()
        {
            // Singleton initialization
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Debug.Log("[GameManager] Instance initialized successfully.");
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            Debug.Log($"[GameManager] Start. Initializing game state to: {initialState}");
            // Initialize the game loop state
            TransitionTo(initialState);
        }

        /// <summary>
        /// Safely transitions the game flow to a new state and alerts all listeners.
        /// </summary>
        /// <param name="newState">The state to transition to.</param>
        public void TransitionTo(GameState newState)
        {
            if (currentState == newState)
            {
                Debug.Log($"[GameManager] Already in state: {newState}. Transition ignored.");
                return;
            }

            GameState oldState = currentState;
            currentState = newState;

            Debug.Log($"[GameManager] ===== STATE TRANSITION: {oldState} -> {newState} =====");

            // Notify listeners of the state transition
            OnStateChanged?.Invoke(oldState, newState);

            // Automatically transition from Intro to InfoGuide after a simulated camera zoom-out delay
            if (newState == GameState.Intro)
            {
                CancelInvoke(nameof(TransitionToInfoGuide));
                Invoke(nameof(TransitionToInfoGuide), 1.5f);
            }
        }

        private void TransitionToInfoGuide()
        {
            Debug.Log("[GameManager] Intro zoom simulated completion. Advancing automatically to InfoGuide.");
            TransitionTo(GameState.InfoGuide);
        }
    }
}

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
        
        private GameState currentState = GameState.Intro;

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
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            // Initialize the game loop state
            TransitionTo(initialState);
        }

        /// <summary>
        /// Safely transitions the game flow to a new state and alerts all listeners.
        /// </summary>
        /// <param name="newState">The state to transition to.</param>
        public void TransitionTo(GameState newState)
        {
            if (currentState == newState) return;

            GameState oldState = currentState;
            currentState = newState;

            Debug.Log($"[GameManager] Transitioning state: {oldState} -> {newState}");

            // Notify listeners of the state transition
            OnStateChanged?.Invoke(oldState, newState);
        }
    }
}

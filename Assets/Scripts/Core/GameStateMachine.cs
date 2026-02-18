using System;
using System.Collections.Generic;
using UnityEngine;

namespace Formula1.Core
{
    /// <summary>
    /// Máquina de estados del juego. Un único punto de verdad para el estado actual.
    /// Los handlers se registran y se invoca Enter/Tick/Exit según corresponda.
    /// </summary>
    public class GameStateMachine : MonoBehaviour
    {
        public static GameStateMachine Instance { get; private set; }

        [SerializeField] private bool persistAcrossScenes = true;

        private readonly Dictionary<GameState, IGameStateHandler> _handlers = new Dictionary<GameState, IGameStateHandler>();
        private IGameStateHandler _current;
        private GameState _currentState = GameState.None;

        public GameState CurrentState => _currentState;
        public event Action<GameState, GameState> OnStateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (persistAcrossScenes)
                DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void Register(IGameStateHandler handler)
        {
            if (handler == null) return;
            _handlers[handler.State] = handler;
        }

        public void TransitionTo(GameState newState)
        {
            if (!_handlers.TryGetValue(newState, out var next))
            {
                Debug.LogWarning($"[GameStateMachine] No handler for state {newState}");
                return;
            }

            var previous = _currentState;
            _current?.Exit();
            _current = next;
            _currentState = newState;
            _current.Enter();
            OnStateChanged?.Invoke(previous, _currentState);
        }

        private void Update()
        {
            _current?.Tick(Time.deltaTime);
        }
    }
}

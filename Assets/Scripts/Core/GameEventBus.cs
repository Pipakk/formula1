using System;
using UnityEngine;

namespace Formula1.Core
{
    /// <summary>
    /// Bus de eventos global para desacoplar gameplay, UI y audio.
    /// Evita referencias cruzadas entre capas.
    /// </summary>
    public static class GameEventBus
    {
        // --- Game flow
        public static event Action OnGameBootFinished;
        public static event Action OnMainMenuRequested;
        public static event Action OnLoadingStarted;
        public static event Action OnLoadingFinished;
        public static event Action OnCountdownStarted;
        public static event Action<int> OnCountdownTick;
        public static event Action OnCountdownFinished;
        public static event Action OnRacingStarted;
        public static event Action OnRacingFinished;
        public static event Action OnResultsRequested;
        public static event Action OnRestartRequested;
        public static event Action OnExitRequested;

        // --- Race (se rellenará en M3/M4)
        public static event Action<int, int> OnLapCompleted;
        public static event Action<int, float> OnSectorCompleted;
        public static event Action<int, int, int> OnPositionChanged;

        public static void RaiseBootFinished() => OnGameBootFinished?.Invoke();
        public static void RaiseMainMenuRequested() => OnMainMenuRequested?.Invoke();
        public static void RaiseLoadingStarted() => OnLoadingStarted?.Invoke();
        public static void RaiseLoadingFinished() => OnLoadingFinished?.Invoke();
        public static void RaiseCountdownStarted() => OnCountdownStarted?.Invoke();
        public static void RaiseCountdownTick(int second) => OnCountdownTick?.Invoke(second);
        public static void RaiseCountdownFinished() => OnCountdownFinished?.Invoke();
        public static void RaiseRacingStarted() => OnRacingStarted?.Invoke();
        public static void RaiseRacingFinished() => OnRacingFinished?.Invoke();
        public static void RaiseResultsRequested() => OnResultsRequested?.Invoke();
        public static void RaiseRestartRequested() => OnRestartRequested?.Invoke();
        public static void RaiseExitRequested() => OnExitRequested?.Invoke();
        public static void RaiseLapCompleted(int racerId, int lap) => OnLapCompleted?.Invoke(racerId, lap);
        public static void RaiseSectorCompleted(int racerId, float sectorTime) => OnSectorCompleted?.Invoke(racerId, sectorTime);
        public static void RaisePositionChanged(int racerId, int oldPos, int newPos) => OnPositionChanged?.Invoke(racerId, oldPos, newPos);

        /// <summary>
        /// Limpia todos los suscriptores. Llamar al cambiar de escena si se usa DontDestroyOnLoad.
        /// </summary>
        public static void ClearAll()
        {
            OnGameBootFinished = null;
            OnMainMenuRequested = null;
            OnLoadingStarted = null;
            OnLoadingFinished = null;
            OnCountdownStarted = null;
            OnCountdownTick = null;
            OnCountdownFinished = null;
            OnRacingStarted = null;
            OnRacingFinished = null;
            OnResultsRequested = null;
            OnRestartRequested = null;
            OnExitRequested = null;
            OnLapCompleted = null;
            OnSectorCompleted = null;
            OnPositionChanged = null;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using Formula1.Core;
using Formula1.Track;

namespace Formula1.Race
{
    /// <summary>
    /// Gestiona la carrera: checkpoints, vueltas, tiempos por vuelta y por sector, mejor vuelta, clasificación.
    /// Anti-cut: solo se avanza si se pasan los checkpoints en orden.
    /// Al completar el jugador las vueltas totales se pide transición a Results.
    /// </summary>
    public class RaceManager : MonoBehaviour
    {
        public static RaceManager Instance { get; private set; }

        [Header("Track")]
        [SerializeField] private TrackDefinition trackDefinition;
        [SerializeField] private int totalCheckpoints = 16;

        [Header("Race")]
        [SerializeField] private int playerRacerId = 0;

        private readonly Dictionary<int, RacerState> _racers = new Dictionary<int, RacerState>();
        private int _nextRacerId = 1;
        private bool _raceFinished;

        public int TotalLaps => trackDefinition != null ? trackDefinition.TotalLaps : 3;
        public int TotalCheckpoints => totalCheckpoints;
        public int PlayerRacerId => playerRacerId;
        public bool RaceFinished => _raceFinished;

        public void SetTrack(TrackDefinition track, int checkpoints)
        {
            trackDefinition = track;
            totalCheckpoints = Mathf.Max(1, checkpoints);
        }

        public event Action<int, int> OnLapCompleted;
        public event Action<int, int, float> OnSectorCompleted;
        public event Action<int, int, int> OnPositionChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (trackDefinition == null)
                trackDefinition = FindFirstObjectByType<TrackDefinition>();
        }

        private void Start()
        {
            UpdateStandings();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        /// <summary>
        /// Registra un corredor. Devuelve el racerId asignado.
        /// </summary>
        public int RegisterRacer(RacerIdentity identity)
        {
            int id = identity.RacerId >= 0 ? identity.RacerId : _nextRacerId++;
            if (identity.RacerId < 0)
                identity.SetRacerId(id);
            _racers[id] = new RacerState(id, totalCheckpoints);
            return id;
        }

        public void OnCheckpointPassed(int racerId, int checkpointIndex, int completingSector)
        {
            if (!_racers.TryGetValue(racerId, out var state)) return;
            if (_raceFinished && state.Finished) return;

            // Anti-cut: solo aceptamos si es el siguiente checkpoint esperado
            int expected = state.NextCheckpointIndex;
            if (checkpointIndex != expected)
                return;

            float now = Time.time;

            // Tiempo de sector
            if (completingSector >= 0 && completingSector < 3)
            {
                float sectorTime = now - state.SectorStartTime;
                state.LastSectorTimes[completingSector] = sectorTime;
                if (sectorTime > 0.001f && (!state.InvalidLap || completingSector == 0))
                {
                    if (state.BestSectorTimes[completingSector] <= 0f || sectorTime < state.BestSectorTimes[completingSector])
                        state.BestSectorTimes[completingSector] = sectorTime;
                }
                state.SectorStartTime = now;
                OnSectorCompleted?.Invoke(racerId, completingSector, sectorTime);
                GameEventBus.RaiseSectorCompleted(racerId, sectorTime);
            }

            state.NextCheckpointIndex = (checkpointIndex + 1) % totalCheckpoints;

            // Vuelta completada (cruce de línea = checkpoint 0)
            if (checkpointIndex == 0 && state.CurrentLap > 0)
            {
                float lapTime = now - state.LapStartTime;
                state.LastLapTime = lapTime;
                if (!state.InvalidLap && lapTime > 0.001f)
                {
                    if (state.BestLapTime <= 0f || lapTime < state.BestLapTime)
                        state.BestLapTime = lapTime;
                }
                state.InvalidLap = false;
                state.CurrentLap++;
                state.LapStartTime = now;

                OnLapCompleted?.Invoke(racerId, state.CurrentLap);
                GameEventBus.RaiseLapCompleted(racerId, state.CurrentLap);

                if (state.CurrentLap >= TotalLaps)
                {
                    state.Finished = true;
                    if (racerId == playerRacerId)
                    {
                        _raceFinished = true;
                        GameEventBus.RaiseRacingFinished();
                        GameEventBus.RaiseResultsRequested();
                        if (Core.GameStateMachine.Instance != null)
                            Core.GameStateMachine.Instance.TransitionTo(Core.GameState.Results);
                    }
                }
            }

            if (checkpointIndex == 0 && state.CurrentLap == 0)
                state.LapStartTime = now;

            UpdateStandings();
        }

        /// <summary>
        /// Marca vuelta inválida (p. ej. por salir de pista). Se puede llamar desde un trigger "off track".
        /// </summary>
        public void SetInvalidLap(int racerId)
        {
            if (_racers.TryGetValue(racerId, out var state))
                state.InvalidLap = true;
        }

        public int GetPosition(int racerId)
        {
            var list = GetStandings();
            for (int i = 0; i < list.Count; i++)
                if (list[i] == racerId) return i + 1;
            return 0;
        }

        public int GetCurrentLap(int racerId)
        {
            return _racers.TryGetValue(racerId, out var s) ? s.CurrentLap : 0;
        }

        public float GetLastLapTime(int racerId)
        {
            return _racers.TryGetValue(racerId, out var s) ? s.LastLapTime : -1f;
        }

        public float GetBestLapTime(int racerId)
        {
            return _racers.TryGetValue(racerId, out var s) ? s.BestLapTime : -1f;
        }

        public float GetCurrentLapElapsed(int racerId)
        {
            if (!_racers.TryGetValue(racerId, out var s)) return 0f;
            return Time.time - s.LapStartTime;
        }

        public float GetSectorTime(int racerId, int sectorIndex)
        {
            if (!_racers.TryGetValue(racerId, out var s) || sectorIndex < 0 || sectorIndex > 2) return -1f;
            return s.LastSectorTimes[sectorIndex];
        }

        public float GetBestSectorTime(int racerId, int sectorIndex)
        {
            if (!_racers.TryGetValue(racerId, out var s) || sectorIndex < 0 || sectorIndex > 2) return -1f;
            return s.BestSectorTimes[sectorIndex];
        }

        public bool IsInvalidLap(int racerId)
        {
            return _racers.TryGetValue(racerId, out var s) && s.InvalidLap;
        }

        public List<int> GetStandings()
        {
            var list = new List<int>(_racers.Keys);
            list.Sort((a, b) =>
            {
                var sa = _racers[a];
                var sb = _racers[b];
                if (sa.Finished != sb.Finished) return sa.Finished ? -1 : 1;
                if (sa.CurrentLap != sb.CurrentLap) return sb.CurrentLap.CompareTo(sa.CurrentLap);
                if (sa.NextCheckpointIndex != sb.NextCheckpointIndex) return sb.NextCheckpointIndex.CompareTo(sa.NextCheckpointIndex);
                return 0;
            });
            return list;
        }

        private void UpdateStandings()
        {
            var list = GetStandings();
            for (int i = 0; i < list.Count; i++)
            {
                int racerId = list[i];
                int newPos = i + 1;
                if (_racers.TryGetValue(racerId, out var s) && s.LastKnownPosition != newPos)
                {
                    int oldPos = s.LastKnownPosition;
                    s.LastKnownPosition = newPos;
                    if (oldPos > 0)
                    {
                        OnPositionChanged?.Invoke(racerId, oldPos, newPos);
                        GameEventBus.RaisePositionChanged(racerId, oldPos, newPos);
                    }
                }
            }
        }

        private class RacerState
        {
            public int RacerId;
            public int NextCheckpointIndex;
            public int CurrentLap;
            public float LapStartTime;
            public float LastLapTime;
            public float BestLapTime;
            public float SectorStartTime;
            public readonly float[] LastSectorTimes = new float[3];
            public readonly float[] BestSectorTimes = new float[3];
            public bool InvalidLap;
            public bool Finished;
            public int LastKnownPosition;

            public RacerState(int racerId, int totalCheckpoints)
            {
                RacerId = racerId;
                NextCheckpointIndex = 0;
                CurrentLap = 0;
                LapStartTime = Time.time;
                SectorStartTime = Time.time;
            }
        }
    }
}

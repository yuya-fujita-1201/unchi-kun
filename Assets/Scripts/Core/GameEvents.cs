using System;

namespace Unchikun.Core
{
    public static class GameEvents
    {
        public static event Action<int> ScoreChanged;
        public static event Action<int> LivesChanged;
        public static event Action<int> TPChanged;
        public static event Action<int> TimeChanged;
        public static event Action<float> ShieldChanged;
        public static event Action GoalReached;
        public static event Action PlayerDied;

        public static void RaiseScore(int v) => ScoreChanged?.Invoke(v);
        public static void RaiseLives(int v) => LivesChanged?.Invoke(v);
        public static void RaiseTP(int v) => TPChanged?.Invoke(v);
        public static void RaiseTime(int v) => TimeChanged?.Invoke(v);
        public static void RaiseShield(float v) => ShieldChanged?.Invoke(v);
        public static void RaiseGoal() => GoalReached?.Invoke();
        public static void RaiseDied() => PlayerDied?.Invoke();

        public static void ClearAll()
        {
            ScoreChanged = null;
            LivesChanged = null;
            TPChanged = null;
            TimeChanged = null;
            ShieldChanged = null;
            GoalReached = null;
            PlayerDied = null;
        }
    }
}

using UnityEngine;

namespace Unchikun.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public int Score { get; private set; }
        public int Lives { get; private set; } = GameConfig.StartLives;
        public int TPCount { get; private set; }
        public int TimeRemaining { get; private set; } = GameConfig.StartTime;
        public float ShieldRemaining { get; private set; }
        public bool IsGameActive { get; private set; }

        private float _timeTicker;
        private float _shieldTicker;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void ResetRun()
        {
            Score = 0;
            Lives = GameConfig.StartLives;
            TPCount = 0;
            TimeRemaining = GameConfig.StartTime;
            ShieldRemaining = 0f;
            _timeTicker = 0f;
            GameEvents.RaiseScore(Score);
            GameEvents.RaiseLives(Lives);
            GameEvents.RaiseTP(TPCount);
            GameEvents.RaiseTime(TimeRemaining);
            GameEvents.RaiseShield(ShieldRemaining);
        }

        public void StartGame()
        {
            ResetRun();
            IsGameActive = true;
        }

        public void StopGame()
        {
            IsGameActive = false;
        }

        public void AddScore(int points)
        {
            Score += points;
            GameEvents.RaiseScore(Score);
        }

        public void AddTP(int amount = 1)
        {
            TPCount += amount;
            GameEvents.RaiseTP(TPCount);
        }

        public bool ApplyDamage()
        {
            if (ShieldRemaining > 0f)
            {
                ShieldRemaining = 0f;
                GameEvents.RaiseShield(0f);
                return false;
            }
            Lives = Mathf.Max(0, Lives - 1);
            GameEvents.RaiseLives(Lives);
            if (Lives <= 0)
            {
                IsGameActive = false;
                GameEvents.RaiseDied();
            }
            return true;
        }

        public void ApplyShield(float seconds)
        {
            ShieldRemaining = Mathf.Max(ShieldRemaining, seconds);
            GameEvents.RaiseShield(ShieldRemaining);
        }

        public void Goal()
        {
            if (!IsGameActive) return;
            IsGameActive = false;
            int bonus = TimeRemaining * GameConfig.ScoreTimeBonus;
            AddScore(bonus);
            GameEvents.RaiseGoal();
        }

        private void Update()
        {
            if (!IsGameActive) return;

            _timeTicker += Time.deltaTime;
            if (_timeTicker >= 1f)
            {
                _timeTicker -= 1f;
                TimeRemaining = Mathf.Max(0, TimeRemaining - 1);
                GameEvents.RaiseTime(TimeRemaining);
                if (TimeRemaining <= 0)
                {
                    IsGameActive = false;
                    GameEvents.RaiseDied();
                }
            }

            if (ShieldRemaining > 0f)
            {
                ShieldRemaining = Mathf.Max(0f, ShieldRemaining - Time.deltaTime);
                GameEvents.RaiseShield(ShieldRemaining);
            }
        }
    }
}

using System;
using Microsoft.Xna.Framework;
using FiveGuysFixed.GameStates;

namespace FiveGuysFixed.Config
{
    public enum GameDifficulty
    {
        Easy,
        Hard,
        Hell
    }

    public class DifficultyManager
    {
        private static DifficultyManager instance;

        public static DifficultyManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new DifficultyManager();
                return instance;
            }
        }

        public GameDifficulty CurrentDifficulty { get; private set; } = GameDifficulty.Easy;

        private DifficultyManager() { }

        public void SetDifficulty(GameDifficulty difficulty)
        {
            CurrentDifficulty = difficulty;
            // Hell mode plays in the dark; enemies become Aquamentus in RoomManager.SwitchRoom
            GameState.darkMode = difficulty == GameDifficulty.Hell;
        }

        public float GetEnemySpeedMultiplier()
        {
            switch (CurrentDifficulty)
            {
                case GameDifficulty.Easy:
                    return 0.7f;
                case GameDifficulty.Hard:
                    return 1.3f;
                case GameDifficulty.Hell:
                    return 1.5f;
                default:
                    return 1.0f;
            }
        }

        public bool ShouldEnemiesTrackPlayer()
        {
            return CurrentDifficulty != GameDifficulty.Easy;
        }
    }
}
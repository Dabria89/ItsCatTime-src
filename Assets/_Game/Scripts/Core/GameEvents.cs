using System;
using ItsCatTime.Data;
using ItsCatTime.Enemies;
using ItsCatTime.Towers;

namespace ItsCatTime.Core
{
    public static class GameEvents
    {
        public static Action<GameState> StateChanged;
        public static Action<int> PointsChanged;
        public static Action<int> LivesChanged;
        public static Action<int, int> WaveStarted;
        public static Action<int, int> WaveCleared;
        public static Action<float> SpeedChanged;
        public static Action<Enemy, int> EnemyKilled;
        public static Action<Enemy> EnemyLeaked;
        public static Action<Tower> TowerPlaced;
        public static Action<Tower> TowerUpgraded;
        public static Action<Tower, int> TowerSold;
        public static Action<Tower> TowerSelected;
        public static Action TowerDeselected;
        public static Action<TowerDefinition> PlacementChanged;
        public static Action<string> Notice;
        public static Action<EnemyDefinition> BossIncoming;

        public static void Clear()
        {
            StateChanged = null;
            PointsChanged = null;
            LivesChanged = null;
            WaveStarted = null;
            WaveCleared = null;
            SpeedChanged = null;
            EnemyKilled = null;
            EnemyLeaked = null;
            TowerPlaced = null;
            TowerUpgraded = null;
            TowerSold = null;
            TowerSelected = null;
            TowerDeselected = null;
            PlacementChanged = null;
            Notice = null;
            BossIncoming = null;
        }
    }
}
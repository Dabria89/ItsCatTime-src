using UnityEngine;

namespace ItsCatTime.Core
{
    public class Economy : MonoBehaviour
    {
        [SerializeField] int startingPoints = 160;

        public int Points { get; private set; }
        public int TotalEarned { get; private set; }

        void Awake() => Points = startingPoints;

        void Start() => GameEvents.PointsChanged?.Invoke(Points);

        public bool CanAfford(int cost) => Points >= cost;

        public bool TrySpend(int cost)
        {
            if (!CanAfford(cost)) return false;
            Points -= cost;
            GameEvents.PointsChanged?.Invoke(Points);
            return true;
        }

        public void AddPoints(int amount)
        {
            if (amount <= 0) return;
            Points += amount;
            TotalEarned += amount;
            GameEvents.PointsChanged?.Invoke(Points);
        }
    }
}
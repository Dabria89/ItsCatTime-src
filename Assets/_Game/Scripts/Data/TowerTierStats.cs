using System;

namespace ItsCatTime.Data
{
    [Serializable]
    public struct TowerTierStats
    {
        public int upgradeCost;
        public float damage;
        public float range;
        public float fireRate;
        public float extra;
    }
}
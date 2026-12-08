using System;
using UnityEngine;

namespace ItsCatTime.Data
{
    [Serializable]
    public struct WaveEntry
    {
        public EnemyDefinition enemy;
        public int count;
        public float interval;
        public float startDelay;
    }
}
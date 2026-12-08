using System;
using UnityEngine;

namespace ItsCatTime.Data
{
    [Serializable]
    public struct WaveData
    {
        public WaveEntry[] entries;
    }

    [CreateAssetMenu(fileName = "WaveSet", menuName = "It's CAT Time/Wave Set")]
    public class WaveSet : ScriptableObject
    {
        public WaveData[] waves = Array.Empty<WaveData>();
    }
}
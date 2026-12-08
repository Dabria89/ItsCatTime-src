using UnityEngine;

namespace ItsCatTime.Data
{
    [CreateAssetMenu(fileName = "TowerDefinition", menuName = "It's CAT Time/Tower Definition")]
    public class TowerDefinition : ScriptableObject
    {
        public TowerKind kind;
        public string displayName;
        public string role;
        [TextArea(2, 4)] public string description;
        public string extraLabel;
        public string specialName;
        [TextArea(2, 3)] public string specialDescription;
        public int placeCost = 50;
        public Color accentColor = Color.white;
        public TowerTierStats[] tiers = new TowerTierStats[4];

        public int MaxTier => tiers.Length - 1;
    }
}
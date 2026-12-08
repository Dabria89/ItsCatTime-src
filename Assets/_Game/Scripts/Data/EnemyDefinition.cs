using UnityEngine;

namespace ItsCatTime.Data
{
    [CreateAssetMenu(fileName = "EnemyDefinition", menuName = "It's CAT Time/Enemy Definition")]
    public class EnemyDefinition : ScriptableObject
    {
        public EnemyKind kind;
        public string displayName;
        [TextArea(1, 3)] public string description;
        public float maxHp = 10f;
        public float moveSpeed = 2.5f;
        public float armor;
        public int rewardPoints = 5;
        public int baseDamage = 1;
        public float healRadius;
        public float healPerSecond;
        public bool stealth;
        public bool slowResist;
        public bool isBoss;
        public int spawnKidsOnDeath;
        public Color skinColor = new Color(0.9f, 0.75f, 0.65f);
        public Color outfitColor = Color.gray;
    }
}
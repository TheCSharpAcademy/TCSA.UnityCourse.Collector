using UnityEngine;

namespace Assets.Scripts
{
    [CreateAssetMenu(
        fileName = "New Collectible Data",
        menuName = "Collector/Collectible Data")]
    public class CollectibleData : ScriptableObject
    {
        [SerializeField] private string displayName;

        [SerializeField] private int points = 1;

        public string DisplayName => displayName;
        public int Points => points;
    }
}

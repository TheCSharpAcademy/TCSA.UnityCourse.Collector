using UnityEngine;

namespace Assets.Scripts
{
    public class Collectible: MonoBehaviour, ICollectible
    {
        [SerializeField] private CollectibleData data;
        public virtual int Points => data.Points;
        public virtual string DisplayName => data.DisplayName;
    }
}
using UnityEngine;

namespace Assets.Scripts
{
    public abstract class Collectible: MonoBehaviour, ICollectible
    {
        public abstract int Points { get; }
        public abstract string DisplayName { get; }
    }
}
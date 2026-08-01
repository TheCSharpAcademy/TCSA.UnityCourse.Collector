using UnityEngine;

namespace Assets.Scripts
{
    public class Collectible: MonoBehaviour
    {
        public virtual int Points => 1;
        public virtual string DisplayName => "Apple";
    }
}
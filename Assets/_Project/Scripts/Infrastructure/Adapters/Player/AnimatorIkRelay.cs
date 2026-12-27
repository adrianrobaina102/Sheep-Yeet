using System;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Player
{
    public sealed class AnimatorIkRelay : MonoBehaviour
    {
        public event Action<int> OnAnimatorIkPass;

        private void OnAnimatorIK(int layerIndex)
        {
            OnAnimatorIkPass?.Invoke(layerIndex);
        }
    }
}

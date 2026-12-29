using System;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Environment
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class BoundaryWall : MonoBehaviour
    {
        public event Action<BoundaryWall, Vector3, int> OnHit;

        private void OnCollisionEnter(Collision collision)
        {
            Vector3 hitPoint = collision.contactCount > 0
                ? collision.GetContact(0).point
                : collision.transform.position;

            OnHit?.Invoke(this, hitPoint, collision.gameObject.layer);
        }
    }
}

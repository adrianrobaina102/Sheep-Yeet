using UnityEngine;

namespace SheepYeet.Infrastructure.Common
{
    public static class VfxSpawner
    {
        public static void Spawn(GameObject prefab, Vector3 position, float lifetimeSeconds, AudioClip sfx = null)
        {
            if (prefab != null)
            {
                GameObject instance = Object.Instantiate(prefab, position, Quaternion.identity);
                if (lifetimeSeconds > 0f)
                    Object.Destroy(instance, lifetimeSeconds);
            }

            if (sfx != null)
                AudioSource.PlayClipAtPoint(sfx, position);
        }
    }
}

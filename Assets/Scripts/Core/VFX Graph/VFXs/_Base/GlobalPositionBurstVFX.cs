using UnityEngine;

namespace Zeke.VFX
{
    public class GlobalPositionBurstVFX : GlobalBurstVFX<Vector3>
    {
        public void PlayAt(Vector3 position) => Enqueue(position);
    }
}
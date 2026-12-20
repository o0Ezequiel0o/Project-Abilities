using UnityEngine;

namespace Zeke.Shaders.Animations
{
    public sealed class RuntimeMaterialOwner : MonoBehaviour
    {
        private Material material;

        public void Initialize(Material runtimeMaterial)
        {
            material = runtimeMaterial;
        }

        private void OnDestroy()
        {
            if (material != null)
            {
                Destroy(material);
                material = null;
            }
        }
    }
}
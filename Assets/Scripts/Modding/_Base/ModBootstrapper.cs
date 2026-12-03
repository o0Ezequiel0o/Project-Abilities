using UnityEngine;
using VContainer;

namespace Zeke.Modding
{
    public class ModBootstrapper : MonoBehaviour
    {
        [SerializeField] private ModLoadPreset modLoadPreset;

        private IObjectResolver resolver;

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        private void Start()
        {
            for (int i = 0; i < modLoadPreset.Mods.Count; i++)
            {
                resolver.Inject(modLoadPreset.Mods[i]);
                modLoadPreset.Mods[i].Enable();
            }
        }
    }
}
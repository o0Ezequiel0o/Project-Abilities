using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.PoolableGameObjects;

namespace Zeke.StatusEffects
{
    public class StatusEffectParticlesPool : MonoBehaviour
    {
        private readonly Dictionary<GameObject, GameObjectPool<ParticleController>> particlePools = new Dictionary<GameObject, GameObjectPool<ParticleController>>();

        private IObjectResolver resolver;

        public ParticleController Get(ParticleController controller)
        {
            if (!particlePools.TryGetValue(controller.gameObject, out GameObjectPool<ParticleController> pool))
            {
                particlePools.Add(controller.gameObject, resolver.CreatePool<ParticleController>());
            }

            return particlePools[controller.gameObject].Get(controller, transform);
        }

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        private void OnDestroy()
        {
            Clear();
        }

        private void Clear()
        {
            foreach (GameObject key in particlePools.Keys)
            {
                particlePools[key].Clear();
            }

            particlePools.Clear();
        }
    }
}
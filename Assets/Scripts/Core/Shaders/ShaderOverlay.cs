using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Zeke.Shaders.Animations
{
    [Serializable]
    public abstract class ShaderOverlay
    {
        [SerializeField] private Shader shader;

        public Shader Shader => shader;

        public virtual IReadOnlyList<ShaderPropertyRequirement> RequiredProperties =>
            Array.Empty<ShaderPropertyRequirement>();

        public Material CreateMaterial()
        {
            if (shader == null) return null;

#if UNITY_EDITOR
            ValidateShader(shader);
#endif
            return new Material(shader);
        }

        public virtual void Setup(Material material, Color rarityColor) { }

#if UNITY_EDITOR
        public void ValidateShader(Shader targetShader)
        {
            if (targetShader == null) return;

            IReadOnlyList<ShaderPropertyRequirement> requirements = RequiredProperties;
            for (int i = 0; i < requirements.Count; i++)
            {
                ShaderPropertyRequirement req = requirements[i];
                int index = targetShader.FindPropertyIndex(req.Name);

                if (index < 0)
                {
                    Debug.LogWarning($"{GetType().Name}: Shader '{targetShader.name}' is missing '{req.Name}' ({req.Type}).", targetShader);
                    continue;
                }

                ShaderPropertyType actualType = targetShader.GetPropertyType(index);
                if (actualType != req.Type)
                {
                    Debug.LogWarning($"{GetType().Name}: Property '{req.Name}' on '{targetShader.name}' is {actualType}, expected {req.Type}.", targetShader);
                }
            }
        }
#endif
    }
}
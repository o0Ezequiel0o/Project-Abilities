using UnityEngine.Rendering;

namespace Zeke.Shaders.Animations
{
    public readonly struct ShaderPropertyRequirement
    {
        public readonly string Name;
        public readonly ShaderPropertyType Type;

        public ShaderPropertyRequirement(string name, ShaderPropertyType type)
        {
            Name = name;
            Type = type;
        }
    }
}
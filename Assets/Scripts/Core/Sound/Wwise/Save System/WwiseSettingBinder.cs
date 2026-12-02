using System.Collections.Generic;
using UnityEngine;
using Zeke.SoundSystem;

public class WwiseSettingBinder : MonoBehaviour
{
    [SerializeReference, SerializeReferenceDropdown] private List<IWwiseBinding> bindings;

    private void OnEnable()
    {
        if (bindings == null) return;

        for (int i = 0; i < bindings.Count; i++)
        {
            bindings[i]?.Bind();
        }
    }

    private void OnDisable()
    {
        if (bindings == null) return;

        for (int i = 0; i < bindings.Count; i++)
        {
            bindings[i]?.Unbind();
        }
    }
}
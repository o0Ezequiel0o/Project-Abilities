using UnityEngine;
using System;
using Zeke.SaveSystem;

namespace Zeke.SoundSystem
{
    public interface IWwiseBinding
    {
        public void Bind();

        public void Unbind();
    }

    [Serializable]
    public class WwiseFloatBinding : IWwiseBinding
    {
        [SerializeField] private FloatSettingData setting;
        [SerializeField] private AK.Wwise.RTPC rtpc;

        private Action<float> callback;

        public void Bind()
        {
            if (setting == null || rtpc == null) return;

            callback = value => rtpc.SetGlobalValue(value);
            callback.Invoke(setting.Value);

            setting.OnValueChanged += callback;
        }

        public void Unbind()
        {
            if (setting == null || callback == null) return;

            setting.OnValueChanged -= callback;
            callback = null;
        }
    }
}
using UnityEngine;

namespace Zeke.VFX
{
    public class LaserVFX : ContinuousVFX
    {
        private static readonly int StartPosId = Shader.PropertyToID("startPos");
        private static readonly int EndPosId = Shader.PropertyToID("endPos");
        private static readonly int WidthId = Shader.PropertyToID("width");

        public void Play(Vector3 startPos, Vector3 endPos, float width)
        {
            UpdateValues(startPos, endPos, width);
            visualEffect.Play();
        }

        public void UpdatePosition(Vector3 startPos, Vector3 endPos)
        {
            visualEffect.SetVector3(StartPosId, startPos);
            visualEffect.SetVector3(EndPosId, endPos);
        }

        public void UpdateValues(Vector3 startPos, Vector3 endPos, float width)
        {
            UpdatePosition(startPos, endPos);
            visualEffect.SetFloat(WidthId, width);
        }
    }
}
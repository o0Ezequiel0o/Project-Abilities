using UnityEngine;
using UnityEngine.VFX;

namespace Zeke.VFX
{
    public class ChainLightningVFX : MonoBehaviour
    {
        [SerializeField] private VisualEffect visualEffect;
        [Tooltip("Maximum perpendicular bend as a fraction of the bolt length.")]
        [Range(0f, 0.5f), SerializeField] private float bendFactor = 0.2f;

        private static readonly int StartPosId = Shader.PropertyToID("StartPos");
        private static readonly int Pos2Id = Shader.PropertyToID("Pos2");
        private static readonly int Pos3Id = Shader.PropertyToID("Pos3");
        private static readonly int EndPosId = Shader.PropertyToID("EndPos");

        private float bendRatio1;
        private float bendRatio2;

        public void Play(Vector3 startPos, Vector3 endPos)
        {
            // Roll curve shape once per strike so moving endpoints don't cause erratic jitter
            bendRatio1 = Random.Range(-1f, 1f);
            bendRatio2 = Random.Range(0f, 1f) * (bendRatio1 >= 0f ? -1f : 1f);

            UpdatePositions(startPos, endPos);
            visualEffect.Play();
        }

        public void UpdatePositions(Vector3 startPos, Vector3 endPos)
        {
            Vector3 delta = endPos - startPos;
            float distance = delta.magnitude;

            Vector3 pos2 = Vector3.Lerp(startPos, endPos, 0.33f);
            Vector3 pos3 = Vector3.Lerp(startPos, endPos, 0.66f);

            if (distance > 0.001f)
            {
                Vector3 perpendicular = new Vector3(-delta.y, delta.x, 0f) / distance;
                float maxOffset = distance * bendFactor;

                pos2 += perpendicular * (bendRatio1 * maxOffset);
                pos3 += perpendicular * (bendRatio2 * maxOffset);
            }

            visualEffect.SetVector3(StartPosId, startPos);
            visualEffect.SetVector3(Pos2Id, pos2);
            visualEffect.SetVector3(Pos3Id, pos3);
            visualEffect.SetVector3(EndPosId, endPos);

            Debug.Log($"startPos: {startPos}, pos2: {pos2}, pos3: {pos3}, endPos: {endPos}");
        }
    }
}
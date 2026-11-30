using UnityEngine;
using Zeke.EventSystem;
using Zeke.SoundSystem;

public class WwiseObject : MonoBehaviour
{
    [SerializeField] private AudioCue cue;

    private void OnEnable()
    {
        GlobalEventBus.Invoke(new CueStartEvent(cue, gameObject));
    }

    private void OnDisable()
    {
        GlobalEventBus.Invoke(new CueStopEvent(cue, gameObject));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        GlobalEventBus.Invoke(new CueStopEvent(cue, gameObject));
    }
}
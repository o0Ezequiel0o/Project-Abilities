using UnityEngine;
using Zeke.EventSystem;
using Zeke.SoundSystem;

public class PlayOneShotCue : MonoBehaviour
{
    [SerializeField] private AudioCue cue;
    [SerializeField] private PlayTrigger trigger;

    private void Start()
    {
        if (trigger == PlayTrigger.Start)
        {
            Play();
        }
    }

    public void Play()
    {
        GlobalEventBus.Invoke(new CueTriggerEvent(cue, transform.position));
    }

    private enum PlayTrigger
    {
        Start,
        Event
    }
}
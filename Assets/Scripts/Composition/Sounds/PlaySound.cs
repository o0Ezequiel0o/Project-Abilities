using UnityEngine;
using Zeke.EventSystem;
using Zeke.SoundSystem;

public class PlaySound : MonoBehaviour
{
    [SerializeField] private AudioCue cue;

    private void OnEnable()
    {
        GlobalEventBus.Invoke(new CueStartEvent(cue, gameObject));
    }
}
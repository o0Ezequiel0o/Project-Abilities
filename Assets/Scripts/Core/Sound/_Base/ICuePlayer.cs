namespace Zeke.SoundSystem
{
    public interface ICuePlayer
    {
        public void PlayOneShot(CueTriggerEvent @event);
        public void Play(CueStartEvent @event);
        public void Stop(CueStopEvent @event);
    }
}
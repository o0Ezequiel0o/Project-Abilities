using UnityEngine;
using VContainer;
using Zeke.SoundSystem;

public class InjectTest : MonoBehaviour
{
    private WwiseCuePlayer cuePlayer;

    // VContainer automatically calls this before Start()
    [Inject]
    public void Construct(WwiseCuePlayer cuePlayer)
    {
        this.cuePlayer = cuePlayer;
        Debug.Log($"[InjectorTest] Successfully injected: {cuePlayer.name}", this);
    }

    private void Start()
    {
        if (cuePlayer == null)
        {
            Debug.LogError("[InjectorTest] WwiseCuePlayer was NOT injected!", this);
        }
    }
}
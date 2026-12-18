using System;
using UnityEngine;

public class GameTimeHandler : MonoBehaviour
{
    public event Action OnPause;
    public event Action OnResume;

    //public bool IsPaused => pauseIDs.Count > 0;
}
using UnityEngine;
using VContainer;

public class Player : MonoBehaviour
{
    [field: SerializeField] public string Name { get; private set; }

    private Run run;

    private bool ranPlayerSpawned = false;
    private bool registered = false;

    [Inject]
    public void Construct(Run run)
    {
        this.run = run;
    }

    private void Start()
    {
        run.PlayerSpawned(this);
        ranPlayerSpawned = true;
        run.AddPlayer(this);
        registered = true;
    }

    private void OnEnable()
    {
        if (ranPlayerSpawned && !registered)
        {
            run.AddPlayer(this);
            registered = true;
        }
    }

    private void OnDisable()
    {
        if (run != null && registered)
        {
            run.RemovePlayer(this);
            registered = false;
        }
    }
}
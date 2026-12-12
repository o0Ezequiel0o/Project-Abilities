using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.UpgradeSystem;

public class PassiveController : MonoBehaviour, IUpgradable
{
    [SerializeField] private List<PassiveData> setPassives;

    public List<PassiveData> DefaultPassives => setPassives;

    private readonly List<IPassive> passives = new List<IPassive>();

    private IObjectResolver resolver;

    [Inject]
    public void Construct(IObjectResolver resolver)
    {
        this.resolver = resolver;
    }

    public void AddPassive(PassiveData passiveData)
    {
        if (HasPassive(passiveData)) return;

        IPassive passive = passiveData.CreatePassive(gameObject, this);

        passive.Inject(resolver);
        passive.Initialize();

        passives.Add(passive);
        RefreshEnabledState();
    }

    public bool TryGetPassive(PassiveData passiveData, out IPassive passive)
    {
        passive = null;

        for (int i = 0; i < passives.Count; i++)
        {
            if (passives[i].Data == passiveData)
            {
                passive = passives[i];
                return true;
            }
        }

        return false;
    }

    public void Upgrade(int levels)
    {
        for (int i = 0; i < passives.Count; i++)
        {
            passives[i].Upgrade(levels);
        }
    }

    public void UpgradePassive(PassiveData passiveData, int levels)
    {
        for (int i = 0; i < passives.Count; i++)
        {
            if (passives[i].Data == passiveData)
            {
                passives[i].Upgrade(levels);
                return;
            }
        }
    }

    private void Awake()
    {
        RefreshEnabledState();
    }

    private void Start()
    {
        for (int i = 0; i < setPassives.Count; i++)
        {
            AddPassive(setPassives[i]);
        }
    }

    private void Update()
    {
        for (int i = 0; i < passives.Count; i++)
        {
            passives[i].Update();
        }
    }

    private void LateUpdate()
    {
        for (int i = 0; i < passives.Count; i++)
        {
            passives[i].LateUpdate();
        }
    }

    private void OnDestroy()
    {
        RemovePassives();
    }

    private void RefreshEnabledState()
    {
        if (!enabled && passives.Count > 0)
        {
            enabled = true;
        }
        else if (enabled && passives.Count == 0)
        {
            enabled = false;
        }
    }

    private void RemovePassives()
    {
        for (int i = passives.Count - 1; i >= 0; i--)
        {
            passives[i].OnRemove();
            passives.RemoveAt(i);
        }

        RefreshEnabledState();
    }

    private bool HasPassive(PassiveData passiveData)
    {
        for (int i = 0; i < passives.Count; i++)
        {
            if (passives[i].Data == passiveData)
            {
                return true;
            }
        }

        return false;
    }
}
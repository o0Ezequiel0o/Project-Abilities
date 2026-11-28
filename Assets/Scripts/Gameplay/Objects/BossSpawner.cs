using System.Collections.Generic;
using UnityEngine;
using Zeke.GlobalEventsBus;

public class BossSpawner : MonoBehaviour, IInteractable, IInteractableTooltipRenderer
{
    [Header("Spawning")]
    [SerializeField] private Transform portalSpawn;
    [SerializeField] private GameObject portalPrefab;

    [Space]

    [field: SerializeField] private List<Character> pool = new List<Character>();

    [Header("Visual")]
    [field: SerializeField] public Sprite InteractOverlay { get; private set; }
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }

    public string Cost => "No Cost";

    private bool activated = false;

    public bool CanInteract(GameObject source) => !activated;
    public bool CanSelect(GameObject source) => !activated;

    public bool Interact(GameObject source)
    {
        Character character = pool[Random.Range(0, pool.Count)];
        GameObject boss = Instantiate(character.Prefab, transform.position, Quaternion.identity);

        if (boss.TryGetComponent(out Damageable damageable))
        {
            damageable.onDespawn += OnBossDeath;
        }

        activated = true;

        return true;
    }

    private void OnBossDeath(Damageable _)
    {
        if (!Application.isPlaying || Run.IsNull) return;
        Instantiate(portalPrefab, portalSpawn.position, Quaternion.identity);
        GlobalEventBus.Invoke(new RunLevelHandler.LevelEndEvent());
    }
}
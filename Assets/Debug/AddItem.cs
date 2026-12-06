using System;
using UnityEngine;
using VContainer;
using Zeke.Items;

public class AddItem : MonoBehaviour
{
    [SerializeField] private int stacks = 1;

    private RunItemRegistry runItemRegistry;

    [Inject]
    public void Construct(RunItemRegistry runItemRegistry)
    {
        this.runItemRegistry = runItemRegistry;
    }

    private void Start()
    {
        TryGetComponent(out ItemHandler handler);

        for (int i = 0; i < stacks; i++)
        {
            ItemRarity rarity = (ItemRarity)Enum.ToObject(typeof(ItemRarity), UnityEngine.Random.Range(0, 5));
            if (rarity == ItemRarity.Unique) rarity = ItemRarity.Common;
            handler.AddItem(runItemRegistry.GetRandomItem(rarity));
        }
    }
}
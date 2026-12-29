using System;
using UnityEngine;
using VContainer;
using Zeke.Items;

public class AddItem : MonoBehaviour
{
    [SerializeField] private int stacks = 1;
    [SerializeField] private ItemData item;

    private RunItemRegistry runItemRegistry;

    [Inject]
    public void Construct(RunItemRegistry runItemRegistry)
    {
        this.runItemRegistry = runItemRegistry;
    }

    private void Start()
    {
        if (TryGetComponent(out ItemHandler handler))
        {
            handler.AddItem(item, stacks);
        }
    }
}
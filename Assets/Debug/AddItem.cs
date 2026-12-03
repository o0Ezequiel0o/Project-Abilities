using UnityEngine;
using Zeke.Items;

public class AddItem : MonoBehaviour
{
    [SerializeField] private ItemData item;
    [SerializeField] private int stacks = 1;

    private void Start()
    {
        if (TryGetComponent(out ItemHandler handler))
        {
            handler.AddItem(item, stacks);
        }
    }
}
using UnityEngine.InputSystem;
using UnityEngine;
using Zeke.Items.UI;

public class PlayerUIController : MonoBehaviour
{
    [Header("Controls / UI")]
    [SerializeField] private InputActionReference toggleItemsMenuInput;

    private ItemsScreenLoader itemsRenderer;

    private void Awake()
    {
        itemsRenderer = GetComponentInChildren<ItemsScreenLoader>();
    }

    private void OnEnable()
    {
        EnableInput();
    }

    private void OnDisable()
    {
        DisableInput();
    }

    private void EnableInput()
    {
        if (itemsRenderer != null)
        {
            toggleItemsMenuInput.action.performed += OnToggleItemsMenuInputPerformed;
        }
    }

    private void DisableInput()
    {
        if (itemsRenderer != null)
        {
            toggleItemsMenuInput.action.performed -= OnToggleItemsMenuInputPerformed;
        }
    }

    private void OnToggleItemsMenuInputPerformed(InputAction.CallbackContext context)
    {
        itemsRenderer.ToggleGraphicVisibility();
    }
}

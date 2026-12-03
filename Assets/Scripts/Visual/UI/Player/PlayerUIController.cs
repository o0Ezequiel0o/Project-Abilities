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
        itemsRenderer = FindAnyObjectByType<ItemsScreenLoader>();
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
        toggleItemsMenuInput.action.performed += OnToggleItemsMenuInputPerformed;
    }

    private void DisableInput()
    {
        toggleItemsMenuInput.action.performed -= OnToggleItemsMenuInputPerformed;
    }

    private void OnToggleItemsMenuInputPerformed(InputAction.CallbackContext context)
    {
        itemsRenderer.ToggleGraphicVisibility();
    }
}

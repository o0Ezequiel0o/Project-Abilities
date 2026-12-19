using UnityEngine.InputSystem;
using UnityEngine;
using Zeke.Abilities;
using Zeke.Entities;
using Zeke.InteractionSystem;
using VContainer;
using System;

public class DynamicPlayerController : MonoBehaviour, IEntityController
{
    [Header("Settings")]
    [SerializeField] private Transform center;

    [Header("Controls / Movement")]
    [SerializeField] private InputActionReference moveInput;

    [Header("Controls / Ability")]
    [SerializeField] private InputActionReference primaryInput;
    [SerializeField] private InputActionReference secondaryInput;
    [SerializeField] private InputActionReference utilityInput;
    [SerializeField] private InputActionReference ultimateInput;

    [Header("Controls / Interaction")]
    [SerializeField] private InputActionReference interactInput;
    [SerializeField] private InputActionReference exitVehicleInput;

    private EntityMove entityMove;
    private EntityAim entityAim;

    private AbilityController abilityController;
    private InteractionHandler interactionHandler;

    private VehicleHandler vehicleHandler;

    private AbilityInput primaryAbilityInput;
    private AbilityInput secondaryAbilityInput;
    private AbilityInput utilityAbilityInput;
    private AbilityInput ultimateAbilityInput;

    private Vector3 mouseWorldPosition;

    private bool inputEnabled = false;

    private GameTimeHandler gameTimeHandler;
    private IPlayerCamera playerCamera;

    [Inject]
    public void Construct(GameTimeHandler gameTimeHandler, IPlayerCamera playerCamera)
    {
        this.gameTimeHandler = gameTimeHandler;
        this.playerCamera = playerCamera;
    }

    public void SetActiveState(bool state)
    {
        enabled = state;
    }

    private void Reset()
    {
        center = GetComponentInChildren<Transform>();
    }

    private void OnEnable()
    {
        UpdateInputState();
    }

    private void OnDisable()
    {
        UpdateInputState();
    }

    private void Awake()
    {
        entityMove = GetComponentInChildren<EntityMove>();
        entityAim = GetComponentInChildren<EntityAim>();

        abilityController = GetComponentInChildren<AbilityController>();
        interactionHandler = GetComponentInChildren<InteractionHandler>();

        vehicleHandler = GetComponentInChildren<VehicleHandler>();

        primaryAbilityInput = new AbilityInput(abilityController.TryUseAbility, AbilityType.Primary);
        secondaryAbilityInput = new AbilityInput(abilityController.TryUseAbility, AbilityType.Secondary);
        utilityAbilityInput = new AbilityInput(abilityController.TryUseAbility, AbilityType.Utility);
        ultimateAbilityInput = new AbilityInput(abilityController.TryUseAbility, AbilityType.Ultimate);
    }

    private void Start()
    {
        gameTimeHandler.OnPause += UpdateInputState;
        gameTimeHandler.OnResume += UpdateInputState;
    }

    private void OnDestroy()
    {
        if (gameTimeHandler != null)
        {
            gameTimeHandler.OnPause -= UpdateInputState;
            gameTimeHandler.OnResume -= UpdateInputState;
        }

        DisableInput();
    }

    private void Update()
    {
        if (!inputEnabled) return;

        UpdateMouseWorldPosition();

        if (entityAim != null)
        {
            UpdateAimDirection();
        }

        if (abilityController != null)
        {
            UpdateAbilityInputs();
        }
    }

    private void UpdateInputState()
    {
        if (gameTimeHandler == null) return;

        bool newInputState = !gameTimeHandler.IsPaused && enabled;

        if (inputEnabled != newInputState)
        {
            if (newInputState)
            {
                EnableInput();
            }
            else
            {
                DisableInput();
            }
        }
    }

    private void EnableInput()
    {
        if (entityMove != null)
        {
            moveInput.action.performed += OnMovementInputPerformed;
            moveInput.action.canceled += OnMovementInputCanceled;
        }

        if (abilityController != null)
        {
            primaryInput.action.started += primaryAbilityInput.OnButtonPressed;
            secondaryInput.action.started += secondaryAbilityInput.OnButtonPressed;
            utilityInput.action.started += utilityAbilityInput.OnButtonPressed;
            ultimateInput.action.started += ultimateAbilityInput.OnButtonPressed;

            primaryInput.action.canceled += primaryAbilityInput.OnButtonReleased;
            secondaryInput.action.canceled += secondaryAbilityInput.OnButtonReleased;
            utilityInput.action.canceled += utilityAbilityInput.OnButtonReleased;
            ultimateInput.action.canceled += ultimateAbilityInput.OnButtonReleased;
        }

        if (interactionHandler != null)
        {
            interactInput.action.started += OnInteractionInputPerformed;
        }

        if (vehicleHandler != null)
        {
            exitVehicleInput.action.performed += OnExitVehicleInputPerformed;
        }

        inputEnabled = true;
    }

    private void DisableInput()
    {
        if (entityMove != null)
        {
            moveInput.action.performed -= OnMovementInputPerformed;
            moveInput.action.canceled -= OnMovementInputCanceled;

            entityMove.StopMoving();
        }

        if (abilityController != null)
        {
            primaryInput.action.started -= primaryAbilityInput.OnButtonPressed;
            secondaryInput.action.started -= secondaryAbilityInput.OnButtonPressed;
            utilityInput.action.started -= utilityAbilityInput.OnButtonPressed;
            ultimateInput.action.started -= ultimateAbilityInput.OnButtonPressed;

            primaryInput.action.canceled -= primaryAbilityInput.OnButtonReleased;
            secondaryInput.action.canceled -= secondaryAbilityInput.OnButtonReleased;
            utilityInput.action.canceled -= utilityAbilityInput.OnButtonReleased;
            ultimateInput.action.canceled -= ultimateAbilityInput.OnButtonReleased;

            primaryAbilityInput.OnButtonReleased();
            secondaryAbilityInput.OnButtonReleased();
            utilityAbilityInput.OnButtonReleased();
            ultimateAbilityInput.OnButtonReleased();

        }

        if (interactionHandler != null)
        {
            interactInput.action.started -= OnInteractionInputPerformed;
        }

        if (vehicleHandler != null)
        {
            exitVehicleInput.action.performed -= OnExitVehicleInputPerformed;
        }

        inputEnabled = false;
    }

    private void UpdateAimDirection()
    {
        entityAim.AimTowards(((Vector2)(mouseWorldPosition - center.position)).normalized);
    }

    private void UpdateMouseWorldPosition()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Ray ray = playerCamera.Camera.ScreenPointToRay(mouseScreenPos);

        Plane gamePlane = new Plane(Vector3.forward, new Vector3(0, 0, center.position.z));

        if (gamePlane.Raycast(ray, out float distance))
        {
            mouseWorldPosition = ray.GetPoint(distance);
        }
    }

    private void UpdateAbilityInputs()
    {
        primaryAbilityInput.Update();
        secondaryAbilityInput.Update();
        utilityAbilityInput.Update();
        ultimateAbilityInput.Update();
    }

    private void OnMovementInputPerformed(InputAction.CallbackContext context)
    {
        entityMove.MoveTowards(context.ReadValue<Vector2>());
    }

    private void OnMovementInputCanceled(InputAction.CallbackContext _)
    {
        entityMove.StopMoving();
    }

    private void OnInteractionInputPerformed(InputAction.CallbackContext _)
    {
        interactionHandler.TryInteractWithClose();
    }

    private void OnExitVehicleInputPerformed(InputAction.CallbackContext context)
    {
        vehicleHandler.ExitVehicle();
    }

    public class AbilityInput
    {
        private readonly Action<AbilityType, bool> action;
        private readonly AbilityType abilityType;

        private bool pressedThisFrame = false;
        private bool held = false;

        public AbilityInput(Action<AbilityType, bool> action, AbilityType abilityType)
        {
            this.action = action;
            this.abilityType = abilityType;
        }

        public void ResetInputState()
        {
            pressedThisFrame = false;
            held = false;
        }

        public void OnButtonPressed(InputAction.CallbackContext _)
        {
            pressedThisFrame = true;
            action?.Invoke(abilityType, false);
        }

        public void OnButtonReleased(InputAction.CallbackContext _) => OnButtonReleased();

        public void OnButtonReleased()
        {
            held = false;
        }

        public void Update()
        {
            if (pressedThisFrame)
            {
                pressedThisFrame = false;
                held = true;
                return;
            }

            if (held)
            {
                action?.Invoke(abilityType, true);
            }
        }
    }
}
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;

public class HealthBarRenderer : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private Damageable damageable;

    [Header("Settings")]
    [SerializeField] private SpriteHealthBar healthBarPrefab;
    [SerializeField] private Transform center;
    [Space]
    [SerializeField] private Vector3 offset = Vector3.zero;
    [SerializeField] private Vector2 size = Vector2.one;
    [SerializeField] private float duration = 5f;

    private SpriteHealthBar healthBar;
    private Transform healthBarTransform;

    private float durationTimer = 0f;
    private int healthBarRequestID = 0;
    private bool pendingHealthBar = false;

    private float oldShield = 0f;
    private float oldHealth = 0f;

    private HealthBarPool pool;

    [Inject]
    public void Construct(HealthBarPool pool)
    {
        this.pool = pool;
    }

    private void Reset()
    {
        damageable = GetComponentInChildren<Damageable>();
        center = GetComponentInChildren<Transform>();
    }

    private void Awake()
    {
        if (center == null) center = transform;
    }

    private void Start()
    {
        if (damageable == null) return;
        SubscribeToEvents();
        RefreshEnabledState();
    }

    private void OnDestroy()
    {
        if (damageable == null) return;

        if (pool != null)
        {
            if (healthBar != null)
            {
                pool.StaggeredDisableAndReturn(healthBarPrefab, healthBar);
                healthBar = null;
                healthBarTransform = null;
            }

            if (pendingHealthBar)
            {
                pool.CancelGet(healthBarRequestID);
                pendingHealthBar = false;
            }
        }

        RefreshEnabledState();
        UnsubscribeFromEvents();
    }

    private void LateUpdate()
    {
        if (healthBar == null) return;
        HealthBarFollowTargetPosition();
        UpdateHealthBarDurationTimer();
    }

    private void RefreshEnabledState()
    {
        if (enabled && healthBar == null)
        {
            enabled = false;
        }
        else if (!enabled && healthBar != null)
        {
            enabled = true;
        }
    }

    private void SubscribeToEvents()
    {
        damageable.onTakenDamage.Subscribe(OnDamageTaken);
        damageable.OnAnyHealthUpdate += UpdateHealthBar;
    }

    private void UnsubscribeFromEvents()
    {
        damageable.onTakenDamage.Unsubscribe(OnDamageTaken);
        damageable.OnAnyHealthUpdate -= UpdateHealthBar;
    }

    private void OnDamageTaken(Damageable.IDealtDamageEvent damageEvent)
    {
        if (healthBar == null && !pendingHealthBar)
        {
            oldHealth = damageable.Health + damageEvent.HealthDamageDealt;
            oldShield = damageable.Shield + damageEvent.ShieldDamageDealt;

            RequestHealthBar();
        }

        ResetHealthBarDurationTimer();
    }

    private void RequestHealthBar()
    {
        healthBarRequestID = pool.StaggeredGet(healthBarPrefab, OnHealthBarReceived);
        pendingHealthBar = true;
    }

    private void OnHealthBarReceived(SpriteHealthBar instance)
    {
        healthBar = instance;
        healthBarTransform = healthBar.transform;

        SetUpHealthBar();

        HealthBarFollowTargetPosition();
        healthBar.gameObject.SetActive(true);

        UpdateHealthBar();

        pendingHealthBar = false;
        RefreshEnabledState();
    }

    private void SetUpHealthBar()
    {
        healthBar.ChangeSize(size);
        healthBar.ResetBar(healthBar.Health, Mathf.Min(damageable.MaxHealth.Value, oldHealth), damageable.MaxHealth.Value, false);
        healthBar.ResetBar(healthBar.Shield, Mathf.Min(damageable.MaxShield.Value, oldShield), damageable.MaxShield.Value, false);
    }

    private void UpdateHealthBar()
    {
        if (healthBar == null) return;
        healthBar.UpdateBar(healthBar.Health, damageable.Health, damageable.MaxHealth.Value);
        healthBar.UpdateBar(healthBar.Shield, damageable.Shield, damageable.MaxShield.Value);
    }

    private void HealthBarFollowTargetPosition()
    {
        healthBarTransform.position = center.position + offset;
    }

    private void UpdateHealthBarDurationTimer()
    {
        durationTimer += Time.deltaTime;

        if (durationTimer >= duration)
        {
            pool.StaggeredDisableAndReturn(healthBarPrefab, healthBar);
            healthBar = null;
            healthBarTransform = null;
            RefreshEnabledState();
        }
    }

    private void ResetHealthBarDurationTimer()
    {
        durationTimer = 0f;
    }
}
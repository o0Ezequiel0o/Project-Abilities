using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;

public class HealthBarRenderer : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private Damageable damageable;

    [Header("Settings")]
    [SerializeField] private SpriteHealthBar healthBarPrefab;
    [SerializeField] private Sprite sprite;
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

    private Dictionary<HealthType, float> trackedValues = new Dictionary<HealthType, float>();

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

    private float GetTrackedOldValue(HealthType type)
    {
        if (trackedValues.TryGetValue(type, out float value))
        {
            return value;
        }

        return 0f;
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
        damageable.OnHealthAdded += OnHealthAdded;
    }

    private void UnsubscribeFromEvents()
    {
        damageable.onTakenDamage.Unsubscribe(OnDamageTaken);
        damageable.OnAnyHealthUpdate -= UpdateHealthBar;
        damageable.OnHealthAdded -= OnHealthAdded;
    }

    private void OnDamageTaken(Damageable.IDealtDamageEvent damageEvent)
    {
        if (healthBar == null && !pendingHealthBar)
        {
            HealthType healthType = damageable.Settings.Health;
            trackedValues[healthType] = damageable.CurrentHealth + damageEvent.GetDamageDealt(healthType);

            for (int i = 0; i < damageable.ExtraHealthTypesList.Count; i++)
            {
                Health extraHealth = damageable.ExtraHealthTypesList[i];
                trackedValues[extraHealth.Type] = extraHealth.Current + damageEvent.GetDamageDealt(extraHealth.Type);
            }

            RequestHealthBar();
        }

        ResetHealthBarDurationTimer();
    }

    private void OnHealthAdded(Health health)
    {
        if (healthBar != null)
        {
            HealthType healthType = health.Type;
            healthBar.AddBar(healthType, healthType.Color, sprite);
            healthBar.ResetBar(healthType, health.Current, health.Max.Value);
        }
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
        healthBar.Clear();

        HealthType healthType = damageable.Settings.Health;
        healthBar.AddBar(healthType, healthType.Color, sprite);
        healthBar.ResetBar(healthType, Mathf.Min(damageable.MaxHealth.Value, GetTrackedOldValue(healthType)), damageable.MaxHealth.Value, false);

        for (int i = 0; i < damageable.ExtraHealthTypesList.Count; i++)
        {
            Health extraHealth = damageable.ExtraHealthTypesList[i];
            HealthType extraHealthType = extraHealth.Type;

            healthBar.AddBar(extraHealthType, extraHealthType.Color, sprite);
            healthBar.ResetBar(extraHealthType, Mathf.Min(extraHealth.Max.Value, GetTrackedOldValue(extraHealthType)), extraHealth.Max.Value, false);
        }
    }

    private void UpdateHealthBar()
    {
        if (healthBar == null) return;

        HealthType healthType = damageable.Settings.Health;
        healthBar.UpdateBar(healthType, damageable.CurrentHealth, damageable.MaxHealth.Value);

        for (int i = 0; i < damageable.ExtraHealthTypesList.Count; i++)
        {
            Health extraHealth = damageable.ExtraHealthTypesList[i];
            healthBar.UpdateBar(extraHealth.Type, extraHealth.Current, extraHealth.Max.Value);
        }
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
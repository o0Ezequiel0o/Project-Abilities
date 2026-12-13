using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.TeamSystem;
using Zeke.VFX;

public class DefenseSystemSkill : PassiveBase
{
    public override PassiveData Data => data;
    private readonly DefenseSystemSkillData data;

    private readonly GameObject source;
    private Damageable damageable;

    private bool hasRequiredComponents = false;

    private readonly Stat radius;

    private GameObject visualInstance;

    private float timer = 0f;

    private readonly List<Collider2D> hits = new List<Collider2D>();

    private TeamManager teamManager;
    private readonly Transform cachedTransform;

    private readonly List<LightingEffectInstance> lightings = new List<LightingEffectInstance>();

    private struct LightingEffectInstance
    {
        public readonly ChainLightningVFX vfx;
        public readonly Transform transform;
        public float stopTimeStamp;

        public Transform Target { get; private set; }
        public GameObject TargetGO { get; private set; }

        public readonly bool IsValidTarget => Target != null && TargetGO.activeInHierarchy;

        public void SetTarget(Transform newTarget)
        {
            Target = newTarget;
            TargetGO = newTarget.gameObject;
        }

        public LightingEffectInstance(ChainLightningVFX vfx, float stopTimeStamp, Transform target)
        {
            this.vfx = vfx;
            this.stopTimeStamp = stopTimeStamp;

            Target = target;
            TargetGO = target.gameObject;

            transform = vfx.transform;
        }
    }

    public DefenseSystemSkill(GameObject source, PassiveController passiveController, DefenseSystemSkillData data, Stat radius) : base(passiveController)
    {
        this.source = source;
        this.data = data;

        this.radius = radius;
        cachedTransform = source.transform;
    }

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        this.teamManager = teamManager;
    }

    public override void Awake()
    {
        LookForComponents();
        CreateVisual();
        AdjustVisualSize();
    }

    public override void Update()
    {
        if (!hasRequiredComponents) return;

        timer += Time.deltaTime;

        if (timer >= data.DamageInterval)
        {
            DealDamage();
            timer = 0f;
        }
    }

    //TODO: VFX global pool and inject it and an VFX interface

    private void TryGetOrAssignVFX(Transform target)
    {
        float stopTimeStamp = Time.time + data.ChainLightingDuration;

        if (TryGetVFXOfTarget(target, out int index))
        {
            LightingEffectInstance instance = lightings[index];
            instance.stopTimeStamp = stopTimeStamp;
            lightings[index] = instance;
        }
        else
        {
            //Get from pool
            LightingEffectInstance instance = new LightingEffectInstance(Object.Instantiate(data.AttackVFX), stopTimeStamp, target);
            //When i get it from the pool update the position instantly and show it instead of instantiating
            instance.vfx.UpdatePositions(cachedTransform.position, instance.Target.position);
            lightings.Add(instance);
        }
    }

    private bool TryGetVFXOfTarget(Transform target, out int index)
    {
        index = -1;

        for (int i = 0; i < lightings.Count; i++)
        {
            if (lightings[i].Target == target)
            {
                index = i;
                return true;
            }
        }

        return false;
    }

    private void UpdateActiveVFX()
    {
        Vector3 sourcePos = cachedTransform.position;

        for (int i = lightings.Count - 1; i >= 0; i--)
        {
            LightingEffectInstance instance = lightings[i];

            if (!instance.IsValidTarget || Time.time > instance.stopTimeStamp)
            {
                //Return VFX to pool;
                Object.Destroy(instance.vfx.gameObject);
                lightings.RemoveAt(i);
            }
            else
            {
                instance.vfx.UpdatePositions(sourcePos, instance.Target.position);
            }
        }
    }

    private void DestroyActiveVFX()
    {
        for (int i = 0; i < lightings.Count; i++)
        {
            //Return all VFX to pool;
            Object.Destroy(lightings[i].vfx.gameObject);
        }

        lightings.Clear();
    }

    public override void LateUpdate()
    {
        if (visualInstance != null)
        {
            visualInstance.transform.position = cachedTransform.position;
        }

        UpdateActiveVFX();
    }

    public override void OnRemove()
    {
        if (visualInstance != null)
        {
            Object.Destroy(visualInstance);
        }

        DestroyActiveVFX();
    }

    protected override void UpgradeInternal(int levels)
    {
        radius.Upgrade(levels);
        AdjustVisualSize();
    }

    private void LookForComponents()
    {
        hasRequiredComponents = source.TryGetComponent(out damageable);
    }

    private void CreateVisual()
    {
        visualInstance = Object.Instantiate(data.AreaVisual, source.transform.position, Quaternion.identity);
    }

    private void AdjustVisualSize()
    {
        if (visualInstance == null) return;
        visualInstance.transform.localScale = 2f * radius.Value * Vector3.one;
    }

    private void DealDamage()
    {
        float damage = Mathf.Max(data.MinDamage, damageable.MaxShield.Value * data.MaxShieldDamageRatio);

        Vector3 position = cachedTransform.position;

        ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.HitLayers, useLayerMask = true };
        int hitsAmount = Physics2D.OverlapCircle(position, radius.Value, contactFilter, hits);

        for (int i = 0; i < hitsAmount; i++)
        {
            GameObject receiver = hits[i].gameObject;

            if (receiver == source) continue;
            if (teamManager.IsAlly(source, receiver)) continue;

            if (receiver.TryGetComponent(out Damageable damageable))
            {
                Transform target = receiver.transform;

                Vector2 direction = (target.position - position).normalized;
                DamageInfo damageInfo = new DamageInfo(damage, data.ArmorPenetration, data.ProcCoefficient)
                {
                    hit = true,
                    direction = direction
                };
                damageable.DealDamage(damageInfo, source, source);
                TryGetOrAssignVFX(target);
            }
        }
    }
}
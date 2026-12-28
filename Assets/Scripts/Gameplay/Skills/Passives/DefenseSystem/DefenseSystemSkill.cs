using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;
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

    private VFXGraphPool pool;
    private TeamManager teamManager;

    private readonly Transform cachedTransform;

    private readonly List<LightingEffectInstance> targeted = new List<LightingEffectInstance>();

    private struct LightingEffectInstance
    {
        public readonly ChainLightningVFX vfx;
        public readonly Transform transform;
        public float nextSparkTimeStamp;
        public float stopTimeStamp;

        public Transform Target { get; private set; }
        public GameObject TargetGO { get; private set; }

        public readonly bool IsValidTarget => Target != null && TargetGO.activeInHierarchy;

        public void SetTarget(Transform newTarget)
        {
            Target = newTarget;
            TargetGO = newTarget.gameObject;
        }

        public LightingEffectInstance(ChainLightningVFX vfx, float stopTimeStamp, float nextSparkTimeStamp, Transform target)
        {
            this.vfx = vfx;
            this.stopTimeStamp = stopTimeStamp;
            this.nextSparkTimeStamp = nextSparkTimeStamp;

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
    public void Construct(VFXGraphPool pool, TeamManager teamManager)
    {
        this.pool = pool;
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

        ReturnActiveVFX();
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

    private void DealDamage()
    {
        float maxShield = damageable.TryGetLayer(data.ShieldType, out HealthLayer shield) ? shield.Max.Value : 0f;
        float damage = Mathf.Max(data.MinDamage, maxShield * data.MaxShieldDamageRatio);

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
                damageable.DealDamage(damageInfo, new DamageableEventSource(source, source, Tag.None));
                TryGetOrAssignVFX(target);
            }
        }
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

    private void TryGetOrAssignVFX(Transform target)
    {
        float time = Time.time;

        float stopTimeStamp = time + data.ChainLightingDuration;
        float nextSparkTimeStamp = time + data.LightingSparkInterval;

        if (TryGetVFXOfTarget(target, out int index))
        {
            LightingEffectInstance instance = targeted[index];
            instance.stopTimeStamp = stopTimeStamp;

            if (time > instance.nextSparkTimeStamp)
            {
                PlaySparkOneShotAtPosition(target.position);
                instance.nextSparkTimeStamp = nextSparkTimeStamp;
            }

            targeted[index] = instance;
        }
        else
        {
            Vector3 position = cachedTransform.position;

            LightingEffectInstance instance = new LightingEffectInstance(pool.Get(data.ChainLightingVFX), stopTimeStamp, nextSparkTimeStamp, target);
            instance.vfx.transform.position = position;
            instance.vfx.gameObject.SetActive(true);
            targeted.Add(instance);

            instance.vfx.Play(position, instance.Target.position);
            PlaySparkOneShotAtPosition(target.position);
        }
    }

    private void PlaySparkOneShotAtPosition(Vector3 position) => pool.GetGlobal(data.ImpactVFX).PlayAt(position);

    private bool TryGetVFXOfTarget(Transform target, out int index)
    {
        index = -1;

        for (int i = 0; i < targeted.Count; i++)
        {
            if (targeted[i].Target == target)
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

        for (int i = targeted.Count - 1; i >= 0; i--)
        {
            LightingEffectInstance instance = targeted[i];

            if (!instance.IsValidTarget || Time.time > instance.stopTimeStamp)
            {
                instance.vfx.gameObject.SetActive(false);
                targeted.RemoveAt(i);
            }
            else
            {
                instance.vfx.transform.position = sourcePos;
                instance.vfx.UpdatePositions(sourcePos, instance.Target.position);
            }
        }
    }

    private void ReturnActiveVFX()
    {
        for (int i = 0; i < targeted.Count; i++)
        {
            if (targeted[i].vfx == null) continue;
            targeted[i].vfx.gameObject.SetActive(false);
        }

        targeted.Clear();
    }
}
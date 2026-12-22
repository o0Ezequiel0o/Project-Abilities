using UnityEngine;
using VContainer;
using VContainer.Unity;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    public class FireBasicLaser : AbilityModule, IActiveTickableModule
    {
        private readonly FireBasicLaserData data;

        private readonly Stat damage;
        private readonly Stat maxRange;
        private readonly Stat damageCooldown;
        private readonly Stat tipDamageMultiplier;

        private Transform spawn;
        private GameObject source;

        private Laser laserInstance = null;

        private IObjectResolver resolver;

        public FireBasicLaser(FireBasicLaserData data, Stat damage, Stat maxRange, Stat damageCooldown, Stat tipDamageMultiplier)
        {
            this.data = data;
            this.damage = damage;
            this.maxRange = maxRange;
            this.damageCooldown = damageCooldown;
            this.tipDamageMultiplier = tipDamageMultiplier;
        }

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            this.spawn = spawn;
            this.source = source;

            ticker.RegisterActiveTickable(this);

            GameObject laserGOInstance = resolver.Instantiate(data.Prefab, source.transform.position, Quaternion.identity);

            if (laserGOInstance.TryGetComponent(out laserInstance))
            {
                laserInstance.SetLaserValues(source, damage.Value, data.Pierce, damageCooldown.Value, data.ArmorPenetration, data.ProcCoefficient, tipDamageMultiplier.Value);
            }

            laserGOInstance.SetActive(false);
        }

        public override bool CanActivate() => true;
        public override bool CanUpgrade() => true;

        public override void Activate(bool holding)
        {
            if (laserInstance == null) return;

            if (!laserInstance.gameObject.activeSelf)
            {
                laserInstance.UpdateRenderingOnly(spawn.position, spawn.up, data.Radius, maxRange.Value, data.TipSizeRatio);
                laserInstance.gameObject.SetActive(true);
            }
        }

        public override void Deactivate()
        {
            if (laserInstance == null) return;

            if (laserInstance.gameObject.activeSelf)
            {
                laserInstance.gameObject.SetActive(false);
            }
        }

        public void UpdateActive()
        {
            if (laserInstance == null) return;

            laserInstance.UpdateLaser(spawn.position, spawn.up, data.Radius, maxRange.Value, data.TipSizeRatio);
        }

        public override void Upgrade(int levels)
        {
            damage.Upgrade(levels);
            maxRange.Upgrade(levels);
            damageCooldown.Upgrade(levels);

            if (laserInstance != null)
            {
                laserInstance.SetLaserValues(source, damage.Value, data.Pierce, damageCooldown.Value, data.ArmorPenetration, data.ProcCoefficient, tipDamageMultiplier.Value);
            }
        }

        public override void Destroy()
        {
            if (laserInstance == null) return;
            Object.Destroy(laserInstance.gameObject);
        }
    }
}
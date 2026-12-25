using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public class BoomerangProjectile : DamageProjectileBase
    {
        [Header("Return settings")]
        [SerializeField] private float returnDeceleration;
        [SerializeField] private float speedIncreaseRate;
        [SerializeField] private float speedCap;

        [Space]

        [SerializeField] private float startRotationSpeed;
        [SerializeField] private float rotationSpeedIncreaseRate;

        [Space]

        [SerializeField] private float maxReturnTime = 10f;

        private BoomerangState state = BoomerangState.Normal;
        private Vector3 lastSourcePosition = Vector3.zero;

        private float currentRotationSpeed = 0f;
        private float targetAngle = 0f;

        private float returnTimer = 0f;

        private TeamManager teamManager;

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void OnRetrievedFromPool()
        {
            base.OnRetrievedFromPool();

            state = BoomerangState.Normal;

            currentRotationSpeed = 0f;
            targetAngle = 0f;
            returnTimer = 0f;
        }

        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, GameObject source, Teams team)
        {
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, source, team);
            OnLaunch(position, speed, direction, maxRange, damageData, knockback, source, team);
        }

        protected override sealed void OnLaunch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, GameObject source, Teams team)
        {
            base.OnLaunch(position, speed, direction, maxRange, damageData, knockback, source, team);
            currentRotationSpeed = startRotationSpeed;
            if (SourceUser == null) lastSourcePosition = position;
        }

        protected override void Update()
        {
            if (SourceUser != null)
            {
                lastSourcePosition = SourceUser.transform.position;
            }

            switch (state)
            {
                case BoomerangState.Slowing:
                    UpdateSlowDownState();
                    break;

                case BoomerangState.Returning:
                    UpdateOwnerTrackingState(lastSourcePosition);
                    break;
            }

            base.Update();
        }

        protected override bool OnCollision(RaycastHit2D hit)
        {
            GameObject receiver = hit.collider.gameObject;

            if (receiver == SourceUser)
            {
                if (state == BoomerangState.Returning)
                {
                    Despawn();
                }

                return false;
            }

            if (objectsNotExited.Contains(receiver)) return false;
            if (!teamManager.IsEnemy(Team, receiver)) return false;

            Hit(receiver);
            return true;
        }

        protected override void OnMaxDistanceReached()
        {
            MaxRange = Mathf.Infinity;
            state = BoomerangState.Slowing;
        }

        private void Hit(GameObject receiver)
        {
            if (state == BoomerangState.Normal)
            {
                state = BoomerangState.Slowing;
            }

            bool damageRejected = DealDamage(receiver);

            if (damageRejected) return;

            ApplyKnockback(receiver, Direction);
        }

        private void UpdateSlowDownState()
        {
            float decelerationStep = returnDeceleration * Time.deltaTime;
            Speed = Mathf.Max(0f, Speed - decelerationStep);

            if (Speed <= 0f)
            {
                InvertDirectionAndRotation();
                state = BoomerangState.Returning;
            }
        }

        private void UpdateOwnerTrackingState(Vector3 targetPos)
        {
            float accelerationStep = speedIncreaseRate * Time.deltaTime;

            Speed = Mathf.Clamp(Speed + accelerationStep, 0f, speedCap);
            currentRotationSpeed += rotationSpeedIncreaseRate * Time.deltaTime;

            targetAngle = GetRotation(targetPos - transform.position);

            float rotationStep = currentRotationSpeed * Time.deltaTime;
            float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle, rotationStep);

            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            Direction = transform.up.normalized;

            returnTimer += Time.deltaTime;

            if (returnTimer > maxReturnTime)
            {
                Despawn();
            }
        }

        private void InvertDirectionAndRotation()
        {
            float angle = GetRotation(Direction * -1f);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            Direction = transform.up.normalized;
        }

        private enum BoomerangState
        {
            Normal,
            Slowing,
            Returning
        }
    }
}
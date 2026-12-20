using UnityEngine;

namespace Zeke.Entities
{
    public class EntityPhysics : Physics
    {
        public Vector2 MoveForces => moveForces;
        public Vector2 MovingDirection => moveForces.normalized;

        private Vector2 moveForces;

        public override void BlockDirection(Vector2 normal)
        {
            moveForces = RemoveAgainstNormal(moveForces, normal);
            base.BlockDirection(normal);
        }

        public void AddMoveForce(Vector2 moveForces)
        {
            this.moveForces += moveForces;
        }

        protected override void UpdateForces()
        {
            base.UpdateForces();

            if (Mathf.Abs(moveForces.x) <= forceStopThreshold && Mathf.Abs(moveForces.y) <= forceStopThreshold)
            {
                moveForces = Vector2.zero;
            }
        }

        protected override void UpdateVelocity()
        {
            Vector2 velocity = forces + moveForces;
            rigidBody.linearVelocity = velocity;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            moveForces = Vector2.zero;
        }
    }
}
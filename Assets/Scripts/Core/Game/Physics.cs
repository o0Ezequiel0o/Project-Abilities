using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class Physics : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] protected Rigidbody2D rigidBody;

    [field: Header("Settings")]
    [SerializeField, Min(0)] protected float forceReceivedMultiplier = 1f;

    [Space]

    [SerializeField, Min(0)] protected float linearDamping = 0.15f;

    public Vector2 Position => rigidBody.position;
    public float Rotation => rigidBody.rotation;
    public float Mass => rigidBody.mass;

    public Vector2 Velocity => rigidBody.linearVelocity;
    public Vector2 Forces => forces;

    protected Vector2 forces;

    protected float forceStopThreshold = 0.01f;

    public virtual void BlockDirection(Vector2 normal)
    {
        forces = RemoveAgainstNormal(forces, normal);
        rigidBody.linearVelocity = RemoveAgainstNormal(rigidBody.linearVelocity, normal);
    }

    public void AddForce(Vector2 force)
    {
        forces += force * forceReceivedMultiplier / rigidBody.mass;
    }

    public void AddForce(float force, Vector2 direction)
    {
        AddForce(force * direction);
    }

    public void AddForce(float force, Vector2 direction, Vector2 normal)
    {
        float dotProduct = Vector2.Dot(direction, -normal);
        float forceMultiplier = Mathf.Max(0f, dotProduct - 0.5f) * 2f;

        AddForce(force * forceMultiplier, direction);
    }

    public void Rotate(float angle, float step)
    {
        rigidBody.rotation = Mathf.MoveTowardsAngle(rigidBody.rotation, angle, step);
    }

    public void MovePosition(Vector2 position)
    {
        rigidBody.MovePosition(position);
    }

    protected static Vector2 RemoveAgainstNormal(Vector2 vector, Vector2 normal)
    {
        float dot = Vector2.Dot(vector, normal);
        return dot < 0f ? vector - normal * dot : vector;
    }

    protected virtual void UpdateForces()
    {
        forces /= 1 + linearDamping;

        if (Mathf.Abs(forces.x) <= forceStopThreshold && Mathf.Abs(forces.y) <= forceStopThreshold)
        {
            forces = Vector2.zero;
        }
    }

    protected virtual void UpdateVelocity()
    {
        rigidBody.linearVelocity = forces;
    }

    private void Reset()
    {
        rigidBody = GetComponentInChildren<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        UpdateVelocity();
        UpdateForces();
    }

    protected virtual void OnDisable()
    {
        forces = Vector2.zero;
        rigidBody.linearVelocity = Vector2.zero;
    }
}
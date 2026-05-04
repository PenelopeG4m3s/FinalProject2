using UnityEngine;

public abstract class Pawn : MonoBehaviour
{
    [HideInInspector] public Controller controller;
    [HideInInspector] public Health health;
    [HideInInspector] public Mover mover;

    public float moveSpeed;
    public float turnSpeed;

    public abstract void Move( Vector3 directionToMove, float moveSpeed );
    public abstract void Rotate( Vector3 directionToRotate, float turnSpeed );
    public abstract void RotateTowards( Vector3 position, float turnSpeed );
    public abstract void Use();
    public abstract void Reload();
    public abstract void Interact();

    public Controller GetController () { return controller; }

    public virtual void Start()
    {
        // Get the mover component
        mover = GetComponent<Mover>();

        // Get the health component
        health = GetComponent<Health>();
    }

    public virtual void OnDestroy()
    {
        Destroy(controller.gameObject);
    }
}
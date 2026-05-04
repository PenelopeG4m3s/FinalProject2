using UnityEngine;

public class Pawn_Mummy : Pawn
{
    public override void Move( Vector3 directionToMove, float moveSpeed )
    {
        mover.Move( directionToMove, moveSpeed );
    }

    public override void Rotate( Vector3 directionToRotate, float turnSpeed )
    {
        mover.Rotate( directionToRotate, turnSpeed );
    }

    public override void RotateTowards( Vector3 position, float turnSpeed )
    {
        mover.RotateTowards( position, turnSpeed );
    }

    public override void Use() {}
    public override void Reload() {}
    public override void Interact() {}
}

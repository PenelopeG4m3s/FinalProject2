using UnityEngine;

public class Mover_Camera : Mover
{
    public override void Move(Vector2 moveDirection, float moveSpeed) {}

    public override void Rotate( Vector2 rotateDirection, float turnSpeed )
    {
        float rotationAmountVertical = rotateDirection.y;
        float rotationAmountHorizontal = rotateDirection.x;
        rotationAmountVertical *= (-turnSpeed) * Time.deltaTime;
        rotationAmountHorizontal *= (turnSpeed) * Time.deltaTime;
        
        float rotationX = transform.rotation.eulerAngles.x + rotationAmountVertical;
        float rotationY = transform.rotation.eulerAngles.y + rotationAmountHorizontal;

        // checks if the rotation is above 180
        if (rotationX > 180.0f)
        {
            // makes the rotation negative since when it's negative is switches to 360
            rotationX -= 360.0f;
        }

        // clamp the rotation so that it never goes outside of bounds
        rotationX = Mathf.Clamp(rotationX, -60.0f, 60.0f);
        rotationY = Mathf.Clamp(rotationY, -360.0f, 360.0f);

        transform.rotation = Quaternion.Euler(
            rotationX, // New x rotation
            rotationY, // New y rotation
            0.0f // make sure this doesn't get rotated
        );
    }

    public override void RotateTowards(Vector3 position, float turnSpeed) {}
}

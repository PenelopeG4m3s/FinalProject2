using UnityEngine;

public class Camera_Player : MonoBehaviour
{
    private Camera myCamera;
    [HideInInspector] public Mover_Camera mover;
    [HideInInspector] public Pawn_Player pawn;
    [HideInInspector] public Transform target;
    [HideInInspector] public bool isAiming;
    [Header("Camera Positioning")]
    public float viewDistance = 10.0f;
    public Vector3 defaultPosition = new Vector3 (1.5f, 1.5f, -3.0f);
    public Vector3 aimingPosition = new Vector3 (1.0f, 1.0f, -2.0f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if ( GetComponent<Camera>() != null )
        {
            myCamera = GetComponent<Camera>();
        }
        if ( target.GetComponent<Mover_Camera>() != null)
        {
            mover = target.GetComponent<Mover_Camera>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Check if the pawn exists
        if ( pawn != null )
        {
            // Have the camera follow the player
            FollowPlayer();
        }
    }

    public void SetPawn( Pawn_Player newPawn )
    {
        pawn = newPawn;
        //target = pawn.cameraLookAt.transform;
    }

    public void FollowPlayer()
    {
        // TODO: Follow the player
        // TODO: Grab the spot that the camera needs to be positioned at
        Vector3 cameraLookAtPosition = target.position + ( target.forward * viewDistance );

        Vector3 cameraNewPosition = new Vector3 (0.0f,0.0f,0.0f);

        if ( isAiming )
        {
            cameraNewPosition = target.position + ( target.forward * aimingPosition.z ) + ( target.right * aimingPosition.x ) + ( target.up * aimingPosition.y );
        }
        else
        {
            cameraNewPosition = target.position + ( target.forward * defaultPosition.z ) + ( target.right * defaultPosition.x ) + ( target.up * defaultPosition.y );
        }

        Vector3 vectorToPawn = transform.position - cameraNewPosition;
        float distanceToPawn = vectorToPawn.magnitude;

        transform.position = Vector3.MoveTowards( transform.position, cameraNewPosition, distanceToPawn * 10.0f * Time.deltaTime );

        transform.LookAt(cameraLookAtPosition);
        Quaternion lookRotation = Quaternion.LookRotation( cameraLookAtPosition );
        transform.rotation = Quaternion.RotateTowards( transform.rotation, lookRotation, 2.0f * Time.deltaTime );
    }

    public void Rotate( Vector2 rotateDirection, float turnSpeed )
    {
        mover.Rotate( rotateDirection, turnSpeed );
    }
}
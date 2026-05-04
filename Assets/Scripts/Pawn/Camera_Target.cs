using UnityEngine;

public class Camera_Target : MonoBehaviour
{
    [HideInInspector] public Pawn pawn;
    [HideInInspector] public Mover_Camera mover;

    void Start()
    {
        mover = GetComponent<Mover_Camera>();
    }

    void Update()
    {
        SetPosition();
    }

    void SetPosition()
    {
        //transform.position = pawn.transform.position;
        
        if ( pawn != null)
        {
            Vector3 vectorToPawn = transform.position - pawn.transform.position;
            float distanceToPawn = vectorToPawn.magnitude;

            transform.position = Vector3.MoveTowards( transform.position, pawn.transform.position, distanceToPawn * 5.0f * Time.deltaTime );
        }
    }

    public void SetPawn( Pawn_Player newPawn )
    {
        pawn = newPawn;
    }
}
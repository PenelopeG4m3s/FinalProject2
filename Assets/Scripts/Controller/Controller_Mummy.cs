using UnityEngine;

public class Controller_Mummy : Controller
{
    public enum AISTATES { Idle, Roam, Chase, Attack};

    public AISTATES currentState;
    public Transform target;
    public float maxAttackingDistance = 2.0f;
    public float hearingDistance = 1.0f;
    public float visionDistance = 10.0f;
    public float FOVAngle = 60.0f;
    public GameObject attackHitboxPrefab;
    public float attackRate;
    [HideInInspector] public float nextAttackTime;

    public override void Start()
    {
        base.Start();
        GameManager.instance.mummy_controller.Add(this);
    }

    public void OnDestroy()
    {
        GameManager.instance.mummy_controller.Remove(this);
    }

    public override void Update()
    {
        SetTarget();
        if (target != null)
        {
            base.Update();
        }
    }

    public override void MakeDecisions()
    {
        // TODO: 
        switch( currentState )
        {
            case AISTATES.Idle:
                DoIdle();
                // Transtion
                if ( CanSee( target.gameObject ) || CanHear( target.gameObject ))
                {
                    ChangeState( AISTATES.Chase );
                }
            break;
            case AISTATES.Roam:
                DoRoam();
                // Transition
                if ( CanSee( target.gameObject ) || CanHear( target.gameObject ))
                {
                    ChangeState( AISTATES.Chase );
                }
            break;
            case AISTATES.Chase:
                DoChase();
                // Transition
                // if the player is no longer detected
                if ( !CanSee( target.gameObject ) && !CanHear( target.gameObject ) )
                {
                    ChangeState( AISTATES.Idle );
                }
                else
                {
                    Vector3 vectorToTarget = pawn.transform.position - target.position;
                    if ( maxAttackingDistance >= vectorToTarget.magnitude )
                    {
                        ChangeState( AISTATES.Attack );
                    }
                }
            break;
            case AISTATES.Attack:
                DoAttack();
                // Transition
                Vector3 vectorToDaTarget = pawn.transform.position - target.position;
                if ( maxAttackingDistance < vectorToDaTarget.magnitude )
                {
                    ChangeState( AISTATES.Chase );
                }
            break;
        }
    }

    public void DoIdle()
    {
        // TODO: Do idle
    }

    public void DoRoam()
    {
        // TODO: Do roam
    }

    public void DoChase()
    {
        Seek( target.position );
    }

    public void DoAttack()
    {
        // TODO: attack
        pawn.RotateTowards( target.position, pawn.turnSpeed );

        Attack();
    }

    public void Attack()
    {
        if ( Time.time >= nextAttackTime )
        {
            // TODO: Create invisible attack item in front of the pawn
            GameObject attackHitbox = Instantiate<GameObject>( attackHitboxPrefab, pawn.transform.position + (pawn.transform.forward * 3), Quaternion.identity );
        
            nextAttackTime = Time.time + ( 1/attackRate );
        }
    }

    public bool CanSee( GameObject target )
    {
        // Find the vector from the agent to the target
        Vector3 agentToTargetVector = target.transform.position - transform.position;
        // Find the angle between the direction our agent is facing (forward in local space) and the vector to the target.
        float angleToTarget = Vector3.Angle(agentToTargetVector, pawn.transform.forward);
        // if that angle is less than our field of view
        if (angleToTarget < FOVAngle) 
        {
            return true;
        }
        else 
        {
            return false;
        }
    }

    public bool CanHear( GameObject target )
    {
        // Check if our target has *NoiseMaker*
        NoiseMaker targetNoiseMaker = target.GetComponent<NoiseMaker>();
        if (targetNoiseMaker == null) return false;

        // If so, are they making noise (>0)
        if ( targetNoiseMaker.noiseVolume > 0 )
        {
            // If so, is the distance between the two centers smaller than the radii added together
            float totalDistance = Vector3.Distance( target.transform.position, pawn.transform.position );
            //Debug.Log(totalDistance);
            if ( totalDistance <= targetNoiseMaker.noiseVolume + hearingDistance )
            {
                return true;
            }

        }

        // Otherwise, return false
        return false;

    }

    public void Seek(Vector3 position)
    {
        // Turn towards the target we are chasing
        pawn.RotateTowards( position, pawn.turnSpeed );

        // Move forward
        pawn.Move(new Vector2( 0, 1 ),pawn.moveSpeed);
    }

    // Function for changing states
    public void ChangeState( AISTATES newState )
    {
        currentState = newState;
    }

    public void SetTarget()
    {
        //float lastDistance = 10000.0f;
        if (GameManager.instance.player_controller.Count != 0)
        {
            if ( GameManager.instance.player_controller[0].pawn != null )
            target = GameManager.instance.player_controller[0].pawn.transform;
        }
        //foreach ( Controller_Player player in GameManager.instance.player_controller )
        //{
            //if (player.pawn != null && pawn != null)
            //{
                //Vector3 vectorToTarget = pawn.transform.position - player.pawn.transform.position;
                //float distanceToPlayer = vectorToTarget.magnitude;
                //if (lastDistance >= distanceToPlayer)
                //{
                    //target = player.pawn.transform;
                //}
                //lastDistance = distanceToPlayer;
            //}
        //}
    }
}
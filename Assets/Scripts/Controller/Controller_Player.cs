using UnityEngine;
using UnityEngine.InputSystem;

public class Controller_Player : Controller
{
    [Header("Inputs")]
    public InputActionAsset inputActions;
    public PlayerInput playerInput;
    public Camera_Player playerCamera;
    private float speedModifier = 0.0f;

    public override void Start()
    {
        // Add this to the list of player
        GameManager.instance.player_controller.Add(this);
    }

    public void OnDestroy()
    {
        // Remove this from the list of player
        GameManager.instance.player_controller.Remove(this);
    }

    public override void MakeDecisions()
    {
        // Sprint
        if (playerInput.actions["Sprint"].IsPressed() && !playerInput.actions["Aim"].IsPressed())
        {
            speedModifier = 10.0f;
        }
        else
        {
            speedModifier = 0.0f;
        }

        // Movement
        Vector2 movementVector = playerInput.actions["Move"].ReadValue<Vector2>();
        Vector2 rotationVector = playerInput.actions["Look"].ReadValue<Vector2>();
        pawn.Move( new Vector2( 0, movementVector.y ), pawn.moveSpeed + speedModifier );
        pawn.Move( new Vector2( movementVector.x, 0 ), pawn.moveSpeed + speedModifier );

        // Check if we're moving
        bool isMoving = (1 == ( ( Mathf.Abs(movementVector.x) + Mathf.Abs(movementVector.y) ) / ( Mathf.Abs(movementVector.x) + Mathf.Abs(movementVector.y) ) ) );

        // Player Rotation
        if ( isMoving || playerInput.actions["Aim"].IsPressed() )
        {
            float pawnY = Mathf.Floor( pawn.transform.rotation.eulerAngles.y * 10.0f ) / 10.0f;
            float camY = Mathf.Floor( playerCamera.target.rotation.eulerAngles.y * 10.0f ) / 10.0f;
            if (pawnY > 180.0f)
            {
                pawnY -= 360.0f;
            }
            if (camY > 180.0f)
            {
                camY -= 360.0f;
            }
            float rotationDifference = Mathf.Floor( ( camY - pawnY ) * 1000.0f ) / 1000.0f;
            if (rotationDifference != 0)
            {
                if (rotationDifference > 180.0f || rotationDifference < -180.0f)
                {
                    rotationDifference = -1.0f * (rotationDifference / Mathf.Abs(rotationDifference));
                }
                else 
                {
                    rotationDifference = rotationDifference / Mathf.Abs(rotationDifference);
                }
            }
            pawn.Rotate( new Vector2( rotationDifference, 0 ), pawn.turnSpeed );
        }

        // Rotate the camera
        playerCamera.Rotate( new Vector2( 0, rotationVector.y ), pawn.turnSpeed );
        playerCamera.Rotate( new Vector2( rotationVector.x, 0 ), pawn.turnSpeed );

        // Aiming
        playerCamera.isAiming = playerInput.actions["Aim"].IsPressed();

        // Use
        if ( playerInput.actions["Shoot"].IsPressed() && playerInput.actions["Aim"].IsPressed() )
        {
            //Debug.Log("Shoot");
            pawn.Use();
        }

        // Reload
        if ( playerInput.actions["Reload"].IsPressed())
        {
            pawn.Reload();
        }

        // Interact
        if ( playerInput.actions["Interact"].IsPressed())
        {
            pawn.Interact();
        }

        InventoryManager inventoryManager = pawn.gameObject.GetComponent<Pawn_Player>().inventoryManager;        
    
        if ( playerInput.actions["Inventory_1"].IsPressed())
        {
            pawn.GetComponent<Pawn_Player>().selectedItem = 0;
            pawn.GetComponent<Pawn_Player>().inventoryManager.ActivateInventorySlot(0);
        }
        if ( playerInput.actions["Inventory_2"].IsPressed())
        {
            pawn.GetComponent<Pawn_Player>().selectedItem = 1;
            pawn.GetComponent<Pawn_Player>().inventoryManager.ActivateInventorySlot(1);
        }
        if ( playerInput.actions["Inventory_3"].IsPressed())
        {
            pawn.GetComponent<Pawn_Player>().selectedItem = 2;
            pawn.GetComponent<Pawn_Player>().inventoryManager.ActivateInventorySlot(2);
        }
        if ( playerInput.actions["Inventory_4"].IsPressed())
        {
            pawn.GetComponent<Pawn_Player>().selectedItem = 3;
            pawn.GetComponent<Pawn_Player>().inventoryManager.ActivateInventorySlot(3);
        }
        if ( playerInput.actions["Inventory_5"].IsPressed())
        {
            pawn.GetComponent<Pawn_Player>().selectedItem = 4;
            pawn.GetComponent<Pawn_Player>().inventoryManager.ActivateInventorySlot(4);
        }
    }
}
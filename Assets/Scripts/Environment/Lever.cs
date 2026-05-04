using UnityEngine;

public class Lever : MonoBehaviour
{
    private Interactable interactable;
    public Door door;

    void Start()
    {
        Interactable interactable = GetComponent<Interactable>();
        SetLever( door.isOpen );
    }

    public void Interact()
    {
        switch(door.isOpen)
        {
            case false:
                // Open the door
                door.Open();

                // Rotate the lever
                SetLever( door.isOpen );
            break;
            case true:
                // Close the door
                door.Close();

                // Rotate the lever
                SetLever( door.isOpen );
            break;
        }
    }

    void SetLever( bool open )
    {
        if (open)
        {
            // TODO: rotate lever
        }
        else
        {
            // TODO: rotate lever
        }
    }
}

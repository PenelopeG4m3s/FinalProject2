using UnityEngine;

public class Door : MonoBehaviour
{
    public bool isOpen;

    void Start()
    {
        Close();
    }

    public void Open()
    {
        Debug.Log("Open the door");
        // TODO: Open the door
        transform.position = new Vector3(transform.position.x, transform.position.y + 3, transform.position.z);
        isOpen = true;
    }

    public void Close()
    {
        Debug.Log("Close the door");
        // TODO: Close the 
        transform.position = new Vector3(transform.position.x, transform.position.y - 3, transform.position.z);
        isOpen = false;
    }
}

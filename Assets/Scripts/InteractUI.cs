using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InteractUI : MonoBehaviour
{
    public Interactable interactable;
    public TMP_Text inputText;

    // Update is called once per frame
    void Update()
    {
        DoText();
    }

    void DoText()
    {
        if (interactable.isSelected)
        {
            inputText.text = "F";
        }
        else
        {
            inputText.text = "";
        }
    }
}

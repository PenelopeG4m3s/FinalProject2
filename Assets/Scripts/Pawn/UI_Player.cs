using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI_Player : MonoBehaviour
{
    [HideInInspector] public Controller_Player controller;
    private Health health;
    private InventoryManager inventoryManager;
    public TMP_Text healthText;
    public Image healthBar;
    public Image inventorySelect;
    //public TMP_Text[] itemText;
    public TMP_Text itemText;
    public TMP_Text ammoText;

    void Start()
    {
        // health
        health = controller.pawn.health;
        // inventory manager
        inventoryManager = controller.pawn.gameObject.GetComponent<Pawn_Player>().inventoryManager;
        // item text
        //itemText = new TMP_Text[ inventoryManager.inventorySize ];
    }

    // Update is called once per frame
    void Update()
    {
        DoHealth();
        DoInventory();
        DoItemText();
        DoItemAmmo();
    }

    void DoHealth()
    {
        healthBar.fillAmount = health.currentHealth / health.maxHealth;
        healthText.text = health.currentHealth + "/" + health.maxHealth;
    }

    void DoInventory()
    {
        if (controller != null && controller.pawn != null)
        {
            int selected = controller.pawn.gameObject.GetComponent<Pawn_Player>().selectedItem;
            Vector3 inventorySelectPosition = new Vector3(16 + (selected * 64),16,0);
            inventorySelect.transform.position = inventorySelectPosition;
        }
    }

    void DoItemText()
    {
        if (controller.pawn != null)
        {
            if (inventoryManager.inventory[controller.pawn.GetComponent<Pawn_Player>().selectedItem] != null)
            {
                itemText.text = "" + inventoryManager.inventory[controller.pawn.GetComponent<Pawn_Player>().selectedItem].myName;
            }
            else
            {
                itemText.text = "";
            }
        }
    }

    void DoItemAmmo()
    {
        if (controller.pawn != null)
        {
            Item item = inventoryManager.inventory[controller.pawn.GetComponent<Pawn_Player>().selectedItem];
            
            if ( item != null)
            {
                if ( item.myType == ItemType.Ammo || item.myType == ItemType.Gun )
                {
                    if (item.myType == ItemType.Ammo)
                    {
                        ammoText.text = item.GetComponent<Item_Ammo>().currentAmmo + "/" + item.GetComponent<Item_Ammo>().maxAmmo;
                    }
                    if (item.myType == ItemType.Gun)
                    {
                        ammoText.text = item.GetComponent<Item_Gun>().currentAmmo + "/" + item.GetComponent<Item_Gun>().maxAmmo;
                    }
                }
                else
                {
                    ammoText.text = "";
                }
            }
            else
            {
                ammoText.text = "";
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class InventorySlot : MyObj
{
    [SerializeField]public UnityEngine.UI.Image ImageView;
    [SerializeField]public TextMeshProUGUI textMeshView;
    [SerializeField]protected Player_ScripTble player_ScripTble;

    protected virtual void OnEnable()
    {
        if(this.ImageView != null)
        {
            if(this.ImageView.sprite == null)
            {
                this.ImageView.enabled = false;
                
            }
        }
    }
    public override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadComponent();
    }
    protected virtual void LoadComponent()
    {
        if(this.player_ScripTble == null)
        {
            string LoadPath = "_Player/Player";
            this.player_ScripTble = Resources.Load<Player_ScripTble>(LoadPath);
        }
        
        if(this.ImageView == null)
        {
            UnityEngine.UI.Image[] images = GetComponentsInChildren<UnityEngine.UI.Image>(true);
            foreach (UnityEngine.UI.Image img in images)
            {
                if (img.gameObject.name == "Image")
                {
                    this.ImageView = img;
                    if(transform.name == "SlotHpHeal")
                    {
                        this.ImageView.sprite = Resources.Load<Sprite>("_Farme/_Ui/HPHeal");
                    }
                    break;
                }
            }
        }

        if (this.textMeshView == null)
        {
            TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (TextMeshProUGUI tmp in texts)
            {
                if (tmp.gameObject.name == "Slot")
                {
                    this.textMeshView = tmp;
                    break;
                }
            }
        }

        
    }

    protected virtual void Update()
    {
        UpdateUI();
    }


    private void UpdateUI()
    {
        string resourceName = transform.name;
        
        // switch (resourceName)
        // {
        //     case "Meat":
        //         amount = this.farmeManager.farme_ScipTble.Meat;
        //         break;
        //     case "Fur":
        //         amount = this.farmeManager.farme_ScipTble.Fur;
        //         break;
        //     case "Flower":
        //         amount = this.farmeManager.farme_ScipTble.Flower;
        //         break;
        //     case "MeatC":
        //         amount = this.farmeManager.farme_ScipTble.Meat;
        //         break;
        //     case "HPHeal":
        //         amount = (this.farmeManager.farme_ScipTble.Flower / 2);
        //         break;
        //     case "Coat":
        //         if(this.player_ScripTble.Coat == 0)
        //         {
        //             amount = 1;
        //         }
        //         else
        //         {
        //             amount = 0;
        //         }
        //         break;
        // }

        // if (textMeshView != null)
        // {
        //     textMeshView.text = $"{amount}";
        // }
    }

    
}

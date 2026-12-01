using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class SlotCtl : MyObj
{
    [SerializeField]protected List<Transform> ListSlot = new List<Transform>();
    [SerializeField]protected Button ExitB;


    public override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadComponent();
    }

    protected virtual void OnEnable()
    {
        if(SceneManager.GetActiveScene().name == "Scene_Play")
        {
            transform.gameObject.SetActive(false);
        }
    }

    protected virtual void Start()
    {
        this.UpgradeUi();
    }

    protected virtual void LoadComponent()
    {
        if(this.ListSlot.Count <= 0)
        {
            foreach(Transform trans in transform)
            {
                if(trans.name == "InvenB")
                {
                    foreach(Transform transf in trans)
                    {
                        this.ListSlot.Add(transf);
                    }
                }
            }
        }
        if(this.ExitB == null)
        {
            Button[] buttons = transform.parent.GetComponentsInChildren<Button>(true);
            foreach (Button tmp in buttons)
            {
                if (tmp.gameObject.name == "ExitInven")
                {
                    this.ExitB = tmp;
                    break;
                }
            }
        }
    }

    protected virtual void UpgradeUi()
    {
        if (this.ExitB != null)
        {
            this.ExitB.onClick.RemoveListener(ExitInven);
            this.ExitB.onClick.AddListener(ExitInven);
        }
    }

    protected virtual void ExitInven()
    {
        this.transform.gameObject.SetActive(false);
    }
    public virtual void AddSlot(Transform transf)
    {
        int AddS = 0;
        foreach(Transform trans in this.ListSlot)
        {
            InventorySlot inventorySlot = trans.GetComponent<InventorySlot>();
            if(AddS == 1) return;
            if(inventorySlot != null)
            {

                if(inventorySlot.ImageView.sprite == null){
                    Debug.Log("1111");
                    SpriteRenderer spriteRenderer = transf.GetComponent<SpriteRenderer>();
                    inventorySlot.ImageView.sprite = spriteRenderer.sprite;
                    inventorySlot.ImageView.enabled = true;
                    AddS++;
                    return;
                }
            }
            
        }
    }
}

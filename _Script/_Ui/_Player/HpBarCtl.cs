using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class HpBarCtl : MyObj
{
    [SerializeField]protected PlayerCtl playerCtl;
    [Header("UI References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI NameText;


    [Header("Animation")]
    [SerializeField] private float fillSpeed = 5f;
    private float targetFillAmount;

     protected virtual void OnEnable()
    {
        if(SceneManager.GetActiveScene().name == "Scene_Play")
        {
            transform.gameObject.SetActive(false);
        }
    }

    public override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadComponent();
        this.LoadcurrentFarme();
    }

    protected virtual void LoadComponent()
    {
        if(this.playerCtl == null)
        {
            this.playerCtl = transform.parent.parent.parent.Find("Prefabs").Find("Player").GetComponent<PlayerCtl>();
            
        } 
        if (this.fillImage == null)
        {
            Image[] images = GetComponentsInChildren<Image>(true);
            foreach (Image img in images)
            {
                if (img.gameObject.name == "Fillimage")
                {
                    this.fillImage = img;
                    break;
                }
            }
        }

        if (this.levelText == null)
        {
            TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (TextMeshProUGUI tmp in texts)
            {
                if (tmp.gameObject.name == "LevelText")
                {
                    this.levelText = tmp;
                    break;
                }
            }
        }

        if (this.NameText == null)
        {
            TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (TextMeshProUGUI tmp in texts)
            {
                if (tmp.gameObject.name == "PlayName")
                {
                    this.NameText = tmp;
                    break;
                }
            }
        }
    }
    private void LoadcurrentFarme()
    {
        targetFillAmount = this.playerCtl.player_ScripTble.CurrentHp / this.playerCtl.player_ScripTble.MaxHp;
        fillImage.fillAmount = targetFillAmount;
        UpdateUI();
    }

    private void Update()
    {
        if (Mathf.Abs(fillImage.fillAmount - targetFillAmount) > 0.001f)
        {
            fillImage.fillAmount = targetFillAmount;
        }

        UpdateUI();
    }

    private void LevelUp()
    {
        fillImage.fillAmount = 0f;
    }

    private void UpdateUI()

    {
        targetFillAmount = this.playerCtl.player_ScripTble.CurrentHp / this.playerCtl.player_ScripTble.MaxHp;
        if (levelText != null) levelText.text = $"{this.playerCtl.player_ScripTble.CurrentHp}";
        if(this.NameText != null) NameText.text = $"{this.playerCtl.player_ScripTble.PlayName}";
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class PlayerXpCtl : MyObj
{
    [SerializeField]protected PlayerCtl playerCtl;
    [Header("UI References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI levelText;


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
            // foreach(Transform trans in transform.parent)
            // {
            //     if(trans.name == )
            this.playerCtl = transform.parent.parent.Find("Prefabs").Find("Player").GetComponent<PlayerCtl>();
            // }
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
    }
    private void LoadcurrentFarme()
    {
        targetFillAmount = this.playerCtl.player_ScripTble.CurrentXp / this.playerCtl.player_ScripTble.MaxXp;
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
        targetFillAmount = this.playerCtl.player_ScripTble.CurrentXp / this.playerCtl.player_ScripTble.MaxXp;
        if (levelText != null) levelText.text = $"Lv. {this.playerCtl.player_ScripTble.Level}";
    }
}

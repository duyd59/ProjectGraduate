using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UiSkillCtl : MyObj
{
    [SerializeField]protected Player_ScripTble player_ScripTble;
    [SerializeField]protected Skill_ScripTble skill_ScripTble;
    [Header("UI References")]
    [SerializeField] private Image fillImage;
    [SerializeField]protected Image ImageB;
    [SerializeField] private TextMeshProUGUI SkillText;


    [Header("Animation")]
    [SerializeField] private float fillSpeed = 5f;
    private float targetFillAmount;


    public override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadComponent();
        this.LoadcurrentSkill();
    }

    protected virtual void FixedUpdate()
    {
        this.CoolDownT();
    }

    protected virtual void CoolDownT()
    {
        if(this.skill_ScripTble.CurrentT <= this.skill_ScripTble.MaxT)
        {
            this.skill_ScripTble.CurrentT+=Time.fixedDeltaTime;
        }
    }

    protected virtual void LoadComponent()
    {
        if(this.player_ScripTble == null)
        {
            string LoadPath = "_Player/Player";
            this.player_ScripTble = Resources.Load<Player_ScripTble>(LoadPath);
        }

        if(this.skill_ScripTble == null)
        {
            string LoadPath = "_Player/_Skill/";
            this.skill_ScripTble = Resources.Load<Skill_ScripTble>(LoadPath + transform.name);
        }
        if (this.fillImage == null)
        {
            Image[] images = GetComponentsInChildren<Image>(true);
            foreach (Image img in images)
            {
                if (img.gameObject.name == "Fillimage")
                {
                    this.fillImage = img;
                    this.fillImage.sprite = Resources.Load<Sprite>("_Player/_Ui/" + transform.name);
                    break;
                }
            }

            Image[] imageB = GetComponentsInChildren<Image>(true);
            foreach (Image img in imageB)
            {
                if (img.gameObject.name == "Image")
                {
                    this.ImageB = img;
                    break;
                }
            }
        }

        if (this.SkillText == null)
        {
            TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (TextMeshProUGUI tmp in texts)
            {
                if (tmp.gameObject.name == "SkillT")
                {
                    this.SkillText = tmp;
                    break;
                }
            }
        }
    }
    private void LoadcurrentSkill()
    {
        targetFillAmount = this.skill_ScripTble.CurrentT / this.skill_ScripTble.MaxT;
        fillImage.fillAmount = targetFillAmount;
        UpdateUI();
    }

    private void Update()
    {
        if (Mathf.Abs(fillImage.fillAmount - targetFillAmount) > 0.001f)
        {
            fillImage.fillAmount = targetFillAmount;
        }
        if(this.skill_ScripTble.CurrentT >= this.skill_ScripTble.MaxT){
            if (InputManger.Instance.Skill1)
            {
                this.skill_ScripTble.CurrentT = 0f;
            }
            if (InputManger.Instance.Skill2){
                this.skill_ScripTble.CurrentT = 0f;
            }
        }

        UpdateUI();
    }

    private void LevelUp()
    {
        fillImage.fillAmount = 0f;
    }

    private void UpdateUI()

    {
        targetFillAmount = this.skill_ScripTble.CurrentT / this.skill_ScripTble.MaxT;
        string resourceName = transform.name;
        string amount = "";

        switch (resourceName)
        {
            case "Skill1":
                amount = this.player_ScripTble.Skill1;
                break;
            case "Skill2":
                amount = this.player_ScripTble.Skill2;
                break;
            
        }
        if (SkillText != null) SkillText.text = amount;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class InputForname : MyObj
{
    [SerializeField]private UnityEngine.UI.Image ImageView;
    [SerializeField]protected Button NameButton;
    [SerializeField] protected TMP_InputField nameInputField;
    [SerializeField]public TextMeshProUGUI textMeshView;
    [SerializeField]protected Player_ScripTble player_ScripTble;
    [SerializeField]protected string defaultName = "Player";

    public override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadComponent();
    }
    protected virtual void Start()
    {
        this.InputName();
        if (this.nameInputField != null)
        {
            //this.nameInputField.gameObject.SetActive(false);
            this.nameInputField.onSubmit.AddListener(_ => this.Forname());
        }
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
                    break;
                }
            }
        }

        if(this.NameButton == null)
        {
            Button[] buttons = GetComponentsInChildren<Button>(true);
            foreach (Button tmp in buttons)
            {
                if (tmp.gameObject.name == "NameB")
                {
                    this.NameButton = tmp;
                    break;
                }
            }
        }
        

        if (this.textMeshView == null)
        {
            TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (TextMeshProUGUI tmp in texts)
            {
                if (tmp.gameObject.name == "NameT")
                {
                    this.textMeshView = tmp;
                    break;
                }
            }
        }
        if (this.nameInputField == null)
        {
            TMP_InputField[] inputs = GetComponentsInChildren<TMP_InputField>(true);
            foreach (TMP_InputField input in inputs)
            {
                if (input.gameObject.name == "NameInput")
                {
                    this.nameInputField = input;
                    break;
                }
            }
        }
    }

    protected virtual void InputName()
    {
        if(this.NameButton != null)
        {
            this.NameButton.onClick.AddListener(BeginInputName);
        }
    }

    protected virtual void BeginInputName()
    {
        if (this.nameInputField == null) return;

        //this.nameInputField.gameObject.SetActive(true);
        this.nameInputField.text = string.Empty;
        this.nameInputField.Select();
        this.nameInputField.ActivateInputField();
    }

    protected virtual void Forname()
    {
        string enteredName = this.nameInputField != null ? this.nameInputField.text.Trim() : string.Empty;
        if (string.IsNullOrWhiteSpace(enteredName))
        {
            Debug.Log("ddsbdf");
            if (this.nameInputField != null)
            {
                this.nameInputField.text = string.Empty;
                this.nameInputField.Select();
                this.nameInputField.ActivateInputField();
            }
            return;
        }

        if (this.textMeshView != null)
        {
            this.textMeshView.text = enteredName;
        }

        if (this.player_ScripTble != null)
        {
            this.player_ScripTble.PlayName = enteredName;
        }
        if (this.nameInputField != null)
        {
            this.nameInputField.DeactivateInputField();
            this.nameInputField.gameObject.SetActive(false);
        }
    }
}

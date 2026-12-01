using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
public class ChoosePlayerCtl : MyObj
{
    [SerializeField]protected Button PlayButton;
    [SerializeField]protected InputForname PlayName;
    [SerializeField]protected Player_ScripTble player_ScripTble;
    public override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadComponent();
    }

    protected virtual void Start()
    {
        this.PlayByClick();
    }
    protected virtual void LoadComponent()
    {
        if(this.PlayButton == null)
        {
            Button[] buttons = GetComponentsInChildren<Button>(true);
            foreach (Button tmp in buttons)
            {
                if (tmp.gameObject.name == "PlayB")
                {
                    this.PlayButton = tmp;
                    break;
                }
            }
        }

        if(this.player_ScripTble == null)
        {
            string LoadPath = "_Player/Player";
            this.player_ScripTble = Resources.Load<Player_ScripTble>(LoadPath);
        }

        if(this.PlayName == null)
        {
            foreach(Transform trans in transform)
            {
                if(trans.name == "PlayerName")
                {
                    this.PlayName = trans.GetComponent<InputForname>();
                }
            }
        }

    }

    protected virtual void PlayByClick()
    {
        if(this.PlayButton != null)
        {
            this.PlayButton.onClick.AddListener(PlayCtl);
        }
    }

    // private void OnEnable()
    // {
    //     SceneManager.sceneLoaded += this.OnSceneLoaded;
    // }

    // private void OnDisable()
    // {
    //     SceneManager.sceneLoaded -= this.OnSceneLoaded;
    // }


    // private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    // {
    //     if (scene.name == "Scene_Village" && SpawnPlayer.Instance != null)
    //     {
    //         SpawnPlayer.Instance.SpawnObj();
    //     }
    // }

    protected virtual void PlayCtl()
    {
        if(string .IsNullOrWhiteSpace(this.player_ScripTble.PlayName)) return;
        this.player_ScripTble.CreatP = true;
        SceneManager.LoadScene("Scene_Village");
    }
}

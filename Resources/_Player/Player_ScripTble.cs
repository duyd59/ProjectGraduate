using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Xml.XPath;
using UnityEngine;
[CreateAssetMenu(fileName = "Player_ScripTble",menuName = "SO/Player_ScripTble")]
public class Player_ScripTble : ScriptableObject
{
    public int Level = 1;
    public string PlayName;
    public bool CreatP;
    public string Skill1 = "Q";
    public string Skill2 = "E";
    public int Coat = 0;
    public float CurrentHp = 100f;
    public float Dmae = 2f;
    public float MaxHp = 100f;
    public float Amor = 10f;
    public float CurrentXp;
    public float MaxXp;
    public float Guard = 10;
    public bool boss1;
    public bool boss2;
    public bool BossKey;
    public int Meat;
    public int HpHeal;
    public float Multiplier = 1.5f;
    public float BaseXp = 10;

    public virtual void ResetInfo()
    {
        this.Level = 1;
        this.CurrentHp = MaxHp;
        this.Amor = 0f;
    }
    public void SetMaxXp()
    {
        this.CurrentXp -= this.MaxXp;
        this.MaxXp = this.BaseXp *Mathf.Pow(this.Multiplier,(float)this.Level - 1);
        this.Level++;
    }
}

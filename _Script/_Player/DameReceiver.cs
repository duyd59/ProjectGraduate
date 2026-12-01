using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DameReceiver : DameManager
{
    
    [SerializeField]protected bool Isdead;
    [SerializeField]protected float currentHp;
    // public float CurrentHp => currentHp;

    // [SerializeField]protected float hpMax;
    // public float HpMax => hpMax;

    public override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadHp();
    }

    protected virtual void Update()
    {
        this.CheckStatus();
    }

    protected virtual void LoadHp()
    {
        this.playerCtl.player_ScripTble.ResetInfo();
        this.currentHp = this.playerCtl.player_ScripTble.CurrentHp;
    }

    public virtual void Deduct(float Hp)
    {
        if(this.playerCtl.player_ScripTble.CurrentHp <= 0) this.Isdead = true;
        else
        {
            Debug.Log(Hp);
            float DeHp = Hp - (this.playerCtl.player_ScripTble.Amor/2);
            Debug.Log(DeHp);
            if(DeHp > 0)
            {
                Debug.Log("2323");
                this.currentHp -= DeHp;
                this.playerCtl.player_ScripTble.CurrentHp = this.currentHp;
            }
        }
    }

    public virtual void AddHp(float Hp)
    {
        if(SceneManager.GetActiveScene().name == "Village")
        {
            if(this.currentHp <= this.playerCtl.player_ScripTble.MaxHp)
            {
                this.currentHp+=1;  
            }
        }
    }

    protected virtual void CheckStatus()
    {
        if(this.Isdead == true)
        {
            Debug.Log("you dead");
            this.Isdead= false;
        }
    }
}

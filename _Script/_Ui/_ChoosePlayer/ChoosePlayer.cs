using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChoosePlayer : MyObj
{
    [SerializeField]protected List<Transform> ListPlayer = new List<Transform>();

    public override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadComponent();
    }

    protected virtual void LoadComponent()
    {
        if(this.ListPlayer.Count <= 0)
        {
            foreach(Transform trans in transform)
            {
                this.ListPlayer.Add(trans);
            }
        }
    }
}

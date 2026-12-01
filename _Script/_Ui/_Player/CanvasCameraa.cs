using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasCameraa : MyObj
{
    [SerializeField]protected Canvas canvas;
    [SerializeField] private float planeDistance = 10f;
    public static CanvasCameraa Instance;

    public override void Awake()
    {
        base.Awake();
        if(CanvasCameraa.Instance == null) CanvasCameraa.Instance = this;
    }
    public override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadComponent();
    }

    protected virtual void LoadComponent()
    {
        if(this.canvas == null)
        {
            this.canvas = transform.GetComponent<Canvas>();
        }
    }

    public virtual void LoadCameraa()
    {
        // if (this.canvas == null) return;
        // if (this.canvas.renderMode != RenderMode.ScreenSpaceCamera) return;
        // canvas.renderMode = RenderMode.ScreenSpaceCamera;
        // Camera mainCam = Camera.main;
        // if (mainCam == null)
        // {
        //     GameObject camObj = GameObject.FindGameObjectWithTag("MainCamera");
        //     if (camObj != null)
        //     {
        //         mainCam = camObj.GetComponent<Camera>();
        //     }
        // }

        // if (mainCam != null)
        // {
        //     Debug.Log("1111");
        //     this.canvas.worldCamera = mainCam;
        //     this.canvas.planeDistance = this.planeDistance;
        // }
    }
}

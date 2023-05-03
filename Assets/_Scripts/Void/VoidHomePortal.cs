using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class VoidHomePortal : MonoBehaviour
{
    public SpriteRenderer portal;
    public SpriteRenderer portalLight;

    void Start()
    {
        portal.DOFade(0.1f,2).SetEase(Ease.InOutSine).SetLoops(-1,LoopType.Yoyo);
        portalLight.DOFade(0,2).SetEase(Ease.InOutSine).SetLoops(-1,LoopType.Yoyo);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

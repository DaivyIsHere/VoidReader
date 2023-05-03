using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;
using FishNet;
using DG.Tweening;

public class VoidPlant : NetworkBehaviour
{
    public ScriptablePlant plant;

    public SpriteRenderer plantSprite;
    public SpriteRenderer rootSprite;

    public bool forceShow = false;

    public override void OnStartClient()
    {
        base.OnStartClient();
        CheckForceShow();
    }

    [ServerRpc(RequireOwnership = false)]
    public void RpcHarvestPlant(PlayerVoid player)
    {
        player.RpcHarvestSuccessful(player.Owner, plant.plantName);
        InstanceFinder.ServerManager.Despawn(this.gameObject);
    }

    void OnDestroy()
    {
        plantSprite.DOKill();
        rootSprite.DOKill();
    }

    public void CheckForceShow()
    {
        if (PlayerProgress.instance)
        {
            if (PlayerProgress.instance.HasItem("Void Goggles"))
            {
                plantSprite.DOFade(1, 1).SetEase(Ease.InOutSine);
                rootSprite.DOFade(1, 1).SetEase(Ease.InOutSine);
                forceShow = true;
            }
            else
                forceShow = false;
        }
    }

    public void ShowPlant()
    {
        plantSprite.DOFade(1, 1).SetEase(Ease.InOutSine);
        rootSprite.DOFade(1, 1).SetEase(Ease.InOutSine);
    }

    public void HidePlant()
    {
        plantSprite.DOFade(0, 1).SetEase(Ease.InOutSine);
        rootSprite.DOFade(0, 1).SetEase(Ease.InOutSine);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsServerOnly)
            return;

        if (!forceShow && other.GetComponent<PlayerVoid>())
            ShowPlant();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (IsServerOnly)
            return;

        if (!forceShow && other.GetComponent<PlayerVoid>())
            HidePlant();
    }
}

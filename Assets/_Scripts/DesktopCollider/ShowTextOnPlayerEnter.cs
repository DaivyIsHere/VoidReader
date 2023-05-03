using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class ShowTextOnPlayerEnter : MonoBehaviour
{
    public TextMeshPro targetText;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            targetText.DOFade(1, 0.5f).SetEase(Ease.InOutSine);

        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            targetText.DOFade(0, 0.5f).SetEase(Ease.InOutSine);
            
        }
    }
}

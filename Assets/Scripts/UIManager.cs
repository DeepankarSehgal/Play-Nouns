using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public RectTransform GameOver;
    public RectTransform nft;
    public RectTransform nftSuccess;
    public RectTransform PostScore;


    public void PopUp()
    {
        GameOver.localScale = new Vector3(0, 0, 0);
        GameOver.DOScale(1, 1).SetEase(Ease.OutBounce);
    }

    public void PopUpPostScore()
    {
        PostScore.localScale = new Vector3(0, 0, 0);
        PostScore.DOScale(1, 1).SetEase(Ease.OutBounce);
    }
    public void PopUpNft()
    {
        nft.localScale = new Vector3(0, 0, 0);
        nft.DOScale(1, 1).SetEase(Ease.OutBounce);
    }

    public void PopUpNftSuccess()
    {
        nftSuccess.localScale = new Vector3(0, 0, 0);
        nftSuccess.DOScale(1, 1).SetEase(Ease.OutBounce);
    }
    public void PopIn()
    {
        GameOver.localScale = new Vector3(0, 0, 0);
        GameOver.DOScaleX(0, 1).SetEase(Ease.InBounce);
        GameOver.DOScaleY(0, 1).SetEase(Ease.InBounce);
        GameOver.DOScaleZ(0, 1).SetEase(Ease.InBounce);
    }
    public void PopInNft()
    {
        nft.localScale = new Vector3(0, 0, 0);
        nft.DOScaleX(0, 1).SetEase(Ease.InBounce);
        nft.DOScaleY(0, 1).SetEase(Ease.InBounce);
        nft.DOScaleZ(0, 1).SetEase(Ease.InBounce);
    }
    public void PopInNftSuccess()
    {
        nftSuccess.localScale = new Vector3(0, 0, 0);
        nftSuccess.DOScaleX(0, 1).SetEase(Ease.InBounce);
        nftSuccess.DOScaleY(0, 1).SetEase(Ease.InBounce);
        nftSuccess.DOScaleZ(0, 1).SetEase(Ease.InBounce);
    }

    public void PopInPostScore()
    {
        PostScore.localScale = new Vector3(0, 0, 0);
        PostScore.DOScaleX(0, 1).SetEase(Ease.InBounce);
        PostScore.DOScaleY(0, 1).SetEase(Ease.InBounce);
        PostScore.DOScaleZ(0, 1).SetEase(Ease.InBounce);
    }
}

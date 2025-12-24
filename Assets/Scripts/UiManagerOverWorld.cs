using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UiManagerOverWorld : MonoBehaviour
{
    public RectTransform RoundsWtf;
    public RectTransform ZeroPodXYZ;
    public RectTransform Member;
    public RectTransform LittleSwagWorld;
    public RectTransform SpellborneWishlist;
    public RectTransform Airline;


    public void PopUpRoundsWtf()
    {
        RoundsWtf.localScale = new Vector3(0, 0, 0);
        RoundsWtf.DOScale(1, 1).SetEase(Ease.OutBounce);
    }
    public void PopUpZeroPodXYZ()
    {
        ZeroPodXYZ.localScale = new Vector3(0, 0, 0);
        ZeroPodXYZ.DOScale(1, 1).SetEase(Ease.OutBounce);
    }

    public void PopUpMember()
    {
        Member.localScale = new Vector3(0, 0, 0);
        Member.DOScale(1, 1).SetEase(Ease.OutBounce);
    }

    public void PopUpLittleSwagWorld()
    {
        LittleSwagWorld.localScale = new Vector3(0, 0, 0);
        LittleSwagWorld.DOScale(1, 1).SetEase(Ease.OutBounce);
    }

    public void PopUpSpellborneWishlist()
    {
        SpellborneWishlist.localScale = new Vector3(0, 0, 0);
        SpellborneWishlist.DOScale(1, 1).SetEase(Ease.OutBounce);
    }

    public void PopUpAirline()
    {
        Airline.localScale = new Vector3(0, 0, 0);
        Airline.DOScale(1, 1).SetEase(Ease.OutBounce);
    }
    public void PopIn()
    {
        RoundsWtf.localScale = new Vector3(0, 0, 0);
        RoundsWtf.DOScaleX(0, 1).SetEase(Ease.InBounce);
        RoundsWtf.DOScaleY(0, 1).SetEase(Ease.InBounce);
        RoundsWtf.DOScaleZ(0, 1).SetEase(Ease.InBounce);
        print("qqqq");
    }
    public void PopInZeroPodXYZ()
    {
        ZeroPodXYZ.localScale = new Vector3(0, 0, 0);
        ZeroPodXYZ.DOScaleX(0, 1).SetEase(Ease.InBounce);
        ZeroPodXYZ.DOScaleY(0, 1).SetEase(Ease.InBounce);
        ZeroPodXYZ.DOScaleZ(0, 1).SetEase(Ease.InBounce);
        print("qqqq");
    }
    public void PopInMember()
    {
        Member.localScale = new Vector3(0, 0, 0);
        Member.DOScaleX(0, 1).SetEase(Ease.InBounce);
        Member.DOScaleY(0, 1).SetEase(Ease.InBounce);
        Member.DOScaleZ(0, 1).SetEase(Ease.InBounce);
        print("qqqq");
    }

    public void PopInLittleSwagWorld()
    {
        LittleSwagWorld.localScale = new Vector3(0, 0, 0);
        LittleSwagWorld.DOScaleX(0, 1).SetEase(Ease.InBounce);
        LittleSwagWorld.DOScaleY(0, 1).SetEase(Ease.InBounce);
        LittleSwagWorld.DOScaleZ(0, 1).SetEase(Ease.InBounce);
        print("qqqq");
    }

    public void PopInSpellborneWishlist()
    {
        SpellborneWishlist.localScale = new Vector3(0, 0, 0);
        SpellborneWishlist.DOScaleX(0, 1).SetEase(Ease.InBounce);
        SpellborneWishlist.DOScaleY(0, 1).SetEase(Ease.InBounce);
        SpellborneWishlist.DOScaleZ(0, 1).SetEase(Ease.InBounce);
        print("qqqq");
    }

    public void PopInAirline()
    {
        Airline.localScale = new Vector3(0, 0, 0);
        Airline.DOScaleX(0, 1).SetEase(Ease.InBounce);
        Airline.DOScaleY(0, 1).SetEase(Ease.InBounce);
        Airline.DOScaleZ(0, 1).SetEase(Ease.InBounce);
        print("qqqq");
    }
}

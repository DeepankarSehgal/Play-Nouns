using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class LinkOpenerFromText : MonoBehaviour
{
    public void OnPointerClick(string Link)
    {
        Application.OpenURL(Link);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Player : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        string Nickname = PlayerPrefs.GetString("Nickname");
        gameObject.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = Nickname;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

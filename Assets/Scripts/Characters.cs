using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Characters : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int characterIndex = PlayerPrefs.GetInt("characterIndex", 0);
        gameObject.transform.GetChild(characterIndex).gameObject.SetActive(true);
    }
}

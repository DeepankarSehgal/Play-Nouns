using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    public GameObject[] PlayerPrefabs;

    public int buildIndex;
    // Start is called before the first frame update
    void Start()
    {
        buildIndex = SceneManager.GetActiveScene().buildIndex;
      // AudioManager.instance.buildIndex = buildIndex;
        int characterIndex = PlayerPrefs.GetInt("characterIndex", 0);
        Instantiate(PlayerPrefabs[characterIndex], new Vector3(-0.47f, 4.0f, 0), Quaternion.identity);
    }
}

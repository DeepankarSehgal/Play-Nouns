using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChracterSelection : MonoBehaviour
{

    public GameObject[] characterPrefabs;
    public int characterSelectionIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        characterSelectionIndex = PlayerPrefs.GetInt("characterIndex", 0);
        characterPrefabs[characterSelectionIndex].SetActive(true);
    }


    public void RandomCharacter()
    {
        int charIndex = Random.Range(0, characterPrefabs.Length);

        // Turn off all GameObjects in the array
        for (int i = 0; i < characterPrefabs.Length; i++)
        {
            characterPrefabs[i].SetActive(false);
        }

        // Turn on only the GameObject at index = charIndex
        characterPrefabs[charIndex].SetActive(true);
        characterSelectionIndex = charIndex;
        PlayerPrefs.SetInt("characterIndex" , characterSelectionIndex);

    }
}

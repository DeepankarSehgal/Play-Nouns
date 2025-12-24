using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialougeManager : MonoBehaviour
{
    public GameObject[] dialogueContent;
    public GameObject dialogueContentParent;
    private int currentIndex = 0;
    private GameObject currentDialogueObject;
    private int count = 1;
    DialougeManager instance;
    public int isPlayedBefore;

    public AudioClip dialougeSfx;
    public AudioSource dialougeSfxSource;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        isPlayedBefore = PlayerPrefs.GetInt("isPlayed",0);
        if (isPlayedBefore == 1)
        {
            FindObjectOfType<PlayerMovement>().enabled = true;
            dialogueContentParent.SetActive(false);
        }
        else
        {
            if (dialogueContent.Length > 0)
            {
                PlayerPrefs.SetInt("isPlayed",1);
                currentDialogueObject = dialogueContent[currentIndex];
                currentDialogueObject.SetActive(true);
            }
        }
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            ToggleNextDialogueObject();
        }
    }

    void ToggleNextDialogueObject()
    {
        if (dialogueContentParent.activeInHierarchy)
        {
            if (currentIndex < dialogueContent.Length && count <= 6)
            {
                dialougeSfxSource.Stop();
                dialougeSfxSource.PlayOneShot(dialougeSfx);
                currentDialogueObject.SetActive(false);
                currentIndex = (currentIndex + 1) % dialogueContent.Length;
                currentDialogueObject = dialogueContent[currentIndex];
                currentDialogueObject.SetActive(true);
                count++;
            }
            else
            {
                dialougeSfxSource.Stop();
                dialougeSfxSource.PlayOneShot(dialougeSfx);
                currentDialogueObject.SetActive(false);
                dialogueContentParent.SetActive(false);
                FindObjectOfType<PlayerMovement>().enabled = true;
            }
        }
       
    }
}

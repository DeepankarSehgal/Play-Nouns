using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [Header("AudioClips")]
    public AudioClip[] backGroundSound;
    public AudioSource SoundSource;

    [SerializeField]
    private GameObject audioBtnOn;
    [SerializeField]
    private GameObject audioBtnOff;
    [SerializeField]
    private GameObject audioNext;

    public int buildIndex;
    private int nextSong = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);
        }
        else
        {
            Destroy(instance.gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        int rand = Random.Range(0, backGroundSound.Length);
        SoundSource.PlayOneShot(backGroundSound[rand]);
        buildIndex = SceneManager.GetActiveScene().buildIndex;
    }
    private void Update()
    {
        if(buildIndex == 0 )
        {
            if (audioBtnOn == null || audioNext == null || audioBtnOff == null)
            {
                audioBtnOn = GameObject.FindGameObjectWithTag("Buttons");
                audioNext = GameObject.FindGameObjectWithTag("ButtonNext");
                audioBtnOff = GameObject.FindGameObjectWithTag("ButtonOff");
                audioBtnOn.GetComponent<Button>().onClick.AddListener(PauseMusic);
                audioNext.GetComponent<Button>().onClick.AddListener(NextSong);
                audioBtnOff.GetComponent<Button>().onClick.AddListener(ResumeMusic);
                audioBtnOff.SetActive(false);
            }
            

        }
        else if (buildIndex == 1 )
        {
            if (audioBtnOn == null || audioNext == null || audioBtnOff == null)
            {
                audioBtnOn = GameObject.FindGameObjectWithTag("Buttons");
                audioNext = GameObject.FindGameObjectWithTag("ButtonNext");
                audioBtnOff = GameObject.FindGameObjectWithTag("ButtonOff");
                audioBtnOn.GetComponent<Button>().onClick.AddListener(PauseMusic);
                audioNext.GetComponent<Button>().onClick.AddListener(NextSong);
                audioBtnOff.GetComponent<Button>().onClick.AddListener(ResumeMusic);
                audioBtnOff.SetActive(false);
            }
        }
        else if (buildIndex == 2 )
        {
            if (audioBtnOn == null || audioNext == null || audioBtnOff == null)
            {
                audioBtnOn = GameObject.FindGameObjectWithTag("Buttons");
                audioNext = GameObject.FindGameObjectWithTag("ButtonNext");
                audioBtnOff = GameObject.FindGameObjectWithTag("ButtonOff");
                audioBtnOn.GetComponent<Button>().onClick.AddListener(PauseMusic);
                audioNext.GetComponent<Button>().onClick.AddListener(NextSong);
                audioBtnOff.GetComponent<Button>().onClick.AddListener(ResumeMusic);
                audioBtnOff.SetActive(false);
            }

        }
    }

    public void PauseMusic()
    {
        SoundSource.Pause();
        audioBtnOn.SetActive(false);
        audioBtnOff.SetActive(true);
    }

    public void ResumeMusic()
    {
        SoundSource.UnPause();
        audioBtnOn.SetActive(true);
        audioBtnOff.SetActive(false);
    }

    public void NextSong()
    {
        nextSong++;
        SoundSource.Stop();
        SoundSource.PlayOneShot(backGroundSound[nextSong]);
    }
}

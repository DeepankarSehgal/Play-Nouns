using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using PlayFab.ClientModels;
using PlayFab;
using Thirdweb.Examples;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public AudioClip combineSfx;

    public LeaderBoard leaderBoard;
    public UIManager uiManager;
    public int CurrentScore { get; set; }

    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _scoreText2;
    [SerializeField] private Image _gameOverPanel;
    [SerializeField] private Image _mainGameOverPanel;
    [SerializeField] private float _fadeTime = 2f;

    public float TimeTillGameOver = 1.5f;

    public StartScreenScript startScreen;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += FadeGame;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= FadeGame;
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        _scoreText.text = CurrentScore.ToString("0");
        _scoreText2.text = CurrentScore.ToString("0");

    }

    public void IncreaseScore(int amount)
    {
        CurrentScore += amount;
        GetComponent<AudioSource>().PlayOneShot(combineSfx);
        _scoreText.text = CurrentScore.ToString("0");
        _scoreText2.text = CurrentScore.ToString("0");
    }

    public void GameOver()
    {
        StartCoroutine(ResetGame());
        print("opopipip");
    }

    private IEnumerator ResetGame()
    {
        _mainGameOverPanel.gameObject.SetActive(true);
        uiManager.PopUp();
        Color startColor = _gameOverPanel.color;
        startColor.a = 0f;
        _gameOverPanel.color = startColor;

        float elapsedTime = 0f;
        while (elapsedTime < _fadeTime)
        {
            elapsedTime += Time.deltaTime;

            float newAlpha = Mathf.Lerp(0f, 1f, (elapsedTime / _fadeTime));
            startColor.a = newAlpha;
            _gameOverPanel.color = startColor;

            yield return null;
        }
    }

    public void PlayAgain(int Index)
    {
        SceneManager.LoadScene(Index);
    }

    public void PostScoreOnPlayFab()
    {
        leaderBoard.SendLeaderBoard(CurrentScore);
        if (startScreen.balancePublic == 0)
        {
           // startScreen.GetNftMedia();
        }
        else
        {
            uiManager.PopUpPostScore();
        }
    }

    public void OnUpdateUserSuccess(UpdateUserDataResult result)
    {
        Debug.Log("User Data Updated Successfully");
    }

    public void OnUpdateUserFailure(PlayFabError error)
    {
        Debug.Log("PlayFab Error: " + error.GenerateErrorReport());
    }

    private void FadeGame(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(FadeGameIn());
    }

    private IEnumerator FadeGameIn()
    {
        _gameOverPanel.gameObject.SetActive(true);
        Color startColor = _gameOverPanel.color;
        startColor.a = 1f;
        _gameOverPanel.color = startColor;

        float elapsedTime = 0f;
        while (elapsedTime < _fadeTime)
        {
            elapsedTime += Time.deltaTime;

            float newAlpha = Mathf.Lerp(1f, 0f, (elapsedTime / _fadeTime));
            startColor.a = newAlpha;
            _gameOverPanel.color = startColor;

            yield return null;
        }

        _gameOverPanel.gameObject.SetActive(false);
    }
}

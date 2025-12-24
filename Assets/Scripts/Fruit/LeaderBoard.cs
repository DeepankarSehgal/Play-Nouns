using MetaMask.SocketIOClient;
using PlayFab.ClientModels;
using PlayFab;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LeaderBoard : MonoBehaviour
{

    public GameObject rowPrefab;
    public Transform rowsParent;
    public Sprite[] rank;

    void Start()
    {
        StartCoroutine(DelayedLeaderBoard());
    }
    public void SendLeaderBoard(int score)
    {
        var request = new UpdatePlayerStatisticsRequest
        {
            Statistics = new List<StatisticUpdate>
            { new StatisticUpdate
            {
                StatisticName = "Noun",
                Value = score
            } }
        };
        PlayFabClientAPI.UpdatePlayerStatistics(request, OnSuccess, Onerror);
    }

    public void GetLeaderBoard()
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = "Noun",
            StartPosition = 0,
            ProfileConstraints = new PlayerProfileViewConstraints()
            {
                ShowDisplayName = true
            },
            MaxResultsCount = 100
        };
        PlayFabClientAPI.GetLeaderboard(request, onLeaderboardGet, Onerror);
    }

    private IEnumerator DelayedLeaderBoard()
    {
        yield return new WaitForSeconds(3);

        GetLeaderBoard();
    }


    public void onLeaderboardGet(GetLeaderboardResult result)
    {
        foreach (Transform item in rowsParent)
        {
            Destroy(item.gameObject);

        }
        foreach (var item in result.Leaderboard)
        {
            GameObject newGo = Instantiate(rowPrefab, rowsParent);
            newGo.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = (item.Position + 1).ToString() + "   :" + item.DisplayName + " " + item.StatValue.ToString();

            if(item.Position == 0)
            {
                newGo.transform.GetChild(1).GetComponent<Image>().sprite = rank[0];
            }
            else if(item.Position == 1)
            {
                newGo.transform.GetChild(1).GetComponent<Image>().sprite = rank[1];
            }
            else if (item.Position == 2)
            {
                newGo.transform.GetChild(1).GetComponent<Image>().sprite = rank[2];
            }
            else if (item.Position > 2)
            {
                newGo.transform.GetChild(1).GetComponent<Image>().sprite = rank[3];
            }
        }

    }
    // Update is called once per frame

    void OnSuccess(UpdatePlayerStatisticsResult result)
    {
        Debug.Log("Success");
    }
    void Onerror(PlayFabError playFabError)
    {
        Debug.Log(" error leadeboard");

        Debug.Log(playFabError.GenerateErrorReport());

    }
}

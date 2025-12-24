using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;



namespace YA
{
    public class GameManager : MonoBehaviour
    {
        public TMP_InputField nicknameInputField;
        public void Start()
        {
        }

        public void EnterWorld()
        {
            CheckIfUserUpdatedNickname();
            if (nicknameInputField.text != null)
            {
                SceneManager.LoadScene(1);
            }
        }

        public void CheckIfUserUpdatedNickname()
        {
            //if (PlayFabManager.instance.nicknameInputField.text != null)
            //{
            //    PlayFabManager.instance.GetNicknameFromUser();
            //}
        }
    }
}

using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using Thirdweb.Examples;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisonManager : MonoBehaviour
{
    private GameObject player;

    public AudioSource gameInteraction;
    public AudioClip sfx;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            transform.GetChild(0).gameObject.SetActive(true);
            player = collision.gameObject;
        }
    }
    private void Update()
    {
        if (transform.GetChild(0).gameObject.activeInHierarchy)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
            {
                if (transform.name == "House")
                {
                    gameInteraction.Stop();
                    gameInteraction.PlayOneShot(sfx);
                    StartCoroutine(AddDelayInScene());
                }
            }
        }
    }

    private IEnumerator AddDelayInScene()
    {
        yield return new WaitForSeconds(1);

        SceneManager.LoadScene(2);
    }

    public void EnablePlayerMovement()
    {
        player.GetComponent<PlayerMovement>().enabled = true;
    }
    public void DisablePlayerMovement()
    {
        player.GetComponent<PlayerMovement>().enabled = false;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        transform.GetChild(0).gameObject.SetActive(false);
    }
}

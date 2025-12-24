using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerLoss : MonoBehaviour
{
    private float _timer = 0f;
    public AudioClip gameOverSfx;

    private bool gameOver;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("GameOver"))
        {
            _timer += Time.deltaTime;
            if (_timer > GameManager.instance.TimeTillGameOver  && !gameOver)
            {
                if (!GetComponent<AudioSource>().isPlaying)
                {
                    GetComponent<AudioSource>().PlayOneShot(gameOverSfx);
                    print("OOOO[[[[[[[");
                }
                else
                {
                    GetComponent<AudioSource>().Stop();
                }
                GameManager.instance.GameOver();
                print("OOOO");
                ThrowFruitController.instance.isGameOver = true;
                gameOver = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 7)
        {
            _timer = 0f;
        }
    }
}

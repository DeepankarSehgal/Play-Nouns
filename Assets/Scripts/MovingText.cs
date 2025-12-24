using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingText : MonoBehaviour
{
    public float moveSpeed = 2f; // Adjust the speed as needed
    public float moveDistance = 5f; // Adjust the distance as needed
    private bool moveRight = true;

    void Update()
    {
        // Move the text object horizontally
        if (moveRight)
        {
            GetComponent<RectTransform>().Translate(Vector3.right * moveSpeed * Time.deltaTime);
        }
        else
        {
            GetComponent<RectTransform>().Translate(Vector3.left * moveSpeed * Time.deltaTime);
        }

        // Check if the text object reached the move distance
        if (Mathf.Abs(GetComponent<RectTransform>().anchoredPosition.x) >= moveDistance / 2)
        {
            // Change the direction
            moveRight = !moveRight;
        }
    }
}

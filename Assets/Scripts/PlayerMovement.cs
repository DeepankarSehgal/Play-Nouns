    using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using Photon.Pun;

public class PlayerMovement : MonoBehaviour
{

    public float speed = 5f;
    public Rigidbody2D rb;
 //   public TMP_InputField chatInputField;
   // private bool inputFieldSelected = false;
    private Vector2 targetPosition;
    Vector2 movement;
    private bool isMovingToClick = false;
    public TMP_Text nameText;
    public Animator animator;
    bool movingTowardsEgg = false;
    private GameObject currentEgg;

    [SerializeField]
    private AudioSource playerSource;

    void Start()
    {
       // chatInputField = FindFirstObjectByType<TMP_InputField>();
        nameText.text = PlayerPrefs.GetString("Nickname");
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //inputFieldSelected = EventSystem.current.currentSelectedGameObject != null;
        //if (inputFieldSelected || chatInputField.GetComponent<TMP_InputField>().isFocused)
        //{
        //    return;
        //}
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

        if (Input.GetMouseButtonDown(0))
        {
            if (hit.collider != null && hit.collider.CompareTag("Egg"))
            {
                movingTowardsEgg = true;
                currentEgg = hit.collider.gameObject; // Set currentRock to the clicked rock
                targetPosition = currentEgg.transform.position;

                if (Vector2.Distance(transform.position, currentEgg.transform.position) > 1f)
                {
                    isMovingToClick = true; // Move towards the clicked rock
                }
            }
            else
            {
                targetPosition = mousePosition;
                isMovingToClick = true;
            }
        }

        // Check for keyboard input to override click-to-move
        if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
        {
            isMovingToClick = false; // Cancel click-to-move if there's keyboard input
        }

        if (isMovingToClick)
        {
            movement = (targetPosition - (Vector2)transform.position).normalized;
            if (Vector2.Distance(transform.position, targetPosition) < 0.1f)
            {
                isMovingToClick = false;
                movement = Vector2.zero; // Stop movement when the target is reached
                //if(hit.collider.CompareTag("Rock")) RockCollision();
            }
        }
        else
        {
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");

            
        }

        animator.SetFloat("Horizontal", movement.x);
        animator.SetFloat("Vertical", movement.y);
        animator.SetFloat("Speed", movement.sqrMagnitude);

        if (movement != Vector2.zero)
        {
            // Player is moving, play the audio clip if it's not already playing
            if (!playerSource.isPlaying)
                playerSource.Play();
        }
        else
        {
            // Player is not moving, stop the audio clip
            if (playerSource.isPlaying)
                playerSource.Stop();
        }
    }


    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}



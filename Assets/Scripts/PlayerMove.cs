using System;
using UnityEngine;
using UnityEngine.UI;
public class PlayerMove : MonoBehaviour
{
    [SerializeField] float movespeed=2f;
    [SerializeField] float xPos;
    [SerializeField] float zPos;
    [SerializeField] float sidespeed=9f;
    [SerializeField] int trackNumber=1;
    [SerializeField] bool currentMove;
    [SerializeField] int moveDirection;
    [SerializeField] float jumpHeight = 2f;
    [SerializeField] float gravity = -20f;
    float verticalVelocity = 0f;
    float groundY = 1f;
    public static bool isBumped;
    
    private bool isGrounded=true;
    
    
    Animator playerAnimator;
    Animator anim;
    public Image gameOverScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isBumped = false;
        GameObject player = GameObject.FindGameObjectWithTag("Remy");
        playerAnimator= player.GetComponent<Animator>();
        anim=GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (transform.position.y <= 1.0f)
        //{

        //    isGrounded = true;
        //}
        verticalVelocity += gravity * Time.deltaTime;

        // Move player vertically
        transform.position += new Vector3(0, verticalVelocity * Time.deltaTime, 0);

        // Ground check
        if (transform.position.y <= groundY)
        {
            playerAnimator.SetBool("isJumping", false);
            transform.position = new Vector3(transform.position.x, groundY, transform.position.z);
            verticalVelocity = 0f;
            isGrounded = true;
        }
        if (!isBumped)
        {

        transform.Translate(Vector3.forward * movespeed * Time.deltaTime, Space.World);
        xPos = transform.position.x;
        zPos = transform.position.z;
        
        if (currentMove == true && moveDirection == 1)
        {
            transform.Translate(Vector3.left * movespeed * Time.deltaTime, Space.World);
            if (xPos <= trackNumber)
            {
                currentMove = false;
                moveDirection = 0;
                transform.position=new Vector3(trackNumber, 1,zPos);
            }
        }
        if (currentMove == true && moveDirection == 2)
        {
            transform.Translate(Vector3.left *-1* movespeed * Time.deltaTime, Space.World);
            if (xPos >= trackNumber)
            {
                currentMove = false;
                moveDirection = 0;
                transform.position = new Vector3(trackNumber, 1, zPos);
            }
        }
            
        }
        // Apply gravity always
        verticalVelocity += gravity * Time.deltaTime;

        // Move player vertically
        transform.position += new Vector3(0, verticalVelocity * Time.deltaTime, 0);

        // Clamp to ground
        if (transform.position.y <= groundY)
        {
            transform.position = new Vector3(transform.position.x, groundY, transform.position.z);
            verticalVelocity = 0f;
            isGrounded = true;
        }

    }
    public void LeftMove()
    {
    
            if (trackNumber == 1)
            {
                currentMove = true;
                moveDirection = 1;
                trackNumber = 0;
            }
            if (trackNumber == 2)
            {
                currentMove = true;
                moveDirection = 1;
                trackNumber = 1;
            }
        //}
    }
    public void ShowGameOverScreen()
    {
        gameOverScreen.gameObject.SetActive(true);
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Track"))
        {
            Debug.Log("Jumped over");
            playerAnimator.SetBool("isJumping", false);
            isGrounded = true;
    
        }
        if (collision.collider.CompareTag("Obstacle"))
        {
            Debug.Log("Obstacle bumped");
            playerAnimator.SetTrigger("HasFallen");
            isBumped = true;
            Invoke("ShowGameOverScreen",2f);
           
        }
    }
    public void RightMove()
    {
    
            if (trackNumber == 1)
            {
                currentMove = true;
                moveDirection = 2;
                trackNumber = 2;
            }
            if (trackNumber == 0)
            {
                currentMove = true;
                moveDirection = 2;
                trackNumber = 1;
            }
        
    }
    public void Jump()
    {
        if (isGrounded)
        {
        
            isGrounded = false;
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            playerAnimator.SetBool("isJumping", true);
        }
        
    }
}

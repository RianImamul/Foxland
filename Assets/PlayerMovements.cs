using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    public static PlayerMovements instance;
    public CharacterController2D controller;
    public Animator animator;
    public float threshold;
    public float runSpeed = 40f;
    int currentHealth = 4;
    
    
    float horizontalMove = 0f;
    bool jump = false;
    bool crouch = false;

    void Start(){
        if(instance == null){
            instance = this;
        }

        //GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");

        //foreach (GameObject obstacle in obstacles)
        //{
        //    BoxCollider2D col =
        //        obstacle.GetComponent<BoxCollider2D>();

        //    if (col == null)
        //    {
        //        col = obstacle.AddComponent<BoxCollider2D>();
        //    }

        //    col.isTrigger = false;
        //}
    }

    // Update is called once per frame
    void Update()
    {
        horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
        animator.SetFloat("Speed", Mathf.Abs(horizontalMove));
		if (Input.GetButtonDown("Jump"))
		{
            animator.SetBool("isJumping", true);
			jump = true;
		}

        if (Input.GetButtonDown("Crouch")){
            crouch = true;
        }else if(Input.GetButtonUp("Crouch")){
            crouch = false;
        }

    }

    public void OnLanding(){
        animator.SetBool("isJumping", false);
    }

    void FixedUpdate(){
        //if (transform.position.y < threshold){
        //    HealthStatus.instance.ChangeHealth(1);
        //    transform.position = new Vector3(-47, 9, 0);
        //}
        controller.Move(
            horizontalMove * Time.fixedDeltaTime, 
            crouch, 
            jump
            );
		jump = false;
		crouch = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            HealthStatus.instance.ChangeHealth(-1);
        }
    }

    private void OnTriggerEnter2D(Collider2D other){
        if(other.gameObject.CompareTag("Cherry")){
            // other.gameObject.SetActive(false);
            Destroy(other.gameObject);
        }

        if(other.gameObject.CompareTag("Gem")){
            Destroy(other.gameObject);
        }    

        if(other.gameObject.CompareTag("Musuh")){
            Destroy(other.gameObject, 0.4f);
        }
    }

    // public void currentHealthValue(){
    //     return currentHealth;
    // }
}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Katak : MonoBehaviour
{
    public Animator animator;
    public int katak = 1;
    private bool passed = false;

    private void OnTriggerEnter2D(Collider2D other){
        if (!passed)
        {
            passed = true;
            if(other.gameObject.CompareTag("Playerss")){
                animator.SetBool("isDie", true);
                // Debug.Log(animator.GetBool("isDie"));
                HealthStatus.instance.ChangeHealth(katak);
                // animator.SetBool("isDie", false);
            }
        }
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
}

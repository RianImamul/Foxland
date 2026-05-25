using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cherry : MonoBehaviour
{

    public int coin = 1;
    private bool passed = false;

    private void OnTriggerEnter2D(Collider2D other){
        if (!passed)
        {
            passed = true;
            if(other.gameObject.CompareTag("Playerss")){
                ScoringSystem.instance.ChangeScore(coin);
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

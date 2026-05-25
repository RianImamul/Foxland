using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gem : MonoBehaviour
{
    public int gem = 1;

    private void OnTriggerEnter2D(Collider2D other){
        if(other.gameObject.CompareTag("Playerss")){
            GemScore.instance.ChangeGemScore(gem);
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

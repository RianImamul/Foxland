using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthStatus : MonoBehaviour
{
    public static HealthStatus instance;
    public GameManager GameManager;
    public Sprite[] HealthSprites;
    public Image HealthUI;
    int currentHealth = 5;

    void Start(){
        if(instance == null){
            instance = this;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(currentHealth <= 0){
            GameManager.EndGame();
            currentHealth = 0;
        }else{
            HealthUI.sprite = HealthSprites[currentHealth];
        }
    }

    public void ChangeHealth(int health){
        currentHealth -= health;
    }
    
}

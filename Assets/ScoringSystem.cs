using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoringSystem : MonoBehaviour
{
    public static ScoringSystem instance;
    public TextMeshProUGUI scoreText;
    public int theScore;
    
    void Start(){
        if(instance == null){
            instance = this;
        }
    }

    public void ChangeScore(int cherry){
        theScore += cherry;
        scoreText.text = "X"+theScore.ToString();
    }

    // void OnTriggerEnter2D(Collider other){
    //     theScore += 1;
    //     scoreText.GetComponent<Text>().text = "Score = "+theScore;
    //     // if(other.gameObject.CompareTag("Cherry")){
    //     other.gameObject.SetActive(false);
    //     Destroy(other.gameObject);
    //     Debug.Log("Triggered");
    //     // }
    //     // GameObject.Destroy(gameObject);
    // }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GemScore : MonoBehaviour
{
    public static GemScore instance;
    public TextMeshProUGUI gemScoreText;
    public int score;
    
    void Start(){
        if(instance == null){
            instance = this;
        }
    }

    public void ChangeGemScore(int gem){
        score += gem;
        gemScoreText.text = "X"+score.ToString();
    }

}
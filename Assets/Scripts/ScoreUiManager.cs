using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreUiManager : MonoBehaviour
{
    public int score = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void AddPointAndUpdateScoreUi()
    {
        score ++;
        Debug.Log("Puntaje: " + score);
    }
}

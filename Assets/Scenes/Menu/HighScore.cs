using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class HighScore : MonoBehaviour
{
    public TMP_Text score; 
    int time;
    // Start is called before the first frame update
    void Start()
    {
        time = PlayerPrefs.GetInt("TotalTime",0);
        if (time <= 0)
        {
            score.enabled = false;
        }
        else
        {
            score.enabled = true;
            int min = Mathf.FloorToInt(time / 60);
            int sec = Mathf.FloorToInt(time % 60);
            string timeTxt = string.Format("{0:00}:{1:00}", min, sec);
            score.text = timeTxt;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

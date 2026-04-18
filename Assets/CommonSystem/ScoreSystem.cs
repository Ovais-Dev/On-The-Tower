using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class ScoreSystem : MonoBehaviour
{
    //public TextMeshProUGUI currentTimer;
    int index = -1;
    public TMP_Text[] currentTimerText;

    float currentTime;
    string initialText;

    bool startTimer = false;

    float totalClimbTime;
    // Start is called before the first frame update
    void Start()
    {
       foreach(var txt in currentTimerText)
        {
            txt.text += " 00:00";
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (EscManager.instance.esc) return;
        if (startTimer)
        {
            currentTime += Time.deltaTime;
            totalClimbTime += Time.deltaTime;
            UpdateTimerText();
        }
    }
    void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        string formattedTimerString = string.Format("{0:00}:{1:00}", minutes, seconds);
        currentTimerText[index].text = initialText.ToString() + formattedTimerString;
    }
    public void StopTimer()
    {
        startTimer = false;
    }
    public void InitializeNextTimer()
    {
        index++;
        currentTime = 0;
        initialText = "Tower_"+(index+1).ToString() + ": ";
        startTimer = true;
    }
    public void ActivateTheNextTimeFirst(int index)
    {
        currentTimerText[index].gameObject.SetActive(true);
    }
    public void SaveTheTimer()
    {
        PlayerPrefs.SetInt("TotalTime", Mathf.FloorToInt(totalClimbTime));
    }
}

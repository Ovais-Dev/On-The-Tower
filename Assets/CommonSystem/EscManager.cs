using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
public class EscManager : MonoBehaviour
{
    public static EscManager instance;
    [Header("Slider System")]
    public HoldingSlider handle;
    public float minMaxValue = 0.51f;
    float currentValue;

   public bool hasHoldDown = false;
    
    [Header("Esc Event")]
    public bool esc = false;
    public GameObject escPanel;
    public GameObject gameStatement;

    LandSystem ls;
    
    void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        
        ls = FindObjectOfType<LandSystem>();
        escPanel.SetActive(false);
        currentValue = 0;
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !ls.wontStop && !ls.gameHasBeenOver)
        {
            esc = true;
            escPanel.SetActive(true);
            Time.timeScale = 0;
            
            if (gameStatement.activeInHierarchy)
                gameStatement.SetActive(false);
            currentValue = 0;
            handle.SetHandlePos(currentValue);
        }
        //if (!esc) return;
        //currentValue = handle.anchoredPos.x / 197f;
        ////hasHoldDown = handle.isHandleHeld;
        //if (!hasHoldDown)
        //{
        //    if (Mathf.Abs(currentValue) < minMaxValue && currentValue != 0)
        //    {
        //        currentValue = 0;
        //        handle.SetHandlePos(currentValue);
        //        //slider.value = currentValue;
        //    }
        //    else if (currentValue < -minMaxValue)
        //    {
        //        if (currentValue != -1f)
        //        {
        //            Invoke("Exit",0.5f);
        //        }
        //        currentValue = -1f;
        //        handle.SetHandlePos(currentValue);
        //        //slider.value = currentValue;
                
        //    }
        //    else if (currentValue > minMaxValue)
        //    {
        //        if (currentValue != 1f)
        //        {
        //            Invoke("Resume", 0.5f);
        //        }
        //        currentValue = 1f;
        //        handle.SetHandlePos(currentValue);
        //        //slider.value = currentValue;
        //    }
        //}
    }
   
    public void Exit()
    {
        Application.Quit();
    }
    public void Resume()
    {
        esc = false;
        escPanel.SetActive(false);
        Time.timeScale = 1;
    }
   public void HoldTrue(bool hold)
    {
        hasHoldDown = hold;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class FadiInOut : MonoBehaviour
{
   // public GameObject transitionObj;
    public Image transitionPanel;
    public float timeToFadeInOut = 2.5f;
    bool startFade = true; // fading will start in beginning
    //two events for other script to make changes during transition
    [HideInInspector]public bool fadeShift = false; // fade-in has completed
    [HideInInspector]public bool fadeCycleCompleted = false; // fade-in - out cycle has completed
    Color initialColor;
    bool completedCycle = true;
    // Start is called before the first frame update
    void Start()
    {
        //if (transitionObj == null)
        //    transitionObj = GetComponentInParent<GameObject>();
        initialColor = transitionPanel.color;
        //startFade = true;
        initialColor.a = 0;
        transitionPanel.color = initialColor;
       
    }

    // Update is called once per frame
    
    void Update()
    {
        if (completedCycle) return;
        if (startFade)
        {
            if (initialColor.a < 1)
            {
                initialColor.a += (1f / timeToFadeInOut) * Time.deltaTime;
                transitionPanel.color = initialColor;
            }
            else
            {
                startFade = false;
                fadeShift = true;
            }
        }
        else
        {
           
            if (initialColor.a > 0)
            {

                initialColor.a -= (1f / timeToFadeInOut) * Time.deltaTime;
                transitionPanel.color = initialColor;
                // Debug.Log("Fading is in progress");
            }
            else
            {
                //transitionObj.SetActive(false);
                fadeCycleCompleted = true;
                completedCycle = true;
                //Debug.Log("Fading Done");
            }
        }
    }
    public void FadeIn()
    {
        startFade = true ;
        completedCycle = false;
        initialColor.a = 0;
        transitionPanel.color = initialColor;
        fadeCycleCompleted = false;
        fadeShift = false;
    }
    public void FadeOut()
    {
        startFade = true;
        initialColor.a = 1;
        transitionPanel.color = initialColor;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class JustFadeIn : MonoBehaviour
{
    public SpriteRenderer transitionPanel;
    public float timeToFadeInOut = 2.5f;
    bool startFade = true; // fading will start in beginning
    Color initialColor;

    [Header("ExtraStuffs")]
    public SpriteRenderer fanOfFan;
    public Material fofMat, bigFanMat;
    public float timeToChange;
    // Start is called before the first frame update
    void Start()
    {
        startFade = false;
        initialColor = transitionPanel.color;
        initialColor.a = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (startFade)
        {
            if (initialColor.a < 1)
            {

                initialColor.a += (1f / timeToFadeInOut) * Time.deltaTime;
                transitionPanel.color = initialColor;
                // Debug.Log("Fading is in progress");
            }
            else
            {
                startFade = false;
                Invoke("BeginMatChange", timeToChange);
            }
        }
    }
    public void FadeInStart()
    {
        startFade = true;
    }
    void BeginMatChange()
    {
        fanOfFan.material = fofMat;
        transitionPanel.material = bigFanMat;
    }
}

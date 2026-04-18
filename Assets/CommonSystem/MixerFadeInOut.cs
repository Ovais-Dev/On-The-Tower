using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
public class MixerFadeInOut : MonoBehaviour
{
    public AudioMixer adMixer;
    public float finalVolume = -40f;

    bool fade = false;
    float toChangeVolume;
    float newVolume = 0f;
    public float timeToChange = 2f;
    // Start is called before the first frame update
    void Start()
    {
        fade = false;
       
    }

    // Update is called once per frame
    void Update()
    {
        if (fade)
        {
            toChangeVolume = Mathf.Lerp(toChangeVolume, newVolume, timeToChange * Time.deltaTime);
            adMixer.SetFloat("Volume", toChangeVolume);
            if (Mathf.Abs(toChangeVolume - newVolume) < 0.01f)
                fade = false;
        }
    }
    public void FadeIn()
    {
        adMixer.SetFloat("Volume",finalVolume);
        toChangeVolume = finalVolume;
        newVolume = 0;
        fade = true;
    }
    public void FadeOut()
    {
        adMixer.SetFloat("Volume", 0);
        toChangeVolume = 0;
        newVolume = finalVolume;
        fade = true;
    }
}

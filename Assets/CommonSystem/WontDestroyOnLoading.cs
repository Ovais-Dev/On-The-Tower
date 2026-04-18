using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WontDestroyOnLoading : MonoBehaviour
{
    public static WontDestroyOnLoading instance;
    private AudioSource adSource;
    float initialVolume;
    public float minVolume;
    bool fade = false;
    float toChangeVolume;
    public float timeToChange = 2f;

    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        if (instance != null)
            Destroy(this.gameObject);
        else
            instance = this;
        adSource = GetComponent<AudioSource>();
        initialVolume = adSource.volume;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        if (fade)
        {
            adSource.volume = Mathf.Lerp(adSource.volume, toChangeVolume, timeToChange * Time.deltaTime);
            if (Mathf.Abs(adSource.volume - toChangeVolume) < 0.01f)
                fade = false;
        }
    }
    public void FadeIn()
    {
        adSource.volume = minVolume;
        toChangeVolume = initialVolume;
        fade = true;
    }
    public void FadeOut()
    {
        adSource.volume = initialVolume;
        toChangeVolume = minVolume;
        fade = true;
    }
}

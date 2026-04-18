using System.Collections;

using UnityEngine;

public class VolumeSystem : MonoBehaviour
{
    public AudioSource adSource; // obviously melody
    public bool hasStopped = false;
    public float againStartTimer = 8f;
    float littleVariation = 2f;
    public float realTimer;
    bool firstTime = true;
    void Start()
    {
       // StartCoroutine(IsPlaying());
    }

    // Update is called once per frame
    void Update()
    {
        if (!adSource.isPlaying && !hasStopped)
        {
            realTimer = (firstTime) ? againStartTimer + Random.Range(-littleVariation, littleVariation) : Random.Range(littleVariation+5f, littleVariation + 15f);
            hasStopped = true;
            firstTime = false;
            WontDestroyOnLoading.instance.FadeIn();
        }
        if (hasStopped)
        {
            if (realTimer < 0)
            {
                hasStopped = false;
                adSource.Play();
                WontDestroyOnLoading.instance.FadeOut();
            }
            else
            {
                realTimer -= Time.deltaTime;
            }
        }
    }
    //IEnumerator IsPlaying()
    //{
    //    yield return new WaitUntil(() => !adSource.isPlaying);
       
    //}
}

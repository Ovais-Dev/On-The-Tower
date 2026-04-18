using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fan : MonoBehaviour
{
    public string fanName;
    [SerializeField] private ParticleSystem alignEffect;
    [HideInInspector] public bool hasAttached = false;
    [SerializeField] private float newRotSpeed = 30f;
    Rotation rot;
    // Start is called before the first frame update
    void Start()
    {
        rot = GetComponent<Rotation>();
    }

    // Update is called once per frame
    void Update()
    {
        if (hasAttached)
        {
            hasAttached = false;
            alignEffect.Play();
            rot.rotationSpeed = newRotSpeed;
        }
    }
}

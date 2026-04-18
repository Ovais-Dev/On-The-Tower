using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GettingDragForTransition : MonoBehaviour
{
    public Transform toDrag;
    public Vector2 targetPos;
    public float lerpTime;

    public bool drag = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (drag)
        {
            transform.position = Vector2.Lerp(toDrag.position, targetPos, lerpTime * Time.deltaTime);
        }
    }
}

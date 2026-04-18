using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float rotationSpeed = 5f;
    public Transform toRotate;

    [SerializeField] private bool lerpRotation;
    Quaternion lerpingQuaternion;

    //[SerializeField] private float lerpSpeed;
    float lerpingAngle;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!lerpRotation)
        toRotate.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        else
        {
           // Debug.Log("Quatenion");
            Quaternion qut = Quaternion.Lerp(toRotate.rotation, lerpingQuaternion, rotationSpeed * Time.deltaTime);
            toRotate.rotation = qut;
        }
    }
    public void InitializeRotation()
    {
        lerpingAngle += -90f;
       
        lerpingQuaternion = Quaternion.AngleAxis(lerpingAngle, Vector3.forward);
    }
    public void DisableLerpRotation()
    {
        lerpRotation = false;
    }
}

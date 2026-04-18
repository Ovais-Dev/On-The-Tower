using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSystem : MonoBehaviour
{

    [SerializeField] private Transform cameraPos;
    [SerializeField] private Transform boxPos;

    public Vector2 xClamp, yClamp;
    public float followSpeed = 2f;
    public float tempSpeed;
    //Vector2 currentPos;
    Vector2 followPos;
    public float moveRange = 2f;
    public bool isCameraMoving;

    ScoreSystem ss;
    Rigidbody2D rb;
    //public float fallTime;
    //float timer;
    //float maxYBoxPos;
    public float maxRangeForSpeed = 15f;
    Box box;
    bool initially = true;
    [Header("Color")]
    public Color[] camBackGroundColor;
    [SerializeField] private LineRenderer draggingLine;
    public Gradient[] lrGradients;
    // Start is called before the first frame update
    void Start()
    {
        followPos = cameraPos.position;
        box = boxPos.GetComponent<Box>();
        ss = FindObjectOfType<ScoreSystem>();
        //currentPos = boxPos.position;
        //timer = fallTime;
        tempSpeed = followSpeed;
        rb = boxPos.GetComponent<Rigidbody2D>();
        //maxYBoxPos = boxPos.position.y;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (Vector2.Distance(followPos, boxPos.position) > moveRange || isCameraMoving)
        {
            cameraPos.position = Vector3.MoveTowards(cameraPos.position, new Vector3(Mathf.Clamp(boxPos.position.x, xClamp.x, xClamp.y), Mathf.Clamp(boxPos.position.y, yClamp.x, yClamp.y), -10f), tempSpeed * Time.fixedDeltaTime);
            followPos = Vector2.MoveTowards(followPos, boxPos.position, tempSpeed * Time.fixedDeltaTime);
        }
    }

    void Update()
    {
        if (!isCameraMoving)
        {
            if(tempSpeed!=followSpeed)
                tempSpeed = followSpeed;
        }
        if (Vector2.Distance(followPos,boxPos.position)>moveRange || isCameraMoving) 
        {
            isCameraMoving = true;
            
                //maxYBoxPos = boxPos.position.y;*/
            if (Mathf.Abs(boxPos.position.y-cameraPos.position.y) > maxRangeForSpeed)
            {
                 tempSpeed = followSpeed * 3f;
                
            }
            //if (timer <= 0)
            //{
            //    tempSpeed = followSpeed * 3f;
            //}
        }
        if (Vector2.Distance(followPos,boxPos.position)<0.01f&&isCameraMoving&&box.grouned&&rb.velocity.magnitude<0.01f)
        {
           // maxYBoxPos = boxPos.position.y;
            isCameraMoving = false;
            if (initially)
            {
                box.boxControl = true;
                ss.InitializeNextTimer();
                initially = false;
            }
            //timer = fallTime;
        }
    }
    public void BoxTransformChange(Transform boxTran)
    {
        boxPos = boxTran;
        box = boxPos.GetComponent<Box>();
        rb = boxPos.GetComponent<Rigidbody2D>();
        initially = true;
       // maxYBoxPos = boxPos.position.y;
    }
    public void ChangeColorSystem(int index)
    {
        cameraPos.GetComponent<Camera>().backgroundColor = camBackGroundColor[index];
        //draggingLine.colorGradient = lrGradients[index];
    }
}

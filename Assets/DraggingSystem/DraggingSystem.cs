using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DraggingSystem : MonoBehaviour
{
    public static DraggingSystem instance;

    public Box jumpingBox;
    public Camera cam;
    [Header("Hell Jump")]
    public float force;

    Vector2 firstPoint;
    Vector2 finalPoint, tempFinalPoint;
    float dragDist;

    public float maxDragDist = 8f;
    
    Vector2 mousePos;
    LineRenderer lr;
    Vector2 dir;
    
    CameraSystem cm;

    public GameObject gameStatement;

    public AudioSource dragOutSfx;
    bool mouseDown = false;
    //bool hasDownFirst = false;
    private void Awake()
    {
        instance = this;

    }
    // Start is called before the first frame update
    void Start()
    {
        lr = GetComponent<LineRenderer>();
        cm = FindObjectOfType<CameraSystem>();
        gameStatement.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (EscManager.instance.esc) { if (lr.enabled) lr.enabled = false; return; }
        if (cm.isCameraMoving) return;
        if (!jumpingBox.draggingSystem)
        {
            if (lr.enabled)
                lr.enabled = false;
            return;
        }
        mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
       if(!mouseDown)
            firstPoint = mousePos;
        if (Input.GetMouseButtonDown(0))
        {
            lr.enabled = true;
            mouseDown = true;
           // firstPoint = mousePos;
            finalPoint = mousePos;
            lr.SetPosition(0, firstPoint);
            lr.SetPosition(1, finalPoint);
        }
        if (mouseDown)
        {
            if (Input.GetMouseButton(0))
            {
                tempFinalPoint = mousePos;
                dir = (tempFinalPoint - firstPoint).normalized;
                if (Vector2.Distance(firstPoint, tempFinalPoint) > maxDragDist)
                {
                    finalPoint = firstPoint + dir * maxDragDist;
                }
                else
                {
                    finalPoint = tempFinalPoint;
                }
                lr.SetPosition(1, finalPoint);
            }
            if (Input.GetMouseButtonUp(0))
            {
                if (gameStatement.activeInHierarchy)
                    gameStatement.SetActive(false);
                Shoot(finalPoint, firstPoint);
                finalPoint = Vector2.zero;
                finalPoint = Vector2.zero;
                lr.SetPosition(0, Vector2.zero);
                lr.SetPosition(1, Vector2.zero);
                tempFinalPoint = Vector2.zero;
                lr.enabled = false;
                dragOutSfx.Play();
                mouseDown = false;
                // hasDownFirst = false;
            }
        }
    }
    void Shoot(Vector2 final, Vector2 initial)
    {
        Vector2 dir = initial - final;
        dir.Normalize();
        dragDist = Vector2.Distance(final, initial);
        jumpingBox.Shoot(dir, dragDist * force);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
public class MenuDrag : MonoBehaviour
{
   

    Vector2 firstPoint;
    Vector2 finalPoint, tempFinalPoint;
    float dragDist;

    public float maxDragDist = 8f;
    public float forceMultiplier;
    Vector2 mousePos;
    LineRenderer lr;
    Vector2 dir;

    public Rigidbody2D rb1, rb2;
    Transform aboveDragTrans, belowDragTrans;
    public bool play, exit;
    //bool hasDownFirst = false;
    public GameObject holdDragObjects;

    public AudioMixer auMixer;
    public AudioSource jumpSound;
    private void Awake()
    {
    }
    // Start is called before the first frame update
    void Start()
    {
        SetResolution();
        lr = GetComponent<LineRenderer>();
        aboveDragTrans = rb1.transform;
        belowDragTrans = rb2.transform;
        play = false;
        exit = false;
        holdDragObjects.SetActive(true) ;
        auMixer.SetFloat("Volume", 0);
    }
    void SetResolution()
    {
        int height = Screen.height;
        int width = Mathf.FloorToInt(16f / 9 * height);
        Screen.SetResolution(width, height, true);
    }

    // Update is called once per frame
    void Update()
    {
        if (play || exit) return;
        if (aboveDragTrans.position.y > -7f)
        {
            play = true;
            rb1.velocity = Vector2.zero;
            rb1.isKinematic = true;
            aboveDragTrans.GetComponent<GettingDragForTransition>().drag = true;
            Invoke("Play", 2.5f);
        }
        if (belowDragTrans.position.y < 7f)
        {
            exit = true;
            rb2.velocity = Vector2.zero;
            rb2.isKinematic = true;
            belowDragTrans.GetComponent<GettingDragForTransition>().drag = true ;
            Invoke("Exit", 2.5f);
        }

        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (Input.GetMouseButtonDown(0))
        {
            lr.enabled = true;
            firstPoint = mousePos;
            finalPoint = mousePos;
            lr.SetPosition(0, firstPoint);
            lr.SetPosition(1, finalPoint);
        }
        if (Input.GetMouseButton(0))
        {
            
            // lr.enabled = true;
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
            if (holdDragObjects.activeInHierarchy)
                holdDragObjects.SetActive(false);
            Shoot(finalPoint, firstPoint);
            finalPoint = Vector2.zero;
            finalPoint = Vector2.zero;
            lr.enabled = false;
            lr.SetPosition(0, Vector2.zero);
            lr.SetPosition(1, Vector2.zero);
            tempFinalPoint = Vector2.zero;
            jumpSound.Play();
        }
    }
    void Shoot(Vector2 final, Vector2 initial)
    {
        Vector2 dir = initial - final;
        dir.Normalize();
        dragDist = Vector2.Distance(final, initial);
        if (dir.y > 0)
        {
            if (Mathf.Abs(rb2.velocity.y) < 1)
                rb1.AddForce(dir * forceMultiplier * dragDist, ForceMode2D.Impulse);
        }
        else
        {
            if (Mathf.Abs(rb1.velocity.y) < 1)
                rb2.AddForce(dir * forceMultiplier * dragDist, ForceMode2D.Impulse);
        }
    }
    public void Exit()
    {
        Application.Quit();
    }
    public void Play()
    {
        SceneManager.LoadScene("Tower");
    }
}

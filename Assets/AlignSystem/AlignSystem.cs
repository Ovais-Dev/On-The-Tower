using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlignSystem : MonoBehaviour
{
    public static AlignSystem instance;
    
    //public string fanName;
    public Transform fanTransform;
    Fan fan;
    //public string boxName;
    public Transform boxTransform;
    Box box;
    float timer = 2f;

    float alignAngle;
    public static bool totallyAligned = false;

    ScoreSystem ss;
    public AudioSource alignSfx;
    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        ss = FindObjectOfType<ScoreSystem>();
        // landSystem = FindObjectOfType<LandSystem>();
        //Invoke("DelayTheAssignment", 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.F))
        //{
        //    boxTransform.position = fanTransform.position;
        //}
        if (fan == null) return;
        
        if (!box.grouned) return;
        if (box.GetComponent<Rigidbody2D>().velocity.magnitude > 0.01f) return;
        if (Vector2.Distance(boxTransform.position, fanTransform.position) <= 2f)
        { /*if (timer != 2f) timer = 2f*/
            boxTransform.position = fanTransform.position;
            box.boxControl = false;
            ss.StopTimer();
            box.GetComponent<Rigidbody2D>().isKinematic = true;
            //if (timer <= 0f)
            //{
            alignAngle = Vector2.Angle(Vector2.up, fanTransform.up) * Mathf.Deg2Rad; // convert into radians
            if (Mathf.Abs(Mathf.Cos(alignAngle)) < 0.01f || Mathf.Abs(Mathf.Sin(alignAngle)) < 0.01f)
            {
                boxTransform.parent = fanTransform;
                box.Aligned();
                fan.hasAttached = true;
                boxTransform.rotation = fanTransform.rotation;
                fan = null;
                totallyAligned = true;
                alignSfx.Play();
            }
        }
        //}
        //else { timer -= Time.deltaTime; }
        
    }
    public void AssignBoxAndFan(Box newBox, TowerSystem tw)
    {
        box = newBox;
        boxTransform = box.transform;
        fan = tw.GetComponentInChildren<Fan>();
        fanTransform = fan.transform;
    }
}

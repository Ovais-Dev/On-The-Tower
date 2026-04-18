using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
public class LandSystem : MonoBehaviour
{

    public int currentSystemIndex;
    public TowerSystem[] towers;
    public Box[] boxes;
    Rigidbody2D[] rb = new Rigidbody2D[4];
    CameraSystem cs;
    FadiInOut fadeInOut;
    Rotation rot;
    ScoreSystem ss;
    public float angle; //check align system of landsystem
    public float currentAngle;
    public bool inRotation = false;

    public Transform fanOfFan; // main rotatory fan;
    public GameObject currentCamera, fanOfFanCamera;
    public Animator animCamAnimator;

    public GameObject gameOverPanel;
    public bool gameHasBeenOver = false;

    [Header("Audio Controls")]
    //public AudioSource windBlowing;
   // float initialVolume;
    public MixerFadeInOut mxFade;

    public bool wontStop = false;
    // Start is called before the first frame update
    void Start()
    {
        gameHasBeenOver = false;
        gameOverPanel.SetActive(false);
        cs = FindObjectOfType<CameraSystem>();
        rot = GetComponent<Rotation>();
        fadeInOut = FindObjectOfType<FadiInOut>();
        ss = FindObjectOfType<ScoreSystem>();
        EnablingTowerSystem();
        for (int i = 0; i < boxes.Length; i++)
        {
            rb[i] = boxes[i].GetComponent<Rigidbody2D>();
        }
        RbKinematic(currentSystemIndex);
        AlignSystem.instance.AssignBoxAndFan(boxes[currentSystemIndex], towers[currentSystemIndex]);

        currentAngle = Vector2.Angle(Vector2.up, fanOfFan.up);
        //initialVolume = windBlowing.volume;
    }
    
    // Update is called once per frame
    void Update()
    {
        if (gameHasBeenOver)
        {
            return;
        }
        if (AlignSystem.totallyAligned)
        {
            wontStop = true;
            Invoke("StartTransition", 2f);
            Invoke("StartRotation", 3f);
            AlignSystem.totallyAligned = false;
        }
        if (!inRotation)
        {
            if (fadeInOut.fadeShift)
            {
                currentCamera.SetActive(false);
                fanOfFanCamera.SetActive(true);
                fadeInOut.fadeShift = false;
                mxFade.FadeOut();
               // adMixer.SetFloat("Volume", toChangeMixerVolume);
            }
            if (fadeInOut.fadeCycleCompleted)
            {
                inRotation = true;
                fadeInOut.fadeCycleCompleted = false;
                if (currentSystemIndex >= 3)
                {
                    gameHasBeenOver = true;
                    Invoke("DelayGameOver", 1f);
                    
                }
            }
        }
       
        if (inRotation)
        {
            angle = Vector2.Angle(Vector2.up, fanOfFan.up);
            if((Mathf.Abs(Mathf.Cos(angle * Mathf.Deg2Rad))<0.01f || Mathf.Abs(Mathf.Sin(angle * Mathf.Deg2Rad)) < 0.01f)&&Mathf.Abs(angle-currentAngle)>20f){
                currentAngle = angle;
                currentSystemIndex++;
               
                    rot.enabled = false;
                    Invoke("StartTransition", 2f);
                
                    
                
                fanOfFan.rotation = Quaternion.AngleAxis(currentSystemIndex * -90, fanOfFan.forward);
                //transform.rotation = Quaternion.AngleAxis(currentSystemIndex * -90, fanOfFan.up);
            }
            if (fadeInOut.fadeShift)
            {
                currentCamera.SetActive(true);
                fanOfFanCamera.SetActive(false);
                EnablingTowerSystem();
                fadeInOut.fadeShift = false;
                ss.ActivateTheNextTimeFirst(currentSystemIndex);
                cs.ChangeColorSystem(currentSystemIndex);
                // adMixer.SetFloat("Volume", 0);
                mxFade.FadeIn();
            }
            if (fadeInOut.fadeCycleCompleted)
            {
                ChangeTheAssignment();
                inRotation = false;
                fadeInOut.fadeCycleCompleted = false;
                wontStop = false;
            }
        }
    }
    void StartTransition()
    {
        fadeInOut.FadeIn();
    }
    void StartRotation()
    {
        rot.enabled = true;
        if (currentSystemIndex >= 3)
        {
            rot.DisableLerpRotation();
            rot.enabled = true;
            rot.rotationSpeed = -120f;
            ss.SaveTheTimer();
        }
        else
            rot.InitializeRotation();
    }
    void DelayGameOver()
    {
        JustFadeIn jsf = FindObjectOfType<JustFadeIn>();
        jsf.FadeInStart();
        animCamAnimator.SetTrigger("ZoomOut");
        Invoke("FinalGameOver", 15f);
    }
    void FinalGameOver()
    {
        gameOverPanel.SetActive(true);
        Invoke("SceneChange", 15f);
    }
    void SceneChange()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }
    void ChangeTheAssignment()
    {
        AlignSystem.instance.AssignBoxAndFan(boxes[currentSystemIndex], towers[currentSystemIndex]);
        RbKinematic(currentSystemIndex);
    }
    void RbKinematic(int index)
    {
        for(int i = 0; i < boxes.Length; i++)
        {
            if(towers[index].GetComponentInChildren<Box>() == boxes[i])
            {
                rb[i].bodyType = RigidbodyType2D.Dynamic;
                boxes[i].boxControl = true;
                DraggingSystem.instance.jumpingBox = boxes[i];
                cs.BoxTransformChange(boxes[i].transform);
                //Debug.Log(i);
            }
            else
            {
                rb[i].isKinematic = true;
                boxes[i].boxControl = false;
            }
        }
    }
    void EnablingTowerSystem()
    {
        foreach (TowerSystem tower in towers)
        {
            // tower.transform.rotation = Quaternion.AngleAxis(tower.towerNo * 90, Vector3.up);
            if (tower.towerNo != currentSystemIndex)
                tower.gameObject.SetActive(false);
            else
                tower.gameObject.SetActive(true);
        }
    }
}

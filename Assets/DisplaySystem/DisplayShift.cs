using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class DisplayShift : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       // Display.Activate(1);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            ShiftDisplay(1);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            ShiftDisplay(0);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
    }
    public void ShiftDisplay(int index)
    {
        Debug.Log("Clicked: "+ index);
        Debug.Log(Display.displays.Length);
        if (index <= Display.displays.Length)
        {
            Display.displays[index].Activate();
        }
        PlayerPrefs.SetInt("UnitySelectMonitor", index);
    }
}

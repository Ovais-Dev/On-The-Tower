using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class HoldingSlider : MonoBehaviour
{
    [SerializeField] private RectTransform handle;
    [SerializeField] private RectTransform handleSlideArea;
    [SerializeField] private float clampXPos = 197f;
    [SerializeField] private float controlledSpeed = 5f;
    Vector2 mousePos;
    public Vector2 anchoredPos;
    
    bool isHolding = false; // set
    public bool isHandleHeld => isHolding; // for get
    private void Start()
    {
        anchoredPos = handle.anchoredPosition;
        
        
    }
    private void Update()
    {
        if (!isHolding) return;
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        anchoredPos.x = mousePos.x * handleSlideArea.rect.xMax / 15f;

        handle.anchoredPosition = Vector2.Lerp(handle.anchoredPosition,new Vector2(Mathf.Clamp(anchoredPos.x, -clampXPos,clampXPos), anchoredPos.y),controlledSpeed*Time.deltaTime);
    }
    public void Hold(bool hold)
    {
        isHolding = hold;
    }
    public void SetHandlePos(float xPos)
    {
        anchoredPos.x = xPos * handleSlideArea.rect.xMax;
        handle.anchoredPosition = anchoredPos;
    }
}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour
{
    public string boxName;
    Rigidbody2D rb;
    public LayerMask whatIsGround;
    //public LayerMask checkLayer;
    public Transform beneathPoint;
    public Transform aboveGroundCheck;
    public float radius = 0.3f;
    public float checkRadius = 1f;

    public bool draggingSystem = false;
    [HideInInspector]public bool grouned = true;
    
    public bool boxControl = true;

    [Header("Aligned")]
    [SerializeField] private Color highlightedColor;
    [SerializeField] private ParticleSystem alignedEffect;

    Animator boxAnim;
    //[SerializeField] private GameObject hitAudioObj;
    void Start()
    {
        boxAnim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        boxControl = false;
        //myCol = GetComponent<Collider2D>();
        //checkLayer = LayerMask.NameToLayer("NewGround");
       // Physics2D.IgnoreLayerCollision(8, 10, true);
    }
    
    void Update()
    {
        if (!boxControl) { draggingSystem = false; return; }
        Collider2D col = Physics2D.OverlapCircle(beneathPoint.position, radius, whatIsGround);
        
        if (col != null)
        {
            grouned = true;
            
            
            if (rb.velocity.magnitude<0.01f)
                draggingSystem =  true;
        }
        else
        {
            draggingSystem = false;
            grouned = false;
           
        }
        Collider2D[] checkWhenWithinGround = Physics2D.OverlapCircleAll(aboveGroundCheck.position, checkRadius, whatIsGround);
        if (checkWhenWithinGround.Length>0)
        {
            Physics2D.IgnoreLayerCollision(10, 8, true);
            Physics2D.IgnoreLayerCollision(10, 9, true);
        }
        else
        {
            Physics2D.IgnoreLayerCollision(10, 8, false);
            Physics2D.IgnoreLayerCollision(10, 9, false);
        }
        /*if(grouned && rb.velocity.y<-20 && checkWhenWithinGround.Length == 0)
        {
            AudioEffect();
            Debug.Log("Rb Vel: " + rb.velocity.y);
        }*/
    }
   /* void AudioEffect()
    {
        Instantiate(hitAudioObj, beneathPoint.position, Quaternion.identity);
    }*/
    public void Shoot(Vector2 dir, float force)
    {
        rb.AddForce(dir * force, ForceMode2D.Impulse);
        boxAnim.Play("Box");
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        //if (collision.collider.gameObject.layer == LayerMask.NameToLayer("NewGround") || collision.collider.istou)
        //{
        //    othercol = collision.collider;
        //}
    }
    public void Aligned()
    {
        alignedEffect.Play();
        GetComponent<SpriteRenderer>().color = highlightedColor;
        GetComponent<SpriteRenderer>().sortingLayerName = "TopLayer";
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(aboveGroundCheck.position, checkRadius);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float movespeed = 4f;
    public float jumpheight = 5f;
    [SerializeField] private int jumpcount = 1;
    [SerializeField] private int currentjumpcount = 0;
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    [SerializeField] private BoxCollider2D feet;
    private InputAction moveinput;
    private InputAction jumpinput;
    private Vector2 movevect;
    private Vector2 targetvel;
    [SerializeField] private float accelcoeff = 5f;
    [SerializeField] private int jumpqueue = 0;
    [SerializeField] private int jumpbuffer = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveinput = InputSystem.actions.FindAction("Move");
        jumpinput = InputSystem.actions.FindAction("Jump");
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        movevect = moveinput.ReadValue<Vector2>();
        targetvel = new Vector2 (movevect.x * movespeed, 0);
        jumpqueue = Mathf.Max(0, jumpqueue - 1);
        if (jumpinput.triggered)
        {
            jumpqueue = jumpbuffer;
        }

    }

    void FixedUpdate()
    {
        if (jumpqueue > 0 && currentjumpcount > 0)
        {
            anim.SetTrigger("Jump");
            rb.linearVelocity = new Vector2 (rb.linearVelocity.x, jumpheight);
            currentjumpcount--;
            jumpqueue = 0;
        }

        rb.linearVelocity = new Vector2 (Mathf.Lerp(rb.linearVelocity.x, targetvel.x, 1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime)), rb.linearVelocity.y);
        
        if(targetvel.x > 0.1f)
        {
            sr.flipX = false;
            anim.SetBool("Moving", true);
        }

        else if(targetvel.x < -0.1f)
        {
            sr.flipX = true;
            anim.SetBool("Moving", true);
        }
        
        else
        {
            anim.SetBool("Moving", false);
        }

        if(rb.linearVelocity.y > 0.1f)
        {
            anim.SetBool("GoingUp", true);
            anim.SetBool("GoingDown", false);
        }
        else if (rb.linearVelocity.y < -0.1f)
        {
            anim.SetBool("GoingUp", false);
            anim.SetBool("GoingDown", true);
        }
    }

    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Ground"))
        {
            if(coll.otherCollider == feet)
            {
                currentjumpcount = jumpcount;
                anim.SetBool("GoingUp", false);
                anim.SetBool("GoingDown", false);
            }
        }
    }
    void OnCollisionExit2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Ground"))
        {
            if(coll.otherCollider == feet)
            {
                currentjumpcount = (currentjumpcount == jumpcount) ? currentjumpcount - 1 : currentjumpcount;
            }
        }
    }
}
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class NewPlayerBehaviour : MonoBehaviour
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
    private InputAction blockinput;
    private InputAction shootinput;
    private Vector2 movevect;
    private Vector2 targetvel;
    [SerializeField] private float accelcoeff = 5f;
    [SerializeField] public float jumpqueue = 0f;
    [SerializeField] public float jumpbuffer = 5f;
    [SerializeField] private float coyote = -1f;
    [SerializeField] private bool coyotereduced = false;
    [SerializeField] private Vector3 blockoffset = new Vector3 (1, 0, 0);
    private int shootqueue = 0;
    private Camera maincam;
    [SerializeField] private GameObject bulletprefab;
    [SerializeField] private GameObject blockprefab;
    private Vector3 mousepos;
    [SerializeField] private float bulletspeed = 8f;
    [SerializeField] private float bulletcooldown = 0.1f;
    private float bulletcooldowncounter = 0f;
    [SerializeField] private Vector3 respawnpoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveinput = InputSystem.actions.FindAction("Move");
        jumpinput = InputSystem.actions.FindAction("Jump");
        blockinput = InputSystem.actions.FindAction("Interact");
        shootinput = InputSystem.actions.FindAction("Attack");
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        maincam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        movevect = moveinput.ReadValue<Vector2>();
        targetvel = new Vector2 (movevect.x * movespeed, 0);
        jumpqueue = Mathf.Max(0, jumpqueue - Time.deltaTime);
        coyote = Mathf.Max(0, coyote - Time.deltaTime);
        bulletcooldowncounter = Mathf.Max(0, bulletcooldowncounter - Time.deltaTime);
        if(coyote == 0  && !coyotereduced)
        {
            currentjumpcount--;
            coyotereduced = true;
        }
        if (jumpinput.triggered)
        {
            jumpqueue = jumpbuffer;
        }
        if (shootinput.triggered && !EventSystem.current.IsPointerOverGameObject())
        {
            shootqueue = 1;
            Vector2 mousescreenpos = Mouse.current.position.ReadValue();
            mousepos = maincam.ScreenToWorldPoint(mousescreenpos);
        }

        if (blockinput.triggered)
        {
            Instantiate(blockprefab, transform.position + new Vector3 (sr.flipX ? -blockoffset.x : blockoffset.x, blockoffset.y, blockoffset.z), transform.rotation);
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

        if(shootqueue > 0 && bulletcooldowncounter == 0)
        {
            GameObject bullet = Instantiate(bulletprefab, transform.position, transform.rotation);
            Rigidbody2D bulletrb = bullet.GetComponent<Rigidbody2D>();
            bulletrb.linearVelocity = new Vector2(
                bulletspeed * (mousepos.x - transform.position.x) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y)),
                bulletspeed * (mousepos.y - transform.position.y) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y))
            );
            shootqueue--;
            bulletcooldowncounter = bulletcooldown;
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
                if(currentjumpcount == jumpcount){
                    coyote =  jumpbuffer;
                    coyotereduced = false;
                }
                else
                {
                    coyote = 0;
                    coyotereduced = true;
                }
            }
        }
    }

    public void Respawn(){
        transform.position = respawnpoint;
    }
}
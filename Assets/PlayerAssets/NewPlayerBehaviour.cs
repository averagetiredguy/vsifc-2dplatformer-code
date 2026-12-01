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
    private InputAction shootinput;
    private Vector2 movevect;
    private Vector2 targetvel;
    [SerializeField] private float accelcoeff = 5f;
    [SerializeField] public float jumpqueue = 0f;
    [SerializeField] public float jumpbuffer = 5f;
    private int shootqueue = 0;
    [SerializeField] private float coyote = -1f;
    [SerializeField] private bool coyotereduced = false;
    private Camera maincam;
    [SerializeField] private GameObject bulletprefab;
    [SerializeField] private Sprite poop1;
    [SerializeField] private Sprite poop2;
    [SerializeField] private Sprite poop3;
    [SerializeField] private float bulletspeed = 8f;
    [SerializeField] private float bulletoffsetdist = 0.707f;
    [SerializeField] private float bulletcooldown = 0.1f;
    private float bulletcooldowncounter = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveinput = InputSystem.actions.FindAction("Move");
        jumpinput = InputSystem.actions.FindAction("Jump");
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
            Vector2 mousescreenpos = Mouse.current.position.ReadValue();
            Vector3 mousepos = maincam.ScreenToWorldPoint(mousescreenpos);
            Vector3 bulletspawnoffset = new Vector3 (
                bulletoffsetdist * (mousepos.x - transform.position.x) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y)),
                bulletoffsetdist * (mousepos.y - transform.position.y) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y)), 
                0
            );
            int rand = Random.Range(0,4);
            GameObject bullet = Instantiate(bulletprefab, transform.position + bulletspawnoffset, transform.rotation);
            Rigidbody2D bulletrb = bullet.GetComponent<Rigidbody2D>();
            SpriteRenderer bulletsr = bullet.GetComponent<SpriteRenderer>();
            bulletsr.sprite = (rand == 0) ? poop1 : (rand == 1) ? poop2 : poop3;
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
}
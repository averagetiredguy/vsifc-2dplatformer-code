using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float movespeed = 4f;
    public float jumpheight = 5f;
    [SerializeField] private int jumpcount = 1;
    [SerializeField] private int currentjumpcount = 0;
    private Rigidbody2D rb;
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
            rb.linearVelocity = new Vector2 (rb.linearVelocity.x, jumpheight);
            currentjumpcount--;
            jumpqueue = 0;
        }
        rb.linearVelocity = new Vector2 (Mathf.Lerp(rb.linearVelocity.x, targetvel.x, 1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime)), rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Ground"))
        {
            if(coll.otherCollider == feet)
            {
                currentjumpcount = jumpcount;
            }
        }
    }
}
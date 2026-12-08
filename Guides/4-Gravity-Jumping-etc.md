# Gravity, Jumping, etc.

## Collider 2Ds

Before we add gravity to anything, we first need to have a platform for the player to land on. Make another square and name it "Platform" or something. Also, make a new tag titled "Ground" and give the platform the new tag, and move it below the player.

In the inspector, give the new platform a **static** Rigidbody2D and a *Box Collider 2D.* The box collider automatically resizes according the scale of the square GameObject, and prevents other GameObjects with colliders from crossing it.

If you start the game and move around, you should stop when you try to run into it, you should stop in place.

## Differences between Rigibody2D types
It's probably best to explain this now so:

***Static***

Not affected by gravity; Does not have linear / angular velocity (can only edit position / rotation in scripts directly); Used for platforms

***Kinematic***

Not affected by gravity; Has linear / angular velocity; Used for projectiles / anything else without gravity

***Dyanamic***

Affected by gravity; Has linear / angular velocity; Used for everything else

## Jumping

### Variables

Now that we have a platform, we can finally and the jumping code.

Define another *private* **InputAction** `jumpinput` with `moveinput`. Also define a *private* **float** `jumpheight`, **int** `jumpcount` & `currentjumpcount`. These are pretty self-explanatory in what they do. Set `jumpheight` to *6f* as a placeholder, `jumpcount` to 1 and `currentjumpcount` to 0.

I didn't mention this earlier, but you can use `[SerializeField]` before defining a *private* variable to show it in the editor. The reason you would want to do this is since *public* variables can be accessed by every script in the project. 

You normally don't want this other than maybe the player's movement speeds as it may cause some weird bugs if you use a common name for variables in different scripts. E.g. if you're programming the enemy's AI and you create a variable *movespeed,* it may use the player's movement speed and the code will break.

You can also put `[Header("string")]` to create sections in the edditor. Isn't really useful but you can section of movement speed variable to debugging tools etc.

### Reading inputs

In `void Start()`, write `jumpinput = InputSystem.actions.FindAction("Jump")`, same as the move input. It's worth noting that *Jump* is a button, whereas *Move* is some weird Vector2 thing. You can get when *Jump* is pressed with `jumpinput.triggered` (a boolean)

In `void Update()`, you can just put:
```
    if (jumpinput.triggered)
    {
        rb.linearVelocity = new Vector2 (rb.linearVelocity.x, jumpheight);
        currentjumpcount--;
    }
```

Since the current code still has the previous 2D movement, we have to remove it and apply `Lerp` to **only** to rb.linearVelocity.x. Instead of Vector2.Lerp, we need to use Mathf.Lerp and set the linear velocity with `rb.linearVelocity = new Vector2(...)`. ***Mathf*** is Unity's built-in equivelent to Python's *math* module for using C# for game dev. Also change `targetvel` to only use `movevect.x`.

In `void FixedUpdate()`, write `rb.linearVelocity = new Vector2 (Mathf.Lerp(rb.linearVelocity.x, targetvel.x, 1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime)), rb.linearVelocity.y);`

Right now, the consolidate code is:

```
using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float movespeed = 8f;
    public float jumpheight = 6f;
    [SerializeField] private int jumpcount = 1;
    [SerializeField] private int currentjumpcount = 0;
    private Rigidbody2D rb;
    private InputAction moveinput;
    private InputAction jumpinput;
    private Vector2 movevect;
    private Vector2 targetvel;
    [SerializeField] private float accelcoeff = 5f;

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
        if (jumpinput.triggered)
        {
            rb.linearVelocity = new Vector2 (rb.linearVelocity.x, jumpheight);
            currentjumpcount--;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2 (Mathf.Lerp(rb.linearVelocity.x, targetvel.x, 1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime)), rb.linearVelocity.y);
    }
}

```

## Detecting collision

You might now notice that we aren't using `jumpcount` and `currentjumpcount`, and that you can jump endlessly and `currentjumpcount` is in the negatives. To limit jumping when `currentjumpcount > 0`, we need to detect when the player is on the ground and reset `currentjumpcount` to `jumpcount`

To get when the player touches the ground, we use the function `void OnCollisionEnter2D(Collision2D coll)`, with *coll* being the game object that collided with the player.

*Note that there is also `void OnCollisionExit2D(Collision2D coll)` which does what you would expect.*

Remember how we set the tag of the platform as *Ground?* It'll be useful here in order to differentiate collisions with the ground and other objects.

Under `void FixedUpdate()`, write out the code

```
    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Ground"))
        {
            currentjumpcount = jumpcount;
        
        }
    }
```

Then, add `currentjumpcount > 0` into the *if* statement of the jumping code. You should now only be able to jump on the ground. Which is good.

However, there's another issue now. If you fall off the platform, you keep your jump when you're not supposed to.

To fix this, write a new block of code under the previous one:

```
    void OnCollisionExit2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Ground"))
        {
        
            currentjumpcount = (currentjumpcount == jumpcount) ? currentjumpcount - 1 : currentjumpcount;
        }
    }
```

What this does is check if the player jumped before leaving the platform. If it didn't, reduce `currentjumpcount` by 1. 

## Seperating walls and floors

Now, for the purpose of this tutorial, create another square and stretch it upwards to make a large wall. Give it the tag "Ground", as well as a BoxCollider2D and *static* Rigidbody2D.


Play the game and jump directly into the wall. You should notice 2 things:

1. You refresh your jump despite not touching the ground.
2. You stick to the wall.

To deal with the first issue, you might think: *"Why not just give the wall a different tag so the player doesn't get back their jump?"*

While this *does* work if you're just going to keep creating new game objects, we'll be moving onto making tilemaps later on which are a single collider. Meaning, the walls, floor and ceiling all would constitude as a single object. This is great for optimising performance, memory and being really convienent once you set it up, but means that you can't set different tags for the ceiling / walls / floors etc. Instead, we can either use Raycast to detect if the player is on the ground when it collides (confusing and prone to bugs) or simply make another box collider for the player that only touches the ground (simple and foolproof (sometimes))!!!!

To set up this *"feet"* collider, we nee to go back to the inspector and make another BoxCollider2D. Change the offset and size such that it only touches the bottom of the player square, like this.

![ideal hitboxes](Screenshots/image-10.png)

If the base box collider has a scale of (1,1) and offset of (0,0), I recommend a scale of (0.8, 0.2) and offset of (0, -0.4) so it lines up perfectly (i think). You may notice the small gap where the player can land and not get their jump back but it's normally fine. You can increase the X scale to 0.9 or 0.95 if you want. Just don't make it ≤ 1 or the feet will detect the player is grounded when it's on a wall.

To implement this into the code, we need to define a `BoxCollider2D` of *feet*. You can make this `[SerializeField] private` or `public` since I don't think it matters. In the `if (coll.gameObject.CompareTag("Ground")){...}` of both `OnCollisionEnter2D` and `OnCollisionExit2D`, add `if (coll.otherCollider == feet){...}` for future proofing, in case you want you add walljumping later.

Save the program and let the Unity editor reload. Then drag the small box collider into the new slot under the movement script.

You should see that your `currentjumpcount` should not increase when you run into the wall. However, you'll still be sticking to the wall, because there's too much friction between the player and the wall. Instead, we need to create a new `Physics Material 2D` with 0 friction. 

Go to **Assets** > **Create** > **2D** > **Physics Material 2D.** Select it in the Project window and set *Friction* to 0. You can mess around with bounciness later. Apply this to **only** the big collider in your player. You shouldn't stick to the wall anymore.

## Jump Buffering

However, you may notice that the code to add the jumping velocity is in `void Update()` and not `void FixedUpdate()`. This isn't really good since you want all physics updates in `void FixedUpdate()`. However, you can't just move the code in `Update` to `FixedUpdate`, since your inputs may not be registered as `FixedUpdate` is every ~50 ms instead of every frame like `Update`. To fix this, we register the jump input in `Update` then apply the jump in `FixedUpdate`. This also lets you buffer inputs to make the game feel more responsive.

Define a *[SerializeField] private int* `jumpbuffer` and `jumpqueue`. In `if(jumpinput.triggered){...}` remove all jump code and instead put `jumpqueue = jumpbuffer`. Additionally, in `void Update()`, we should `- Time.deltaTime` from `jumpqueue` until `jumpqueue` = 0. We can simply this to `jumpqueue = Mathf.Min(0, jumpqueue - Time.deltaTime)`. Time.deltaTime is used so that every machine can have the same window to buffer a jump.

In `void FixedUpdate()`, we should add the previous jump code and instead of `if(jumpinput.triggered ...)`, put `if(jumpqueue > 0 ...)`, and set `jumpqueue = 0` below `currentjumpcount--`. 

Thus, the current code is:

```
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
    [SerializeField] private float jumpqueue = 0f;
    [SerializeField] private float jumpbuffer = 0.1f;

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
        jumpqueue = Mathf.Max(0, jumpqueue - Time.deltaTime);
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

    void OnCollisionExit2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Ground"))
        {
            currentjumpcount = (currentjumpcount == jumpcount) ? currentjumpcount - 1 : currentjumpcount;
        }
    }
}
```

You should be able to press space a few frames in advance and still jump. I recommend to set `jumpbuffer` to ~10 for decently responsive gameplay.

## Coyote Time

*Note: this is mostly optional but there would be a dissonance with the tutorials and `NewPlayerBehaviour` if I didn't do this*

Another way 2D platformers make the player feel more responsive is **Coyote Time.** Coyote Time gives the player a brief time period (~0.1s) where it can still jump after walking off a ledge. To implement this, set a timer when the player walks off the ledge without jumping, and if the timer ends without the player jumping, reduce `currentjumpcount` once, with a boolean. You can probably do this on your own.


```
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
    [SerializeField] private float jumpqueue = 0f;
    [SerializeField] private float jumpbuffer = 0.1f;
    [SerializeField] private float coyote = 0f;
    [SerializeField] private bool coyotereduced = false;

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
        jumpqueue = Mathf.Max(0, jumpqueue - Time.deltaTime);
        coyote = Mathf.Max(0, coyote - Time.deltaTime);

        if(coyote == 0  && !coyotereduced)
        {
            currentjumpcount--;
            coyotereduced = true;
        }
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
```

In this case I used the same time for jumpbuffer and coyote time, you can make it seperate if you want.

## Camera follow

*Note: couldn't find anywhere else to put this*

You might note that the camera isn't moving and that the player can just leave the view of the camera.

To make the camera follow the player, we need to make a new C# script, the same way we made the player movement script.

Define a `public GameObject player`, a `[SerializeField] private Vector3 offset`, and a `[SerializeField] private float accelcoeff`. Yes, ***Lerp*** is making a return, in a new Vector3 flavour.

We can delete `void Start()`, and replace `void Update()` with `void LateUpdate()`. *LateUpdate* activates **after** every other *Update*, ensuring that the camera is following the latest version of the player after each frame.

In `void LateUpdate()`, write the line:

```
transform.position = Vector3.Lerp(
    transform.position, 
    player.transform.position + offset, 
    1f - Mathf.Exp(-accelcoeff * Time.deltaTime)
);
```

Fun fact, you can freely add Vector2s and Vector3s with other Vector2s & Vector3s respectively.

If you need, the full code is:

```
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float accelcoeff = 0.2f;

    void LateUpdate()
    {
        transform.position = Vector3.Lerp(
            transform.position, 
            player.transform.position + offset, 
            1f - Mathf.Exp(-accelcoeff * Time.deltaTime)
        );
    }
}
```

`1f - Mathf.Exp(-accel * Time.deltaTime` works the same way as in the previous tutorial, only this time acting on the Vector3 instead of Vector2.

I recommend setting `accelcoeff = 8`, and `offset = new Vector3 (0, 1, -5)`. Note that **$z$ must** be less than the **$z$** coordinate of an object for it to show the object. It doesn't actually affect the scale of the view of the camera though.

If you play now, you might realise that the camera is a bit choppy. It's not actually because the camera following script is jittery, but because the player's movement is jittery. To fix this, we can go to the player's Rigidbody2D and enable **Interpolate.** This smoothes out the player's movement so that the camera can follow it really smooth. The reason we don't just write `transform.position = player.transform.position + offset` is to create a "Dead zone" to add "weight" and "polish" which doesn't matter and just means it looks better. Now the basic movement code of the player is complete! You can go ahead with making a platforming level until we move onto importing assets and media.

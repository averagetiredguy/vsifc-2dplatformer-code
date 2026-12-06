# Prefabs and Instantiating

Prefabs are reusable GameObjects assets that can be spawned through scripts instead of placed beforehand, commonly for projectiles / enemies / anything that is required across multiple scenes, since changing the prefab changes it across all instances.

## Making Prefabs

To make a prefab, make any 2D GameObject in the Hierachy (for this guide just make a square), and drag it into the project window. You should see a new *.prefab* file created. You can delete the square in the hierachy now. You can click and edit the prefab in the inspector and any instance of it in every scene will be edited.

Of course, the main reason you would want to use prefabs is to **dyanmically spawn GameObjects.**

## Instantiating

Instantiating is a function that clones a GameObject, Prefab or Component (less useful) while the game is running. For this tutorial, we will spawn a block in front of the player when a key is pressed.

It's worth going through the baasic syntax first. For a prefab, the code is:

`Instantiate(prefab, [spawnposition], [spawnrotation], [parenttransform])`

Passing a `parenttransform` makes the new GameObject a **child** of the **GameObject** who's *Transform* was passed. If you pass a parent without `spawnposition` or `spawnrotation`, the prefab will spawn with position and rotation **relative** to the parent. 

*(e.g. if the prefab has a Transform postion of (0, 1, 0) in the inspector and the parent has a current world coordinates of (1, 2, 1), the prefab will spawn at (1, 3, 1) )*

Passing a `spawnposition` or `spawnrotation` regardless of whether you passed a `parenttransform` will make the new GameObject spawn at the **world coordinates** of the `spawnposition` or `spawnrotation`. 

Worth noting that `spawnrotation` is a **Quaternion** leftover from the 3D Unity editor, so if you want to just spawn the prefab with no rotation put `Quaternion.identity` in `spawnrotation`, since if you have a `spawnposition`, `spawnrotation` is also required.

---

To do place a block in front of the player, get any other key from the **Input System Package** in **Project Setting**, in the same way as when you implemented jumping. For this example, I used the `E` key. While you could instantiate the block as a child of the player, you generally shouldn't since any direct position, rotation or scale changes to the player will also affect the block. 

You can get the position and rotation of the player with `transform.position` and `transform.rotation` respectively. Also add an offset to the block so it doesn't spawn on the player.

The instantiating code is:

```
        if (blockinput.triggered)
        {
            Instantiate(blockprefab, transform.position + new Vector3 (sr.flipX ? -blockoffset.x : blockoffset.x, blockoffset.y, blockoffset.z), transform.rotation);
        }
```

`sr.flipX ? -blockoffset.x : blockoffset.x` checks where the player is facing and mirrors the offset horizontally so the block is always in front of the player.

If you are also using the `E` key, under *Interact* in the **Input System Package**, remove the *Hold* interaction so that `blockinput.triggered` works.

Remember to make the actual prefab for the block, with a collider and rigidbody if you want.

## Firing bullets

Now that we know how to spawn objects, we need to give them velocity. Before that, we need to know where to shoot. 

### Getting Mouse position

The main way people get the mouse's location in screen coordinates is:

```
    Vector2 mousescreenpos = Mouse.current.position.ReadValue();
    Vector3 mousepos = maincam.ScreenToWorldPoint(mousescreenpos);
```

`maincam` is a *Camera* defined earlier with all the other variables. Drag the main camera in the hierachy into the slot for `maincam`. The position of the mouse relative to the player is `mousepos - transform.position`

However we can't just give the bullet velocity equal to the relative position, since the speed of the bullet will differ depending on how far the mouse is when you fire the bullet. We need to normalise the bullet's direction vector, or:

![alt text](Screenshots/image-16.png)

Such that the magnitude of the vector is always ***1*** whilst facing the same direction.

### Normalising vectors

Normalise vectors by dividing the $x$ & $y$-components of the vector by the magnitude of the vector, or, for $\vec{v} = (x, y)$

$$\left(\frac{x}{\sqrt{x^2+y^2}}, \frac{y}{\sqrt{x^2+y^2}}\right)$$

We can do this in our code by accessing the *Rigidbody2D* of the instantiated *bullet prefab* and using the line:

```
    bulletrb.linearVelocity = new Vector2(
        bulletspeed * (mousepos.x - transform.position.x) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y)),
        bulletspeed * (mousepos.y - transform.position.y) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y))
    );
```

In order to implement the whole bullet firing, we need to:

1. Get the input of the mouse in Update
2. Read the mouse position
3. Spawn the bullet in FixedUpdate
4. Prevent the bullet from colliding with the Player
5. Give the bullet velocity
---
### 1. Get the input of the mouse in Update

This can be done the same way we did for every other input, finding the input in the *Input System Package* (this time *Attack* on the LMB), defining the *InputAction* in the player behavior script and getting it in Start().

### 2. Read the mouse position 

Under `if (shootinput.triggered && shootqueue < 1)`, set a queue for the bullet to be fired in FixedUpdate, and get the mouse position to be used later.

```
    shootqueue = 1;
    Vector2 mousescreenpos = Mouse.current.position.ReadValue();
    mousepos = maincam.ScreenToWorldPoint(mousescreenpos);
```

We don't need to make `shootqueue` a counter since there's no reason to make a buffer to shoot. Setting `shootqueue` instead of adding prevents too many bullets being shot at once.

### 3. Spawn the bullet in FixedUpdate

You can instantiate a GameObject and define it as a variable at the same time with 
`GameObject bullet = Instantiate(bulletprefab, transform.position, transform.rotation);`

Create a GameObject to use as `bulletprefab` the same way as `blockprefab`, and give it the bullet sprite in Assets.

### 4. Prevent the bullet from colliding with the Player

There's 3 main ways to do this:

If you don't want the bullet to collide at all:

1. Make the bullet's collider a *trigger*

If you don't want the bullet to collide with the player:

2. Give the bullet prefab and player new layers, and disable the collision between the player and the bullet in the *Layer Collision Matrix* in *Physics 2D* in *Project Settings*.

![alt text](Screenshots/image-17.png)

If you want the bullet to collide with the player:

3. Spawn the bullet with an offet

4. Disable the bullet's collision during a counter after spawning

The NewPlayerBehaviour script uses approach *2*, since approaches *3* and *4* are quite buggy. However I will still note approach *3* below since it makes for interesting gameplay if you can get it working smoothly.

To calculate the offset, we can normalise the bullet direction vector and multiply it by some constant, of how many units away the bullet spawns from the player, using

```          
    Vector3 bulletspawnoffset = new Vector3 (
        bulletoffsetdist * (mousepos.x - transform.position.x) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y)),
        bulletoffsetdist * (mousepos.y - transform.position.y) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y)), 
        0
    );
```

then, add the Vector3 to the player's position when instantiating:

`GameObject bullet = Instantiate(bulletprefab, transform.position + bulletspawnoffset, transform.rotation);`
    
### 5. Give the bullet velocity

Get the bullet's Rigidbody2D with `GetComponent<Rigidbody2D>()`. Then, set the `bulletrb.linearVelocity` to the previous normalised vector multiplied by a `bulletspeed` constant, with

```
    bulletrb.linearVelocity = new Vector2(
        bulletspeed * (mousepos.x - transform.position.x) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y)),
        bulletspeed * (mousepos.y - transform.position.y) / Mathf.Sqrt((mousepos.x - transform.position.x)*(mousepos.x - transform.position.x) + (mousepos.y - transform.position.y)*(mousepos.y - transform.position.y))
    );
```

Wrap 3-5 in an if statment `shootqueue > 0` in FixedUpdate. If you want, also add a cooldown counter.

The final code is:

```
using UnityEngine;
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
        if (shootinput.triggered &&)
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
}
```

You should now be able to fire bullets in-game!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!

Note: if your bullets are clipping into the tilemap, change the bullet prefab's **Collision Detection** under **Rigidbody2D** for *Discrete* to *Continuous*. It has higher CPU overhead but prevents tunneling / clipping more reliably.
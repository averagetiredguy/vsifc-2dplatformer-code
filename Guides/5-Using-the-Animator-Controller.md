# Using the Animator Controller

## Importing spritesheets

Now that we have the basic movement nailed down, we can move onto adding the sprites to it. Firstly, what are spritesheets? Spritesheets are a single image files that conpact multiple frames / sprites into a single file to save GPU and memory usage, compared to making a bunch of GIF files. It also lets you thread together the frames in the Unity editor instead of hopping between Aseprite and Unity.

![spritesheet eg](../Assets/PlayerAssets/templateguy.png)

*Spritesheet example*

For the basic movement script we have, we need 5-6 animations. An *Idle*, *Moving*, *Jumping*, *Going Up*, *Going Down*, and an optional *Up > Down Transition* animation (the template doesnt have one). You can always update the spritesheet if you want. As along as you preserve the orignal position of the previous frames you can add new frames without affecting the existing animation clips. 

To export your animations as a spritesheet in Aseprite, go to **File** > **Export** > **Export Sprite Sheet,** or hit *Ctrl+Alt+E*. Change the sheet type to *Packed* if you want (doesn't really change anything i just think it looks better) and save it as a PNG.

To import any sprites, right-click the project window and click **Import New Asset.** Find wherever you spritesheet is (like in your Aseprite folder) and select it.

You should see a new Texture 2D in the Project window. Before we split it up, we need to change some of the texture settings so it doesn't look weird and blurry in the game itself.

Under **Advanced,** change the ***Filter Mode*** from *Bilinear* to *Point (no filter)*. This makes sure the pixel art isn't blurry in the game. Change the ***Format*** from *Automatic* to *RGBA 32 bit.* From experience this does't really do much but sometimes the colours in your sprite is messed up and this fixes that.

Now that your spritesheet (should) be looking good, we need to split the spritesheet up into individual sprites. Change the ***Sprite Mode*** from *Singular* to *Multiple*. Change ***Mesh Type*** from *Tight* to *Full Rect* since it's better for pixel art. Also, change the ***Pixels per unit*** to the size of a singular sprite (16 for the template) so that the player is the size of one unit in the grid (later). Now, press *Apply* at the bottom and open the sprite editor.

You might see that the sprites have been automatically generated and look fine. Unfortunately Unity is stupid and the different sprite sizes will mess up the pivots and centering for all our future animation clips. Instead, we will be doing it ourselves. Press ***Slice*** and change ***Type*** to *Grid by Cell Size*. Change the dimensions to whatever your sprite is. I recommend square dimensions and even better if its a multiple of 16. The template spritesheet is 16 x 16.

![sprite editor](Screenshots/image-11.png)

Press *Apply* and close the sprite editor. When you click the arrow next to the spritesheet in the Project window, you should see the individual frames seperated.

## Making animation clips

Now that we have our individual clips, we can make the animation clips. Drag in the first sequence of frames from the Project window to the Scene. Name it whatever the animation is for (e.g. "PlayerIdle") and save, preferably in a folder dedicated for the player. Move the player movement script and spritesheet there too. You should a new *Animation Clip* and *Animatior Controller*, labelled whatever you named the file, as well as a GameObject with the sprites in it. Leave those first and do the same for every animation in the spritesheet. Note that dragging in singular frames won't generate animation clips for it, so instead drag in 2 frames and delete the other one in the *Animation* tab. Also drag in the first idle sprite into the player object's *Sprite* under the *Sprite Renderer* to make sure the player looks fine in game.

![split up spritesheet](Screenshots/image-13.png)

These are the frames split up for your convienience, in order of the animations mentioned earlier.

Now that we have all animation clips ready, delete **every** *GameObject* of the sprites and **all but one** *Animator Controller*. Open the remaining *Animator Controller*. You should see in the *Animator* tab 4 nodes. An *Entry* node, *Any State* node,  *Exit* node, and an *Animation Clip* of whatever animator controller you used.

To briefly explain, the animator works by linking *animation clips* with *transitions*. *Entry* is the animation the player starts with (usually *Idle*) and *Any state* is a node that can transition to another animation clip regardless of what state the player is currently in (usually jumping or taking damage), so you dont have to draw arrows from every state to jumping. Drag in every animation clip from the project window to the animator tab, and organise it so it isn't clumped up.

To make any transitions, we need parameter that can be accessed by the player's movement script. Under the *Parameters* tab on the left, add 3 *booleans*, "Moving", "GoingUp", "GoingDown", and a *trigger* "Jump".

Now we need to make transitions linking every animation together. Right click the "from" animation and click *Make Transition*. Click on the "to" animation to make a transition. I'm not going to write out every transition since they're mostly self-explanatory but really excruciating to do in reality. Just note to turn "Has Exit Time" off and turn "Transition Duration" to 0. Also remember to actually put transition conditions, unless the animation is solely for transition from one animation to another (e.g. *playerupdowntrans*) in which case put "Has Exit Time" on and make sure there's only on transition from it.

![animator](Screenshots/image-12.png)

Ideally it should look something like this.

Remove *playerupdowntrans* if the spritesheet doesn't have it.

Now that the the transitions are done, we need to set the parameters in the player's script, as well as flip the player's sprite if the player moves.

To do so, first we need to add an *Animator* component to the player object, and define the `SpriteRenderer` *(sr)* and `Animator` *(anim)* in the script, the same way we did for the `Rigidbody2D`. Remember to `GetComponent` in `Start`. To flip the sprite, we can access `sr.flipX` (a boolean) based on the velocity of the player. In `FixedUpdate`, write:

```
    if(targetvel.x > 0.1f)
    {
        sr.flipX = false;
    }
    else if(targetvel.x < -0.1f)
    {
        sr.flipX = true;
    }
```

While you *could* put the threshold at 0, some floating point drift could mess it up so it's generally better to put a small threshold away from 0.

In order to control when the animator's parameters change, we use `anim.SetBool("[bool name]", [true / false])` for booleans or `anim.SetTrigger("[trigger name]")` for triggers.

In `FixedUpdate`, we need to check:

1. If the player is moving
2. When the player is moving up
3. When the player is moving down
4. If the player jumped

For `Moving`, `GoingUp`, and `GoingDown`, the code to detect it is here:

```
    if(targetvel.x > 0.1f)
    {
        sr.flipX = false;
    }

    else if(targetvel.x < -0.1f)
    {
        sr.flipX = true;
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
```

You also need to set the trigger for jumping in the code and set `GoingUp` and `GoingDown` as false when the player is grounded so the player isnt perpetually falling.

The final code for this part is here:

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
```
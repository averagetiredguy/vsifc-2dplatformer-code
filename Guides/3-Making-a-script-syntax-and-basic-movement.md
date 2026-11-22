# Making a script, syntax, and basic movement

Unity Scripts are generally written in C#. It's similar to C++ in syntax but more complex (including semicolons after each line).

This is where VS Code comes in handy, since you don't want to do this in Geany and Unity automatically recompiles the project when you update the C# script.

To make a C# file, right click the **Assets folder** in the **Project window** and go to **Create** > **Scripting** > **MonoBehaviour Script.** Name it *NewPlayerBehaviour* or somthing.

To attach this script to the player object, do the same as when you added the Rigidbody2D, you should see your script when you search the file name.

When you open the file in VS Code (or better yet open the entire Unity Project Folder), you should see the starting template:

```
using UnityEngine;
public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
```
I don't think that any of this is important except for `void Start()` and `void Update()`; but it's pretty self explanatory what they do.

## Using Rigidbody2D

The Rigibody2D is a type of component you can add to a GameObject in the inspector.

To add a RigidBody2D, scroll to the bottom of the Player's inspector and click *Add Component.* Search up *Rigidbody2D* and click specifically the **2D** version to add the component to the GameObject.

The body type is *Dynamic* by default (meaning it has gravity) but we're doing that later. So change that to *Kinematic* for now.

To access the Rigidbody2D in the C# script, below `public class NewMonoBehaviourScript : MonoBehaviour {`, type `private Rigidbody2D rb;`, then in `void Start() {`, add `rb = GetComponent<Rigidbody2D>();`. You will now be able to edit the gravity (not now though) and *linearVelocity* of the Rigidbody2D.

So right now, the code will look like:

```
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
```

## Getting Inputs

Since Unity decided to be a fucking bodoh they changed the simple *Input Manager* to the stupid *Input System Package* so we have to deal with it.

Firstly *(note that I'm not sure if you have to do this step, just do it to be safe),* you need to go to **Assets** > **Settings** in the Project window and click on the *Input Systems_Actions* to open it in the Inspector. 

![input package icon](Screenshots/image-7.png) (should look like this). 

Once it's in the Inspector click *Generate C# class* and click apply.

Next, in your *NewPlayerBehaviour,* at the top below `using UnityEngine`, add `using UnityEngine.InputSystem`. You also need to define `private InputAction moveinput` and `private Vector2 movevect` in the same place as `private Rigidbody2D rb`, as well as a **float** for the movement speed of the player. Note that due to almost everything physics related in Unity being stored in floats, anytime you add / define any numbers in our C# scripts, you should put a 'f' behind the number (e.g. *6f* or *80f*) to tell the compiler it is a float. Otherwise you might get some weir errors about how you "can't mix doubles and floats" or somthing.


Then, in `void Start() {`, add `moveinput = InputSystem.actions.FindAction("Move")`. From now on, `moveinput` will continuously take in the input of the keyboard's WASD or ↑←↓→. However, you still need to turn the input into a Vector2 to work with the Rigidbody2D and other components.

Thus, in `void Update() {`, you should type `movevect = moveinput.ReadValue<Vector2>()`. For example, if you're holding 'W' and 'A', `movevect` will equal to (-1, 1). Now, while we could apply velocity in `void Update()`, it's normally better to do it instead in a new function `void FixedUpdate()`, which is called every few milliseconds instead of every frame, so that people on different frame rates move at the same speed. To do so, put `rb.linearVelocity = new Vector2(movevect.x * movespeed, movevect.y * movespeed)` in `void FixedUpdate()`. *(note that you **have** to put new Vector2).*

Hence, the final code should be:
```
using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float movespeed = 4f;
    private Rigidbody2D rb;
    private InputAction moveinput;
    private Vector2 movevect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveinput = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
       movevect = moveinput.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movevect.x * movespeed, movevect.y * movespeed);
    }
}

```
With this, when you hit play for the first time, the player square should move with your inputs!


## Using Vector2.Lerp()
*note to people using these to teach, you should probably put this in another lesson if you only have like 2 hours per session*

While this kind of code is pretty fine, you may notice that the player moves really "rigidly" / doesn't turn smoothly. This is since we are currently **setting** the velocity of the Rigidbody2D without smoothing out the difference. To do this, we use `Vector2.Lerp(a, b, c)`, where *a* is the body's current velocity, *b* is the target velocity (what we're currently setting velocity as), and *c* is the acceleration coefficient.

`Vector2.Lerp` works using the equation 

*Lerp(a,b,c) = a + (b - a) * c*

For example, if we're currently moving at a velocity of 8 units per timestep North (0, 8), and we want our velocity to be 4 units per timestep East (4, 0), and our acceleration coefficient is 0.5, the velocity after 1 timestep will be:

$Lerp(a,b,c)_x = 0 + (4 - 0) ⋅ 0.5 = 2$

$Lerp(a,b,c)_y = 8 + (0 - 8) ⋅ 0.5 = 4$ 

$∴ Lerp(a,b,c) = (2, 4)$

After 2 timesteps, the velocity of our body will be:

$Lerp(a,b,c)_x = 2 + (4 - 2) ⋅ 0.5 = 3$

$Lerp(a,b,c)_y = 4 + (0 - 4) ⋅ 0.5 = 2$

$∴ Lerp(a,b,c) = (3, 2)$


After 3 timesteps, the velocity of our body will be:

$Lerp(a,b,c)_x = 3 + (4 - 3) ⋅ 0.5 = 3.5$

$Lerp(a,b,c)_y = 2 + (0 - 2) ⋅ 0.5 = 1$

$∴ Lerp(a,b,c) = (3.5, 1)$

![graph](Screenshots/image-8.png)

As you can see from this graph of Lerp(a,b,c).x, it creates a negative exponential graph with an asymptote of 4. But what really matters is the natural curve the graph has, which eases the current velocity of the graph to the target velocity smoothly.

So how can we implement this? 

Firstly, we need to define the target velocity before anything, as well as a float to serve as the acceleration constant (I trust you can do that at this point).

The target velocity's formula (in Update()) should be the same as when we directly set the velocity of the body beforehand, being `targetvel = new Vector2 (movevect.x * movespeed, movevect.y * movespeed)`.

Then, in FixedUpdate(), we need to set rb.linearVelocity using Vector2.Lerp, with the code `rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetvel, 1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime));`.

*What the hell is `1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime)`???*

### Time.deltaTime

Firstly, we need to explain deltaTime & fixedDeltaTime. Time.deltaTime gives a float of the number of seconds between frames, while Time.fixedDeltaTime gives a float of the number of seconds between each timestep of physics calculation (generally 0.02 seconds but can be affect by device performance or changing the Fixed Timestep in the Project Settings) 

### Mathematical theory

*Note that this is more of a mish-mash / summary of stuff I found online*

Let's now assume we're moving $a$ units a timestep and we want to grind to a complete halt.

$Lerp(a, 0, c) = a + (0 - a) ⋅ c$, 

simplifying to:

$Lerp(a,0,c) = a ⋅ (1 - c)$, 

Since *c = 1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime)*, 

or in actual math, letting *accelcoeff* be $k$ and *Time.fixedDeltaTime* be $dt$:

$c = 1 - e^{-k⋅dt}$,

$Lerp(a,0,c) = a ⋅ [1 - (1- e^{-k⋅dt})] = a ⋅ (e^{-k⋅dt})$

Now, given a time frame of $T$ seconds, thanks to the properties of deltaTime, given a machine with faster fixed timesteps which can process $t_1$ timesteps in $T$ seconds and has an ideally constant fixedDeltaTime of $dt_1$, and a machine with slower fixed timesteps which can process $t_2$ timesteps in $T$ seconds and has an ideally constant fixedDeltaTime of $dt_2$,

$t_1 ⋅ dt_1 = t_2 ⋅ dt_2 = T$

Let $a_{t_1}$ be the velocity of the body after $t$ timesteps on the faster machine. For example, $a_1$ is the velocity of the body after 1 timestep.

$a_1 = a_{initial} ⋅ (e^{-k⋅dt_1})$

$a_2 = a_1 ⋅ (e^{-k⋅dt_1}) = a_{initial} ⋅ (e^{-k⋅dt_1})  ⋅ (e^{-k⋅dt_1})$

Hence it can be given that $a$ after $T$ seconds can be given as $a_{final} = a_{initial} ⋅ (e^{-k⋅dt_1})^{t_1}$. Since $(a^m)^n = (a^{m⋅n})$, $a_{final} = a_{initial} ⋅ (e^{-k⋅dt_1⋅t_1}) = a_{initial} ⋅ (e^{-k⋅T})$ 

Then, let $a_{t_2}$ be the velocity of the body after $t$ timesteps on the slower machine. For example, $a_1$ is the velocity of the body after 1 timestep.

$a_1 = a_{initial} ⋅ (e^{-k⋅dt_2})$

Using the same principle as before, $a_{final} = a_{initial} ⋅ (e^{-k⋅dt_2})^{t_2}$.

$a_{final} = a_{initial} ⋅ (e^{-k⋅dt_2⋅t_2}) = a_{initial} ⋅ (e^{-k⋅T})$ 

Since both velocities end up being the same after $T$ seconds, no matter the initial velocity $a_{initial}$ or acceleration coefficient $k$, we can presume that *1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime)* is an effective method of normalising the change in velocity across differently performing machines.

If we were to simply use *c = accelcoeff * Time.fixedDeltaTime*, the velocity after $T$ seconds on the faster machine would be $a_{initial} ⋅ (1 - k ⋅ dt_1) ^ {t_1}$, while the velocity after $T$ second on the slower machine would be $a_{initial} ⋅ (1 - k ⋅ dt_2) ^ {t_2}$, which are pretty clearly not the same. Let's use the values: 

$k=1$, $a_{initial} = 5$, $T = 1$, 

$t_1 = 10$, $dt_1 = 0.1$, 

$t_2 = 2$, $dt_2 = 0.5$. 

Even though $t_1 ⋅ dt_1 = t_2 ⋅ dt_2 = T$, 

Using machine 1,

$a_{final} = a_{initial} ⋅ (1 - k ⋅ dt_1) ^ {t_1} = 5 ⋅(1-1⋅0.1)^{10}=5⋅0.9^{10} ≈ 0.349$, 

Using machine 2,

$a_{final} = a_{initial} ⋅ (1 - k ⋅ dt_2) ^ {t_2} = 5 ⋅(1-1⋅0.5)^2 = 5⋅0.5^2 = 1.25 ≠ 0.349$

However, if we use the exponential formula,

Using machine 1,

$a_{final} = a_{initial} ⋅ (e^{-k⋅dt_1})^{t_1} = 5 ⋅ (e^{-1⋅0.1⋅10}) = 5e^{-1} ≈ 1.84$

Using machine 2,

$a_{final} = a_{initial} ⋅ (e^{-k⋅dt_2})^{t_2} = 5 ⋅ (e^{-1⋅0.5⋅2}) = 5e^{-1} ≈ 1.84$

Using this incredibly scientific method, we can show that *c = accelcoeff * Time.fixedDeltaTime* doesn't work most of the time, and that *c = 1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime)* does!!!!! (and this works for any value of $b$ )

Even then, in $Lerp(a, b, c), 0 ≤ c ≤ 1$, so *c = accelcoeff * Time.fixedDeltaTime* wouldn't work anyways if you run it with a really low fixed timestep. Since  *c = 1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime)* is a negative exponent graph (see below), it has an asymptote at $0 + 1 = 1$ and only goes below $-1 + 1 = 0$ (important equations), when time is negative (which doesn't normally happen) ![1-e^-x](Screenshots/image-9.png)

I've maybe gotten carried away and made half this markdown file about math proof, so we need to go back to coding.

The full code for this chapter is here:

```
using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float movespeed = 4f;
    private Rigidbody2D rb;
    private InputAction moveinput;
    private Vector2 movevect;
    private Vector2 targetvel;
    public float accelcoeff = 5f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveinput = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
       movevect = moveinput.ReadValue<Vector2>();
       targetvel = new Vector2 (movevect.x * movespeed, movevect.y * movespeed);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, targetvel, 1f - Mathf.Exp(-accelcoeff * Time.fixedDeltaTime));
    }
}

```
Note that you can temporarily edit variables while you're playtesting in the inspector! You should play around with movespeed and accelcoeff, but I recommend 8f for both.
# Making a script, syntax, and basic movement

Unity Scripts are generally written in C#. It's similar to C++ in syntax but more complex.

This is where VS Code comes in handy, since you don't want to do this in Geany and Unity automatically recompiles the project when you update the C# script.

To make a C# file, right click the **Assets folder** in the **Project files** and go to **Create** > **Scripting** > **MonoBehaviour Script.** Name it *NewPlayerBehaviour* or somthing.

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

Firstly *(note that I'm not sure if you have to do this step, just do it to be safe),* you need to go to **Assets** > **Settings** in the Project files and click on the *Input Systems_Actions* to open it in the Inspector. 
![input package icon](Screenshots/image-7.png) (should look like this). Once it's in the Inspector click *Generate C# class* and click apply.

Next, in your *NewPlayerBehaviour,* at the top below `using UnityEngine;`, add `using UnityEngine.InputSystem;`. You also need to define `private InputAction moveinput;` and `private Vector2 movevect;` in the same place as `private Rigidbody2D rb;`.


Then, in `void Start() {`, add `moveinput = InputSystem.actions.FindAction("Move");`. From now on, `moveinput` will continuously take in the input of the keyboard's WASD or ↑←↓→. However, you still need to turn the input into a Vector2 to work with the Rigidbody2D and other components.

Thus, in `void Update() {`, you should type `movevect = moveinput.ReadValue<Vector2>();`. For example, if you're holding 'W' and 'a', `movevect` will equal to (-1, 1). Now, while we could apply velocity in `void Update()`, it's normally better to do it instead in a new function `void FixedUpdate()`, which is called every few milliseconds instead of every frame, so that people on different frame rates move at the same speed. To do so, put `rb.linearVelocity = new Vector2(movevect.x * movespeed, movevect.y * movespeed);` in `void FixedUpdate()`. *(note that you **have** to put new Vector2).*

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
With this, when you hit play for the first time, the player square should move your inputs!

# uGUI

Unity has 2 main ways to make UI for games; the ***UI toolkit*** and ***uGUI***. For these tutorials, uGUI will be used, since the UI toolkit is weird and i dont like it

uGUI is Unity's built-in GameObject based UI system to make UI directly in the Game Scene. All uGUI elements besides the *Canvas* and *EventSystem* are children of the *Canvas*.

## Basics

You can make Canvases the same way you make any other GameObject under **UI (Canvas)** > **Canvas**. An **EventSystem** will also be made alongside the new Canvas. You should see a big box in the game scene. Right-click the canvas to fit it in the screen.

Right-click the Canvas to make a child GameObject of the Canvas. There are 4 basic uGUI elements, **Images**, **Text**, **Buttons** and **Panels**. We'll go through images and text first.

Before that, we need to configure the canvas so it works correctly. 

In the Canvas Scaler, change the **UI Scale Mode** to *Scale With Screen Size*. Change the **Reference Resolution** to your screen's resolution (usually *1920 x 1080*) and the **Reference Pixels per Unit** to *16* or whatever your UI assets are. You *can* change the **Match** if you want, with *0* referencing only the screen's width and *1* referencing the screen's height, and *0.5* referencing both.

## Images and Text

You can find *Images* and *Text - TextMeshPro* in **UI (Canvas)**. Add both to the hierachy as children of the canvas, and download whatever packages you need to use TextMeshPro. Beginning with the image, drag in whatever sprite you want into the **Source Image** of the **Image** component, and move it to a corner of the canvas. Playing the game, you should see the image moving with the screen as UI. 

Now with the text, drag it to below the image and input any text into the first *Text Input* in the **TextMeshPro** component. You can make any adjustments to the format below. You should see the text in game below the image.

## Panels & 9-slicing

Panels are containers for other UI elements. Generally this would be a square or something. For this tutorial we will use this container:

<div align = "center">

<img src = "Screenshots/LosslessImages/9slicetemplate.svg" alt = "window" width = 200 style="image-rendering: pixelated;">

</div>

However as you can see we only have one size for our container. If we want to put more elements or make it taller or wider, we normally would have to make new sprites for every variation of size. Instead we can use a techique called **9-slicing**.

Instead of making new sprites for each size, we split up one sprite into 3x3 sections and scale each individually. In particular, the corners do not scale, the sides scale either width or height, and the center scales with both width and height (see below). This preserves the original artwork on the sides and corners whilst leaving the ease of customisability of having a single window sprite.

<div align = "center">

<img src = "Screenshots/LosslessImages\9sliceeg.svg" alt = "9slice" width = 200 style="image-rendering: pixelated;">

</div>

To do this in Unity, open the 9-slice template and configure it the same way and the rest of the sprites. Note to set the **Sprite Mode** as *Single*.

Opening the sprite in the Sprite Editor, you may have already noticed the green squares on the sides of the sprite. Drag these inwards and you should see green lines marking how the sprite is split. Move these to set the proper borders for the 9 slice, like below:

![eg 9 slice](Screenshots/image-18.png)

Press *Apply* and close the sprite editor. Now we can make a panel. Create a panel under **UI (Canvas)** as a child of the canvas. Move the panel above the text and image in the Hierachy to move it behind them in the scene. Drag in the sliced up window in the project window into the *Source Image* of the **Image** component. Switch the **Image Type** to *Sliced* if it isn't already. The image should automatically scale correctly when you drag the corners around, with it preserving the pixel art in the corners and the sides. If the window is translucent, click on the **Color** propoerty under **Source Image** and increase the Alpha. Note that if you want to make a 9-slice panel yourself, you can't put non-uniform details on the sides & any details in the center, since they'll be strecthed out when you change the size of the panel.

## Buttons

Buttons are useful since you can attach scripts to them. For this tutorial we will create a respawn button. You can do this by making a new script or a new function in the player behaviour script. Since the function directly involves the player, we will put it directly in the player's script.

Create a new **Button - TextMeshPro** as a child of the canvas. A Button with a child Text (TMP) GameObject will be created. You can delete the Text child if you don't need a label. The given button's spritesheet contains, in order:


<div align = "center">

<img src = "Screenshots/LosslessImages\buttonpress.svg" alt = "button spritesheet" width = 300 style="image-rendering: pixelated;">

</div>

A hightlighted / selected state, a default state, a pressed state, and a disabled state. Any custom buttons will also require at least these four states.

Configure the button spritesheet and split it up accordingly. In the button GameObject's **Image** and **Button** components, drag in sprites into the respective slots. Playing the game, you should be able to click on the button and see it react to being highlighted & pressed. However, it doesn't do anything yet.

To attach a function on button press, first we need to create a function in the player behavior script. Define `[SerializeField] private Vector3 respawnpoint` with every other variable. Then, under the collision exit function, create a new **public** function labelled "respawn" or something so it can be accessed by the button. put `transform.position = respawnpoint` in it. Don't overcomplicate it.

```
    public void Respawn(){
        transform.position = respawnpoint;
    }
```

Going back to the button, under **On Click**, press the plus icon and drag the **Player Object** into the slot below *Runtime Only*. Beside it, open the dropdown and go to **whatever your player's script is called** > **whatever the resqpan funciton is called**

Playtesting the game, you should be able to press the button and teleport back to the spawn point!

With this guide done, you should have all the basics of Unity done! Now you can go ahead and make your own games!!!!!!!!!!!!!!!!!!!!!!!!!!!!

<div align = "center">

<img src = "Screenshots/star.png" alt = "button spritesheet">

</div>
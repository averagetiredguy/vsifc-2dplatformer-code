# Using the Animator Controller

## Importing spritesheets

Now that we have the basic movement nailed down, we can move onto adding the sprites to it. Firstly, what are spritesheets? Spritesheets are a single image files that conpact multiple frames / sprites into a single file to save GPU and memory usage, compared to making a bunch of GIF files. It also lets you thread together the frames in the Unity editor instead of hopping between Aseprite and Unity.

![spritesheet eg](../Assets/templateguy.png)

*Spritesheet example*

For the basic movement script we have, we need 5-6 animations. An *Idle*, *Moving*, *Jumping*, *Going Up*, *Going Down*, and an optional *Up > Down Transition* animation. You can always update the spritesheet if you want. As along as you preserve the orignal position of the previous frames you can add new frames without affecting the existing animation clips. 

To export your animations as a spritesheet in Aseprite, go to **File** > **Export** > **Export Sprite Sheet,** or hit *Ctrl+Alt+E*. Change the sheet type to *Packed* if you want (doesn't really change anything i just think it looks better) and save it as a PNG.

To import any sprites, right-click the project window and click **Import New Asset.** Find wherever you spritesheet is (like in your Aseprite folder) and select it.

You should see a new Texture 2D in the Project window. Before we split it up, we need to change some of the texture settings so it doesn't look weird and blurry in the game itself.

Under **Advanced,** change the ***Filter Mode*** from *Bilinear* to *Point (no filter)*. This makes sure the pixel art isn't blurry in the game. Change the ***Format*** from *Automatic* to *RGBA 32 bit.* From experience this does't really do much but sometimes the colours in your sprite is messed up and this fixes that.

Now that your spritesheet (should) be looking good, we need to split the spritesheet up into individual sprites. Change the ***Sprite Mode*** from *Singular* to *Multiple*. Change ***Mesh Type*** from *Tight* to *Full Rect* since it's better for pixel art. Now, press *Apply* at the bottom and open the sprite editor.

You might see that the sprites have been automatically generated and look fine. Unfortunately Unity is stupid and the different sprite sizes will mess up the pivots and centering for all our future animation clips. Instead, we will be doing it ourselves. Press ***Slice*** and change ***Type*** to *Grid by Cell Size*. Change the dimensions to whatever your sprite is. I recommend square dimensions and even better if its a multiple of 16. But for the template spritesheet it's 22 x 22.

![sprite editor](Screenshots/image-11.png)

Press *Apply* and close the sprite editor. When you click the arrow next to the spritesheet in the Project window, you should see the individual frames seperated.

Before we create any animation clips, check if the sprites are up to scale. Drag the first sprite (the idle sprite) into the first tab of the Sprite Renderer (*Sprite*) of the player object. If the player is really small, go back to the sprite sheet and lower the ***Pixels per unit*** to ~20. At 20 the sprite should line up exactly with the colliders, with the outline clipping into the ground (good).

## Making animation clips

Now that we have our individual clips, we can make the animation clips. Drag in the first sequence of frames from the Project window to the Scene. Name it whatever the animation is for (e.g. "PlayerIdle") and save, preferably in a folder dedicated for the player. Move the player movement script and spritesheet there too. You should a new *Animation Clip* and *Animatior Controller*, labelled whatever you named the file, as well as a GameObject with the sprites in it. Leave those first and do the same for every animation in the spritesheet. Note that dragging in singular frames won't generate animation clips for it, so instead drag in 2 frames and delete the other one in the *Animation* tab.

Now that we have all animation clips ready, delete **every** *GameObject* of the sprites and **all but one** *Animator Controller*. Open the remaining *Animator Controller*. You should see in the *Animator* tab 4 nodes. An *Entry* node, *Any State* node,  *Exit* node, and an *Animation Clip* of whatever animator controller you used.

To briefly explain, the animator works by linking *animation clips* with *transitions*. *Entry* is the animation the player starts with (usually *Idle*) and *Any state* is a node that can transition to another animation clip regardless of what state the player is currently in (usually jumping or taking damage), so you dont have to draw arrows from every state to jumping. Drag in every animation clip from the project window to the animator tab, and organise it so it isn't clumped up.

To make any transitions, we need parameter that can be accessed by the player's movement script. Under the *Parameters* tab on the left, add 3 *booleans*, "Moving", "GoingUp", "GoingDown", and a *trigger* "Jump".

Now we need to make transitions linking every animation together. Right click the "from" animation and click *Make Transition*. Click on the "to" animation to make a transition. I'm not going to write out every transition since they're mostly self-explanatory but really excruciating to do in reality. Just note to turn "Has Exit Time" off and turn "Transition Duration" to 0. Also remember to actually put transition conditions. 
# Tilesets and Auto Tiles

## Tilesets

Tilesets are spritesheets that contain tiles to speed up level development (wow). There's 2 main types of tilesets: "Wang" 16-tile and "blob" 47-tile tilesets, named after the respective amount of tiles in each tileset

![16 tile](Screenshots/templatetilemap16.png)

Example of 16-tile tileset

![47 tile](../Assets/templatetilemap.png)

Example of 47-tile tileset

As you can see the 47-tile tileset is more robust than the 16-tile tileset, but the 16-tile tileset is simplier and faster to sprite. The 16-tile is mainly used for prototyping for 2D-platformers before upgrading to 47-tile, although the 16-tile is fine for top-down games.

## Implementing

Import the tileset the same way you did for the player spritesheet, with all the same settings. The ***Pixels per unit*** is also 16. Slice the sprite into 16 x 16 sprites.

Rightclick the project window and **Create** > **2D** > **Tiles** > **Auto Tile**. 

For once Unity actually did something good with the new update and replaced the stupid **Rule Tile** with the several times more convienent **Auto Tile**

<img src ="Screenshots/image-14.png" alt = "holy shit" width = 30%>

This was incredibly cancerous to do multiple times to the point that I had to use a HTML <img> tag instead of the standard markdown format to decrease the size of the image

Luckily the auto tile can fit in this document normally

![auto tile](Screenshots/image-15.png)

To do this open the new **Auto Tile** in the Inspector and put the basic block as the *Default Tile*. Change the ***Tile Collider*** to *Grid* so that the tileset's hitboxes don't become weird when you begin using actual sprites. The mask type changes the amount of neighbour connections the tiles use to decide which tile to use. *Mask_2x2* is used for 16-tile tilesets and *Mask_3x3* is for 47-tile tilesets.

Add a ***Used Textures*** and drag in the entire tileset into the slot. You should see the tileset split up below. Increase the scale if you can't see it. Now you can paint directly on the tileset, where the red is where the tile's neighbours are. You can copy the format above, just remember to colour in the center as well for some reason. If you have multiple variants of the same tile, turn on *Random*. Any tiles with the same neighbour connections will be picked randomly.

Now that the **Auto Tile** is ready, we need to create a *Tilemap* in the game scene in order to use it in the scene.

Right click the *Hierachy* and go to **Create** > **2D Object** > **Tilemap** > **Rectangular**. You should see a *Grid* generated with a child *Tilemap*.

In order to draw onto the scene, go to **Window** > **2D** > **Tile Palette**. Drag the window next to the inspector tab so it doesn't block anything. You should see the prompt to *Drag Tile, Sprite, Texture (Sprite type) asset/s here to create a new **Rectangle** Tile Palette*.

Drag the **Auto Tile** in the *Project window* into the window. The *Tile Palette* works like an actual painting palette, selecting a tile in the *Tile Palette* lets you draw in the scene. Select the paintbrush in the *Tile Palette* and click the tile in the palette. You should be able to paint onto the hierachy's tilemap now.

We also need to add a collider to the tilemap. Give it the *Tilemap Collider 2D* and *Composite Collider 2D* components. A *Rigidbody2D* will be generated automatically. The composite collider merges the individual box colliders of the tilemap collider. Just change the ***Composite Operation*** in the tilemap collider to *Merge* to use the composite collider, and change the *Rigidbody2D* ***Body type*** to *Static* so it doesn't fall. Also give the tilemap the tag *Ground* so you get your jump back.

With this your level creation and memory optimisation should be imporved a lot. The basic tools for making a 2D platformer is mostly done gameplay-wise, but we will still be going onto instantiating and UI later on. You should be able to make an actual platformer now if you want.
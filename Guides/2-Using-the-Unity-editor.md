# Using the Unity editor

To make your first project, go to **New project** > **Universal 2D.** Name it anything and wait like a few minutes for it to load.

Once it opens, you should see something like this ![editor](Screenshots/image-2.png)

It looks really cluttered and confusing but there's only a few things that will be usedd most of the time.

![scene](Screenshots/image-6.png)

This is the *Scene*, where your actual game is previewed. You can also go to the *Game* tab to see what it looks like from the Main Camera

![hierachy](Screenshots/image-3.png)

This is the *Hierachy*, where all **GameObjects** are stored.

![project files](Screenshots/image-4.png)

This is the *Project window*, where all project files are stored.

![inspector](Screenshots/image-5.png)

This is the *Inspector,* where you can see and add components for **GameObjects** and some other stuff.

## Making GameObjects

To create a **GameObject,** right click the *Hierachy* and go to **Create** > **2D Objects** > **Sprites** > **Square.** You should see a square near the center of the scene, as well as a new GmaeObject "Square" in the Hierachy. I recommend you put the coordinates of the square to (0, 0, 0) as we will be making this our player object and computers don't like big floating-points. You can also see under the name of the square at the top-left is a *Tag.* Change it from *Untagged* to *Player.* You should also rename the GameObject to "Player" to avoid confusion.
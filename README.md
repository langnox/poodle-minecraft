# Poodle in Minecraft

A giant black poodle made of blocks, standing in a natural world in Minecraft Bedrock Edition. A C# program generates the Minecraft world and saves it as a `.mcworld` file that Minecraft can import.

The poodle has a teddy clip and natural curly hair. It has no topknot and no pompom on its tail. It is 48 blocks high, 36 blocks wide and 70 blocks long.

![A giant black poodle made of blocks in a natural Minecraft world, with a village behind it](docs/images/poodle.jpg)

## How it was built

### It started with a wolf puppy

Minecraft has wolves, and wolves have puppies, but there is no poodle. The idea was to take the shape of the baby wolf, give it a much higher resolution, and turn it into a poodle. In a statue this big there are enough blocks to show real curls.

![The poodle next to a wolf puppy of the same size](docs/images/poodle-and-wolf.png)

This picture from the 3D preview shows the poodle next to the wolf puppy that it is based on.

### First a picture, then the code

The poodle began as a 3D preview on a web page, so that its shape could be judged before any C# was written. After the first look, the body became slightly longer, the tongue smaller, and the eyes smaller and darker.

![The 3D preview of the poodle, with a player at its feet](docs/images/preview.png)

The small figure in front of the poodle is a player.

The model is not a list of blocks. It is a set of smooth shapes, such as ellipsoids and capsules, that melt into each other. Hundreds of small curls grow on the surface, and each curl has its own size, direction and turn. The program then asks for each block: is this point inside the poodle? That is why the same model works at different sizes.

![The curls on the side of the poodle in the game](docs/images/curls.jpg)

When the shape was right, it was rewritten in C#. The tests check that the C# poodle is the same as the approved preview, block for block.

### A placeholder dog

Before the poodle, the program had to prove that it could write a world that Minecraft opens. A Bedrock world is a small database, and the program writes that database itself. The first world contained a simple wolf puppy made of blocks. Minecraft opened it, and the first reaction was: "It's just the default Minecraft dog. Is that intentional?" It was. The next version had the poodle.

### Finding a place to stand

At first the poodle stood in a flat, empty world. It deserved a real landscape, so the search began for a natural world with an area that was already almost flat. The world has a fixed seed, which means that Minecraft always makes the same land around the poodle.

A survey of the saved world gave the height of the ground in each column. The best area was a grassy piece of land between two lakes, longer from west to east than from north to south. So the poodle turned to look east.

![The poodle and the land around it from the air](docs/images/landscape.jpg)

### The land that sank

Then something strange happened. The poodle was perfect, but the land around it was wrong, up to 112 blocks away. Hills were lower, and some land was under water.

Minecraft thought that the poodle's part of the world came from an old version of the game. To hide the border between old and new land, the game blends the two. It believed that the old ground was at the very bottom of the world, so it pulled the hills down toward it.

The first repair was to mark the poodle's land with the current game version. That was not enough. The second repair was to add the small record that says "do not blend", together with the real ground heights. After that, the land was the same as in the untouched world.

### A pad, a slope and some trees

The ground under the poodle is completely flat. Around this pad, a slope 16 blocks wide joins the flat ground to the natural hills, so there is no hard edge.

![Map of the land before and after the ground was made flat](docs/images/ground-before-and-after.png)

The map shows the land from above, with north at the top: on the left as Minecraft makes it, on the right with the flat pad.

The slope was bare at first, and trees at its border were cut in half. Now it has the same grass, flowers and acacia trees that grow there in the untouched world. When the ground under a tree moves up or down, the whole tree moves with it.

## Building the world on your machine

You need the .NET 11 SDK. You can get it from https://dotnet.microsoft.com/download.

Run this command in the folder of the project:

```sh
dotnet run --project src/PoodleMinecraft
```

The program writes the world to `output/Poodle.mcworld`.

To make a smaller or larger poodle, add its height in blocks, from 32 to 72:

```sh
dotnet run --project src/PoodleMinecraft -- --height 64
```

There is a village to the west. A poodle of 63 blocks or more needs so much space that parts of the nearest houses disappear.

To run the tests, use this command:

```sh
dotnet test
```

## Importing the world into Minecraft

You need Minecraft Bedrock Edition. This is the version for Windows, consoles, phones and tablets, not the Java Edition. The world was tested with version 1.26.71 on Windows.

Delete any older Poodle world first. Then open the `Poodle.mcworld` file. Minecraft starts and imports the world. The new world is called Poodle and appears in your world list.

You start on the flat pad, in front of the poodle's nose, in Creative mode. Fly up to see the curls on its back.

## License

The project is licensed under the MIT License. See the `LICENSE` file.

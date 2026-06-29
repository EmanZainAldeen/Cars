# Build Instructions

These steps target Unity 2021.3.3f1 Personal on Windows.

1. Open this folder as a Unity 3D project.
2. Wait for Unity to compile the scripts.
3. Click **Tools > Generate Full Racing Game**.
4. Open `Assets/Scenes/MainMenu.unity`.
5. Press Play in the Unity Editor to test the game.
6. Drive with the old Input Manager controls: **W/S** or **Up/Down** for acceleration and reverse, **A/D** or **Left/Right** for steering, and **Space** for braking.
7. Collect yellow time boxes for +10 seconds, avoid gray rocks that subtract -10 health, and cross the green finish line.
8. Click **Tools > Build Windows Version** to create the Windows x86_64 build using the normal File > Build Settings pipeline.
9. The executable is written to `Builds/Windows/Azhar_Racing_Game.exe`.

Optional screenshots:

1. Open the generated game scene.
2. Click **Tools > Capture Racing Game Screenshots**.
3. Check `Documentation/Screenshots` for generated screenshot files.

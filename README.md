# Riva Sprint

Take kart 07 around Porto Sole, a 798 m coastal circuit. Beat five computer drivers over three laps. Your settings and best lap stay on this PC.

## Play on this PC

Double-click **Play Riva Sprint.cmd**. This starts the game using the existing Godot 4.7 .NET installation in Downloads. To play from the editor, open **project.godot** with Godot 4.7 .NET, then press **F5**.

Press **Enter** to race. Accelerate when GO appears. If you want help following the road, steering assist is on by default. You can change it under Settings.

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Accelerate | W or Up | Right trigger |
| Brake, then reverse | S or Down | Left trigger |
| Steer | A and D, or Left and Right | Left stick |
| Drift | Hold Space in a turn | Hold the west face button |
| Look back | Hold C | Left shoulder |
| Put the kart back on the road | R | Top face button |
| Pause or resume | Esc or P | Start |
| Start or select | Enter | Bottom face button |
| Change a menu selection | Arrows | D-pad |

You can also click the menus. Your kart is the yellow marker on the map. Cyan arrows on the road give a short boost. To earn another, hold drift through a bend until the bar turns yellow, then release. Brake before the black and yellow chevrons. The faster you hit a barrier, the more speed you lose.

## First changes to try

1. Use **Settings → Rivals** to choose Club, Pro or Expert. Expert is the default. Click the row to cycle, or select it and press Left or Right. The choice is saved on this PC and takes effect at the next start. **Simulation/Rival.cs** controls how the field brakes, approaches the apex, chooses boost pads, and passes another kart.
2. In **PortoSole.tscn**, select **Sun** and change its rotation for longer or shorter shadows.
3. Change the display colors in **Dashboard.cs**. The palette is described in **ART.md**.

## Project layout

* **Race.cs** controls input, the countdown, position, timing, collisions, and the camera. **Radio.cs** synthesizes the soundtrack and effects. **Dashboard.cs** draws the interface.
* **Simulation/** contains the course, steering and tire model, and contact response. The physics update runs at 120 Hz of game time. This arcade model keeps each kart on the road surface and simulates tire slip, weight transfer, speed loss and drift boosts. It has no independent suspension, jump model or damage simulation.
* **Porto.cs** loads the meshes, textures, animation rigs, lights and sky. The course and karts are generated from the source in **Workshop/** and displayed in the editor as a preview. They are assembled again at runtime. Edit the generator to make lasting changes to their geometry.
* **Art/circuit.bin** holds the generated 3D meshes. After editing the course knots in **Simulation/Circuit.cs** or geometry in **Workshop/**, close the game and run the following command in this project folder. It uses the installed .NET 11 SDK. Reopen the scene afterwards so the displayed track matches the steering and timing code.

```powershell
dotnet run --project Workshop/Workshop.csproj -c Release -- Art/circuit.bin
```

The game assembly targets .NET 8. Use the .NET edition of Godot. The launcher and NuGet configuration refer to the Godot installation on this PC. If you move the engine, update those paths. The game stores records in `user://porto.cfg` and has no online features.

## Art credits

The kart, helmet, buildings, harbor, track, menus and synthesized soundtrack are original. The sky and photographic surface maps come from [Poly Haven](https://polyhaven.com/license) under CC0.

* [Kloppenheim 06 Pure Sky](https://polyhaven.com/a/kloppenheim_06_puresky)
* [Asphalt Track](https://polyhaven.com/a/asphalt_track)
* [Rock Face 03](https://polyhaven.com/a/rock_face_03)
* [Grass Path 2](https://polyhaven.com/a/grass_path_2)
* [Coast Sand Rocks 02](https://polyhaven.com/a/coast_sand_rocks_02)
* [Concrete Wall 004](https://polyhaven.com/a/concrete_wall_004)

Barlow Condensed is by the [Barlow Project Authors](https://github.com/jpt/barlow). The SIL Open Font License is included in **Art/Type/OFL.txt**.

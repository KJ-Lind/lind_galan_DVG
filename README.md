# Ring-Con Target Shooter Prototype

![Unity](https://img.shields.io/badge/Unity-2021.1.15f1-000000?style=flat&logo=unity)
![Input System](https://img.shields.io/badge/Input%20System-1.0.2-blue?style=flat)
![Render Pipeline](https://img.shields.io/badge/Render%20Pipeline-Built--in-lightgrey?style=flat)

A Unity gameplay prototype exploring motion-controlled aiming and target shooting with a **Nintendo Switch Ring-Con** controller. Because Unity does not natively read Ring-Con flex sensor packets over Bluetooth, the project pairs the Joy-Con(s) and Ring-Con with a desktop Bluetooth bridge/driver (such as **Ringcon-Driver** with **ViGEmBus**) to translate physical ring tilt, rotation, and compression into standard virtual PC inputs.

---

## Features

* **Bluetooth Ring-Con Input Pipeline:** Reads Right Joy-Con IMU orientation and Ring-Con flex sensor values via a PC Bluetooth driver bridge and routes them into Unity's Input System (`1.0.2`)[cite: 9].
* **Motion-Based Aiming:** Translates Ring-Con tilt/rotation and mapped cursor coordinates into on-screen aiming (`Rotations.cs`, `GetMouse.cs`).
* **Squeeze-to-Shoot Mechanics:** Converts Ring-Con compression (flex press) into projectile firing (`PlayerShot.cs`), player stat tracking (`PlayerStats.cs`), animation triggers (`ActivateAnimations.cs`), and session resets (`ResetGame.cs`).
* **Waypoint & Route-Based Targets:** Moves targets along custom-built paths (`RoutMaker.cs`, `RoutFollow.cs`, `TargetMovement.cs`).
* **Diegetic Target Menus:** Lets players launch the game, open credits, or quit by shooting in-world targets (`Play_Target.cs`, `Credits_Target.cs`, `Exit_Target.cs`) alongside UI controls (`HUD.cs`, `UI.cs`, `ButtonFuncs.cs`)[cite: 10].
* **Audio Feedback:** Triggers sound effects for shots and target hits (`PlaySounds.cs`)[cite: 10].

---

## Tech Stack & Dependencies

* **Engine:** Unity `2021.1.15f1` (`e767a7370072`)
* **Render Pipeline:** Built-in Render Pipeline[cite: 9]
* **Unity Packages:**
  * `com.unity.inputsystem` (`1.0.2`) — Receives virtual controller/pointer bindings from the Bluetooth bridge[cite: 9]
  * `com.unity.textmeshpro` (`3.0.6`) & `com.unity.ugui` (`1.0.0`) — HUD and menu UI[cite: 9]
  * `com.unity.timeline` (`1.5.5`) — Sequenced animations and events[cite: 9]
* **Hardware & External Software:**
  * Nintendo Switch **Ring-Con** + **Right Joy-Con** (optional Left Joy-Con)
  * PC Bluetooth adapter
  * Desktop Joy-Con / Ring-Con Bluetooth driver (e.g., `Ringcon-Driver` + `ViGEmBus` virtual Xbox 360 controller emulation)

---

## Project Architecture

```text
Input Pipeline:
[Ring-Con + Joy-Con] ──(Bluetooth HID)──> [PC Ring-Con Driver / Virtual Controller] ──> [Unity Input System]

Assets/Scripts/
├── Aim/                        # Ring-Con rotation and cursor/aim tracking[cite: 1]
│   ├── GetMouse.cs             # Captures mapped aim/cursor coordinates[cite: 10]
│   └── Rotations.cs            # Handles Ring-Con orientation and aiming rotation[cite: 10]
├── Audio/                      # Sound playback[cite: 2]
│   └── PlaySounds.cs           # Gameplay and UI sound effect triggers[cite: 10]
├── Bullet/                     # Projectile behavior[cite: 3]
│   └── BulletScript.cs         # Projectile movement and collision handling[cite: 10]
├── HUD/                        # Heads-up display and menu callbacks[cite: 4]
│   ├── ButtonFuncs.cs          # UI button action handlers[cite: 10]
│   ├── HUD.cs                  # In-game HUD updates[cite: 10]
│   └── UI.cs                   # General UI state management[cite: 10]
├── Pathing/                    # Target path construction and traversal[cite: 5]
│   ├── RoutFollow.cs           # Moves objects along defined routes[cite: 10]
│   └── RoutMaker.cs            # Generates target movement routes[cite: 10]
├── Player/                     # Player actions, stats, animations, and game loop[cite: 6]
│   ├── ActivateAnimations.cs   # Triggers player/Ring-Con animations[cite: 10]
│   ├── PlayerShot.cs           # Firing mechanics triggered by Ring-Con squeeze[cite: 10]
│   ├── PlayerStats.cs          # Tracks player score and session metrics[cite: 10]
│   └── ResetGame.cs            # Resets scene/session state[cite: 10]
└── Targets/                    # Gameplay and menu targets[cite: 7]
    ├── Credits_Target.cs       # Shootable target that opens Credits[cite: 10]
    ├── Exit_Target.cs          # Shootable target that exits the application[cite: 10]
    ├── Play_Target.cs          # Shootable target that starts gameplay[cite: 10]
    ├── Target.cs               # Base target hit detection and behavior[cite: 10]
    └── TargetMovement.cs       # Target motion controller[cite: 10]

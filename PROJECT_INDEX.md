# Semester323 Project Index

## Project Type

Unity 2D project using Universal Render Pipeline, Cinemachine, Tilemap, Unity UI, and the Input System package.

## Main Folders

- `Assets/Animation` - Player animation clips and animator controller.
- `Assets/Art/Player` - Player sprite sheet art.
- `Assets/Scenes` - Main Unity scene, map prefabs, and generated tile assets.
- `Assets/Scripts` - Gameplay, audio, menu, movement, and map transition scripts.
- `Assets/Settings` - Rendering and project asset settings.
- `Assets/Sounds` - Audio files used by gameplay.
- `Assets/TextMesh Pro` - TextMesh Pro support assets.
- `Assets/Tiles` - Tile assets and sprite atlas for the village maps.
- `Packages` - Unity package manifest and lock file.
- `ProjectSettings` - Unity project, quality, input, physics, build, and editor settings.

## Important Files

- `Assets/Scenes/SampleScene.unity` - Current playable scene.
- `Assets/Scripts/PlayerController.cs` - Grid-style player movement, sprinting, collision checks, and temporary input locks.
- `Assets/Scripts/PlayerFootsteps.cs` - Plays the assigned footstep clip from the player while `PlayerController` is moving.
- `Assets/Scripts/MapTransition.cs` - Handles teleporting between map areas and updates the Cinemachine confiner.
- `Assets/Scripts/MenuController.cs` - Toggles an in-game menu canvas with Escape.
- `Assets/Scripts/TabController.cs` - Switches UI tab pages.
- `Assets/Scripts/StartMenuController.cs` - Automatically shows the designed start menu overlay when `SampleScene` starts, then runs a loading screen before gameplay resumes.
- `Assets/Scripts/BookInteractable.cs` - Attach to a book object with a 2D trigger collider so the player can press `E` nearby to read it.
- `Assets/Scripts/BookReviewInterface.cs` - Builds the book review interface, pauses gameplay while open, and closes with `Escape` or the `Close` button.
- `Assets/DialogueNPC.cs` - ScriptableObject that stores an NPC name, portrait, dialogue lines, typing speed, and optional voice blips.
- `Assets/Scripts/NPC.cs` - Holds a reference to a `DialogueNPC` asset for a character.
- `Assets/Scripts/NPCInteractable.cs` - Lets the player press `E` near an NPC to start dialogue (same interaction pattern as books).
- `Assets/Scripts/DialogueBoxUI.cs` - Builds the dialogue box at the bottom of the screen with typewriter text, portrait, and line advancement.
- `Assets/Editor/StartMenuSceneBuilder.cs` - Unity editor command that creates the start menu scene and updates Build Settings.
- `ProjectSettings/EditorBuildSettings.asset` - Currently lists the scenes included in builds.

## Start Menu Setup

Press Play on `SampleScene` and the start menu appears automatically before gameplay begins. Choosing `Start Game` switches to a loading screen with a progress bar, keeps gameplay paused, then resumes the game only after loading completes.

There is also an optional scene builder. Open the project in Unity, then run `Semester323 > Create Start Menu Scene` from the top menu. This creates `Assets/Scenes/StartMenu.unity` and sets the build order to:

1. `Assets/Scenes/StartMenu.unity`
2. `Assets/Scenes/SampleScene.unity`

After that, pressing Play from the start menu scene shows the title screen with `Start Game` and `Quit` buttons.

## Book Interaction Setup

To make any book readable, select the book GameObject in Unity and add `BookInteractable`. Make sure it has a `Collider2D`; the script keeps it set as a trigger. Edit `Book Title`, `Review Text`, and `Review Points` in the Inspector. Use `Interaction Range` to resize the readable area and `Interaction Offset` to move that area away from the object center. When the player enters the range, a prompt appears, and pressing `E` opens the review interface.

To add more book-style interactions, duplicate the book GameObject or add `BookInteractable` to another object, then give it different title/text/review points. Change `Interaction Prompt` if the action should say something like `inspect`, `study`, or `open`.

## NPC Dialogue Setup

1. Create dialogue data: right-click in the Project window → **Create → Scriptable Objects → DialogueNPC**, or use an existing asset such as `Assets/NPC/NPC1/DialogueNPC.asset`.
2. Fill in **NPC Name**, **NPC Portrait**, and **Dialogue Lines**. Optionally set **Auto Progress Lines** (one bool per line) and **Typing Speed**.
3. On the NPC GameObject in the scene, add **NPC** and assign the `DialogueNPC` asset to **Dialogue Data**.
4. Add **NPCInteractable** on the same object (it auto-finds `NPC`). Add a **Collider2D** trigger; adjust **Interaction Range** if needed.
5. Press Play, walk near the NPC, press **E** to talk. Press **E** / **Space** to advance lines, or **Escape** to close early.

The dialogue box UI is created automatically at runtime. `Assets/Resources/DialogueBoxSimple.png` is used as the box background when present.

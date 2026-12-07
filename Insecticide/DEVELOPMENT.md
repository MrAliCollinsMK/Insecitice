# INSECTICIDE development record

## State as of 6 December 2026

The project has one saved RTS prototype scene, a working camera controller, and a six-unit autonomous patrol prototype. The Unity CLI and Pipeline package were installed manually under the Windows user's setup before live connectivity was verified. The session established live Editor access, built and saved the prototype scene, added and tested the RTS camera and six autonomous patrols, and created the three persistent project documents. The closing handover updates documentation and checks the saved Unity state.

## Unity project configuration

- Unity 6 Editor version **6000.0.73f1**, revision **a166abc3bf0e**, from `ProjectSettings/ProjectVersion.txt`.
- Built-in Render Pipeline for the prototype. Graphics Settings have no custom render pipeline asset. Both HQ materials use the Standard shader.
- Active Input Handling is **Both** (`activeInputHandler: 2`). The camera uses `UnityEngine.InputSystem`.
- The project-wide Run In Background setting is off. The Pipeline Play Mode start command can temporarily enable it for the session.
- The Build Settings scene list is empty. The prototype has been verified in the Editor.

### Packages

Direct packages other than Unity's built-in modules, from [Packages/manifest.json](Packages/manifest.json).

| Package | Version |
|---|---|
| `com.unity.addressables` | 2.9.1 |
| `com.unity.ai.navigation` | 2.0.17 |
| `com.unity.behavior` | 1.0.17 |
| `com.unity.charactercontroller` | 1.4.5 |
| `com.unity.feature.characters-animation` | 1.0.0 |
| `com.unity.feature.worldbuilding` | 1.0.1 |
| `com.unity.inputsystem` | 1.19.0 |
| `com.unity.ml-agents` | 4.2.0 |
| `com.unity.multiplayer.center` | 1.0.0 |
| `com.unity.pipeline` | 1.0.1 |

The manifest also lists the built-in `com.unity.modules.*` dependencies at version 1.0.0. [Packages/packages-lock.json](Packages/packages-lock.json) records resolved versions and transitive dependencies. Package presence alone does not imply that the prototype uses a package for gameplay.

## Live Editor connection

- Project root `D:\Insecticide\New Unity Project`
- Unity CLI executable `C:\Users\alico\AppData\Local\Unity\bin\unity.exe`
- Editor Pipeline package `com.unity.pipeline` 1.0.1. The working connection targets the project's live Main Editor.
- Pipeline descriptor `D:\Insecticide\New Unity Project\Library\Pipeline\.unity-pipeline-port`

Use the Unity agent plugin's CLI and Pipeline workflow with the target project open in Unity. Start with read-only queries in PowerShell.

```powershell
& 'C:\Users\alico\AppData\Local\Unity\bin\unity.exe' command console status --project-path 'D:\Insecticide\New Unity Project' --format json
& 'C:\Users\alico\AppData\Local\Unity\bin\unity.exe' command scene get_hierarchy --project-path 'D:\Insecticide\New Unity Project' --format json
```

A successful console response and hierarchy response confirm the CLI reached the live Editor. Use `command editor status` with the same project path and format flags when checking the Editor lifecycle. Keep the descriptor contents private. It contains a local authentication token.

The sandbox account was `BEAST\CodexSandboxOffline`. Its PATH did not resolve `unity`, and reading the descriptor returned Access Denied even while its timestamp was refreshing. The fix was to locate the executable under the Windows user's account and use its absolute path in individually approved commands outside the sandbox. Use the session's approval mechanism for the specific CLI command if sandbox access fails. Earlier commands ran with individual outside-sandbox approval. The handover commands ran under the current automatic reviewer, and a fresh session may have different permissions. Reinstallation, ACL changes, and changes to security protections were unnecessary.

### Compile and Play Mode procedure

1. Run `command script recompile` and poll `command script recompile_status` until compilation finishes. Inspect errors and allow time for domain reload before issuing the next Editor command.
2. Run `command editor.playmode start`. Check `command editor status` for Play Mode and an advancing frame count before running input tests.
3. The first Play Mode attempt stayed in Edit Mode. Retrying after `command editor set_auto_tick --enabled true --persist false` entered Play Mode, but the player loop initially stalled at frame 1. `command editor focus` brought Unity to the foreground and the frame count advanced. The temporary auto-tick command used no persistence.
4. After verification, run `command editor.playmode stop`, confirm Edit Mode, then save any intended scene changes. Recheck hierarchy and console status.

## Scene and assets

[Assets/Scenes/Prototype.unity](Assets/Scenes/Prototype.unity) was created from the initial untitled scene. The five original enabled root objects have no children. The NPC milestone added an NPC Prototype root.

| Object | Configuration |
|---|---|
| Main Camera | Original camera and Audio Listener. Orthographic size 26. Positioned at `(0, 52, -48)` and aimed at `(0, 2, 0)`. Both HQs fit in the initial view at the verified aspect ratio of approximately 1.78. |
| Directional Light | Original scene light. |
| Ground | Unity plane at the origin, scaled to `(10, 1, 10)` for a 100 × 100 unit surface on XZ. Has a Mesh Collider. |
| RedHQ | Cube at `(-20, 2, 0)`, scale `(4, 4, 4)`, with a Box Collider and [RedHQ.mat](Assets/Scenes/RedHQ.mat). |
| BlueHQ | Cube at `(20, 2, 0)`, scale `(4, 4, 4)`, with a Box Collider and [BlueHQ.mat](Assets/Scenes/BlueHQ.mat). |

### RTS camera controller

[RTSCameraController.cs](Assets/Scripts/Camera/RTSCameraController.cs) is attached to Main Camera. WASD and arrows pan relative to camera heading on the XZ plane. Q and E orbit around the ground focus. The mouse wheel changes orthographic size. The controller smooths position, yaw, and zoom and clamps the ground focus to the map bounds.

| Inspector setting | Default |
|---|---|
| Movement speed | 24 units/s |
| Rotation speed | 90 degrees/s |
| Zoom speed | 4 orthographic size units per processed scroll input |
| Smoothing time | 0.15 s |
| Minimum and maximum orthographic size | 10 and 45 |
| Minimum and maximum map focus (X, Z) | `(-50, -50)` and `(50, 50)` |

### Autonomous NPC prototype

The `NPC Prototype` root contains `Units`, `Patrol Routes`, and `Sight Obstacles`. There are three red and three blue cubes, each with a four-waypoint loop. The south lane is open. The Central Wall and North Screen are cubes with solid Box Colliders that block sight across portions of the centre and north lanes. Each unit has a Mesh Filter, Mesh Renderer, Box Collider trigger, NpcVision, and NpcPatrol. Each route object has a PatrolRoute and four child waypoint Transforms. Unit colliders are triggers and visibility rays ignore triggers. Non-trigger colliders on the configured occlusion layers can block sight.

- [PatrolRoute.cs](Assets/Scripts/NPC/PatrolRoute.cs) stores the waypoint Transforms and draws the closed route.
- [NpcVision.cs](Assets/Scripts/NPC/NpcVision.cs) exposes faction, detection range, horizontal field of view, eye offset, and occlusion layers. It checks active opposing NPCs in the same scene and tests a single line segment between eye points.
- [NpcPatrol.cs](Assets/Scripts/NPC/NpcPatrol.cs) follows the route on XZ, faces the direction of travel, and stops on sighting an opponent. An amber per-renderer colour override preserves the shared HQ material assets and is removed when patrol resumes.
- Inspector defaults in the scene use 3 units/s for blue and 3.5 units/s for red, a 100-degree field of view, and detection ranges of 10 for red and 17 for blue. Blue Patrol 01 uses a 36-degree field of view and a 23-unit range to watch the open lane. Red Patrol 01 withdraws as far as X = -19 on its loop.
- Enable Gizmos and select a patrol unit in Scene view to see its route, range ring, and field-of-view sector. Selecting a route also draws its waypoints and closed loop.

## Verification and known limitations

- Live scene inspection verified the original five roots, the saved scene path, and RTSCameraController on Main Camera. The Editor was left in Edit Mode with the scene saved.
- Compilation succeeded. The final console reported zero errors and warnings.
- Simulated Unity Input System events in Play Mode verified keyboard and arrow panning, continued smoothing after key release, both rotation directions, scroll zoom, both zoom limits, and clamping against a map edge. Physical keyboard and mouse input and subjective camera feel remain unverified. No standalone build was tested.
- Map bounds constrain the camera's ground focus. The camera transform and visible footprint can extend beyond the plane. Mouse-driven orbit remains a proposal.
- HQs and NPCs are placeholder geometry. Unit selection, player orders, economy, construction, production, combat, fog of war, and skirmish AI remain future work.
- NPC Play Mode checks verified that all six units moved and turned, and the south blue scout alerted and resumed naturally. Controlled checks verified range and field-of-view rejection, faction filtering, wall occlusion, pause, the amber colour override, and restoration of movement and faction colour after losing sight. The final saved hierarchy contains six routes of four waypoints and two sight obstacles. The scene was saved in Edit Mode with zero console errors or warnings. Gizmo drawing compiled but was not visually inspected.
- Patrols follow authored straight segments with no pathfinding or collision avoidance. Two units that can see each other indefinitely remain paused until their sight line changes. The per-unit opponent scan is intended for this small prototype.
- Backlog includes improved mouse-driven camera rotation, such as drag orbit. See [ROADMAP.md](ROADMAP.md) for other proposed milestones.
- No additional financial expenditure was incurred.

## Handover checkpoint

- The Unity 6000.0.73f1 Main Editor is connected and stopped in Edit Mode. `Assets/Scenes/Prototype.unity` is the active scene, with no unsaved scene changes. Unity's save-all scenes and save-assets commands were run.
- Last compilation completed successfully. The handover console check reported zero errors and warnings.
- The saved project contains one scene, two shared faction materials, four gameplay C# scripts, and their Unity metadata. No gameplay implementation is approved for the next session.
- The project has no Git worktree available at this location. Handover integrity was checked by comparing file hashes under Assets, Packages, and ProjectSettings before and after the handover, and by inspecting the live hierarchy.

## Recommended next steps, pending user approval

1. Visually inspect the patrol Gizmos and test camera feel with a physical keyboard and mouse in the prototype.
2. For the next gameplay increment, propose single-unit selection and a visible selection indicator. Validate it with the existing patrol cubes before adding group selection or move orders.
3. Keep improved mouse-driven camera rotation in the backlog and review its bindings alongside future selection and order controls. See [ROADMAP.md](ROADMAP.md) for milestone status.

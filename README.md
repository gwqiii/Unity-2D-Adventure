# 2DAdventure

Unity 2D action-adventure game developed independently as a personal client-side development project.

## Project overview

The game contains a main menu, Forest and Cave locations, character movement and combat, enemy AI, interactable objects, save points, persistent chests, scene transitions, audio settings and mobile input support.

The project was developed with Unity 2022.3.62f3 and C#.

## Key systems

- Player controller: movement, jumping, attack state, damage reaction and death flow.
- Combat: trigger-based hitboxes with per-target damage cooldown to avoid repeated damage in a single contact.
- Enemy AI: patrol and chase states implemented with a lightweight state machine.
- Event communication: ScriptableObject event channels decouple scene loading, UI, audio and character state changes.
- Scene management: Addressables and additive scene loading are used for menu/location transitions, fade effects and spawn positions.
- Save system: `ISaveable` registration, stable object IDs and JSON persistence for scene, position, health, power and interactable state.
- Input: Unity Input System with keyboard, gamepad and mobile controls.
- Camera: Cinemachine Confiner2D for location bounds and impulse-based camera shake.

## Architecture flow

```text
Input System
    |
    v
PlayerController ----> Character ----> PlayerStateBar
    |                      |
    |                      +----------> ISaveable / DataManager
    v
Animator / Attack hitbox

TeleportPoint --SceneLoadEventSO--> SceneLoader
                                      |
                                      +--> Addressables additive scene load
                                      +--> FadeCanvas
                                      +--> CameraControl
                                      +--> UIManager

Gameplay systems --ScriptableObject event channels--> AudioManager / UIManager
```

## Technical highlights

The project was built from an empty Unity project while learning the relevant systems. Public tutorials and documentation were used as learning references; the gameplay integration, scene setup, save-data extensions, mobile input support and debugging were completed and adapted independently.

## How to run

1. Open the project with Unity `2022.3.62f3`.
2. Open `Assets/Scenes/Initialization.unity`.
3. Press Play, or build the Windows Standalone target.

## Controls

- Move: keyboard/gamepad movement input
- Jump: jump action
- Attack: attack action
- Confirm: interact with chests, save points and teleport points
- Pause: settings button in the persistent UI

## Third-party assets

The project uses third-party pixel-art, audio, DOTween and Unity package assets. Their original licenses are retained in the corresponding asset directories. Gameplay code and system integration are the author's work.

## Improvement checklist

- Add automated PlayMode tests for scene transitions and save/load round trips.
- Record representative Profiler data on the target build device.
- Consider splitting runtime scripts into separate assembly definitions as the project grows.

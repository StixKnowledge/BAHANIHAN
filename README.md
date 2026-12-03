# BAHANIHAN

**BAHANIHAN** is a Unity study project for cooperative multiplayer game systems. It demonstrates role-based teamwork, team-versus-team scoring, AI-controlled characters, timed match progression, 2D physics, Unity UI, and early Unity Multiplayer Services integration.

The playable Blue team is currently local and can select a Driver, Engineer, or Thrower role. The Red team is controlled by NPC logic, while [TestLobby.cs](Assets/MultiplayerTest/TestLobby.cs) demonstrates anonymous authentication and lobby setup foundations.

> **Study project note:** this repository is primarily a learning and prototyping codebase. It is not yet a complete network-authoritative multiplayer game.

## Core gameplay loop

1. Start from the Main Menu.
2. Select the **Driver**, **Engineer**, or **Thrower** role.
3. Help the Blue team prepare for an incoming flood.
4. The match advances through Normal, Rising Water, Critical Flood, and Emergency stages.
5. Collect or manage wood, build bridges, supply citizens, and evacuate citizens through rooftops.
6. When the ten-minute timer ends, compare Blue and Red scores in the results screen.

## Player roles

| Role | Responsibility | Controls |
| --- | --- | --- |
| **Driver** | Collect spawned wood and deliver it to the Engineer. Uses Rigidbody2D boat physics. | `WASD` / arrow keys to move |
| **Engineer** | Hold wood and build bridges by aiming a rotating raycast at a rooftop bridge site. | `WASD` / arrow keys to move, `E` to build |
| **Thrower** | Throw supply packages toward citizens to restore their health. | Move, then left mouse / `Space` / `Enter` to throw |

The shared input configuration is stored in [InputSystem_Actions.inputactions](Assets/InputSystem_Actions.inputactions).

## Functional scripts worth studying

### Multiplayer and match foundations

- [TestLobby.cs](Assets/MultiplayerTest/TestLobby.cs)  
  Initializes Unity Services, signs in anonymously, and contains lobby creation scaffolding.

- [MatchInitializer.cs](Assets/_Project/Scripts/Manager/MatchInitializer.cs)  
  Spawns the Blue team from the selected role and creates the NPC-controlled Red team. Its Gizmos help visualize spawn positions in the Scene view.

- [BaseCharacter.cs](Assets/_Project/Scripts/Core/Roles/BaseCharacter.cs)  
  Defines the shared player-versus-NPC initialization pattern used by all three roles.

- [RoleManager.cs](Assets/_Project/Scripts/Manager/RoleManager.cs)  
  Preserves the selected role between scenes using a persistent singleton.

### Role and AI implementations

- [DriverCharacter.cs](Assets/_Project/Scripts/Core/Roles/Driver/DriverCharacter.cs)  
  Good reference for Rigidbody2D vehicle movement, player input, wood inventory, NPC resource collection, team filtering, and delivery behavior.

- [EngineerCharacter.cs](Assets/_Project/Scripts/Core/Roles/Engineer/EngineerCharacter.cs)  
  Good reference for ground-checked 2D movement, raycasting, bridge construction, build cooldowns, wood capacity, NPC rooftop routing, and team-specific AI.

- [ThrowerCharacter.cs](Assets/_Project/Scripts/Core/Roles/Thrower/ThrowerCharacter.cs)  
  Good reference for sweeping aim, cooldown handling, target selection, moving-target prediction, line-of-sight checks, projectiles, and NPC decisions.

- [SupplyProjectile.cs](Assets/_Project/Scripts/Core/Supply/SupplyProjectile.cs)  
  A small example of team-aligned projectile behavior and citizen healing.

### World interactions

- [WoodSpawner.cs](Assets/_Project/Scripts/Core/Wood/WoodSpawner.cs)  
  Demonstrates timed spawning and limits on active objects.

- [Wood.cs](Assets/_Project/Scripts/Core/Wood/Wood.cs)  
  Handles collision-based wood pickup.

- [WoodDropOff.cs](Assets/_Project/Scripts/Core/Wood/WoodDropOff.cs)  
  Transfers wood between a matching team Driver and Engineer.

- [BridgeSite.cs](Assets/_Project/Scripts/Core/Bridge/BridgeSite.cs)  
  Tracks bridge construction requirements, completes bridges, triggers evacuation, and updates match statistics.

- [Rooftop.cs](Assets/_Project/Scripts/Core/Rooftop/Rooftop.cs)  
  Stores evacuation waypoints and starts trapped citizens along their routes.

- [Citizen.cs](Assets/_Project/Scripts/Core/Citizen/Citizen.cs)  
  Demonstrates a small state machine for trapped, evacuating, rescued, and lost citizens.

- [CitizenHealth.cs](Assets/_Project/Scripts/Core/Citizen/CitizenHealth.cs)  
  Demonstrates health decay, supply healing, loss handling, and team loss tracking.

- [SafeZone.cs](Assets/_Project/Scripts/Core/SafeZone/SafeZone.cs)  
  Processes successful citizen rescues and updates team metrics.

### Match state and UI

- [MatchTracker.cs](Assets/_Project/Scripts/Manager/MatchTracker.cs)  
  Centralizes team rescue, loss, supply, and bridge metrics. Team scores are calculated from these values.

- [MatchTimer.cs](Assets/_Project/Scripts/Core/Timer/MatchTimer.cs)  
  Runs the match countdown and emits flood-stage and match-ended events.

- [HUDManager.cs](Assets/_Project/Scripts/Manager/HUDManager.cs)  
  Switches role-specific panels and updates timer, flood-stage, team score, and role information.

- [MatchResultUI.cs](Assets/_Project/Scripts/UI/MatchResultUI.cs)  
  Pauses play, displays final statistics, determines the winner, and handles restart or main-menu navigation.

## Scoring

The current score formula is defined in [MatchTracker.cs](Assets/_Project/Scripts/Manager/MatchTracker.cs):

- Rescued citizen: **+10**
- Lost citizen: **-10**
- Supply delivered: **+1**
- Bridge built: **+2**

Scores cannot fall below zero.

## Project structure

```text
Assets/
  _Project/
    Scenes/
      MainMenuScene.unity
      RoleSelectionScene.unity
      GameScene.unity
    Scripts/
      Core/
      Manager/
      UI/
  MultiplayerTest/
    TestLobby.cs
  InputSystem_Actions.inputactions
Packages/
ProjectSettings/
```

## Requirements

- Unity **6000.3.13f1**
- Universal 2D / URP setup included in the project
- New Input System
- Unity Netcode for GameObjects
- Unity Multiplayer Services and Lobby packages

See [Packages/manifest.json](Packages/manifest.json) for the complete package list.

## Opening and running

1. Open this repository in Unity **6000.3.13f1** or a compatible Unity 6 version.
2. Open [MainMenuScene.unity](Assets/_Project/Scenes/MainMenuScene.unity).
3. Enter Play mode.
4. Select **Single Player**, then choose a role.
5. The project will load [GameScene.unity](Assets/_Project/Scenes/GameScene.unity).

If the Game or role-selection scene does not load correctly, verify that `MainMenuScene`, `RoleSelectionScene`, and `GameScene` are registered in **File > Build Settings**.

## Networking status

The repository includes multiplayer-related Unity packages and a lobby/authentication prototype, but the gameplay scripts shown above use local Unity objects and do not yet synchronize players across the network.

This project is therefore useful for studying:

- How a role-based match can be separated into shared base behavior and role-specific logic
- How NPC and player-controlled characters can be initialized through the same interfaces
- How 2D physics, raycasts, triggers, waypoints, timers, and Unity events drive a game loop
- How team and match state can be centralized
- How lobby and multiplayer packages can be introduced before converting gameplay to networked ownership

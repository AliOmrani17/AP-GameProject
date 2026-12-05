# Ashenheim

**A two-player local co-op action-adventure set in a pixel-art fantasy world.** Play as the Knight and the Archer, explore together or split up to tackle different parts of the map, and solve environmental puzzles on the way to a boss fight.

![Ashenheim title screen against a moonlit castle](https://github.com/user-attachments/assets/a9b6487c-98b0-4479-ac88-a996404f2a99)

## Level 1 · Explore, solve, fight

Level 1 takes the pair from outdoor ruins into castle interiors. Its puzzles use objects already in the environment. Pressure plates respond to players or crates and can open or close passages. Placing a rock on its target reveals a key. Another puzzle releases a key only when all three of its targets are satisfied at the same time. Keys unlock specific chests and doors, so solving a puzzle can change where the pair can go next.

![Level 1 courtyard with a stone mechanism, movable objects, and locked chests](https://github.com/user-attachments/assets/eba94d99-ef47-4ba2-9f21-2917e06d75d1)

*The outdoor puzzle area in Level 1.*

## Two heroes, one screen

| Hero | Play style | Basic controls |
| --- | --- | --- |
| **Knight** | Close-range sword attacks, a defensive shield, a charge, and a returning shield throw. | **WASD** to move, **Space** to attack. |
| **Archer** | Mouse-aimed shots, a three-arrow spread, and a charged piercing arrow. | **Arrow keys** to move, **left click** or **Enter** to attack. Tap **right click** for a spread shot or hold it for a heavy shot. |

Combat abilities unlock as you progress. If a partner goes down, the survivor can revive them at close range. Each hero carries a separate inventory. Coins can be spent on health, damage, and stamina upgrades for either hero.

| Castle combat | Checkpoint room |
| --- | --- |
| ![Knight and Archer fighting enemies inside the castle](https://github.com/user-attachments/assets/d91f8891-5fa4-4c0c-9d4b-fad157a2ec65) | ![Knight and Archer near a checkpoint statue and spike traps](https://github.com/user-attachments/assets/7c7456a0-2a19-46fb-b4f9-52f23f5c5a96) |

## Under the hood

- **Dynamic split-screen.** Cinemachine switches between a shared camera and individual views based on the distance between the heroes. Cinematic sequences can bring both views back together, while a shared minimap helps both players navigate. [Camera code](AP-GameProject/Assets/Scripts/DynamicSplitScreen.cs)
- **State-driven combat.** Player actions and enemy behaviors use finite state machines. Ranged enemies can patrol, pursue targets on their floor, and retreat when crowded. The boss can switch targets between players and becomes more aggressive at half health. [Enemy states](AP-GameProject/Assets/Scripts/EnemyStateMachine.cs) · [Boss logic](AP-GameProject/Assets/Scripts/BossStateMachine.cs)
- **Cinematics and checkpoints.** The event-driven cutscene system supports English and Persian dialogue, character movement, animation, and camera cues. Checkpoint statues save both players’ progress in a local JSON file. [Cutscene system](AP-GameProject/Assets/Scripts/CutsceneManager.cs) · [Save system](AP-GameProject/Assets/Scripts/SaveManager.cs)

![Knight and Archer confronting the boss inside the castle](https://github.com/user-attachments/assets/ae566a79-60db-42ec-b132-8a3e9892dfd2)

*The boss encounter with separate health indicators for both heroes.*

## Run locally

1. Clone this repository and install **Unity 6000.4.10f1** through Unity Hub.
2. In Unity Hub, choose **Add → Add project from disk** and select the inner [`AP-GameProject/`](AP-GameProject) folder containing `Assets`, `Packages`, and `ProjectSettings`.
3. Open [`Assets/Scenes/Menu.unity`](AP-GameProject/Assets/Scenes/Menu.unity), press **Play**, and select **New Game**.

Built with **Unity 6**, **C#**, **URP 2D**, **Cinemachine**, and the **Unity Input System**. See the [contributors](https://github.com/AliOmrani17/AP-GameProject/graphs/contributors) for repository contributions.

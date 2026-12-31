# Teo's 2D Platformer

Reach the green flag on the highest platform before you run out of lives. You can go straight for a fast finish or take a longer route to collect all 16 coins for a perfect score of **160 points**.

## Run the game

1. Clone or download the repository.
2. In Unity Hub, add the project folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Open it with **Unity 6 (6000.3.19f1)** and wait for Unity to import the assets and packages.
4. Open [GameScene](Assets/Scenes/GameScene.unity), press the Unity Editor's Play button, then select **Play** in the game menu.

## Controls

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Move left or right | A / D or ← / → | Left stick |
| Jump | Space | South button (A on Xbox) |
| Dash | Left Shift | Press the left stick |

Dash in the direction you're facing to cross wider gaps. Landing restores your dash. Near the top of the level, jump through the small turquoise platform from below and land on it to reach the next ledge.

## Rules

- **Lives and checkpoints.** You start with three lives. Falling off the map or touching a red enemy costs one life. If you have lives left, you return to the last checkpoint you touched, or the start if you haven't reached one yet.
- **Score.** Each coin gives 10 points. Collected coins stay gone after a death. Checkpoints only change your respawn position.
- **Enemies.** Some patrol while others stay still. The spawner tries to place an enemy every five seconds, up to five active enemies.
- **Time.** The clock starts when you select Play and keeps running through deaths. Reaching the flag stops it. The victory screen shows your time, best time, score and deaths.
- **Restarting.** Restart or Play Again resets lives, score, checkpoints, coins and the timer. Your fastest completed run is saved locally using Unity's `PlayerPrefs`.

## Code and design patterns

| Pattern | How the game uses it |
| --- | --- |
| State | [PlayerMovement](Assets/Scripts/Player/PlayerMovement.cs) chooses between grounded, airborne and dashing states. Each state calculates the player's velocity for a physics step. |
| Observer | [GameManager](Assets/Scripts/Mangers/GameManager.cs) announces changes between Start, Playing, Game Over and Victory. [UIManager](Assets/Scripts/Mangers/UIManager.cs) listens for these changes and for score and lives events. |
| Object pooling | [EnemyPool](Assets/Scripts/Enemies/EnemyPool.cs) creates five enemies at startup. When an enemy hits the player, it returns to a queue for reuse. |
| Inheritance and polymorphism | [Enemy](Assets/Scripts/Enemies/Enemy.cs) handles contact with the player. PatrolEnemy and StationaryEnemy override the movement method. |
| Interface | Enemies call `TakeDamage()` through [IDamageable](Assets/Scripts/Enemies/IDamageable.cs). PlayerRespawn handles the player's response to damage. |

The [coin settings](Assets/Coins/CoinSettings.asset) and [enemy settings](Assets/Enemies/EnemySettings.asset) are ScriptableObjects. Select them in the Inspector to adjust coin value, spawn interval, enemy limit, patrol speed and patrol distance.

### Core class diagram

```mermaid
classDiagram
    class Enemy {
        <<abstract>>
        #Move()
    }
    class IDamageable {
        <<interface>>
        +TakeDamage()
    }
    Enemy <|-- PatrolEnemy
    Enemy <|-- StationaryEnemy
    IDamageable <|.. PlayerRespawn
    Enemy ..> IDamageable : damages
    EnemySpawner --> EnemyPool : requests enemies
    EnemyPool o-- Enemy : reuses
    Checkpoint --> PlayerRespawn : sets spawn point
    PlayerRespawn ..> GameManager : Died event
    GameManager --> LivesManager : updates lives
    GameManager --> LevelTimer : times runs
    FinishLine --> GameManager : completes level
    Coin --> CoinSpawner : reports pickup
    CoinSpawner --> ScoreManager : adds points
    UIManager --> GameManager : listens for state
    UIManager --> LivesManager : listens for lives
    UIManager --> ScoreManager : listens for score
    UIManager --> LevelTimer : reads time
```

## Run the tests

In Unity, open **Window → General → Test Runner**, select **PlayMode** and click **Run All**. Each test loads a fresh copy of GameScene.

The five [Play Mode tests](Assets/Tests/GameTests.cs) check that a new run starts with three lives, a death costs one life, collecting a coin adds ten points, restarting clears the score and the enemy pool reuses the same object.

## Credits

Player, platform and coin sprites from **Simple 2D Platformer BE2** by [Goldmetal](https://www.goldmetal.co.kr), © 2021 Goldmetal.

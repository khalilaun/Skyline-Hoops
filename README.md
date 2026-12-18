# Skyline Hoops
**Rooftop basketball against the CPU** · Unity 6 · C# · Khalil Aun

**[Download for Mac](https://github.com/khalilaun/Skyline-Hoops/releases/download/v1.0.0/Skyline-Hoops-Mac.zip)** · Unzip and open the app. Unity is not required.

Choose 1v1, 2v2 or 3v3. Play to 11 points against computer opponents with a 14-second shot clock.

<a href="./Gameplay.png?raw=true"><img src="./Gameplay.png" alt="Skyline Hoops gameplay" width="720"></a>

[Open full-resolution gameplay screenshot](./Gameplay.png?raw=true)

## How to play

Hold Space to charge a shot and release in the green zone. Pass to switch control to a teammate. On defense, get close before attempting a steal.

| Control | Action |
| --- | --- |
| WASD or arrows | Move |
| Shift | Sprint |
| Space | Shoot on offense or block on defense |
| E | Pass or switch players in team modes |
| Q | Attempt a steal |
| Esc | Pause |

## How it works

Each defender tracks an opponent and aims for a point between that player and the hoop. Shot timing, distance and defensive pressure all affect the chance of scoring.

[Read the implementation in Hoops.cs](Hoops.cs)

## Run the project

1. [Download the Unity project](Skyline-Hoops.zip) and extract it.
2. In Unity Hub, select **Add project from disk** and choose the extracted folder containing `Assets`, `Packages` and `ProjectSettings`.
3. Open with Unity **6000.3.26f1** and let the packages import.
4. Open `Assets/Hoops.unity` and press **Play**.

The C# files above are included for quick review. The ZIP contains the full project with its scene, scripts, assets and settings.

## Screenshots

<a href="./Menu.png?raw=true"><img src="./Menu.png" alt="Skyline Hoops menu" width="720"></a>

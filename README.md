
# Midnight Jackpot – Arcade Edition

## Game Overview

Midnight Jackpot is a retro arcade-style slot machine game
developed using Unity and C#. The game combines classic slot
machine mechanics with a custom purple and gold interface,
smooth reel animations, and interactive gameplay.

The game uses virtual credits only and does not involve
real-money gambling.

## Game Features

- Three independently spinning reels.
- Four unique symbols: Seven, Cherry, Bell and BAR.
- Randomized outcomes using Unity's Random Number Generator.
- Smooth acceleration and deceleration of reels.
- Sequential reel stopping.
- Winning combination detection and payout calculation.
- Interactive mechanical lever.
- Virtual credit management.
- Reset functionality.
- Original arcade-style sound effects.

## How to Play

- The player starts with 1,000 virtual credits.
- Each spin costs 50 credits.
- Click the SPIN button or the mechanical lever.
- Match all three symbols to win credits.
- Click RESET to restore the starting balance.

## Winning Combinations

| Combination | Multiplier | Payout |
|-------------|------------|--------|
| Seven x3    | 20x        | 1000   |
| BAR x3      | 15x        | 750    |
| Bell x3     | 10x        | 500    |
| Cherry x3   | 5x         | 250    |

## Creative Additions

- Animated circular balance display.
- Procedurally generated custom UI panels.
- Animated credit counter.
- Winning reward tile animations.
- Interactive mechanical lever animation.
- Smooth button press animations.
- Original procedurally generated sound effects.
- Custom Midnight Jackpot visual theme.

## Technical Implementation

- Engine: Unity 6.6 (6000.6.11f1)
- Programming Language: C#
- Platform: WebGL
- UI: Unity UI and TextMeshPro
- Animation: Coroutine-based animation
- RNG: Unity Random.Range
- Audio: Unity Audio Sources

## Project Structure

    Assets/
        Scripts/
        Sprites/
        Prefabs/
        Animations/
        Scenes/
        Sounds/
        UI/
    Packages/
    ProjectSettings/
    Build/
        WebGL/

## Running the Unity Project

1. Clone or download this repository.
2. Open Unity Hub.
3. Add the downloaded project folder.
4. Open the project using the compatible Unity version.
5. Open MainScene from Assets/Scenes.
6. Press Play.

## Running the WebGL Build

The WebGL release build is available in Build/WebGL.

The build uses Brotli compression and must be served through
a compatible HTTP server with appropriate compression headers.

Alternatively, open the Unity project, select the Web build
profile, and use Build And Run to launch the game locally.

## Development Approach

The development process focused on implementing the core
slot machine functionality first, followed by reel animation,
winning logic, credit management and visual improvements.

The code is separated into dedicated classes for reel behavior,
game management, audio management, lever animation and UI
effects to improve readability and maintainability.

Random outcomes are generated independently before the reels
finish spinning, keeping the visual animation separate from
the outcome calculation.

The interface was designed to give the supplied assets a
distinctive retro arcade identity.

## Asset Credits

Visual assets were provided as part of the assignment.
Sound effects were procedurally generated for this project.
AI assistance was used during development.

## Developer

Tallapalli Hemanth

B.Tech Computer Science and Engineering (Gaming Technology)
VIT Bhopal University

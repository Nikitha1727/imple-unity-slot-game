# Slot Game Assignment Brief

This file records the assignment requirements supplied for this project. The implementation and verification results are described in [README.md](README.md) and [VALIDATION.md](VALIDATION.md).

## Overview

Build a playable basic slot machine game in Unity using the provided assets. The assignment evaluates Unity knowledge, animation, randomization (RNG), clean code structure and game development practices.

## Provided assets

[Asset & Design Document Download Link](https://drive.google.com/file/d/1LA8Ma42PWi1sz8xlvIsbpHQfNSLwSamF/view)

The supplied local `Slot Machine.zip` artwork is included under `Assets/Art/Provided/`.

## Game features and requirements

- **Winning logic:** the player wins when all slots have the same symbol.
- **Smooth reel animations:** realistic, smooth spinning animations for the reels.
- **Clean symbol display:** clear and consistent symbol design and alignment.
- **Randomized outcomes:** use an RNG for unpredictable and fair outcomes.
- **Winning combinations and payouts:** clearly define win conditions and simulate payouts.
- **Optional bonus features:** bonus symbols or features inspired by classic slot games may be added.

## Technical expectations

- **Engine:** Unity.
- **Structure:** use object-oriented programming with meaningful class and variable names.
- **Code quality:** keep code clean, well-commented and consistent with standard coding conventions.
- **Folder organization:** separate assets, scripts, prefabs and other project resources.
- **Comments and notes:** explain critical logic, complex sections and assumptions.

## Submission guidelines

1. Create a public GitHub repository for the project.
2. Push the full Unity project.
3. Include a WebGL build in the repository, for example `Build/WebGL/`.
4. Include a README containing the game overview, WebGL run instructions, any bonus features and the development approach.
5. Keep meaningful progress commits instead of one large commit.
6. Use an organized project structure containing:

   - `Assets/Scripts/`
   - `Assets/Prefabs/`
   - `Assets/Animations/`
   - `Assets/UI/`
   - `Assets/Sounds/` when applicable

7. Submit the public repository link.

## Evaluation criteria

| Criteria | Weight |
| --- | --- |
| Core Functionality Implementation | ★★★★☆ |
| Code Cleanliness & Structure | ★★★★☆ |
| Reel Animation & Game Feel | ★★★☆☆ |
| Git Commit History & Repo Quality | ★★★☆☆ |
| Bonus Features / Creative Additions | ★★☆☆☆ |
| UI/UX Clarity | ★★☆☆☆ |

## Scope of this implementation

The implementation intentionally stays beginner friendly: three reels, four supplied symbols, one fixed bet, simulated credits, a payout table, a result message and a reset button. Optional bonuses and sound were not added. Reel motion is implemented in a coroutine, so the `Animations` folder is reserved and no Animator clips are needed.

**Play online:** https://simple-slot-machine-play.leisurelykoi32.chatgpt.site/

**Repository:** https://github.com/Nikitha1727/imple-unity-slot-game

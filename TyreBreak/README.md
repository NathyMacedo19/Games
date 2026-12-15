# Tyre Break

![Tyre Break main menu](Docs/menu.png)

A one-button racing puzzle about choosing the right tyre at the right moment.
Prototype made in Unity for the Game Design module (CA2) at Dorset College Dublin.

**Play it:** [nathyui.itch.io/tyrebreak](https://nathyui.itch.io/tyrebreak) (Windows)
**Download:** see the Releases section of this repository.

## How it plays

1. **Plan:** each level has gaps in the road. Click each slot to place a ramp or a bridge. Big gaps need a ramp, rivers need a bridge, and you only have a few of each.
2. **Race:** the car drives itself. Press Space or left click to cycle the tyre: Slick > Off-road > Wet.
3. **Survive:** match the tyre to the surface. Signs warn you what is coming. Stay on the wrong tyre too long and the grip runs out.

Three levels (Learn, Test, Combine). Three stars per level: finish, collect all valve caps, beat the time goal.

**Controls:** Space or left click to swap tyres, A/D or arrow keys to look ahead while planning, Esc to pause.

## Opening the project

- Unity **6000.3.24f1** (Unity 6.3 LTS), Universal 2D (URP).
- In Unity Hub: **Add > Add project from disk** and choose this `TyreBreak` folder. Unity rebuilds the `Library` folder on first open, which takes a few minutes.
- Start from `Assets/Scenes/MainMenu.unity`.

## Project structure

- `Assets/Scenes`: MainMenu, Level1, Level2, Level3
- `Assets/Scripts`: gameplay (car, grip, planning, game manager, UI)
- `Assets/Editor`: editor tools under the **Tyre Break** menu that build the levels, UI and effects
- `Assets/Sprites`: all art, made by me in Piskel and Figma
- `Assets/Audio/Music` and `Assets/Resources/SFX`: music and sound effects

## Credits

- Art and design: Nathalia Figueredo Macedo
- Music: "Run Amok", "Surf Shimmy" and "Cyborg Ninja" by Kevin MacLeod (incompetech.com), licensed under CC BY 4.0
- Sound effects: Pixabay (pixabay.com), Pixabay Content License

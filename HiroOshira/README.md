# Hiro Oshira

![Hiro Oshira banner](Docs/banner.png)

A branching dark fantasy story made in Twine for the UX/UI module (Twine Story Game assignment, 2025) at Dorset College Dublin.

**Play it:** [nathyui.itch.io/twine-story-game-assingm-uiux](https://nathyui.itch.io/twine-story-game-assingm-uiux) (in the browser)

## The story

You are Hiro Oshira, a low-level hunter who takes easy missions to pay for your sister's cancer treatment. During a hunt in a low-level dungeon you are struck by a mysterious energy and wake up with a glowing mark on your hand. A hooded figure tells you that your fate is now bound to the power of vampires, wolves, sorcerers and shadows.

Every choice leads somewhere different: escape, fight alone, call for help, trust the vampire or confront the sorceress. Different paths lead to three endings.

## How to play

1. Click **Run game** on itch.io, then click anywhere on the first screen to start the music.
2. Read each scene and choose one of the options at the bottom.
3. Use **Start over** at an ending to try another path.

To play offline, download the `Game` folder and open `index.html` in a browser. Keep the `music` folder next to it. The scene images and some tracks load from the internet.

## UX/UI decisions

- One stylesheet for all scene images, with a maximum width so they fit on small screens.
- Light text on a dark background, and link colours chosen for contrast (including visited links).
- A dark panel behind the text when a scene has a bright background image.
- Left-aligned text and short paragraphs, so long scenes are easier to read.
- No blinking text. Alt text on every image.
- Each ally has its own music, so sound gives feedback on the path you chose.

## Screenshots

| | |
|---|---|
| ![Title screen](Docs/screenshot-title.png) | ![The mark](Docs/screenshot-the-mark.png) |
| ![Wolf power](Docs/screenshot-wolf-power.png) | ![Fight](Docs/screenshot-fight.png) |

## Project structure

- `Source/Hiro Oshira.twee`: the story source (Twee 3, Harlowe 3.3.9). Import it in Twine with **Library > Import**.
- `Game/index.html`: the published game.
- `Game/music`: opening and ally tracks.
- `Docs`: banner and screenshots.

## Credits

- Story, characters and design: Nathalia Figueredo Macedo
- Images: generated with Pixlr's AI image generator
- Music: Pixabay (pixabay.com), Pixabay Content License
- Code review in December 2026 (fixed audio tags and colour names, moved image styles into one stylesheet, added alt text, corrected typos, split long paragraphs and wrote two short endings from the original text): Claude (Anthropic)

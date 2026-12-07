# Daydream

A short pixel-art puzzle platformer with nine endings, first made for the INFINIA & Harmonia Games Game Jam.

You wake up on a starship that is about to destroy itself. Talk to the crew, find keycards and other items, and decide how the story ends: save the ship, escape it, or fail in one of many funny ways. Every ending you find is kept in the Endings showcase, and the ones you are missing show a small hint.

* Play it in the browser on [itch.io](https://jystxen.itch.io/daydream).
* More games from the programmer on [Hydofbl's itch.io profile](https://hydofbl.itch.io).

## Controls

| Action | Keyboard | Gamepad |
|---|---|---|
| Move | A / D or arrow keys | Left stick or d-pad |
| Jump | Space | A |
| Interact | E | X |
| Next dialog line, continue after an ending | Space | A |
| Pause | Esc | Start |
| Menus | Arrow keys, Enter, Esc | D-pad, A, B |

Button prompts follow the device you last used. The pause menu also lists the controls.

## Features

* Nine endings and an Endings showcase that remembers the ones you found
* Pause menu with options: master, music and effects volume, fullscreen and screen shake
* Full gamepad support
* Pixel-perfect 640x360 art scaled to the screen

## Team

* Hidayet Furkan Birel – Programming
* Yaren Çetinkaya – Art
* Oğuzhan Hüseyin Kayalı – Game Design, Level Design

Alagard font by Hewett Tsoi.

## Building

* Unity 6000.3.27f2 with URP 2D, Cinemachine 2.10.7 and the Input System package.
* Scenes in build order: `MainMenuScene`, `MainGameplayScene`, `EndingsShowcaseScene`. The game loads the next scene by build index, so keep this order.
* Targets: Windows (starts in fullscreen) and WebGL (1280x720 canvas). The WebGL build uses the page template in `Assets/WebGLTemplates/Daydream`: only the game and a loading bar, no Unity footer.
* Found endings and settings are saved in PlayerPrefs. To see the showcase empty again in the editor, use Edit > Clear All PlayerPrefs.

## License

MIT, see [LICENSE](LICENSE).

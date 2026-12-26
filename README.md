# Animate a UI Toolkit menu in Unity 6

The project from the video "How to Animate UI Toolkit in Unity 6". You start with a game menu that works but doesn't move, and add the motion one step at a time from C#.

It uses [Cascade Lite](https://github.com/twitchedd/cascade-lite), a free, MIT-licensed tween library for UI Toolkit. I make Cascade.

## Open it

1. Clone or download this repository.
2. Open the folder in Unity 6000.4.7f1 or a newer Unity 6 version. The first open needs a network connection, because Unity downloads Cascade Lite 1.3.0 from GitHub.
3. Open `Assets/MenuTutorial/Scenes/Start.unity` to follow along, or `Final.unity` to see the finished menu.

## Scenes

| Scene | Script | Use it for |
|---|---|---|
| `Start.unity` | `MainMenu.cs` | Following along. The menu works, but nothing moves. You type into `MainMenu.cs`. |
| `Final.unity` | `MainMenuFinal.cs` | The finished menu, the same code as step 7. |
| `FinalSpace.unity`, `FinalAirship.unity` | `MainMenuFinal.cs` + `LookSwitch.cs` | The end of the video: the same UXML and the same script with a different stylesheet (`Space.uss`, `Airship.uss`). |

All scenes are in `Assets/MenuTutorial/Scenes/`. The UI is `Assets/MenuTutorial/UI/MainMenu.uxml` with `MainMenu.uss`.

## Steps

Each file in `Steps/` is `MainMenu.cs` at the end of that step. Paste it over `Assets/MenuTutorial/Scripts/MainMenu.cs` to catch up or start over. `Steps/` is outside `Assets/`, so Unity doesn't compile it.

| File | What it adds |
|---|---|
| `step-00-start.cs` | The menu with no animation |
| `step-00-uss-only.txt` | A fade with USS transitions, and where it stops |
| `step-01-panel-in.cs` | Fade and slide a panel in |
| `step-02-sequence.cs` | Title and buttons, one after another |
| `step-03-press-feedback.cs` | Button press and a shake for "no" |
| `step-04-count-and-progress.cs` | A counting number, a progress bar and a coin that pops |
| `step-05-toast.cs` | A toast that comes and goes |
| `step-06-async-await.cs` | Settings in and out with async/await |
| `step-07-cancel-and-interrupt.cs` | Cancelling and interrupting safely |

## License

The code is MIT, see [LICENSE](LICENSE). The fonts and the AI-generated pictures below are not covered by it. The code was written by Claude Code under my direction.

The fonts in `Assets/MenuTutorial/UI/Fonts` are Google Fonts under the SIL Open Font License 1.1, see `Assets/MenuTutorial/UI/Fonts/OFL.txt`.

The pictures in `Assets/MenuTutorial/UI/Sky`, `Space` and `Airship`:

- 10 are AI-generated (Google's Nano Banana model, through fal) and are **not** covered by the MIT License: `background.png` and `avatar.png` in all three folders, `Airship/board.png`, `Airship/parchment.png`, `Sky/coin.png` and `Airship/coin.png`.
- The other 24 (the icons, `gloss.png`, `bevel.png`, `frame.png` and `Space/coin.png`) were drawn for this project.

# Gun Battle Arena

A small tactical combat prototype about bullet penetration. Unity 6000.7.1f1, URP.

## Play

Open `Assets/_Project/Scenes/Arena.unity` and press Play.

| Input | Action |
| --- | --- |
| WASD | Move |
| Mouse | Aim |
| Left click | Fire |
| R | Reload |
| F1 | Ballistics view |
| F5 | Restart |
| Esc | Quit (builds only) |

`Scenes/TestRange.unity` compares wall materials: press Play, then Space.

## Code

All in `Assets/_Project/Scripts`. Penetration and damage math is in `Ballistics` and is covered by
Edit Mode tests. Material, ammunition and weapon values are assets in `Assets/_Project/Data`.

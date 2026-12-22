<p align="center"><a href="https://nearbycoder.github.io/make-no-mistakes/"><img src="site/img/share.jpg" alt="Make No Mistakes: Sam at his desk at night, lit by a monitor" width="100%"></a></p>

# Make No Mistakes

A first-person comedy about AI. You are Sam (no, not that one), a software engineer who presses Y when the AI asks him to. One night it asks for something new, and you don't read it.

You wake up in an office, with a narrator. His name is Nigel. He's a language model with a British accent, and he tells you what you do next. You can do it, or you can go through the other door. There are fourteen endings, and a run takes a few minutes.

**[Play it in your browser](https://nearbycoder.github.io/make-no-mistakes/play/)**, or [download it](https://github.com/nearbycoder/make-no-mistakes/releases/latest) for Windows, Mac, Linux, Android or iPhone.

| | Keyboard and mouse | Gamepad | Touch |
| --- | --- | --- | --- |
| Walk and look | W A S D, mouse | Sticks | Left thumb, right thumb |
| Use | E or click | A | Tap Use |
| Pause | Esc | Start | Menu |

## Installing the downloads

None of the downloads are signed with a paid certificate, so your computer will want a word the first time.

- **Windows**: extract the zip, start `Make No Mistakes.exe`, then choose *More info* and *Run anyway*.
- **Mac**: open the app once, then allow it in *System Settings → Privacy & Security*.
- **Linux**: unpack and run `./MakeNoMistakes.x86_64`.
- **Android**: open the APK and allow your browser to install apps.
- **iPhone and iPad**: the `.ipa` is unsigned. Install it with [AltStore](https://altstore.io) or [Sideloadly](https://sideloadly.io), which sign it with your own Apple ID.

## Building it

You need Unity 6000.7.1f1. Open `game/` and press play. The scene, the lighting and the materials are all built by scripts, so nothing is arranged by hand:

```sh
script/unity.sh WorldBuilder.Final     # settings, rooms, light bake, test build (about two minutes)
script/endings.sh fast                 # an autopilot plays all fourteen endings at once and reports
script/titles.sh                       # photographs the title screen after each ending
script/tour.sh                         # photographs every room
script/trailer.py                      # cuts the trailer from pieces filmed with script/film.sh
script/build.sh Web                    # or Mac, Windows, Linux, Android, IOS
script/pack.sh 1.0.0                   # makes the downloads
script/site.sh 1.0.0                   # makes the website
```

The scripts are written for a Mac.

| Folder | What's in it |
| --- | --- |
| `game/Assets/Scripts` | The game. `Story.cs` is what happens, `Nigel.cs` says it, `Hud.cs` draws every menu. |
| `game/Assets/Editor` | `WorldBuilder.cs` lays out the building, `Setup.cs` makes the materials. |
| `script/lines.txt` | Every spoken line. |
| `art/` | Blender and Python scripts for the models, posters and textures. See [art/README.md](art/README.md). |
| `audio/` | Scripts that generate the voices, music and sound effects on your own machine. |
| `site/` | The website. |

## Licence

The code is [MIT](LICENSE). Scans, fonts, voices and music are listed with their licences in [CREDITS.md](CREDITS.md).

This is a parody. It isn't affiliated with, or endorsed by, any AI company, or The Stanley Parable, which it admires.

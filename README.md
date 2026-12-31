<p align="center"><img src=".github/icon.png" width="96" alt="StrandBerry"></p>

# StrandBerry

A pass-the-phone party game for 2 to 8 players. Shipwrecked fruits gather food, water and wood, and build a raft. When something runs out, everyone chooses in secret: share and go hungry, or betray somebody, who becomes dinner. English and Greek.

Made for Unity 6000.3.9f1. Version 0.1.15.

## Play it

- On the computer: open the project in Unity, set the Game view to a portrait size such as 1080x2280, and press Play.
- On an Android phone: connect it with USB debugging switched on and run `Controls/Build APK.bat`. The file is saved as `Builds/StrandBerry.apk`, also when no phone is connected. Unity must be closed or have another project open.

## Change things

| What | Where in `Assets/StrandBerry` |
| --- | --- |
| Tuning numbers | `Scripts/Rules/Balance.cs` |
| Rules | `Scripts/Rules/Match.cs` |
| Words, English and Greek | `Scripts/App/Texts.cs` |
| Fishing, water, wood and wreck games | `Scripts/App/SmallGames.cs` |
| Share or betray | `Scripts/Rules/Pact.cs`, pages in `Scripts/App/PactPages.cs` |
| The menu and the settings | `Scripts/App/Menu.cs` |
| Sounds and music | `Scripts/App/Sounds.cs` and `Scripts/App/Music.cs`. The loops in `Resources/StrandBerry/Music` are made by `ArtSource/music.py` in Blender |
| Last picture, winner page and credits | `Scripts/App/Finale.cs` and `Scripts/App/Ending.cs`, awards in `Scripts/Rules/Awards.cs` |
| Screens | `Scripts/App/Screens.cs`, styles in `Resources/StrandBerry/Game.uss` |
| Raft and island | `Scripts/App/Island.cs` |
| Pictures and icon | `Resources/StrandBerry/Art` and `Icons`, made by the Blender scripts in the `ArtSource` folder of the project |

Rules tests: Window > General > Test Runner > EditMode > Run All.

Bagel Fat One, Dela Gothic One, Commissioner and Noto Serif (the newspaper) are under the SIL Open Font License (`Assets/StrandBerry/Licenses`).

## License

MIT for my own work. The fonts keep their own licenses. Made by [Antreas Kouloumis](https://www.antreaskouloumis.com).

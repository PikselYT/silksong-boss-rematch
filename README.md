# Boss Rematch

[Polski](README.pl.md) | [Mod page](https://pikselyt.github.io/silksong-boss-rematch/)

A mod for Hollow Knight: Silksong. Fight a boss you have already beaten again. The mod times the fight and shows whether you took a hit. Afterwards you are back on your bench, with the same progress as before.

![Hornet fighting Sister Splinter, with the fight time and the words no hit in the top right corner](strona/img/walka-en.jpg)

| Boss list (example results) | After the fight |
|---|---|
| ![Boss icons on the left, portrait, description and results on the right](strona/img/lista-en.jpg) | ![Summary with the options Fight again, Choose another boss and Leave](strona/img/wynik-en.jpg) |

## Bosses

- Sister Splinter
- Broodmother
- Cogwork Dancers

The mod is a prototype. The plan for the other bosses is in [docs/projekt.md](docs/projekt.md) (in Polish).

## How to fight

1. Sit on a bench and choose **Boss Rematch** in the pause menu, or press **F7**.
2. Pick a boss by its icon from the Hunter's Journal, with a controller, keyboard or mouse. Next to the icons you see the portrait, the description and your results at each setting. The list has only the bosses you have beaten on this save.
3. You start in the arena with full health, at the moment the boss enters. The mod skips walking there and the long introductions. For a second after the start nothing can hurt you. The clock starts together with the fight and stops when the game is paused.
4. After a win or a loss the summary appears while you are still in the arena. **Fight again** and **Choose another boss** work right from there, **Leave** puts Hornet back on the bench. Walking out of the arena also ends the rematch.

You lose no rosaries, leave no cocoon and get no rewards a second time.

## Settings

In the game's main menu: **Mods > Boss Rematch**. The first option, **Whole Mod**, turns the mod off without uninstalling it: the game then behaves as if the mod were not there, and your other settings are kept.

| Setting | Values | What it does |
|---|---|---|
| **Boss Health** | 100%, 150%, 200%, 300% | How much health the boss has in a rematch. Fight phases scale with it. |
| **Boss Damage** | x1, x2, x3 | How many times more masks a boss hit takes. |

Every boss has two records at each of the 12 combinations: the fastest win and the fastest win without a hit. The list shows them all at once. Records are separate for each save slot. They are kept in `BepInEx\config\pikselyt.silksong.bosses.rekordy.txt`, not in the game save.

The key of the list is changed in `BepInEx\config\pikselyt.silksong.bosses.cfg` (`KlawiszListy` in the `Walki` section), then restart the game.

The mod follows the language of the game: English, German, Spanish, French, Italian, Portuguese, Russian, Japanese, Korean, Simplified and Traditional Chinese, and Polish with the [Polish translation](https://github.com/PikselYT/silksong-po-polsku). The texts have not been checked by native speakers, so corrections are welcome.

## Installation

Works on Windows, with the GOG and Steam versions of the game. Close the game first.

1. Download [SilksongMody.exe](https://github.com/PikselYT/silksong-mody/releases/latest/download/SilksongMody.exe), the shared installer of all [PikselYT mods](https://pikselyt.github.io/silksong-mody/), and run it. It finds the game on its own.
2. Windows shows a blue window, because the file has no paid signature: *More info*, then *Run anyway*.
3. Tick **Boss Rematch** and press the button.

Only this mod: download `SilksongBosses-setup-<version>.exe` from the [release page](https://github.com/PikselYT/silksong-boss-rematch/releases) and run it. If you prefer to see what you run, take `SilksongBosses-<version>.zip`, unpack it and run `Zainstaluj.bat`. It is the same installer as a plain script.

## Updating

Open the shared installer again. Settings and records stay.

## Removing

Untick the mod in the shared installer. Its settings and records are removed too. You can also run `Odinstaluj.bat` in `BepInEx\plugins\SilksongBosses` in the game folder. The mod does not replace game files.

## Other mods

Works next to other BepInEx 5 mods. Game functions that another mod changes too are listed in `Player.log`.

During a rematch the mod replaces the handling of death (`GameManager.PlayerDead`), so there is no cocoon and no lost rosaries. It also takes over leaving the arena (`GameManager.BeginSceneTransition`) and blocks saving and achievements. Outside a rematch it leaves them alone.

## Tested

GOG 1.1.33502, on one 107% save in act 3. A win, a loss and leaving the arena all return to the bench. The state of the save in memory was compared field by field: the only difference is the play clock, which also ticks without a fight.

Not tested: a real controller, Steam, Linux, Steel Soul mode and saves from earlier acts. The full list is in [docs/projekt.md](docs/projekt.md) (in Polish).

## Building

You need the .NET SDK and the game with BepInEx 5: `powershell -ExecutionPolicy Bypass -File build.ps1 -GameDir "game folder"`. The mod page is in `strona/`, and its list of bosses is in `strona/bossowie.js`.

## License

The code is under the [MIT license](LICENSE). Components by other authors: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). A fan project, not affiliated with Team Cherry. Hollow Knight: Silksong is the property of Team Cherry.

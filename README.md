# Boss Rematch

[Polski](README.pl.md) | [Mod page](https://pikselyt.github.io/silksong-boss-rematch/)

A mod for Hollow Knight: Silksong. Fight a boss you have already beaten again. The mod times the fight and keeps your records, and in a no-hit fight the first hit ends the attempt. Afterwards you are back on your bench, with the same progress as before.

![Hornet fighting Sister Splinter, with the fight time and the number of hits taken in the top right corner](strona/img/walka-en.jpg)

| Boss list (example results) | After the fight |
|---|---|
| ![Boss icons on the left, portrait, description and results on the right](strona/img/lista-en.jpg) | ![Summary with the options Fight again, Choose another boss and Leave](strona/img/wynik-en.jpg) |

## Bosses

43 fights from all three acts. The list in the game shows only the bosses you have already beaten.

- Moss Mother
- Bell Beast
- Skull Tyrant
- Lace
- Forebrothers Signis & Gron
- Gurr the Outcast

<details>
<summary>The other 37 fights (spoilers)</summary>

- Savage Beastfly
- Sister Splinter
- Moorwing
- Widow
- Disgraced Chef Lugoli
- Phantom
- Last Judge
- Second Sentinel
- The Unravelled
- Cogwork Dancers
- Trobbio
- Broodmother
- Groal the Great
- Crawfather
- Great Conchfly
- Great Conchfly x2
- Voltvyrm
- Watcher at the Edge
- Palestag
- Shrine Guardian Seth
- Dreadclaw
- Plasmidia
- Abersham the Insatiable
- Moss Mother x2
- Savage Beastfly II
- Fourth Chorus
- Lace II
- First Sinner
- Clover Dancers
- Lost Garmond
- Pinstress
- Tormented Trobbio
- Skarrsinger Karmelita
- Nyleth
- Crust King Khann
- Grand Mother Silk
- Lost Lace

</details>

Some arenas send in waves of enemies before the boss. They are part of the fight.

## How to fight

1. Sit on a bench and choose **Boss Rematch** in the pause menu, or press **F7**.
2. Pick a boss by its icon from the Hunter's Journal, with a controller, keyboard or mouse. Next to the icons you see the portrait, the description and your results at each setting. The list has only the bosses you have beaten on this save.
3. After you pick a boss, the cursor stands on **Fight**: confirm once more to start. To change the fight first, go up to the fight type, health or damage, and switch the value with left and right.
4. You start in the arena with full health, at the moment the boss enters. The mod skips walking there and the long introductions. For a second after the start nothing can hurt you. The clock starts together with the fight and stops when the game is paused.
5. After a win or a loss the summary appears while you are still in the arena. **Fight again** and **Choose another boss** work right from there, **Leave** puts Hornet back on the bench. Walking out of the arena also ends the rematch.

You lose no rosaries, leave no cocoon and get no rewards a second time.

## Settings

You change the fight type, health and damage right after picking a boss. The same settings are in the game's main menu: **Mods > Boss Rematch**. The first option, **Whole Mod**, turns the mod off without uninstalling it: the game then behaves as if the mod were not there, and your other settings are kept.

| Setting | Values | What it does |
|---|---|---|
| **Fight Type** | Normal fight, No hit | In a no-hit fight, the first hit ends the attempt at once. On the list, `Tab`, LB, L1 or a click also switches the type. |
| **Boss Health** | 100%, 150%, 200%, 300% | How much health the boss has in a rematch. Fight phases scale with it. Final bosses always have 100%. |
| **Boss Damage** | +0, +1, +2, +3 | How many extra masks a boss hit takes in a normal fight. Not for final bosses. |

The mod keeps your fastest win against every boss: separately for each combination of health and damage in a normal fight, and for each health setting in a no-hit fight. The list shows all records of the chosen type at once. Records are separate for each save slot. They are kept in `BepInEx\config\pikselyt.silksong.bosses.rekordy.txt`, not in the game save.

The key of the list is changed in `BepInEx\config\pikselyt.silksong.bosses.cfg` (`KlawiszListy` in the `Walki` section), then restart the game.

The mod follows the language of the game: English, German, Spanish, French, Italian, Portuguese, Russian, Japanese, Korean, Simplified and Traditional Chinese, and Polish with the [Polish translation](https://github.com/PikselYT/silksong-po-polsku). The texts have not been checked by native speakers, so corrections are welcome.

## Installation

Works on Windows, with the GOG and Steam versions of the game. Close the game first.

1. Download [SilksongModsHub.exe](https://github.com/PikselYT/silksong-mods-hub/releases/latest/download/SilksongModsHub.exe), the shared installer of all [PikselYT mods](https://pikselyt.github.io/silksong-mods-hub/), and run it. It finds the game on its own.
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

All 43 fights were won in the game by an automated test, with a check that the fight starts, the boss appears and the save stays the same. GOG 1.1.33502, on one 107% save in act 3. A win, a loss and leaving the arena all return to the bench. The state of the save in memory was compared field by field: the only difference is the play clock, which also ticks without a fight.

Not tested: a real controller, Steam, Linux, Steel Soul mode and saves from earlier acts. The full list is in [docs/projekt.md](docs/projekt.md) (in Polish).

## Building

You need the .NET SDK and the game with BepInEx 5: `powershell -ExecutionPolicy Bypass -File build.ps1 -GameDir "game folder"`. The mod page is in `strona/`, and its list of bosses is in `strona/bossowie.js`.

## Authors

* **PikselYT:** the idea, decisions about how it looks and works, testing in the game.
* **Claude (AI by Anthropic):** code, in-game texts and their translations, installer, website and automated tests in the game.

## License

The code is under the [MIT license](LICENSE). Components by other authors: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md). A fan project, not affiliated with Team Cherry. Hollow Knight: Silksong is the property of Team Cherry.

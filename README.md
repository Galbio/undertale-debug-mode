<img src="https://github.com/user-attachments/assets/2f504b2d-5903-4e5c-a273-4f8451a1c9a8" width="500" alt="logo"/>

Custom debug mode scripts to use with Undertale Mod Tool for Undertale.\
Only works with paid version of the game.

Fork from Jazzky's DELTARUNE Debug Mode you can find [here](https://github.com/Jazzky/deltarune-debug-mode).

[![Français](https://img.shields.io/badge/Readme_disponible-en_Français-red)](README.fr-FR.md)

## 📖 Installation

* Download the `scripts.zip` file from the <a href="releases">releases tab</a>.
* Extract the zip file.

### Installation with UTMT GUI

* In the `Scripts` tab  from Undertale Mod Tool, press on  `Run other scripts...` .
* Select the right `debug_mode.csx` file in Undertale Mod Tool.
* Save the modified data.win file once as appeared the popup saying that the debug mode has been successfully installed.

### Installation with UTMT CLI

* With a terminal, execute this command:\
`<UTMT CLI path> load <data.win file> -s <.csx script path> -o <output data.win path>`.

Example (Windows) : `"...\UndertaleModCli.exe" load ".../Undertale/data.win" -s ".../debug_mode.csx" -o ".../Undertale/data.win"`
Example (Posix)   : `../UndertaleModCli load "../Undertale/data.win" -s "../debug_mode.csx" -o "../Undertale/data.win"`

---

## 🛠️ Main shortcuts and debug mode features

#### General
| Key(s) | Description |
| :--- | :--- |
| <kbd>F10</kbd> | Toggle debug mode |
| <kbd>D</kbd> | Open debug menu |
| <kbd>S</kbd> | Save game |
| <kbd>L</kbd> | Load last save |
| <kbd>R</kbd> | Reload current room |
| <kbd>Backspace</kbd> + <kbd>R</kbd> | Restart game |
| <kbd>O</kbd> | Toggle between 30, 60 and 120 FPS (Can only go as high as your screen's refresh rate) |
| <kbd>`</kbd> | Set game to 150 FPS |
| <kbd>P</kbd> | Set game to 1 FPS |
| <kbd>M</kbd> | Mute the game |
| <kdb>Shift</kdb> + <kbd>M</kbd> | Stop every playing sound |

#### Navigation
| Key(s) | Description |
| :--- | :--- |
| <kbd>Insert</kbd> | Go to next room |
| <kbd>Suppr</kbd> | Go to previous room |

#### Battles
| Key(s) | Description |
| :--- | :--- |
| <kbd>W</kbd> | Spare the enemies |
| <kdb>Shift</kdb> + <kbd>W</kbd> | Kill the enemies |
| <kbd>V</kbd> | Skip enemy's turn |
| <kbd>Alt</kbd> + <kbd>P</kbd> | Disable battle dialog autoskip |

#### Cheats
| Key(s) | Description |
| :--- | :--- |
| <kbd>G</kbd> | Toggle *Godmode* |
| <kbd>H</kbd> | Fully restore party PV |

## Contribution

If you have any suggestions or encounter bugs, feel free to let us know!

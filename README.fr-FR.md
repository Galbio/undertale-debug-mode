<img src="https://github.com/user-attachments/assets/2f504b2d-5903-4e5c-a273-4f8451a1c9a8" width="500" alt="logo"/>

Scripts de debug mode customisés pour Undertale Mod Tool fonctionnant avec Undertale.\
Fonctionnent uniquement avec la version payante du jeu sur Steam et GOG.

Fork du Debug Mode conçu par Jazzky pour [DELTARUNE](https://github.com/Jazzky/deltarune-debug-mode).

[![English](https://img.shields.io/badge/Read_this_readme-in_English-blue)](README.md)

## 📖 Installation

* Télécharger le fichier `script.zip` depuis le menu <a href="releases">releases</a>.
* Extraire le fichier zip.

### Installation avec UTMT GUI

* Dans l'onglet `Scripts` d'Undertale Mod Tool, appuyer sur `Run other scripts...` .
* Sélectionner le fichier `debug_mode.csx` extrait depuis `script.zip`.
* Sauvegarder le fichier data.win modifié une fois qu'est apparue la fenêtre indiquant que le debug mode a été correctement installé.

### Installation avec UTMT CLI

* À l'aide d'un terminal de commande, exécuter la commande :\
`<chemin de UTMT CLI> load <chemin du data.win d'entrée> -s <chemin du script .csx> -o <chemin du data.win de sortie>`.

Exemple (Windows) : `"...\UndertaleModCli.exe" load ".../Undertale/data.win" -s ".../debug_mode.csx" -o ".../Undertale/data.win"`
Exemple (Posix)   : `../UndertaleModCli load "../Undertale/data.win" -s "../debug_mode.csx" -o "../Undertale/data.win"`

---

## 🛠️ Raccourcis principaux et fonctionnalités du debug mode

#### Général
| Touche(s) | Description |
| :--- | :--- |
| <kbd>F10</kbd> | Activer ou désactiver le debug mode |
| <kbd>D</kbd> | Ouvrir le menu debug |
| <kbd>S</kbd> | Sauvegarder la partie |
| <kbd>L</kbd> | Charger la dernière sauvegarde |
| <kbd>R</kbd> | Recharger la salle actuelle |
| <kbd>Retour arrière</kbd> + <kbd>R</kbd> | Relancer le jeu |
| <kbd>O</kbd> | Basculer entre 30, 60 et 120 FPS |
| <kbd>`</kbd> | Mettre le jeu à 150 FPS |
| <kbd>P</kbd> | Mettre le jeu à 1 FPS |
| <kbd>M</kbd> | Enlève le son du jeu |
| <kdb>Shift</kdb> + <kbd>M</kbd> | Arrête tous les sons en court |

#### Navigation
| Touche(s) | Description |
| :--- | :--- |
| <kbd>Insert</kbd> | Se téléporter à la salle suivante |
| <kbd>Suppr</kbd> | Se téléporter à la salle précédente |

#### Combats
| Touche(s) | Description |
| :--- | :--- |
| <kbd>W</kbd> | Gagner un combat pacifiquement |
| <kdb>Shift</kdb> + <kbd>W</kbd> | Gagner un combat via violence |
| <kbd>V</kbd> | Passer le tour de l'ennemi |
| <kbd>Alt</kbd> + <kbd>P</kbd> | (Dés)activer le défilement automatique des dialogues en combat |

#### Triche
| Touche(s) | Description |
| :--- | :--- |
| <kbd>G</kbd> | Activer ou désactiver le *Godmode* |
| <kbd>H</kbd> | Restaurer intégralement les PV |

## Contribution

Si vous avez toutes sortes de suggestions ou vous rencontrez des bugs, n'hésitez pas à nous le faire savoir !

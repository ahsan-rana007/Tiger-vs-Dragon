# Tyco King — Dragon vs Tiger Multiplayer

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Tyco-King/)**

A Dragon vs Tiger concept multiplayer card-betting game built in Unity. Players log in, join a lobby, and place chip bets on Dragon, Tiger or Equal before the cards are shuffled and the winner is declared, with balances kept in sync across clients.

## Gameplay / Features

- Dragon vs Tiger betting table: bet on Dragon, Tiger or Equal with selectable chips (`BetSelection`, `ChipSelection`, `ChipsLauncher`)
- Timed game states — free time, place bets, stop bets, card shuffle and winner declaration (`TDGameStateManager`)
- Real multiplayer with host/client flow, lobby list and joinable rooms (Netcode for GameObjects, Unity Lobby/Relay/Multiplay services)
- Anonymous/guest login plus account login, with currency balances loaded and saved via Firebase
- Coin/chip spawn and movement animations synchronised over the network (ServerRpc/ClientRpc)
- Loading, login, main-menu and Dragon vs Tiger game scenes, with URP rendering

## Tech Stack

- Unity 2022.3.11f1
- C#
- Netcode for GameObjects
- Unity Services: Lobby, Relay, Multiplay, Authentication
- Firebase (database/auth)
- Universal Render Pipeline (URP)
- TextMesh Pro / uGUI

## Project Structure

- `Assets/Scripts/` — betting, chips, card shuffle, game states, lobby and networking logic
- `Assets/Scenes/` — `Loading`, `LoginPanel`, `MainMenu` and `Games/Multiplayer/Dragon vs Tiger`
- `Assets/Art/`, `Assets/Prefabs/`, `Assets/Animations/` — table art, prefabs and animation
- `Packages/manifest.json` — package dependencies

## Getting Started

1. Clone this repository.
2. Open the project folder in Unity Hub using the Unity version listed above (or a compatible newer 2021/2022 LTS release).
3. Let Unity import the assets and resolve packages from `Packages/manifest.json`.
4. Open the main scene listed in the project structure and press Play in the Editor.
5. For a device build, switch the platform in Build Settings (Android is the primary target for these mobile projects) and build as usual.

## Notes

- AdMob / Unity Ads / Google API identifiers in this repository were replaced with placeholders (for example `YOUR_ADMOB_APP_ID`); add your own IDs before publishing a build.
- Firebase desktop (x86_64) plugin libraries larger than GitHub's 100 MB per-file limit were excluded from this repository; they remain in the original project archive and would need Git LFS or a fresh Firebase SDK import to restore.
- Multiplayer requires your own Unity Services project (Lobby/Relay) and Firebase configuration to run online.

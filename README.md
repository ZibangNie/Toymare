# Toymare

A third-person shooter built in Unity. Survive waves of toy enemies, pick up bouncing or piercing rounds, or challenge friends to a ten-minute online match.

[**Watch gameplay from 2:35**](https://www.bilibili.com/video/BV1PfMTzvEz4?t=155.2) · [Play solo](#play-solo) · [Controls](#controls) · [Play online](#play-online) · [Code guide](#code-guide) · [FAQ](#faq)

[![Toymare title artwork surrounded by black-and-white toy sketches](https://media.githubusercontent.com/media/ZibangNie/Toymare/544683f622bc762626491ae2e1fe80db3280582f/Assets/UI/Toymare_starter.png)](https://www.bilibili.com/video/BV1PfMTzvEz4?t=155.2)

## Play solo

You need Git, Git LFS and **Unity 2022.3.55f1c1**. The exact editor version is recorded in [ProjectVersion.txt](https://github.com/ZibangNie/Toymare/blob/main/ProjectSettings/ProjectVersion.txt). Install Git LFS before cloning so Unity imports the artwork, models and audio correctly.

```sh
git lfs install
git clone https://github.com/ZibangNie/Toymare.git
cd Toymare
git lfs pull
git lfs fsck
```

1. Add the cloned folder to Unity Hub. Open the folder that contains `Assets`, `Packages` and `ProjectSettings`.
2. Let Unity finish importing the assets and resolving the [packages](https://github.com/ZibangNie/Toymare/blob/main/Packages/manifest.json).
3. In a fresh editor session, open `Assets/Scenes/Game.unity` and press **Play**. Outside a Photon room, the game spawns a solo player and enables the enemy waves, pickups and score display.
4. Click inside the Game view. Move around, aim with the mouse and clear the first wave to trigger the next one.

To try the menu, open `Assets/Scenes/MainMenu.unity` and choose **single player**. The menu starts a Photon connection even before you pick a mode. Opening the game scene directly skips that connection step.

## Controls

| Action | Keyboard and mouse |
| --- | --- |
| Move relative to the camera | **W A S D** or arrow keys |
| Turn and aim | Move the mouse to rotate the camera. Your character faces its horizontal direction. |
| Fire continuously | Hold the left mouse button or **Left Ctrl** |
| View the online scoreboard | Hold **Tab** |

## Play online

Multiplayer uses Photon PUN. You need an internet connection and two clients. To test on one computer, use the editor for one player and a standalone build for the other.

1. In Unity, select `Assets/Photon/PhotonUnityNetworking/Resources/PhotonServerSettings.asset`. Configure a Photon Realtime App ID you control. Both clients must use the same app, version and region. Keep your local settings out of commits.
2. For a standalone build, check **File → Build Settings**. The [enabled scenes](https://github.com/ZibangNie/Toymare/blob/main/ProjectSettings/EditorBuildSettings.asset) are `Entrance`, `MainMenu`, `LobbyScene` and `Game`. If the intro stalls, disable `Entrance` locally so the build starts at `MainMenu`. Keep the remaining scenes in order.
3. Launch the build and press **Play** in `MainMenu.unity` in the editor. Choose **multiplayer** on both clients.
4. Enter a different nickname on each client and the same room number. Select **Join/Create Room** on each. The host starts the match when the second player joins.

The timer uses a shared room start time. Compare the countdown and scoreboard on both screens. The current multiplayer code can produce inconsistent hit damage and may leave a client in the game when the timer expires. Use a fresh session for a repeat test.

## Code guide

| Start here | What to look for |
| --- | --- |
| [GameInitializer](https://github.com/ZibangNie/Toymare/blob/main/Assets/Scripts/Core/GameInitializer.cs) | Chooses the player prefab and enables the right managers based on Photon room membership. |
| [WaveManager](https://github.com/ZibangNie/Toymare/blob/main/Assets/Scripts/Local%20Managers/WaveManager.cs) | Schedules spawns and waits for the last enemy to fall before advancing. |
| [PlayerShooting](https://github.com/ZibangNie/Toymare/blob/main/Assets/Scripts/Local%20Player/PlayerShooting.cs) and [Bullet](https://github.com/ZibangNie/Toymare/blob/main/Assets/Scripts/Misc/Bullet.cs) | Create projectiles and resolve hits, ricochets and piercing shots. |
| [RoomGameManager](https://github.com/ZibangNie/Toymare/blob/main/Assets/Scripts/Network/RoomGameManager.cs) and [MatchTimer](https://github.com/ZibangNie/Toymare/blob/main/Assets/Scripts/Network%20managers/MatchTimer.cs) | Start the round, synchronize the clock and show final scores. |

## FAQ

**Why are textures, models or sounds missing?**

Close Unity and run `git lfs pull` followed by `git lfs fsck` from the repository root. Resolve any reported download or integrity errors before reopening the project. The [LFS rules](https://github.com/ZibangNie/Toymare/blob/main/.gitattributes) cover PNG, PSD, FBX and WAV files.

**Why does the intro stay on screen?**

Open `MainMenu.unity` directly. If the Console reports a missing script, check the intro component in `Entrance.unity`. Its script file is named `EntranceFadeInOut.cs`, while the component class is named `FadeInOut`.

**Why is Join/Create Room disabled?**

The button requires a nickname, a room number and a ready Photon lobby. Check the Console for connection errors. If the lobby is already connected and the button stays disabled, restart Play mode and open `LobbyScene.unity` directly. This avoids loading the connection components in both the menu and the lobby.

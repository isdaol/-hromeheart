# Chromeheart

Chromeheart is a single-player 2D platformer for Android and iOS, built with Unity 6 and C#. Guide a small chrome robot through a neon city and futuristic ruins. Collect coins, dodge traps, and use double jumps, wall jumps, and shots to reach the exit or defeat the final boss.

![Chromeheart promotional artwork showing the robot running toward a neon portal](Release/Store/Chromeheart-feature-1024x500.png)

## Levels

| Stage | Unity scene | Objective |
| --- | --- | --- |
| 1. Neon city | `Physics Game` | Collect every coin and reach the portal while avoiding spikes. |
| 2. Survival | `Level2` | Collect every coin or survive for 60 seconds to open the portal. Dodge falling hazards and turret fire along the way. |
| 3. Ruins | `Level4` | Collect coins and reach the portal past spikes, patrols, a charging enemy, a shooter, and a flying drone. |
| 4. Boss arena | `Level3` | Dodge projectiles and defeat the boss. At half health, the boss turns red and fires 1.5 times as often. |

## Controls

| Action | Touch | Keyboard | Gamepad |
| --- | --- | --- | --- |
| Move | Virtual joystick | `A` / `D` or `←` / `→` | Left stick |
| Jump | Jump button | `Space` | South face button |
| Fire | Fire button | `X` | West face button |

Use the on-screen pause button for the pause menu. Jump again in midair for a double jump, or jump while sliding against a wall to push off it. See the [mobile controls guide](Documentation/Mobile-Controls.md).

## Progress and settings

- Clearing a level unlocks the next stage. The victory screen shows the clear time, personal best, and earned stars. Finish with three hearts for three stars, two hearts for two stars, or one heart for one star.
- Unlocked levels, best times, stars, and preferences are saved on the device. The name entered in Settings appears above the robot.
- The interface supports English, Russian, and Kazakh. Music and sound effects have separate volume settings.
- When a rewarded video is available on mobile, you can revive once per attempt at the last safe position with one heart. The Unity Editor simulates the revive reward for testing.

## Run in Unity

1. Clone the repository and open the project folder in Unity Hub with **Unity 6000.6.0f1**.
2. Let Unity import the assets and resolve the packages.
3. Open `Assets/Scenes/Main menu.unity` and press **Play**. Start from the main menu to load the saved profile and level progression.

## Mobile builds

- **Android.** Install Android Build Support, SDK and NDK Tools, and OpenJDK for the project's Unity editor. The project targets Android API 36. Configure an external upload keystore in Unity Publishing Settings and choose **Chromeheart → Build signed Android AAB and APK**. The build command writes `Builds/Android/Chromeheart.aab` and `Builds/Android/Chromeheart.apk`.
- **iOS.** Install iOS Build Support, build the iOS target from Unity, and open the exported project in Xcode to configure signing and run on a device.

The Android and iOS builds use Google sample ad units for the banner, interstitial, and rewarded placements. See the [release and build notes](Release/Submission-notes.txt) and [privacy policy](https://chromeheart-privacy-policy.steepsnail64.chatgpt.site).

## Project documentation

- [Development decisions and team contributions](DECISIONS.md)
- [Level design and balance report](Release/Balance/balance_table-2.md)
- [Store listing draft](Release/Store/listing.json)

Chromeheart is a student team project at Narxoz University.

## Sound Pass audio credits

| Files in `Assets/Audio/Resources/SoundPass` | Source | License |
| --- | --- | --- |
| `button.wav`, `jump.wav`, `dashcharge.wav`, `lightningcharge.wav` | [8-bit Platformer SFX by MoxieCat](https://opengameart.org/content/8-bit-platformer-sfx-0) | CC0 1.0 |
| `miss.ogg` (Miss), `stage-clear-short.ogg` (Stage Clear Short), `game-over.ogg` (GameOver Jingle) | [8bit Action Jingle & Mini Loop by MintoDog](https://opengameart.org/content/8bit-action-jingle-mini-loop) | CC0 1.0 |
| `specular-city.mp3` | [Specular City by vitalezzz](https://opengameart.org/content/specular-city) | CC0 1.0 |

The two charge effects were shortened and leveled to fit the enemy wind-up time. The game plays the opening of Miss when the player dies, then plays GameOver when the level restarts.

| Other files in `Assets/Audio` | Source | License |
| --- | --- | --- |
| `ahmed_abdulaal-laser-312360.mp3` | [Laser by Ahmed_Abdulaal](https://pixabay.com/sound-effects/film-special-effects-laser-312360/) | Pixabay Content License |
| `damage.mp3` | [Original Pixabay download](https://cdn.pixabay.com/download/audio/2025/10/24/audio_76d285d913.mp3) | Pixabay Content License |
| `fhealth-pickup.mp3` | [Original Pixabay download](https://cdn.pixabay.com/download/audio/2021/08/09/audio_07e661df12.mp3) | Pixabay Content License |
| `freesound_gamestudio-heal-sound-2-409138.mp3` | [Heal Sound 2 by freesound_gamestudio](https://pixabay.com/sound-effects/film-special-effects-heal-sound-2-409138/) | Pixabay Content License |
| `jimgor33-loading-main-menu-145077.mp3` | [Loading Main Menu by jimgor33](https://pixabay.com/music/synthwave-loading-main-menu-145077/) | Pixabay Content License |
| `krnbeatz-8-bit-retro-coin-584191.mp3` | [8-Bit Retro Coin by KRNBEATZ](https://pixabay.com/ko/sound-effects/%EC%98%81%ED%99%94-%EB%B0%8F-%ED%8A%B9%EC%88%98-%ED%9A%A8%EA%B3%BC-8-bit-retro-coin-584191/) | Pixabay Content License |
| `622080__pavee2__coin-pickup.wav` | [Coin pickup by Pavee2](https://freesound.org/people/Pavee2/sounds/622080/) | CC0 1.0 |

See the [Pixabay Content License summary](https://pixabay.com/service/license-summary/) for the terms that apply to the Pixabay files.

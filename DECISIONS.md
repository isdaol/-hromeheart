# DECISIONS

## Week 11 — Assignment 10

- 2026-11-11 I asked Codex to help publish my existing Assignment 10 work to GitHub; the gameplay code was already in the project and was not written by Codex.
- 2026-11-11 I tested the level with two players; the first completed it in three attempts and the second in two.
- 2026-11-11 After the test, I changed the Charger wind-up from 1.0 to 0.5 seconds and the Shooter cooldown from 2.0 to 1.6 seconds, shortening the warning and the time between shots.
- 2026-11-11 I kept the enemy implementation and Level 4 changes in two commits, then merged the branch into `main` so this week's work is visible together.
## Week 12 — Assignment 11

- 2026-11-16 I moved player, projectile, hazard, boss, and Level 4 enemy balance values into ScriptableObject assets so I can tune them without editing gameplay code.
- 2026-11-16 I kept the survival timer on Level 2; the other levels use coin collection as their goal.
- 2026-11-16 I tested a malformed save file. The game loaded default data without crashing and wrote a new save.json.
- 2026-11-16 After returning to the main menu, ResetButton could target a destroyed duplicate SaveManager. I changed it to use SaveManager.Instance through MenuButtons and confirmed the reset works.

## Week 13 — Assignment 12

- 2026-11-24 I asked Codex to check which clips were already in the game and find the missing effects and a separate music track for the levels.
- 2026-11-24 The original enemy warning clips were longer than the wind-up. I kept short versions so players hear the cue before the attack.
- 2026-11-24 I made the Music and SFX sliders in Unity and asked Codex to connect them to separate mixer groups and save both values.
- 2026-11-24 I  softened the music on pause and vary the pitch of repeated effects. The pause snapshot changes a separate group so it preserves the user's volume setting.

## Week 14 — Assignment 13: Juice Pass

- 2026-11-30 I used AI to create five particle sprites and understand the assignment requirements.
- 2026-11-30 The landing dust first appeared too high. I based its position on the robot sprite so the puff starts near the feet.
- 2026-11-30 I made the effects editable in the Unity Inspector and set camera shake and hit stop to trigger when a hit leaves the player with one heart.
- 2026-12-03 I published the Juice Pass in commit [`456eb9d`](https://github.com/isdaol/-hromeheart/commit/456eb9dec908a484dba7371b55b02caa1b7f3fd9). It includes the five particle effects, the boss flash, post-processing, and the FPS counter.

## Weeks 14–15 — Release Sprint

- 2026-12-07 The release task requested Kazakh, Russian and English. The same UI sprites now use a shared text dictionary and a language stored in the existing save file.
- 2026-12-07 Codex prepared Google sample ad integrations. The health bonus is linked to the earned-reward callback, and the interstitial cooldown is stored separately from level progress.
- 2026-12-07 The player bullet now returns to an object pool on impact or timeout. The previous build provides the baseline for the Profiler comparison.
- 2026-12-07 The developer supplied a public contact address for the privacy policy. Phone measurements and test recordings still need to be recorded and documented by the developer.

## Final Exam

#### Dinara: Levels + balance 

I used AI to understand the assignment and translate technical information. I completed the project changes and testing myself.

**Decisions**

- **Boss is the last level.** Level4 was easier than the boss (0 deaths, rated 3 vs. 4), so I moved the boss to the end. The order has to be changed in two places: the levels array in MenuButtons and Build Profiles. New order: Physics Game, Level2, Level4, Level3 (boss).
- **Double jump is a separate script (DoubleJump.cs).** Jumping lives in Player2D (Dasha's part), so to avoid conflicts I made a new script. The number of extra jumps and the force are set in LevelData, so I can turn it on or off per level without touching code. It unlocks before the boss so the player can dodge bullets.
- **Boss phase 2 is in BossPhase2.cs.** The boss code is Daniyal's part, so I added only two small things to his scripts (HealthPercent and FireRateMultiplier). At 50% health the boss shoots 1.5x faster and turns red. Both values are in LevelData_03.
- **"Next level" button on the victory screen (NextLevelButton.cs).** Before, players had to go back to the menu after every level. The button loads the next scene from Build Profiles, hides itself on the last level, and shows the same ad as "Back to menu".
- **More spikes on Level4.** After moving the boss to the end, Level4 became too easy. I added a few spikes: average deaths went from 0 to 1.00 in my test (2.5 for new players).
- **Balance based on new players.** I got faster with every pass, so my own numbers are lower than what a new player feels. I trust the numbers from two people who had never played (see balance_table.md).

**Problems**

- **Victory screen appeared at level start.** I turned VictoryOverlay on to add the button and saved the scene that way. Now I check it is off in every level scene before committing.
- **Menu opened levels in the old order.** I had changed only Build Profiles, but the menu uses the levels array in MenuButtons. I fixed both.

#### Dina: Saves + settings

I used AI (Claude) to write most of the code, generate the star images and guide me through the Unity and GitHub steps. I chose what to add, tested every change in Unity myself and can explain how each script works.

**Decisions**

- **Level stars are saved in save.json as a list (LevelRecord).** JsonUtility cannot save a Dictionary, so each level is a record with its scene name and stars. Only the best result is kept, so replaying a level never lowers the stars.
- **Stars come from hearts.** No heart lost = 3 stars, one lost = 2, otherwise 1. It is easy to understand and does not need extra data in every level.
- **I did not change the save version.** New fields just get default values in old saves; raising the version would have wiped everyone's progress.
- **Save backup.** The game writes to save.json.tmp first, copies the old file to save.bak and only then replaces save.json. I used Copy/Delete/Move because File.Replace is not reliable on mobile. On load: main file → backup → old PlayerPrefs → defaults.
- **Stars in the level menu and a total counter (earned / possible).** The empty star (star22) is a separate image, because the first version blended into the background.
- **Stars on the victory screen.** They are in the VictoryTimes prefab, so every level and the boss got them without editing scenes. The pop-in animation uses unscaled time because the game is paused (timeScale = 0) on that screen.
- **Enemy fixes like in real platformers.** The player passes through enemies (new Enemy layer, Player×Enemy collision off), touching an enemy costs one heart with knockback, and player bullets make enemies flash for 2 seconds. Charger damage now checks collider overlap instead of physics contact.
- **Wall jump is a separate script (WallJump.cs).** Player2D is Dasha's part, so I only added a small hook there; the component adds itself to the player, so no level scene had to change.

**Problems**

- **Merge conflict with Dasha's best-time records** in LevelProgress and SaveManager. I kept both: her time records and my stars.
- **Stars covered the level buttons.** I moved them above the buttons.
- **Charger killed the player instantly.** It had the "Enemy" tag, which Player2D treats as instant death. The player could also stand on enemy heads and get stuck, and Shooter had no collider, so bullets flew through it. All three are fixed.
- **My first stun attempt broke Charger** (its collider got deleted in the scene). I rolled the scene back to main and redid the change.
- **Victory stars touched the crown.** I made them smaller and moved them lower.
- **Backup test:** I broke save.json on purpose; the game restored progress from save.bak and the stars stayed.

#### Daniyal: Enemies and logic

I used AI (Gemini) to generate the 2D enemy sprites matching our boss style, write the turret and drone scripts, and guide me through the Git workflow. I assembled the enemies in Unity, tuned their parameters, and tested them on Level4 myself.
Decisions
- Stationary turret with a separate rotating head (Turret.cs). Instead of rotating the whole sprite, I split the turret into a fixed base and a rotating cannon head so it stays grounded while aiming at the player within a set detection radius.
- Patrolling drone with wall-bounce movement (WallBounceDrone.cs). Instead of setting up manual waypoint objects across the map, the drone flies horizontally and automatically flips direction upon hitting a wall (using a forward raycast and collision normal checks), shooting when the player enters its detection range.
- Standalone enemy projectile script (TurretProjectile.cs). Adapted from BossProjectile.cs, removing the BossStats dependency so speed, damage, and lifetime can be tuned directly in the Inspector without touching boss balance.
- Custom 2D sprites matching the boss art style. Generated side-view sprites for the turret base, rotating gun head, and flying drone using the same dark armor, red accents, and glowing orange plasma core palette as the boss so Level4 enemies look cohesive.

Problems
- 3D vs. 2D physics component conflict on Drone. I accidentally added a 3D Box Collider to the drone, which blocked adding Rigidbody 2D. Replaced it with Box Collider 2D and set gravity scale to 0 so the drone flies smoothly.
- Git pull blocked by local Unity asset changes. Opening the project modified UniversalRenderPipelineGlobalSettings.asset and EditorBuildSettings.asset locally. Reverted those two files via git checkout before pulling and pushing my changes.

#### Darya Iskakova — Data & Progression Developer

I used Codex to help implement the player name label, reconcile the team's changes, and run Unity Editor checks on the integrated build.

**Decisions**

- **Level data and balance.** I moved player, enemy, projectile, hazard, and boss settings into `ScriptableObject` assets so we can adjust game balance in the Unity Inspector. I used `LevelData` to keep each scene's objective and hazard settings together.
- **Level completion and unlocks.** I connected portal exits and the boss fight to the same progression system. Finishing a level unlocks the next one. On a survival stage, collecting every coin or reaching the end of the timer opens the portal.
- **Clear times and personal bests.** I added per-level times in hundredths of a second and used scene names as the keys in the save file. The level selection screen shows each personal best, and the victory screen shows the current clear time and highlights a new record. During integration, I kept Dina's star records alongside the time records.
- **Player name.** I connected the name saved in Settings to a label that follows the robot in all four levels. The label is hidden when the name field is blank.

**Problems and checks**

- **The menu and build could use different level orders.** I aligned the menu, build scenes, and Next Level button with Dinara's order. The Unity Editor checks confirmed the sequence from Physics Game to Level2, then Level4, then the boss in Level3.
- **Renaming the project changed the save folder.** I added a migration for the previous desktop save. On the first launch with an empty save folder, the game can copy progress and settings from the old save or its backup. The Unity Editor check confirmed that the saved name and unlocked levels loaded under `Chromeheart` and that the original save file was preserved.

[Data and saves](https://github.com/isdaol/-hromeheart/commit/30389a7) · [Level time records](https://github.com/isdaol/-hromeheart/commit/2a077d1) · [Final integration](https://github.com/isdaol/-hromeheart/commit/9beaa05cfe160470477cc6e65c7b29f26583099d)

#### Zhangir: Revive mechanic + Android build & ads

I used AI (Gemini) to design the rewarded-ad revive logic, configure the UI prefab across scenes, and guide me through Git conflict resolution and Android .aab and .apk builds. I implemented the scripts, set up the UI in Unity, and tested the builds on my phone xiaomi.

**Decisions**
- **Unified enemy health system (`EnemyHealth.cs`).** Initially, enemies could not be killed by player shots. I implemented EnemyHealth.cs so enemies take bullet damage and get destroyed properly, and replaced legacy enemy scripts/components and `OnClick` / event bindings on existing enemies across the levels.
- **Centralized revive controller ReviveController.cs** Instead of duplicating ad callbacks in every death handler, I created a singleton `ReviveController` that pauses the game, and connects to the existing rewarded ad callback to restore 1 heart once per run.
- **Safe-position respawn and temporary invulnerability.** In Player2D.cs, the player's last grounded position is recorded whenever landing on ground (and at level start). Upon reviving, the player is moved back to that safe spot with zeroed velocity and receives standard post-hit invincibility in `Health.cs` so pits, spikes, or nearby enemies do not cause an instant second death.
- **Reusable ReviveOverlay prefab across all levels.** I duplicated pauseOverlay to preserve the game's visual style and SafeArea layout, converted it into prefab, and deployed it across all scenes.
- **Bottom-aligned banner ad ReleaseAds.cs.** During Android APK testing, the top banner overlapped upper gameplay elements, so I changed initialization from Top to Bottom. 

**Problems**
- **Invincible legacy enemies.** Older enemy objects ignored player bullets due to outdated scripts and event bindings. Adding `EnemyHealth.cs` and rebinding their components and `OnClick` / event callbacks resolved the issue so all enemies can be defeated.
- **Revive panel could not be tested in the Unity Editor.** I added a `#if UNITY_EDITOR` testing branch in `ReviveController.cs` so UI layout and respawn behavior could be verified before building for Android.
- **Watch-ad button was hidden and layout stretched on wider scenes.** After duplicating `PauseOverlay`, `RewardHeartButton` was disabled by default and `ReviveOverlay` lacked full-screen stretch anchors on some canvases. I enabled the button, set `Stretch` anchors on `ReviveOverlay`, placed it last in the `Canvas` hierarchy, and applied prefab overrides across all levels.
- **Git merge conflicts and generated Android template files.** Switching platforms to Android generated local Gradle templates, `Build Profiles/Android.asset`, and an accidental nested repo folder. I cleaned up untracked build artifacts, aborted the stuck merge, reset to `origin/main`, and isolated changes in clean `feature/` branches.
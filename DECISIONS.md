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

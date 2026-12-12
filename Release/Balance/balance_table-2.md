# Chromeheart: levels and balance

Dinara, branch `feature/levels-dinara`

My part of the project is Levels + balance. My job was to make the four levels get harder step by step, so the game feels fair from the first level to the boss. I kept all the numbers that tune a level in the `LevelData_0X` assets, so I can change them without touching the code.

## 1. How I measured

I played every level 3 times and wrote down the time and the number of deaths. The time runs from the start of the level until the victory screen, so the time after a death is included too. One death means the level restarted once.

I did this twice: first with the original game ("before"), then after my changes ("after"). Then I asked two people who had never played the game to try each level once ("playtest").

## 2. Before my changes

| Level | Goal | Coins | Dangers | Enemies | Time, s (3 passes) | Avg time, s | Deaths (3 passes) | Avg deaths | My difficulty 1-5 |
|---|---|---|---|---|---|---|---|---|---|
| Physics Game | collect all coins | 3 | spikes | none | 12.46 / 10.56 / 8.11 | 10.4 | 0 / 0 / 0 | 0.00 | 1 |
| Level2 (old version: wait for the timer, then the portal opens) | survive the timer | 3 | spikes, flying bomb, rock, platforms | 1 | 67.60 / 21.93 / 23.27 | 37.6 | 3 / 0 / 0 | 1.00 | 2 |
| Level3 | defeat the boss | none | boss bullets | boss | 16.55 / 81.49 / 25.51 | 41.2 | 0 / 4 / 1 | 1.67 | 4 |
| Level4 | collect all coins | 3 | platforms, water | Patroller, Charger, Shooter | 40.89 / 30.72 / 24.45 | 32.0 | 0 / 0 / 0 | 0.00 | 3 |

On Level2 I died by falling off a platform and by touching the enemy. On Level3 I died from the boss bullets.

## 3. What I found

1. The last level was too easy. Level4 had 0 deaths, and I rated it 3, while the boss level was a 4. The final level should be the hardest.
2. The boss level was very random. One time I finished in 16 seconds without dying, another time it took 81 seconds and 4 deaths. It all depends on the bullets.
3. Level2 was about waiting for a timer, so the time I measured didn't say anything about how hard it was.
4. I got faster on every pass because I was learning the level. So the first pass is the most honest number for a new player.

## 4. What I changed

| Change | Where | Why |
|---|---|---|
| Level2 goal: collect all coins instead of waiting for the timer | `LevelData_02` | now the time shows the real difficulty |
| Double jump | `DoubleJump.cs`, `Extra Air Jumps` in `LevelData` | a new skill for the player, it helps to dodge the boss bullets |
| Boss phase 2: below 50% health the boss shoots 1.5 times faster | `BossPhase2.cs`, `LevelData_03` | the fight gets harder at the end |
| The boss is now the last level | `MenuButtons.levels` and Build Profiles | the final level should be the hardest |
| More spikes on Level4 | Level4 scene | it was too easy |
| "Next level" button on the victory screen | `NextLevelButton.cs` | you can go on without going back to the menu |

The level order is now: Physics Game, Level2, Level4, Level3 (boss).

## 5. After my changes (me, 3 passes)

| Round | Level | Time, s (3 passes) | Avg time, s | Deaths (3 passes) | Avg deaths | My difficulty 1-5 | What killed me |
|---|---|---|---|---|---|---|---|
| 1 | Physics Game | 8.26 / 5.81 / 6.28 | 6.8 | 0 / 0 / 0 | 0.00 | 1 | nothing |
| 2 | Level2 | 21.94 / 38.98 / 24.00 | 28.3 | 1 / 2 / 2 | 1.67 | 2 | the bomb, the enemy (twice), falling off a platform |
| 3 | Level4 | 22.19 / 19.54 / 33.27 | 25.0 | 0 / 1 / 2 | 1.00 | 3 | spikes |
| 4 | Level3 (boss) | 51.32 / 14.72 / 18.67 | 28.2 | 2 / 0 / 0 | 0.67 | 4 | boss bullets |

Right after I changed the goal of Level2, my first measurement was 17.34 / 23.69 / 9.99 s with deaths 0 / 1 / 0 (average 17.0 s and 0.33 deaths). The later one is higher, so Level2 changes a lot from one try to another because the bomb and the enemy are random.

Before and after, average of 3 passes:

| Level | Time before, s | Time after, s | Deaths before | Deaths after |
|---|---|---|---|---|
| Physics Game | 10.4 | 6.8 | 0.00 | 0.00 |
| Level2 | 37.6 (old timer version) | 28.3 | 1.00 | 1.67 |
| Level4 | 32.0 | 25.0 | 0.00 | 1.00 |
| Level3 (boss) | 41.2 | 28.2 | 1.67 | 0.67 |

Only my first pass on each level (like a new player):

| Round | Level | Time, s | Deaths |
|---|---|---|---|
| 1 | Physics Game | 8.3 | 0 |
| 2 | Level2 | 21.9 | 1 |
| 3 | Level4 | 22.2 | 0 |
| 4 | Level3 (boss) | 51.3 | 2 |

## 6. Playtest with two new players

Each of them played every level once, and I didn't give any hints.

| Round | Level | Player | Time, s | Deaths | What killed them | Difficulty 1-5 |
|---|---|---|---|---|---|---|
| 1 | Physics Game | 1 | 15.70 | 0 | nothing | 1 |
| 1 | Physics Game | 2 | 12.44 | 0 | nothing | 1 |
| 2 | Level2 | 1 | 39.57 | 3 | spikes, falling twice | 3 |
| 2 | Level2 | 2 | 15.63 | 1 | falling | 2 |
| 3 | Level4 | 1 | 54.95 | 3 | spikes, Shooter, water | 4 |
| 3 | Level4 | 2 | 52.85 | 2 | water, Shooter | 3 |
| 4 | Level3 (boss) | 1 | 64.48 | 3 | boss bullets | 5 |
| 4 | Level3 (boss) | 2 | 75.84 | 4 | boss bullets | 5 |

Average of the two players:

| Round | Level | Avg time, s | Avg deaths | Avg difficulty |
|---|---|---|---|---|
| 1 | Physics Game | 14.1 | 0.0 | 1.0 |
| 2 | Level2 | 27.6 | 2.0 | 2.5 |
| 3 | Level4 | 53.9 | 2.5 | 3.5 |
| 4 | Level3 (boss) | 70.2 | 3.5 | 5.0 |

## 7. Conclusion

I wanted the deaths to grow from 0 on the first level to about 2-4 on the last one, and the difficulty to grow from 1 to 4-5.

My own numbers are good but not perfect. My difficulty rating now goes 1, 2, 3, 4 (before it was 1, 2, 4, 3), and the spikes on Level4 work: deaths went from 0 to 1.00. The boss is still the hardest on the first try (51 seconds and 2 deaths), but once I learned the bullets I beat it in 15-19 seconds without dying. Also, the average deaths don't grow in a straight line (0, 1.67, 1.00, 0.67). Level2 is harder than it looks, because the bomb and the enemy are random.

The two new players show the curve better. For them, time, deaths and difficulty all grow in every round: 14.1, 27.6, 53.9 and 70.2 seconds, 0.0, 2.0, 2.5 and 3.5 deaths, and a rating of 1.0, 2.5, 3.5 and 5.0. The boss has 3.5 deaths on average and both of them gave it a 5, which is what I wanted for the last level. They also died much more than me on Level4 (2.5 against 1.0) and on the boss (3.5 against 0.67), simply because I already know the levels. So for the real difficulty I trust the players, not my own numbers.

Most deaths have clear places. Three of the four deaths on Level2 were falls from platforms, and two of the five deaths on Level4 were the water. If I had to make a level easier, I would start there.

I think the numbers are fine for the final version. If I had more time, I would try two small things, both only in `LevelData` and without changing code: make the bombs on Level2 less frequent (`Spawn Interval` in `LevelData_02`), and make the boss phase 2 a bit harder (`Boss Phase 2 Fire Rate Multiplier` in `LevelData_03`, from 1.5 to 2.0).

I tested with only 3 passes of mine and 2 other players, so this is a small test, not a real study.

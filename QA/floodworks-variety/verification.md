# Floodworks variety — v0.13.2

## Play the new content

Choose **Floodworks Preview → Drainage Run** for one encounter, or **Event Previews** to try Recovered Cargo and Pressure Tap, edit the resulting loadout, then fight Drainage Run. The existing three-fight course and Sluicekeeper remain separate tabs.

Cargo offers a guaranteed matching-copy purchase or unfamiliar gear at the normal copy price. The tap offers one displayed item with 75% success; failure costs ceil(8% maximum integrity), success causes no injury. Both have free exits. The event preview supplies 30 temporary salvage. Costs, item categories, rarity, effects, stats, fusion outcomes and a consumed second hand are shown before committing. Rewards use production storage/fusion rules and retain equipped item kill history. Failed rewards say NOT RECEIVED; unchosen cargo says PASSED. Combat resumes only from the workbench's Let's Fight button.

These are isolated previews. They do not change the 21-fight journey, saved inventory, Office, Sparks, rarity weights, weapon/ability stats, ultimate progression, or Deadeye order. Temporary event rewards do not leave practice. The balancing candidates below are disabled in normal play.

## Controlled Full PhysX comparisons

**320 encounters/courses:** eight kits (Samurai, Human Pinball, Deadeye, Siphon and four mixed controls), Common/Rare, four seeds (1741, 4319, 7013, 9091). Lock Gates' gap candidate and the boss damage candidate are tested separately. Courses carry health and surviving crowds across three fights. All runs passed finite-state, order, concealed-entry and body/kill-accounting checks; no timeouts occurred.

| Test | Current | Candidate | Mean ending integrity, current → candidate |
| --- | ---: | ---: | ---: |
| Three-fight course / long gaps 3× → 3.5× | 60/64 completed | 59/64 completed | 88.0% → 88.4% |
| Sluicekeeper / raw surge 9.6 → 16 | 64/64 defeated boss | 64/64 defeated boss | 98.4% → 96.9% |
| Drainage Run | 64/64 completed | — | 98.3% |

Completion of an ordinary encounter means survival to its scheduled checkpoint, not necessarily clearing every remaining enemy. Raw reports include survivors. Complete authored kits are not a human win-rate estimate.

**Deadeye is the exception in the course.** Common completed 0/4 under either timing. Rare completed 4/4 with current gaps and 3/4 with longer gaps. The candidate increased Rare mean ending health (26.9% → 36.2%, including the death), but traded away one completion. It is not a reliable fix. Drainage Run let Common Deadeye complete 4/4 at 79.4% mean integrity; Rare completed 4/4 at 97.3%.

The stronger boss surge is a small, targeted consequence: Common Deadeye ended at 74.6% versus 86.0%; Rare ended at 89.4% versus 94.7%, with every seed still winning. Control, wards and healing often negate the surge entirely. These results do not justify global item nerfs or a rifle buff.

## Actual journey drafts

Ten adaptive source journeys (five policies × two seeds, fully unlocked pool) each completed the first 13 ordinary encounters. Detached snapshots at entry to encounters 8 and 14 retain the actual weapons, abilities, gear, augments, inventory, current integrity, ammunition and ultimate countdown. They produce **50 shadow trials**, all completed: 20 course variants, ten Drainage Runs, and 20 boss variants.

| Shadow test | Default ending integrity | Candidate ending integrity |
| --- | ---: | ---: |
| Three-fight course | 93.7% | 94.6% |
| Drainage Run | 98.3% | — |
| Sluicekeeper | 99.8% | 99.9% |

The small boss difference comes from timing, control and healing, not evidence that higher damage is protective. Policy labels are preferences, not forced archetypes: the gun policy at seed 1741 entered the middle act with a Rare Dead Letter Pistol/scattergun and switched to an Epic two-handed hammer before the boss. Its boss win is not a rifle result. Actual loadouts and all 170 draft choices are retained.

These samples are adaptive, fully unlocked journeys across **two independent seeds**, not ten independent seeds, fresh-player difficulty, or a completed alternate-district integration. Each shadow trial starts on a fresh map; prior bodies and temporary combat buffs are not copied. The existing journey still has its original encounters, events and final reveal.

## Event economy

Three 1,000-seed production samples use a Common sword, 100 salvage, 180/280 integrity and one event resolution. All purchases/risks resolve once, respect eligible pools and ultimate gating, and use existing rarity/fusion acquisition.

| Choice | Items / attempts | Mean salvage spent | Mean integrity lost |
| --- | ---: | ---: | ---: |
| Matching Common copy | 1000/1000 | 12.00 | 0 |
| Unfamiliar gear | 1000/1000 | 17.394 | 0 |
| Pressure Tap | 749/1000 | 0 | 5.773 |

Unfamiliar gear rolled 549 Common / 270 Uncommon / 120 Rare / 51 Epic / 10 Legendary, consistent with existing 55/27/12/5/1 weights. The tap's failure cost is 23 integrity at 280 maximum, so its mean cost is only 2.06% of maximum integrity. This is a generosity flag, not an equivalent salvage valuation; item usefulness depends on the build and future copies. The event preview wallet does not establish real middle-act affordability.

## Recommendations — not applied

1. **Keep Lock Gates' long gaps at 3×, Deadeye's current order and rifle damage 42.** The gap candidate did not reliably improve completion. Diagnose the fixed Common Deadeye kit through contribution/gear comparisons rather than reducing pressure for every build.
2. **Adopt Sluicekeeper surge damage 16 instead of 9.6 after approval.** Keep health 1600, charge seven seconds, warning 1.8 seconds, opening four seconds and interrupt/escort rules. It adds consequence to an unbroken surge while every tested kit still wins. It does not make the boss threatening to mature control/sustain builds by itself.
3. **Before integrating Pressure Tap into the journey, test failure cost 8% → 16% of maximum integrity**, retaining 75% success and the free exit. That raises the expected loss from roughly 2% to 4% of maximum health. Do not apply it without an ordinary-budget/value comparison.
4. Keep Cargo at current copy prices for now. Finish the remaining formations/champion, assess rewards at real middle-act budgets, then offer Floodworks against Bell Foundry within the current 21 encounters.

## Regression and presentation

- New mechanics: 24 assertions; final native review: 75 assertions and three complete Drainage fights. Screens at 1280×720 (reduced motion), 1920×1080 and 2560×1080 were inspected, including menu, purchases, failures, fusion before/after, workbench and combat.
- 65/66 standard combat scenarios passed: all 50 variety cases and the full eight-wave case passed. Known `core-reroll-1741` again ended Defeated in wave 2 with 973 mechanic assertions, zero order errors and zero visible spawns. It remains reported, not tuned away.
- Existing formation checks 829 headless / 862 rendered; 72 paired baseline/current formation encounters valid. District mechanics 713 and 24 boss comparisons passed. Existing event checks 1,600 headless / 1,659 rendered, 9,000 economy assertions and a four-assertion fresh-process resume passed.
- Loadout checks 525 model / 2,564 rendered; tutorial checks 174 headless / 2,092 rendered; progression checks 163. The progression collector initially expected report.json, but that checker emits checks.txt. Its exit code was zero and all 163 passed. The raw collector failure and [correction](progression-collector-correction.json) are retained.
- Final 1080p frame sampling ran alone at a 60 FPS cap, 240 frames per speed. Results below are a small preview sample, not a crowded full-journey benchmark. Requested 4× behavior is unchanged.

| Speed | Median / p95 ms | Living enemies / bodies |
| --- | ---: | ---: |
| 1× | 16.667 / 16.668 | 13 / 7 |
| 4× | 16.667 / 16.669 | 12 / 20 |

## Provenance and reproduction

The final screenshot review found a misleading Receive · Storage label after failed/passed rewards. It was corrected to Not received / Passed, and the native review was repeated. Earlier screenshots remain in the local work directories; the curated images show the corrected player.

Comparisons and regression use `bc83d0511ff4aa9e75cd6407a9c4987ac7e6e212f0d52e44baf8c1e0139973f2`. The installed candidate uses `5d00835231aca48167fa42c14642fcdb257d528e8e5dc302fb7d9df0a929cf44`. Normalized Cecil comparison across 4,177 methods finds exactly three changed event-card presentation methods, with no added/removed methods. All combat, economy, draft, save and review logic is identical. The final native review uses the latter assembly directly. See [assembly-equivalence.json](assembly-equivalence.json).

Build with Unity 6000.3.27f1 using Build Windows.ps1. `python QA/floodworks-variety/run.py --mode balance --out <fresh directory>` reproduces the fixed-kit matrix; `--mode natural` reproduces the adaptive source/shadow trials. Use `--mode checks`, `--mode regression`, `--mode native` and `--mode native-regression` for validation. Native modes must run alone. Profiles are isolated. The final label fix does not require repeating unchanged combat comparisons; assembly equivalence records that boundary.

[Balance data](balance-summary.json), [acceptance manifests](acceptance.json), [raw evidence](evidence.zip), [curated screenshots](screenshots) and the separate [installation receipt](installation.json) preserve the results. Native legacy tutorial/loadout images remain in the staging capture folders after player installation; representative captures are also curated here.

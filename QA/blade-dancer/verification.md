# v0.11.0 — Blade Dancer / Sever offshoot

November 28, 2026. Implements the user's samurai-inspired close-range sword/AoE archetype, extending Sever as selected. Five identities: Windcutter Katana, Crescent Draw, Petal Flurry, Blade Dancer Rig and Thousand Cuts. See DESIGN.md for exact starting values and gates.

Try **Combat Preview → SAMURAI** without spending Sparks. In ordinary progression, the offshoot starts at **Sever → Rivet Sabre → Windcutter Katana**. Existing saves retain their frozen reward pools; new unlocks enter future journeys. Existing costs, 21 encounters, checkpoint-three ultimate, five-slot order, two-handed grouping and rarity/fusion rules remain.

The katana has a bounded crescent follow-up. Flurry/ultimate cuts land over time inside their original action; SLASHING bars and TOTAL damage labels describe that commitment. Three consecutive landed blade actions trigger the rig. Paired/two-handed groups count once, misses and other sequence actions reset it, ultimates are neutral, and derived cuts cannot feed it. Real severable bodies and item-owned kills are preserved. Each item has a distinct procedural glyph; the katana gains a guard and wrapped hilt. No external assets or licenses were added.

## Matched comparisons

**144/144 valid Full PhysX encounters**, all reaching a checkpoint: eight variants × two seeds (1741/4319) × Common/Rare/Legendary × three authored formations. Normal health, identical rarity across a kit, no augments, full initial ultimate countdown. Baseline: paired Edge Swords, Gravity Well, Reaping Cut, Razor Fan, Surveyor, Duelist, Recovery Treads, Amplifier and Razor Cyclone. The first five variants replace only the indicated weapon pair/item. Full Samurai replaces the weapons, both cutting abilities, rig and ultimate; heavy Samurai uses the existing greatsword.

| Variant | Mean ending health | Mean carried enemies |
| --- | ---: | ---: |
| Baseline sword build | 313.0 | 2.11 |
| Katana pair only | 312.7 | 2.28 |
| Crescent Draw only | 312.6 | 2.11 |
| Petal Flurry only | 312.5 | 2.33 |
| Blade Dancer Rig only | 313.0 | 2.17 |
| Thousand Cuts only | 312.5 | 2.17 |
| Full katana Samurai | 312.7 | 2.50 |
| Greatsword Samurai | 311.6 | 2.33 |

Recommendation: **retain these starting values**. No clear overpowering item appears in these encounters. The full katana kit carries slightly more survivors and records 18.0s aggregate item target-wait time versus 15.7s for baseline; that includes arrival waits and cannot by itself establish a reach problem. At Common, the heavy kit ends at 296.0 health versus 299.1 baseline; the gap is small. Before proposing buffs, test sustained boss pressure and separate arrival waits from out-of-reach waits. Do not raise global sword damage, add automatic gap-closing or change sequence order from these samples.

Checkpoint arrival can carry survivors and is not a clean-kill rate. Two seeds across approachable ordinary encounters are not proof of equal strength or a human win rate. These comparisons do not establish Samurai boss balance or natural draft reliability.

Three ordinary-loot, Sever-policy journeys with fresh/legacy/unlocked pools completed all 21 encounters with valid ordering and visibility/accounting. Their actual ending kits were predominantly fists, Breaker and mixed control/lightning—not Samurai kits. These establish compatibility and progression access, not successful natural assembly of the archetype. Exact kits are in summary.json and the raw initial validation archive.

## Final validation and known result

Final assembly SHA-256: `7dc918fd77b768abbbba7bce0b0ee183223947996317f40296d4398b7d359283`.

- Constellation mechanics/profile/pool/fusion checks: **2,543 assertions passed**. Dedicated checks exercise all five rarities, circular/rear versus frontal coverage, later beats, large steps, Focused, per-host crescent limits, paired/two-handed chain counting, missed/non-blade resets, ultimate neutrality, derived-proc exclusion and rig-owned kills.
- Native constellation review: **2,625 assertions passed**. Inspected all five new nodes and checkpoints at 720p, 1080p and ultrawide, plus actual third flurry beat, fourth ultimate beat and rig payoff. Native chart navigation verifies nonoverlapping hit areas. Total damage and SLASHING timing are visible.
- Workbench: **497 headless checks and 2,437 rendered checks passed**, including text fit, exact destinations, fusion and inventory behavior.
- Existing variety matrix: **50/50 scenarios plus full-variety run passed**; every scenario executes **973 production-effect assertions**.
- Core matrix: **14/15 runs passed**. The reroll-1741 run passed its 973 mechanics assertions and draft/model/manual/order/visibility checks, but **died in wave 3**, so its overall survival assertion failed. It drafted Pile Knuckles, fists, Vector Tether, Vector Sling and Arc Bolt after the expanded pool changed seeded offers. No new Samurai item was equipped. The failure is retained in reroll-loss.json/log; the test was not weakened or hidden. Treat this as a draft/balance observation before making existing-item changes.
- Progression/save checks: **140 passed**. Native sound/effect fixture: **73 passed**, including bounded effect/audio pools. No maximum-density performance claim is made.

The final regression batch therefore reports **68/69 successful jobs** and exits nonzero for that documented reroll survival failure. It must not be presented as an entirely green suite.

The 144 comparisons and three ordinary journeys used assembly `c181cf16709000b1a758b64460e92307e37f55749a9091fdc03beb5db3ec37df`. Subsequent edits changed UI totals/rig copy, native review pointer handling, audio cues and test expectations/coverage; production combat values and effects were unchanged. Those expensive comparisons were not rerun on the final assembly. Final UI, core/variety, save and native checks above use the final hash.

## Initial findings retained

An initial compile required explicit array expressions before Concat. The first chart review found overlap after scaling the larger overview; overview star sizing was corrected and all hit areas rechecked. The first broad regression batch stopped at a fixed 0.6s ultimate-contact assumption; Thousand Cuts has a 1.6s action whose first contact is at 44%. That assertion now advances to at least 45% of the actual action duration. The identity count was updated from 79 to 84. See initial-issues.json, initial-build-errors.txt, initial-contact-check.log and initial-validation.json.gz.

All profiles are isolated. No player Sparks, unlocks or saved journey were edited for testing. Screenshots and reports accompany this file. The comparison runner and complete validation runner remain available for reproduction; `--regression-only` skips the already successful comparisons/journeys. Delivery provenance is recorded separately in delivery.json after installing through Launcher/Install Build.ps1.

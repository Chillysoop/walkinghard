# Sluicekeeper and Deadeye order review — v0.13.1

Choose **Floodworks Preview → Sluicekeeper / Boss Preview**. The new guardian approaches from the hidden horizon with escorts while the Walker holds ground. It builds pressure, telegraphs one surge, then opens its valves; stagger and body impacts can interrupt the surge. The three-fight course remains a separate tab. Saved journeys, Sparks, rewards, the 21-fight itinerary, item stats and the original Deadeye preset are preserved.

## Matched Deadeye orders

Forty continuous courses compare ten seeds at Common and Rare. Both variants have identical items and seed; health and surviving enemies carry across all three fights. The candidate order is **Vector Tether → Suppressive Volley → linked Rifle attacks → Breach Salvo**. The production preset retains its rifle before Volley. Full PhysX is used, not the approximate fast simulator.

| Rarity | Order | Clears | Mean ending health | Mean out-of-reach wait |
| --- | --- | ---: | ---: | ---: |
| Common | Current | 0/10 | 0.0% | 2.39s |
| Common | Volley first | 0/10 | 0.0% | 2.53s |
| Rare | Current | 9/10 | 19.9% | 2.27s |
| Rare | Volley first | 1/10 | 3.2% | 2.41s |

These are fixed-kit comparisons, not human win-rate estimates. Earlier PhysX batches produced different exact clear counts but the same ordering recommendation; this table uses only the release player. Failures retain zero ending health; timing and contribution averages include early deaths. The short reach waits do not support a target-wait stall explanation. Reordering changes hit timing and crowd evolution; these data alone do not identify one item as responsible. The current order is clearly the safer default in this sample.

## Boss accessibility

All **64** Full PhysX boss encounters completed: eight kits × four seeds × two rarities. There were no timeouts, order violations, visible spawns or body-accounting failures on the fixed build. The four mixed kits start from a fresh inventory and deliberately combine existing mechanics; they are authored controls, not natural-loot drafts. Ultimates begin with the full recharge, and trials use normal health.

| Kit | Common / Rare mean time | Common / Rare mean ending health |
| --- | ---: | ---: |
| Samurai | 48.1s / 35.7s | 95.3% / 99.2% |
| Human Pinball | 81.7s / 54.3s | 100.0% / 100.0% |
| Deadeye | 83.6s / 55.1s | 86.0% / 95.2% |
| Siphon | 81.7s / 53.8s | 100.0% / 100.0% |
| Mixed Sword + Pistol | 83.2s / 57.6s | 100.0% / 100.0% |
| Mixed Hammer + Drain | 65.7s / 45.8s | 100.0% / 100.0% |
| Mixed Rifle + Melee | 80.8s / 56.7s | 99.8% / 100.0% |
| Mixed Fists + Pistol | 67.5s / 40.3s | 100.0% / 100.0% |

The boss is forgiving with these complete loadouts. Samurai is fastest. Pinball interrupts almost every surge (mean seven interruptions at Common, five at Rare). Siphon can finish full while healing real damage: mean 33.6 health at Common. Deadeye takes the most damage but still clears every seed. This establishes access for ranged, melee and mixed sequences; it does not justify nerfing Samurai, wards, healing or Pinball globally.

## Recommendations — not applied

1. **Keep the current Deadeye preset and Rail Rifle damage at 42.** Volley-first performs worse in this matched set. Do not change player-authored sequences.
2. **Test Lock Gates' two long gaps from 3.0× to 3.5× the base interval.** This changes the eight-arrival cycle from 8× to 9×, about 11% less average pressure, while preserving its burst spacing and roles. Compare all four builds, not only Deadeye, before applying. Both Common Deadeye orders failed all ten courses; the problem is broader than the proposed ordering change.
3. **Test Sluicekeeper surge damage from 9.6 to 16 raw damage (3× → 5× enemy damage).** Keep its health, seven-second charge, 1.8-second warning, four-second opening, escort roster and interrupt budgets fixed for this comparison. It should make a missed interrupt more consequential without extending the fight. This is a candidate, not an applied retune; do not compensate with global item nerfs.
4. After the local comparisons, add a ranged-friendly long-lane encounter, two Floodworks events and reward emphasis, then offer the district as a Bell Foundry alternative. Keep the full journey at 21 encounters. These remain future work.

## Ragdoll correction and initial failures

The first boss matrix recorded 63 completed fights and one deterministic engine failure: Common mixed fists/pistol, seed 7013, actor 13 at 40.98288 combat seconds. A Singularity launch stretched its forearm joint beyond three metres and produced a 135 m/s limb velocity. The guardian had released zero surges, so this was not caused by its environmental shove. Replays and joint traces reproduce the failure.

Investigation found that Singularity could launch a newly killed target during its live-target pass, then launch the same body again in its corpse sweep before PhysX integrated either force. The corpse sweep now skips identities already in the same cascade. A production-effect fixture asserts one launch and no repeated pending impulse/on-launch effect. Existing damage values, collision budgets, ragdoll hierarchy and joint settings are preserved.

A broader dynamic-transform experiment was rejected: it cleared the boss replay but exposed a different forearm instability in an ordinary journey at fight 17. That transform change is fully reverted. Both initial failures, replays and diagnostic traces remain archived; final comparisons use the narrower duplicate-launch correction.

Other retained development findings: the first impulse assertion read velocity before PhysX integrated AddForce and was corrected to step physics; the boss/Live Stats and synergy-cue overlaps were caught visually and corrected. A newly added 0.5 m peak joint-gap assertion rejected a stable wall fixture at 0.530 m. That uncalibrated transient threshold was removed; joint separation remains diagnostic, and finite-body/speed, body-count and full-duration assertions remain mandatory. Stress completion establishes finite simulation and accounting, not perfect anatomical rigidity in every extreme contact.

## Native presentation and validation

The rendered boss review passes **46 assertions** and eight complete Rare boss fights. Captures at 1280×720 (reduced motion), 1920×1080 and 2560×1080 were inspected for chooser/workbench fit, surge warning, valve opening, boss framing, held weapons, and collapsed/expanded Live Stats. Live Stats now sits below the left-side synergy cue. The review also verifies pause freeze, independent mode switching, retry, concealed horizon arrivals, existing checkpoint preservation and 21-fight resume.

Short 1080p frame samples used a 60 FPS cap, 240 frames at each of 1× and 4×, with no other Unity/player workers running. Median/p95 were approximately 16.67 ms at both speeds, with seven/eight living enemies and six/nine bodies. This is a small boss-preview sample, not a crowded full-journey performance claim. Requested 4× behavior is retained.

The final standard suite passed **68/69** scenarios: all 50 variety scenarios, the full eight-wave scenario, constellation, progression and loadout model checks passed. The known `core-reroll-1741` scripted survival loss remains visible; it passes 973 mechanic assertions with zero order/visible-spawn violations. Rendered tutorial (2,092), loadout (2,564), district (713) and combat-feel (76) checks passed. District comparisons completed 24 valid encounters and the repeated physics stress review completed all 56 fixtures. Stress peaks reached 64.13 m/s and 3.17 m joint separation under extreme repeated launches; no finite-body or accounting failure occurred.

An unlocked-pool gun-policy journey, seed 1741, completed all 21 fights at 320 health. Its assembly is `73cb08839b10a226c261fe386a64071204df06d991d204d4cd43ed29857e194b`; the release assembly is `7d04a9a6431a4fa9cc454c15593393e5498fd55b3e8fd24fc9642803a9b51eae`. The only differences are the new review-only one-launch assertions and their lambdas, verified across 4,077 methods in [assembly-equivalence.json](assembly-equivalence.json). All other release evidence uses the release assembly directly. No post-validation production changes were made.

Detailed final acceptance, regression counts and exact assembly provenance are recorded in [acceptance.json](acceptance.json). Raw initial failures, traces and final reports are in [evidence.zip](evidence.zip); selected native captures are in [screenshots](screenshots). [balance-summary.json](balance-summary.json) preserves the aggregate tables and matched pairs. Installation provenance is recorded separately in [installation.json](installation.json).

## Reproduce

Build with Unity 6000.3.27f1 using `Build Windows.ps1`. Run `python QA/sluicekeeper/run.py --mode orders --out <fresh folder>` for the 40 matched courses, `--mode boss` for 64 encounters, `--mode checks` for mechanics, `--mode native` for the rendered boss review (run alone), `--mode regional` for district mechanics/balance plus an ordinary-loot gun journey, and `--mode native-regression` for tutorial/workbench/district/effect captures. All profiles are isolated. `-sluicekeeperReview -sluiceBalance -seed 7013 -trialRank 1 -sluiceTrace` reproduces the diagnostic set with a bounded physics trace. `-ragdollStress` runs 56 repeated launch/sever/wall/fork fixtures.

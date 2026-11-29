# v0.14 — Floodworks becomes a journey district

After Cinderworks (fight 7), a new journey chooses Bell Foundry or Floodworks. Floodworks supplies six formations, the corpse-throwing Dredger champion, Recovered Cargo and Pressure Tap events, and the Sluicekeeper at fight 14. The itinerary still has 21 fights, the original reward count, the checkpoint-three ultimate draft and the final Pursuer reveal. Schema-17 saves keep their existing Bell itinerary. The approved Sluicekeeper surge increase from 9.6 to 16 is applied; health, timings and interruption rules are unchanged.

Dredger must physically retrieve a visible body, telegraph its throw, then recover. Stealing the body interrupts pickup without losing the player's flight ownership. Thrown bodies have bounded contacts and cannot retain stale player kill credit. Cargo uses normal prices, rarity odds and acquisition/fusion. Its cards show exact fusion stat changes and warn when fusion empties a weapon hand.

## Ordinary journeys

Sixteen full-physics, ordinary-loot journeys completed all 21 fights: four adaptive draft policies × two seeds × two districts. Every run retained 20 item selections and five augment selections. Exact save/resume was checked at fights 7, 11 and 14. No visible-spawn, sequence-order or identity errors were recorded.

| Policy / seed | Bell final integrity | Floodworks final integrity | Bell / Flood salvage |
| --- | ---: | ---: | ---: |
| Gun / 1741 | 100% | 98.1% | 23 / 17 |
| Gun / 4319 | 100% | 100% | 16 / 20 |
| Pinball / 1741 | 100% | 100% | 5 / 23 |
| Pinball / 4319 | 100% | 100% | 21 / 26 |
| Sever / 1741 | 100% | 90.7% | 17 / 9 |
| Sever / 4319 | 98.7% | 51.3% | 11 / 20 |
| Siphon / 1741 | 100% | 98.6% | 9 / 13 |
| Siphon / 4319 | 99.3% | 94.7% | 4 / 20 |

These are two independent seeds with fully unlocked pools, not a human win-rate estimate. Policies can pivot: the Gun label does not mean a fixed rifle build. Routes change encounters and downstream rewards, so these results establish viability, not an isolated difficulty or reward-value advantage. Carry-over enemies remain permitted. Actual loadouts and per-fight data are retained.

## Controlled encounters

All 48 new fixed-kit encounters cleared: four builds × Common/Rare × convoy/carriers/Dredger × two seeds. Mean ending integrity:

| Encounter / rarity | Deadeye | Pinball | Samurai | Siphon |
| --- | ---: | ---: | ---: | ---: |
| Dredger / Common | 46.4% | 94.4% | 98.9% | 95.9% |
| Dredger / Rare | 68.7% | 99.6% | 99.8% | 100% |
| Carriers / Common | 83.2% | 100% | 100% | 100% |
| Carriers / Rare | 100% | 100% | 100% | 100% |
| Convoy / Common | 45.5% | 96.6% | 99.6% | 97.8% |
| Convoy / Rare | 92.9% | 100% | 99.7% | 99.2% |

The Common Deadeye Dredger fight averaged 58.1 seconds; most others took about 53 seconds. These are fixed-kit access checks, not proof of balanced human difficulty. Existing comparison suites also passed: 72 baseline/candidate formation encounters, 24 district-boss cases and 24 champion cases.

## Pressure Tap at actual middle-act budgets

Six unresolved fight-11 checkpoints were frozen from the ordinary Floodworks runs. Each pair keeps the same loadout, health, maximum health, wallet, offered item/rank and success samples. Each cost received 1,000 production event resolutions per snapshot: **12,000 total resolutions**, not 12,000 games.

| Failure cost | Successes / rolls | Mean integrity lost | Mean maximum integrity lost |
| --- | ---: | ---: | ---: |
| 8% (live) | 4,500 / 6,000 | 5.875 | 2.04% |
| 16% (test only) | 4,500 / 6,000 | 11.583 | 4.01% |

All six snapshots began at full health with 280–312 maximum integrity and 10–22 salvage. We also forced one failure at each cost and continued the exact saved build through fight 14: all 12 continuations cleared, and all reached that checkpoint at full health with matching paired salvage. Sever/4319 did carry a temporary deficit: after fight 12, 277.6 versus 253.5 integrity; after fight 13, 302.1 versus 281.7; after fight 14, both 312. This is a short-term consequence, not evidence that 16% creates a durable resource tradeoff. Physics timing can diverge after a different health loss.

Cargo offers were prepared against these same budgets as a counterfactual value check; they were not six naturally visited Cargo events. The sampled copy cost 26 or 36 in every case, so none was affordable. Five builds nevertheless owned an eligible cheaper copy costing 12 or 18. The sampled unfamiliar gear cost 12 and was affordable in five cases. This is a six-snapshot finding, not a population affordability rate.

## Recommendations — not applied

1. **Keep Pressure Tap at 8% for now.** Doubling the cost caused a temporary deficit in one build but changed no tested clears or checkpoint resources. Test injured entries before making a broader difficulty claim.
2. **Test Cargo choosing an affordable owned copy when one exists**, retaining same-rarity matching, current prices and the unfamiliar-gear alternative. Compare purchase/fusion rates and later fights before adoption. Do not discount all gear to fix an offer-selection problem.
3. **Compare Common Deadeye against the protected convoy and Dredger with one control/defensive slot changed at a time.** Track shield uptime, waits and incoming damage before recommending item numbers. Keep rifle damage 42, strict order and Lock Gates' 3× gaps.

## Regression, rendering and limitations

- Standard core/variety: **65/66 passed**. All 50 variety cases and the full eight-wave case passed. The pre-existing `core-reroll-1741` fixture again ended defeated in wave 2; it is retained rather than reported as a pass or tuned away.
- Final assembly: all ten headless review jobs passed, including district, Sluicekeeper, formations, champions, bosses, events/economy, progression, loadout and tutorial. A real schema-17 isolated event profile passed four fresh-process resume assertions.
- Final native district review: 160 assertions. Inspected district choice, Cargo fusion, Tap success/failure, concealed formations, Dredger pickup/throw, the actual resumed branching road and Sluicekeeper at 720p, 1080p and ultrawide, including reduced motion. Existing native suites passed 862 formation, 98 champion, 713 boss and 1,659 event assertions.
- Native 1×/4× samples ran alone: 120 frames each, median 16.667 ms and p95 16.668 ms, 11 living enemies and 1/9 bodies. This is a small scene at a 60 FPS cap, not a dense-crowd performance claim. Requested 4× behavior is unchanged.
- These automated checks do not establish new-player clarity or human pacing. No real player profile was modified.

## Evidence and reproduction

The initial risk harness incorrectly used the later run's maximum health for its second trial. Eight obsolete risk tails were intentionally stopped **after** their valid ordinary journeys completed. Their raw manifest therefore contains eight failed/interrupted jobs. Ordinary-run records are extracted independently; **all initial risk-tail results are excluded**. The corrected comparison freezes the original maximum and ends at fight 14. No production combat change was needed.

Full journeys, fixed encounters and core regressions used assembly `e15c8a53d5d60e50e97b4d70a55192ad786478ae4ab810eff2cfbd30cef9e489`. Final risk checks, headless checks and native reviews use `c99b659f68806a057fd7f23a58a3fc94a7abaa822cb09aa14d3a54eab9dc3eff`. Normalized Cecil comparison of 4,271 methods permits only the corrected review harness, UI/text-fit changes, cosmetic reset references and cosmetic valve pose restoration. Combat, spawning, rewards, event resolution and physics bodies match. The initial allowlist failure and subsequent inspection of the generated review closure constructor are retained in the lineage files.

Build with Unity 6000.3.27f1 using `Build Windows.ps1`. Run `python QA/floodworks-district/run.py --mode <checks|journey|balance|risk|native|native-regression> --out <fresh directory>`. Native modes run alone. Risk/native modes use the six isolated checkpoints in the evidence archive; extract it into this directory first. The archive also contains the original reports/manifests/logs, excluded failures and historical capture scripts. Standard regression uses `QA/floodworks-variety/run.py --mode regression`; formation pairing uses `QA/encounter-formations/run-comparisons.py`.

[Summary](summary.json), [assembly lineage](assembly-lineage.json), [raw evidence](evidence.zip), [file hashes](evidence-manifest.json), [selected native captures](screenshots) and the separate [installation receipt](installation.json) preserve the result. Other native captures remain in local work folders. `summarize.py` rebuilds the summary from the extracted reports; `archive.py` packages the evidence and selected captures from the local run folders.

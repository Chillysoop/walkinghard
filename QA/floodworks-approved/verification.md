# v0.14.2 — Approved Cargo and Deadeye changes

Recovered Cargo now keeps an affordable original matching copy, or substitutes an affordable owned identity at the same rarity when the original costs too much. If no eligible copy is affordable, the original stays. Prices, the unfamiliar alternative, future event RNG and already-open saved offers retain their terms. Event practice uses the same helper.

New Deadeye practice kits replace Vector Tether with Force Push. The sequence is **Force Push → rifle hand group → Suppressive Volley → Breach Salvo**, with the existing equipment, rarity and Redline ultimate. Player-authored saved loadouts are not rewritten. Rifle damage remains **42** and Pressure Tap's failure cost remains **8%**. These implement the approved [v0.14.1 recommendations](../floodworks-balance/verification.md); no further balance changes were applied.

## Verification

All checks use Unity 6000.3.27f1 and the same v0.14.2 Windows assembly:

`c1cfea40caaf770b4eaf0905008408db99ec2b3af8402a7a28ea921f647831e3`

| Coverage | Result |
| --- | --- |
| Targeted integration pilot | 1,839 assertions |
| Targeted integration in final batch | 1,839 assertions |
| Native integration at 720p, 1080p and 2560×1080 | 1,863 assertions; Cargo text-fit checks pass |
| Existing district-event mechanics / native review | 1,600 / 1,659 assertions |
| Event economy | 9,000 assertions |
| Resume of the archived pre-district event fixture | 4 assertions |
| District mechanics | 108 assertions |
| Core / variety / full variety | 15 / 50 / 1 scenarios; full variety runs eight fights |
| Ordinary-loot journeys | Gun seed 1741 and Sever seed 4319 both clear all 21 fights |
| Floodworks practice courses | All four Rare kits clear all three encounters at seeds 1741 and 4319: eight courses, 24 encounter records |
| Sluicekeeper | All eight Rare kit/order cases clear |

The final batch contains 76 jobs; the separate native review contains two and the pilot contains one. These are integration scenarios, not 79 independent ordinary games. Machine-readable results and loadouts are in [summary.json](summary.json). Raw reports, logs and checksums are retained in [evidence.zip](evidence.zip) and [evidence-manifest.json](evidence-manifest.json).

The targeted fixture checks **448 wallet/seed contexts** (seven wallets × 64 seeds) against original Cargo generation. It checks unchanged unfamiliar offers and event draw counts, matching ownership/rarity, existing prices, no spend on opening, preservation of an affordable original, and the no-affordable-option case. Both expensive legacy offers and new fallback offers survive exact save/resume; browsing does not reroll either.

A live 12-salvage purchase consumes exactly 12 once, fuses three Common swords into one Uncommon sword, carries all seven test kills to the survivor, and returns the consumed second hand to fists. Native previews show the resulting rarity, damage and affected hand. All five preset rarities and the Drainage, event, course and Sluicekeeper entry paths use the approved Deadeye kit. A real combat fixture verifies that Force Push deals damage in the chosen order with no visible spawns. Explicit isolated flags retain the historical Tether/Cargo baselines for future comparisons.

The two ordinary-loot journeys use the fully unlocked pool and Floodworks as the middle district, preserve 20 item choices and five augment choices, and exercise save/resume at checkpoints 7, 11 and 14. Gun finishes at 309.48/310 integrity; Sever at 312/312. Their full item lists and encounter records remain in the evidence. Fixed kits and two automated journeys demonstrate integration and access; they do not establish human win rates, best-in-slot rankings or frame-rate improvements. Full PhysX outcomes are not bit-repeatable.

## Native inspection

The native reviews ran alone, before the headless worker pool. Inspected Cargo's affordable purchase and fusion preview at 720p, the fusion receipt at ultrawide, Deadeye's sequence at 720p and ultrawide, and the combat capture. Text stays within its panels, the rifle remains visibly grouped, and Force Push is the first ability. The fixture also captured 1080p screens. One existing HUD issue is visible in combat: fractional maximum integrity can render as `303 / 302` because the two values round differently. Record this for the next UI pass; this change does not alter health values or their formatting.

- [Cargo preview, 720p](screenshots/cargo-1280.png)
- [Fusion receipt, ultrawide](screenshots/fusion-2560.png)
- [Deadeye sequence, 720p](screenshots/deadeye-1280.png)
- [Deadeye sequence, ultrawide](screenshots/deadeye-2560.png)
- [Deadeye combat](screenshots/deadeye-combat.png)

## Reproduction and delivery

Build once with `Build Windows.ps1`. Run against that unchanged staging player, with fresh output directories:

```powershell
python QA/floodworks-approved/run.py --mode pilot --out QA/floodworks-approved/work-pilot-01 --workers 1
python QA/floodworks-approved/run.py --mode native --out QA/floodworks-approved/work-native-01
python QA/floodworks-approved/run.py --mode checks --out QA/floodworks-approved/work-checks-01 --workers 4
python QA/floodworks-approved/package.py
```

Native mode must run alone. The final batch uses one bounded pool of four workers, with the long journeys queued first. The resume job copies `QA/floodworks-district/work-legacy-profile`, the genuine historical fixture restored from the v0.14 evidence archive, into a fresh isolated profile. No review uses or funds the player's Office save. Every process verifies the staged assembly hash before launching. Do not rebuild while the batch can launch players.

The installation receipt is recorded in `installation.json` after installing this exact tested assembly through `Launcher/Install Build.ps1`. The existing desktop updater continues to launch the permanent installation until main contains this feature branch. Staged player files are removed after verified installation; reports and captures remain.

The next proposed content slice is [v0.15 Floodworks equipment](../../EXPANSION_DESIGN.md#proposed-next-slice--v015-floodworks-equipment): Undertow Rig and Pressure Vessel armor. They are documented proposals, not shipped items or approved tuning.

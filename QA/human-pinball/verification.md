# v0.11.3 — Human Pinball

Ricochet Core is a new, optional Impact rig. A qualifying body collision redirects the same body toward another visible enemy. Its next later contact can earn rig-owned bonus damage. One rebound per originating action shares the existing six-contact cascade, two-hop limit and derived-hit budget. It does not refresh flight lifetime, teleport, hit through walls or retrigger launch passives. A white direction streak and REBOUND cue identify it.

The chart adds one node after Impact Lens, costing 6 Sparks with the existing Completion Seal requirement. Existing purchases, frozen journey pools, rarity odds and item balance values are preserved. The chart now has 42 nodes costing 268 Sparks in total. Combat Preview → HUMAN PINBALL works without purchases. The new icon is an original procedural etched glyph using the existing icon renderer; no external art dependency was added.

Checkpoint schema 16 preserves pending rebound identity, damage and timing. Older checkpoints acquire no invented bonus. The checks cover real PhysX direction, five rarities, one-per-action and same-contact-batch restrictions, exhausted budgets, visibility/range/wall exclusions, ragdolls, kill ownership, fusion, unlock gates and graph migration.

## Controlled comparisons

The initial matrix contains **216 encounters**: two seeds (1741, 4319), Common/Rare/Legendary, three formations, three matched kit pairs, and Full PhysX/Fast simulation. Every pair has the same seed, roster, rarity, weapons, sequence and other equipment. Only its rig differs:

| Kit | Sequence after the shared Gravity Well → locked weapon pair | Weapon | Alternative rig |
| --- | --- | --- | --- |
| Hammer | Mass Driver → Breaker | Impact Hammer | Fault Line |
| Conductive | Mass Driver → Conductive Brand | Impact Hammer | Relay Coil |
| Sever crossover | Mass Driver → Reaping Cut | Greatsword | Salvage Magnet |

All kits also use Impact Lens, Bulwark Plate, Counterweight Boots and Freight Train at matching rarity. The formations are Freight Crossing, Split Procession and Broken Convoy. These are fixed-kit timed encounters with normal health; they are not boss tests or full games. They deliberately include unlocked equipment and an ultimate. Do not infer early-game difficulty or natural acquisition rates from them.

All 216 reached their checkpoint with valid body accounting, no visible creation or order errors, and no cascade beyond two hops. Survivors can carry over at the timer; reaching a checkpoint does not mean every enemy died.

Mean remaining-integrity difference, **Ricochet Core minus the alternative**, across six pairs per cell:

| Comparison | Full Common | Full Rare | Full Legendary | Fast Common |
| --- | ---: | ---: | ---: | ---: |
| vs Fault Line / hammer | −8.9 | +0.2 | 0.0 | −11.2 |
| vs Relay / Conductive | +0.7 | +0.04 | 0.0 | +40.4 |
| vs Magnet / Sever | −18.4 | −2.2 | −3.8 | −34.4 |

Core creates more hammer collisions: +8.3 / +6.2 / +3.7 per Full encounter at Common/Rare/Legendary. That does not automatically mean greater damage; Fault Line adds damage to ordinary collision contacts, whereas Core's bonus requires a subsequent contact. In the Common hammer sample, 48 bonus contacts followed 91 rebounds in Full, versus 65/91 in Fast. Target deaths, misses and budget/lifetime exhaustion can prevent a bonus. Recorded bonus contacts are accepted hit attempts, not guaranteed unmitigated damage.

**Serial confirmation:** 54 additional Full encounters repeat seed 1741/Common, all three kit pairs and formations, three times with one worker and no competing game or simulation process. The three complete result sets are identical. Mean Core-minus-alternative health is −8.8 vs Fault Line, +1.3 vs Relay and −9.7 vs Magnet. These repeats confirm that case; they are not three new independent seeds. Parallel and serial Full results differ despite identical gameplay code. Treat marginal Full outcomes as requiring serial confirmation.

Recommendations, **not applied**:

- Test Core's Common next-contact bonus at **10 instead of 8**, retaining 15% growth per rarity step (10 / 11.5 / 13 / 14.5 / 16). The initial Full and serial Common hammer results both suggest a modest shortfall despite extra collisions.
- Keep one rebound, the six-contact/two-hop budgets, 0.75 retained-energy factor, target reach and lifetime unchanged for that test. Change one tuning dimension at a time.
- Keep Fault Line, Relay and Salvage Magnet unchanged. Magnet's lead in a sever-focused kit is an appropriate specialization advantage. Fast's large Common Conductive advantage is not corroborated in Full and is not grounds for a Relay nerf.
- No overpowered rig is demonstrated here. Rare/Legendary health ceilings and universal timed-encounter survival limit that conclusion. Check harder sustained fights before a larger buff or nerf.

Machine-readable summaries: [initial matrix](comparison-summary.json), [serial confirmation](confirmation-summary.json). The reproducible runners retain actual equipment, damage attribution, contact/proc counts, waits and survivors.

## Ordinary journeys and presentation

Three ordinary-loot 21-encounter journeys, seed 1741 and the pinball policy, completed in fresh, legacy and fully unlocked pools. All were valid with no ordering/visible-spawn errors. Final integrity was 310, 311.74 and 340 respectively. These are compatibility samples, not win-rate estimates.

The unlocked drafter acquired Common Ricochet Core at checkpoint 7, used it for 86.1 attributed collision damage and two kills, then replaced it. Its final sequence was Gravity Well / Drain Brand / Breaker / locked Impact Hammer. The fresh and legacy drafts pivoted to fists and Breaker-heavy builds. Policy labels do not establish a pure archetype or prove that Core won a whole journey.

Headless constellation checks passed **2,705 assertions**; rendered checks passed **2,787**. Native workbench review passed **2,564 assertions**, including production interactions and text fit. All seven chart views were inspected across 720p, 1080p and ultrawide. Human Pinball's new card, glyph and rebound cue were inspected at those sizes. Native presentation review and 68 timed mechanic fixtures completed without exceptions; the current motion trace has 816 records. Relevant captures are retained under [captures](captures).

## Regression history and provenance

Initial failures are retained rather than overwritten:

1. The first broad run stopped on an obsolete `84 unique identities` assertion. It now correctly requires 85 non-module identities; the existing 17 modules bring the total to 102.
2. After that correction, all 50 variety scenarios passed, and 14 of 15 core scenarios passed with 973 production-effect assertions each. The established `reroll / 1741` fixture still died in encounter 3. Its ordering, visibility, ownership and mechanic checks passed; this remains an unresolved survival case.
3. The eight-wave full-variety fixture completed all encounters but its test rejected the existing `SLASHING` progress label after drafting Thousand Cuts. The test now accepts that label only with an active blade pulse, no preparation delay and an unfinished native action. Combat and UI behavior did not change.

The 216 comparisons, journeys and native reviews used assembly `f6b52832b752b5ce4846f080f2f68c010dbaaf29195577757947465f0d25eef3`. The final assembly is `629a9365b841b1cc479b99721f3d28addec8f839595ded0942c3a3bfcca72f5a`. A normalized IL comparison of **3,808 methods** found only `QACheckWeapons` changed: the stricter SLASHING assertion above. All gameplay and rendering methods match. See [assembly equivalence](assembly-equivalence.json). Serial comparisons ran against the final assembly.

Final acceptance: **14/15 core scenarios passed**, with only the same reroll survival failure; **full variety completed all eight waves and passed**, including its delay checks; the final headless constellation review passed all 2,705 assertions. All 50 variety scenarios passed on the gameplay-equivalent compared assembly. See [acceptance](acceptance.json). Raw reports, initial failures, native traces and assembly manifests are preserved in `evidence.zip`. Tests used isolated profiles; no player Sparks, unlocks or checkpoint were funded or overwritten.

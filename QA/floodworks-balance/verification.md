# v0.14.1 — Floodworks rewards and ranged counterplay

This update corrects the automated Cargo buyer and the reroll survival fixture. Player-facing offer generation, prices, item stats, Deadeye's practice kit and Pressure Tap's 8% cost remain unchanged. Affordable Cargo fallback and alternate Deadeye loadouts are recommendations, not live changes.

## Cargo: improve access without discounts

Six frozen, fully unlocked fight-11 checkpoints supplied actual builds and wallets of 10–22 salvage. Each received 1,000 paired event seeds: **6,000 offers per variant, 12,000 total event resolutions/attempts**, not games. The candidate retains an already affordable matching copy; otherwise it substitutes an affordable owned identity at matching rarity when available. It preserves current prices, the unfamiliar item/rank, and subsequent event RNG.

| Measure | Existing offers | Affordable-copy candidate |
| --- | ---: | ---: |
| Affordable matching copy | 2,071 / 6,000 (34.5%) | 5,000 / 6,000 (83.3%) |
| Automated purchases | 4,189 / 6,000 (69.8%) | 5,000 / 6,000 (83.3%) |
| Immediate fusions | 224 | 447 |
| Total salvage spent | 56,712 | 68,766 |
| Affordable options overlooked | 0 | 0 |

The sixth budget holds only 10 salvage, below the 12-salvage minimum, so neither policy manufactures an affordable purchase there. The candidate's extra fusion rate comes with extra spending; it is not a free rarity increase. The same six inventories are reused across seeds, so these percentages are offer-access rates for those contexts, not estimates of the player population.

All **12 paired Full PhysX continuations** reached the fight-14 checkpoint at full integrity. Paired final wallets matched. In four pairs, the candidate changed which item the buyer selected; in these particular continuations neither branch immediately fused. Thus the continuation evidence covers changed purchases, while the broader fusion count comes from the event samples. It does not establish long-run balance for every new fusion.

The initial comparison exposed a buyer defect: it ranked all lots, then left if its favorite was unaffordable, overlooking a purchasable alternative. The corrected buyer ranks affordable Cargo lots first. Both variants were rerun with that same correction. Human selection, event terms, Auction behavior and the player reward pool are unchanged. Initial results and intentional cancellation records remain archived.

**Recommendation:** adopt the affordable-copy fallback, preserving all prices and the unfamiliar alternative. No blanket discount or rarity-odds change is justified by this evidence.

## Deadeye: control and defense already solve the pressure

Eighty Full PhysX encounters used four seeds (1741, 4319, 7013, 9091), Common/Rare kits, two encounters and five loadouts. Each candidate replaces exactly one ability or armor item at the same rarity; rifle, remaining gear, ultimate and sequence positions stay fixed. All 80 cleared.

Mean ending integrity:

| One-slot change | Common convoy | Common Dredger | Rare convoy | Rare Dredger |
| --- | ---: | ---: | ---: | ---: |
| Baseline | 38.8% | 40.7% | 86.8% | 70.1% |
| Tether → Gravity Well | 44.8% | 22.4% | 89.9% | 69.4% |
| Tether → Force Push | **92.3%** | **83.0%** | **99.2%** | **99.4%** |
| Breach Salvo → Counterguard | 80.5% | 83.5% | 96.5% | 95.2% |
| Ballistic Vest → Duelist Jacket | 42.2% | 36.2% | 92.4% | 65.9% |

Common Force Push reduced mean incoming damage from 186.5 to 26.6 in the convoy and 183.8 to 55.6 against Dredger. Common Counterguard reduced it to 61.5/61.6. Damage-source records point primarily to the melee escorts, not the champion alone. At seed 1741, the baseline took 9.6 directly from Dredger versus 150+ from the other attackers.

Force Push did not solve this by eliminating range waits: Common out-of-reach waits rose from 5.1 to 6.3 seconds in the convoy and 4.4 to 5.6 against Dredger. It reduced crowd pressure despite that tradeoff. Convoy closed-shield actor-seconds fell from 155.0 to 103.1; Counterguard instead survived better while that measure rose to 195.8. Actor-seconds sum across shield bearers and are not a single enemy's uptime percentage. These are two distinct answers: control spacing, or absorb pressure.

**Recommendation:** change only the Deadeye practice preset's first action from Vector Tether to Force Push. Keep rifle damage **42**, the remaining order and live item stats. Counterguard is a supported alternative for players who prefer to keep Tether, replacing Breach Salvo instead. Do not make the tested Duelist or Gravity Well swap the default. These four-seed fixed kits establish viable answers, not universal best-in-slot rankings or human win rates.

A final two-encounter pilot did not reproduce the exact earlier health values despite matching combat method bodies. That repeat is preserved in [pilot-confirmation.json](pilot-confirmation.json). We therefore ran another **20 Common encounters sequentially**, with no competing simulation jobs, at seeds 1741/4319. All cleared and both Force Push and Counterguard again substantially improved both encounters. Full PhysX trajectories are not bit-repeatable here; the recommendation rests on the consistent large improvement, not exact health predictions. The serial data is included separately in the summary.

## Pressure Tap with injured entries

Thirty-six Full PhysX continuations used the same six checkpoints, artificially reduced to 25% or 50% integrity, with three choices: leave, force an 8% failure, or force a 16% failure. The offered item and future event RNG were matched. All 36 cleared through fight 14.

| Starting integrity | Choice | Clears | Mean final integrity | Mean lowest integrity (points) |
| --- | --- | ---: | ---: | ---: |
| 25% | Leave | 6/6 | 100% | 70.5 |
| 25% | 8% failure | 6/6 | 100% | 47.9 |
| 25% | 16% failure | 6/6 | 99.1% | 24.7 |
| 50% | Leave | 6/6 | 100% | 140.7 |
| 50% | 8% failure | 6/6 | 100% | 120.1 |
| 50% | 16% failure | 6/6 | 100% | 97.2 |

The 25% Sever/4319 entry finished the 16% trial at 296.1/312 integrity; every other continuation finished full. Minimum values are absolute integrity because equipment can change maximum health during the continuation. Exact lethal-boundary checks blocked both costs without consuming the attempt.

**Recommendation: retain 8%.** The higher cost roughly halves the low-health cushion in the 25% entries, but changes no tested clears and leaves little lasting resource cost after recovery. These are mature builds drawn from fully unlocked pools, across two source seeds; they do not justify a global risk increase for weaker or fresh-player builds. This tests failed-event consequences, not natural 75%-success win rates.

## Reroll failure: retire an invalid survival assumption

On the previously installed v0.14 assembly, both strategies were repeated twice at seeds 1741 and 4319. Every run passed the same **973 mechanic assertions** and draft checks, with zero ordering or visible-spawn errors.

| Strategy | Seed 1741 | Seed 4319 |
| --- | --- | --- |
| Legacy fixed fallback | Lost twice during fight 3 | Cleared twice, 194.2 integrity |
| Existing projected Pinball chooser | Cleared twice, 183.0 integrity | Cleared twice, 260.8 integrity |

The legacy chooser exhausts its rerolls, then often chooses the first remaining card. At 1741 this leaves a Tether/Sling/Arc Bolt sequence with Pile Knuckles and fists; its later equipment selections do not create the necessary survival package. The projected chooser uses the same offered cards and reroll budget, while evaluating and equipping a coherent build. Its three Breaker copies have legal different rarities; they were obtained from the real draft, not injected.

This is evidence of a brittle survival expectation, not a reroll transaction or combat engine defect. `Validate Prototype.ps1` now selects the existing `-qaSmartReroll` strategy for that survival case, retaining all assertions. `-LegacyReroll` reproduces the original behavior. The dedicated repeated diagnostic preserves both losses as failures; it does not relabel them as passes. Earlier reports described this as a wave-two loss because `waves: 2` counts completed fights. Logs confirm death during fight 3.

The corrected final build passed **66/66 current core/variety scenarios**, including the full eight-wave fixture. Event mechanics passed 1,600 assertions, event economy 9,000, and Floodworks district mechanics 108. Final baseline confirmation passed its engine integrity checks; the subsequent 20-case serial comparison addressed the observed numerical variability. The two legacy reroll losses remain recorded separately, alongside their repeated passing projected counterparts.

## Provenance and limits

The fixed-kit matrix uses assembly `fbd7c18f333db19d275b3f485e7fa201f138c871d2b205b58140ec2925853515`. Corrected Cargo, injured Tap and current validation use `341489ea943d50524ce393c334aeaa698a14dcc297c424a24787d02e40dccd55`. Normalized comparison across 4,318 methods allows only the automated Cargo buyer and the corrected review harness to differ. All fixed-kit combat, player offers, event resolution and tuning methods match. The original reroll comparison uses the previously installed `c99b659f68806a057fd7f23a58a3fc94a7abaa822cb09aa14d3a54eab9dc3eff` assembly.

Initial Cargo outputs use the defective buyer. Initial Tap outputs have a skip control that consumes different future event RNG. Both were retained, their unfinished tails explicitly stopped, and all final economy/risk conclusions use the corrected cohorts. The final harness aligns the skip control's RNG draw with a failed tap and suppresses intermediate disk writes; it still restores the actual checkpoint and runs Full PhysX at 60 Hz. No player save was used or funded. UI and effects are unchanged, so this update does not claim a new visual playtest.

Build with Unity 6000.3.27f1 using `Build Windows.ps1`. See [SIMULATIONS.md](../../SIMULATIONS.md) for modes. Extract the six isolated checkpoints from [v0.14 evidence](../floodworks-district/evidence.zip) into their original `work-middle-checkpoints` location. Then run `python QA/floodworks-balance/run.py --mode <deadeye|cargo|tap|checks|regression|reroll> --out <fresh directory>`. `--workers` caps simultaneous processes; `--player` can select a verified immutable player. Do not rebuild while a runner can launch more players.

[Summary](summary.json), [assembly lineage](assembly-lineage.json), [original reroll results](reroll-summary.json), [raw evidence](evidence.zip), [file hashes](evidence-manifest.json) and [installation receipt](installation.json) preserve the work. `summarize.py` rebuilds the summary from corrected reports; initial data is explicitly excluded.

# Build reliability investigation — November 28, 2026

**Recommendation: do not ship automatic reward steering, and do not buff Flurry, swords or healing from these results.** The useful lead is that the Sever drafter undervalues a high-rarity sustain crossover. Rare Drain Brand rescued the actual failing checkpoint; changing Flurry to Breaker did not.

This branch adds opt-in research tools and archived evidence. It does not change ordinary rewards, item values, sequence order, the default draft policy, or the installed v0.11.1 game. The research entry point requires `-progressionReview -buildReliabilityReview` and an isolated save directory. The experimental offer method is never called by production `Roll()`.

## Reward access: 704 draft simulations, including matched controls

These are draft-only simulations, not played games. We used the production reward schedule, receive/equip/store/fusion rules, current Sever draft policy and seeded reward emphasis. They omit combat, deaths and events. Main comparisons use the same 128 seeds, 94000–94127, with the fully unlocked pool. An additional 64 cases cover fresh-pool and gun-policy controls. The final batch repeats the 128 baseline cases on the revised research assembly.

An experimental card is eligible only at checkpoint **8**, or **8 and 15**, in the existing mixed pick. The walker must already equip two distinct blade identities. The replacement is a missing blade action, gathering setup, or explicitly linked Sever payoff; it is not a guaranteed Blade Dancer. It replaces card 2 (array index 1), preserving its rarity/copy count, both other cards, unlock filter, and the route's ability/equipment emphasis. Checkpoint-three ultimates and weapon-discovery checkpoints 2/9/16 remain untouched. Candidate selection does not consume the reward RNG.

| Rule | Ever assembled Blade Dancer / 128 | Ended with chain / 128 | Cards replaced | Replaced the bot's previously preferred card |
|---|---:|---:|---:|---:|
| Current rewards | 13 | 10 | 0 | 0 |
| Replace at checkpoint 8 | 12 | 10 | 81 | 23 |
| Replace at checkpoints 8 and 15 | 13 | 10 | 165 | 36 |
| 8/15, preserving existing blade-compatible cards | 14 | 11 | 133 | 28 |

The last rule offered the rig in 44/128 drafts, versus 43/128 normally, and claimed it in 20 versus 18. Its extra working chain is a **one-seed difference**, not strong evidence of improved reliability. It still removed four Drain Brand and four Counterguard opportunities. Those are meaningful crossovers, even though they are not blade-themed.

The first two rules sometimes replaced already useful blade cards, including the rig itself. Their failures are retained. The guarded follow-up corrects that specific flaw, but still yields too little benefit to justify losing general support choices. Its candidate had lower estimated immediate gain than the displaced offer in 27/133 replacements. This opportunity-cost metric is the bot's heuristic, not a human preference or measured win rate.

Fresh-pool controls never received a locked rig. The gun policy triggered six replacements in 16 experimental drafts when its actual equipment included blades; one temporarily assembled the chain. This illustrates why a policy label is not evidence of the build actually played, and why automatic theme steering can affect crossover builds.

**Decision:** retain current offer rules, rarity odds and reward counts. Do not add a guaranteed rig or a fourth reward. Any later access proposal should preserve sustain/control alternatives and demonstrate a larger benefit before becoming a player-facing rule.

## Exact failing checkpoint: 27 Full PhysX replays

We archived the isolated v0.11.1 seed-4319, unlocked Sever checkpoint immediately after encounter five. Every replay restores that same graph: RNG states, actors/corpses, positions, inventory, history, current health and itinerary. No real player profile was read or altered.

Starting state: **91.27 / 300 integrity**, Common Siphon Blade plus starter fists, Rare Focused Arc Bolt, Common Reaping Cut, Uncommon Petal Flurry, Common Guillotine Array and Recoil Rig; no armor. The unchanged control died 27.22 seconds into encounter six. A repeated control produced the same damage/healing result. The effective seeded encounter is Volatile Breach; the initial raw report's `route: Standard` describes the optional route override, not the itinerary. The later report records `RegionalRoute` directly.

### Ability, weapon and order isolation

The first 16 cases compare Flurry versus **Uncommon** Breaker, Siphon/fist versus paired starter fists, current order versus the focal ability first, and saved health versus full health. Matching Breaker's rarity isolates the item rather than reproducing the Common Breaker originally offered. Moving the ability first preserves the other actions' relative order and fist adjacency; it does not silently split the paired fists. Full-health cases are diagnostic controls, not a proposed heal.

- All **8 saved-health configurations died**. Neither a Breaker swap, fists swap nor reordering was sufficient at that point.
- All **8 full-health configurations reached the checkpoint**, ending at 190.9–210.0 integrity.
- The repeated baseline also died. There were no sequence-order, actor-accounting or visible-spawn errors.

This supports accumulated attrition as a major factor in this loss. It does not prove that the initial choices were interchangeable: these interventions occur at checkpoint five, after the preceding damage has already happened.

### Sustain alternatives that were actually offered

The original opening offered **Rare Drain Brand** against Common Reaping Cut. Checkpoint three offered **Common Harvest** against Common Guillotine Array. Ten additional replays test these choices at checkpoint five, with paired saved/full-health controls. For fairness across the ultimate swap, every case in this group starts its ultimate on a full cooldown. Therefore this group's baseline differs slightly from the snapshot's remaining timer.

| Intervention | From 91.27 HP | From full 300 HP |
|---|---:|---:|
| Current kit, normalized ultimate timer | Died | 198.1 HP |
| Common Harvest instead of Guillotine | Died | 217.9 HP |
| Move Common Reaping Cut first | Died | 177.9 HP |
| Common Drain Brand instead of Reaping, placed first | Died | 198.9 HP |
| **Rare Drain Brand instead of Reaping, placed first** | **Cleared: 30.8 HP** | **226.4 HP** |

The successful saved-health Drain Brand case took 157.1 damage and healed 96.6. The normalized original case died after taking 123.1 and healing 31.8. Reaping-first and Common-Drain-first controls separate simple order changes from the stronger offered sustain option. Harvest improved the full-health result but did not rescue the low-health state alone.

Rare Drain Brand combines a different effect and higher rarity; this is not proof that the Common item needs a buff. It demonstrates a useful offered crossover the themed drafter declined. It also does not simulate how taking Drain Brand at the start would have changed the first five encounters, later offers and other choices.

**Next recommendation:** improve and compare the simulator's valuation of available sustain/control across archetypes, specifically Rare Drain Brand versus Common Reaping Cut in this opening. Preserve a blade identity without requiring every choice to be a blade. Then replay the first six encounters across several seeds; do not change player damage, healing caps, rarity scaling or early-wave pressure on the basis of this one checkpoint.

## Verification and reproduction

- Initial matrix: 448 draft simulations and 17 combat replays, all valid execution outcomes.
- Guarded follow-up: 256 drafts and 10 sustain replays, all valid execution outcomes.
- 2,161 offer-invariant assertions passed in each batch: eligibility, rarity/copy preservation, distinct identities, unlock filter, emphasis, untouched protected checkpoints and RNG neutrality.
- The normal regression passed 14 of 15 core fixtures plus all 151 progression assertions. All core fixtures passed their 973 mechanics assertions. The known scripted reroll-1741 loss in encounter three remains a failed survival result; its draft/model/manual checks, order, spawn visibility and kill attribution passed. The runner exits nonzero and preserves that failure in `regression.json.gz`.
- All 128 repeated baseline draft records are identical between the initial and guarded research assemblies, including offers, choices, ending loadouts and chain outcomes.
- No UI, art, player save or installed executable changed. Native visual testing is unnecessary for these opt-in headless research paths.

Initial research assembly: `ebdcf4d28652b73a4a804c2cc4bf6ff8dcc150c772c905bec9dc61505a23bd8c`.
Guarded/sustain assembly: `a1dd74d1a53865c8b6d6e047d5982c592d3a662ebb0a7aa424fb2ccf42c42d9a`.
Each matrix includes its own baseline. Raw outcomes, opportunity costs, exact kits and fixture checksum are retained in the compressed reports and `summary.json`.

After building staging, run:

```
python -X utf8 QA/build-reliability/run.py --pilot --out <fresh-path>
python -X utf8 QA/build-reliability/run.py --out <fresh-path>
python -X utf8 QA/build-reliability/run.py --guarded-only --out <fresh-path>
```

The runner restores only the included synthetic checkpoint into each worker's isolated profile. Four hidden workers execute explicit experiments; losses are valid outcomes, engine errors are not. `validate.py` runs the existing fifteen core fixtures and progression checks. `analyze.py` aggregates the conventional local `comparisons`, `guarded` and `regression` directories.

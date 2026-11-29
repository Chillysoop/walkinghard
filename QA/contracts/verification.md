# v0.12 — optional contracts and Ricochet Core follow-up

## Scope

Rush Hour, Heavy Freight and Live Cargo are optional modifiers for the existing 21-encounter journey. The main-menu selector explains each rule and displays its own best score and deepest cleared encounter. Retry, checkpoint resume and combat/checkpoint headings retain the selected contract. Ordinary journeys remain available.

Rewards, unlock costs, frozen reward pools, the checkpoint-three ultimate draft, ordered actions and normal boss rules are preserved. The contracts use existing hidden entrances and enemy effects. The normal Ricochet Core definition remains **8 Common next-contact damage**. The 10-point candidate is confined to `-coreBalance` and restored before that diagnostic exits.

## Ricochet Core candidate

48 Full PhysX encounters: 8 versus 10 base bonus; Common, Rare and Legendary; seeds 1741 and 4319. The fixed hammer kit includes Gravity Well, Mass Driver, Breaker, Impact Lens, Bulwark Plate, Counterweight Greaves and Freight Train, with every equipped item at matching rarity. No augments. All other Core parameters are unchanged.

Contexts are Broken Convoy starting at 35% integrity, Split Procession at 50%, the second district boss and the final boss. All 48 reached their checkpoint or defeated the boss with valid accounting, hidden creation, correct action order and bounded hops. Timed checkpoints may carry living enemies.

At Common, the 10-point candidate changed remaining integrity by **−28.2 / +19.9** in the two Convoy seeds and **+11.0 / +31.7** against the final boss. Those final-boss clears took **4.9 / 6.3 seconds longer**. The second district boss was also slightly slower. Rare final-boss health moved **−6.7 / −2.1**, despite faster clears. Legendary health largely hit a ceiling. Landed bonus contacts and effective damage can decrease when altered kill timing changes subsequent targets and physical collisions.

**Recommendation: retain 8.** The candidate has no consistent survival or clear-time advantage in this sample, and no failed baseline was rescued. Keep reach, lifetime, collision budgets and competing rigs unchanged. These are two seeds, not a win-rate estimate. Parallel Full PhysX runs can differ in marginal outcomes; these deltas do not justify adopting the candidate. No combat tuning is changed.

## Contract comparisons

144 Full PhysX encounters: standard plus all three contracts, two seeds, Common/Rare equipment, three fixed kits and all three authored formations. Pinball uses the hammer/Core kit; Samurai uses paired Windcutter Katanas, Crescent Draw, Petal Flurry and Blade Dancer; the ranged kit uses the rifle, Tether, Suppressive Volley, Breach Salvo, Vent Greaves and Rangefinder. Full definitions are in `ContractReview.cs`.

All 144 reached their timed checkpoint with no sequence-order errors, visible creation or body-accounting errors. Mean arrivals were **46.3 standard, 46.7 Rush Hour, 30.3 Heavy Freight and 46.3 Live Cargo**. Heavy Freight raised the mean heavy count from **9.7 to 14.3**. Live Cargo added about **11 carriers**, with **2.7 Common / 6.2 Rare** detonations per encounter. Surviving enemies carry forward in ordinary play; a timed checkpoint is not a clean-room clear.

Mean remaining-integrity difference against the same standard seed/kit/formation, Common equipment, six pairs per cell:

| Kit | Rush Hour | Heavy Freight | Live Cargo |
| --- | ---: | ---: | ---: |
| Pinball | +1.0 | −13.0 | +3.5 |
| Samurai | +0.4 | −1.9 | 0.0 |
| Ranged | −2.0 | +32.2 | +4.3 |

Heavy Freight benefits the ranged kit and pressures Common Pinball differently; it is not a universal difficulty increase. Rare results are mostly near the health ceiling. **Recommendation: keep these initial contract rules and separate records; do not add enemy health/damage buffs or reward multipliers from this sample.** Contract-wide averages would hide the build differences. Revisit difficulty only if broader ordinary-loot journeys show one contract becoming an obvious default.

The machine-readable [comparison summary](comparison-summary.json) contains every paired delta, and the raw reports retain counts, waits and final health. Native visual review and ordinary journeys supplement this encounter matrix.

## Ordinary-loot journeys

Eight ordinary-loot full journeys completed all 21 encounters: seed 1741, fully unlocked pool, adaptive pinball and gun draft policies, standard plus each contract. Every run passed ordering, hidden-spawn, body/kill identity and reward-count checks. Remaining integrity:

| Journey | Pinball policy | Gun policy |
| --- | ---: | ---: |
| Standard | 340.0 | 314.9 |
| Rush Hour | 277.3 | 320.0 |
| Heavy Freight | 299.5 | 316.8 |
| Live Cargo | 334.9 | 317.9 |

These are compatibility samples, not eight independent seeds or pure archetype builds. All final sequences included Gravity Well, Drain Brand and Breaker. Pinball drafts finished with a Legendary hammer in standard and Epic hammers in the contracts; gun drafts finished with a Rare Dead Letter Pistol and Epic Scattergun. Reward choices and later offers can diverge with health, ownership and survival. Do not attribute their final-health differences solely to encounter difficulty. Actual drafts and equipment are in [journey summary](journey-summary.json).

## Reroll / seed 1741

The previously installed v0.11.3 player was retested in two isolated profiles. The scripted draft lost at zero health; the legal projected drafter completed with **183 health**. Both passed **973 production-effect assertions**, ordering and hidden-spawn checks. Assembly: `629a9365b841b1cc479b99721f3d28addec8f839595ded0942c3a3bfcca72f5a`.

The losing script builds Pile Knuckles/fists with Common Tether, Common Sling and Rare Arc Bolt. It passes useful early direct damage and defense. The projected drafter starts from the same first set of offers and legal reroll limit, then makes different ownership-dependent later drafts; it finishes with Breaker-heavy actions. This reproduces the prior draft-policy diagnosis. **No enemy nerf, player health buff or reroll reward exception is recommended.** The known negative scripted fixture remains visible in regression results.

See [reroll results](reroll-summary.json). These tests did not alter the player's profile.

## Save and presentation verification

Final contract review passed **52 model assertions / 85 rendered assertions**. It covers old saves without the contract field, exact contract phase/pool/offer restoration, retry and ordinary-start behavior, cross-version score separation, corrupt-score backup recovery, idempotent records, and preserving results when a score cannot be saved. Native mouse handlers and text measurements passed at 720p, 1080p and ultrawide. Menu, contract cards, combat label, checkpoint header and results were visually inspected; selected [captures](captures) are retained.

Native tutorial review passed **2,092 assertions** and native workbench review passed **2,564**. Headless formation checks passed **829**; constellation checks passed **2,705**, progression checks **163**. The full 50-scenario variety suite and eight-wave full-variety fixture passed. Core regression is **14/15**, with only the known scripted reroll survival loss above. See [acceptance](acceptance.json).

The tutorial text audit exposed pre-existing overflow in the Static Shroud and Blade Dancer compact descriptions. Both were shortened, and the Ricochet Core compact description was shortened for the same width constraint. Detailed rules and all gameplay values are unchanged. The successful audit checks every item at every rarity plus supported augmented summaries.

## Initial failures and provenance

The first contract and formation save checks rejected an empty nested contract record. Unity serializes a null nested object as an empty object; the loader now normalizes only that exact empty sentinel before validating schema and contract identity. The second run passed both suites and the tutorial checks. Initial failed reports are retained.

All test profiles are isolated under the ignored `work-*` directories. Reproducible runners, curated reports and captures are kept here; raw reports and logs are archived in `evidence.zip`. No real Office currency, unlocks or checkpoint were funded or overwritten.


The controlled matrix, eight journeys and broad regression used assembly `1f651b69fe17de41ec28432ec633c3aa6fb511afb775c2c37fab1dc1f78d406b`. Final native acceptance used `642e3d94a8db5c2f36419f6e065e403eae6fa06323d01f4e1b75f8d09ff059af`. [Normalized IL comparison](assembly-equivalence.json) covers 3,907 methods. The six changed named methods concern compact copy, results UI, score-save exit protection and contract tests; added/removed compiler helpers belong only to those tests. Combat, draft, spawn and reward methods are unchanged. Final contract and native tests cover the changed exit paths and text.

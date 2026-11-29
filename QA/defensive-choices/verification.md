# v0.11.2 — defensive choices and crossover clarity

The existing item comparison now puts distinct setup/payoff hints ahead of the long rules text. Drain Brand and Siphon Blade identify equipped damage partners; Reclaimer explains healing and its low-health bonus. Barrier/control links use the same prominent position. Explicit destination previews read the resulting equipment, excluding replaced partners. These hints use a separate presentation method: reward curation still calls the unchanged original synergy lookup.

The automated drafter now adds bounded sustain, barrier and control estimates to its existing damage, rarity and archetype valuation. Estimates use the equipped kit, mark strength/duration, shared per-action healing cap, paired/locked action timing and compatible passive triggers. Duplicate marks do not add rates. Coverage, overkill and defensive utilization are discounted; stacking gets diminishing returns. This is a heuristic, not an exact combat model. It does not anticipate all enemy movement, target survival, future offers or augments.

No item stats, rarity odds, reward counts, healing caps, enemy pressure, unlock gates or player sequence rules changed. No real player profile was used for tests. Human Pinball's proposed new capstone is a subsequent content update, not part of this release.

## Matched early-run comparisons

Final assembly: `f35be0f6a7362071ab38554165259a4930a3f5d4ca611450c8470faa8b623551`.

The main batch ran **56 Full PhysX journeys through encounter six**, comprising 28 old/new pairs. Eight seeds (`1741`, `4319`, `83100`–`83105`) cover Sever, gun and pinball preferences with all patterns unlocked. Four seeds also cover fresh-pool Sever. Both variants use the same binary, starting seed/pool, normal health, automatic decisions and current encounter/reward rules. `-originalDefenseDraft` disables only the new defensive valuation. Four hidden workers finished the main batch in 422.7 seconds.

The runner stops at the checkpoint after six completed encounters, before taking that checkpoint's rewards. These are early-run results, not full-journey win rates. Choices can change later reward eligibility, augments and event decisions. A clear may carry ordinary survivors under existing rules.

| Preference / pool | Old clears | New clears | Old mean ending HP | New mean ending HP |
|---|---:|---:|---:|---:|
| Sever / fresh | 4/4 | 4/4 | 200.6 | 255.1 |
| Sever / unlocked | 5/8 | 5/8 | 95.9 | 141.2 |
| Gun / unlocked | 6/8 | 6/8 | 115.0 | 163.0 |
| Pinball / unlocked | 7/8 | 8/8 | 155.6 | 219.7 |
| **Total** | **22/28** | **23/28** | | |

Mean HP includes deaths as zero and can reflect gear changing maximum health. This small sample does not establish a population survival improvement. Some matched finishes worsened: unlocked gun `83104` ended at 47.4 rather than 76.2, and pinball `83102` at 149.6 rather than 188.0.

### Actual builds and the extra clear

The additional clear (`83104`, pinball preference) was a **pivot into Siphon Blades**. The old drafter moved into a Common Impact Hammer and died in encounter five. The new drafter selected an Uncommon Siphon Blade, then a two-copy Rare offer, and ended with two Rare blades plus Steel Jab, Arc Bolt, Breach Salvo, Epic Last Bastion and an Uncommon Tactician Visor. It finished six encounters at 270.8 HP. A separate serial old/new confirmation reproduced the death/clear and the same final HP. This is useful adaptation, not evidence that the pinball archetype itself became stronger.

At the end of the eight unlocked cases, actual sword ownership stayed **7/8** for both Sever variants. Gun ownership fell **6/8 → 4/8** under the gun preference. The launcher-family count fell **3/8 → 2/8** under pinball. These are adaptive preferences; their labels must not be used as proof of the assembled archetype. All seven equal-rarity catalog preference checks still pass, including distinct kits, a sword for Sever, a gun for gun, a launcher for pinball and a drain source for Siphon. For weapon-specific comparisons, continue using committed-weapon fixtures and inspect actual equipment.

### Marginal sword seed and execution variation

The first pilot assembly (`0c531489786504d7231829254eebe201cc82963a6c14b7614f7f60d9057dfbd0`) retained the old loss for unlocked Sever `4319`. The revised drafter took the originally available Rare Drain Brand instead of Common Reaping Cut and reached checkpoint five with **147.12 HP instead of 91.27**, but still died in encounter six. Different choices also produced different augment offers; this was not the earlier checkpoint-only intervention.

In the final four-worker matrix, both variants of this seed narrowly cleared (10.13 and 32.77 HP). We therefore repeated it **three times per variant, serially, on the same final binary**. Every old repeat died at 271.78 simulated seconds with 204 kills; every new repeat died at 286.42 seconds with 220 kills. Checkpoint-five HP was consistently 91.27 versus 147.12. These serial repeats reproduced the pilot outcomes.

This reveals execution-sensitive divergence in the full physics journey; its cause was not isolated here. Do not call the seed fully deterministic across execution conditions or use the narrow parallel clear as proof of rescue. Both the initial losses and later clears are retained. The separate serial pivot confirmation remains a much larger, reproduced effect. Total final-binary early runs: **64** (56 main + 6 marginal-seed repeats + 2 pivot confirmations), plus the two initial pilot runs.

## Recommendations

- Keep the clearer hints and the bounded defensive evaluator. It discovers useful offered crossovers and improves the early-health examples while preserving the Sever weapon identity in this sample.
- **No combat buffs, healing nerfs, reward steering or early-wave nerfs from these results.** The sample is small, adaptive builds differ, and the marginal physics outcome varies with execution conditions.
- Before further weapon/archetype balance claims, use actual equipped-family cohorts or committed-weapon controls and serial confirmations of marginal findings. Investigate the full-journey execution divergence separately.
- The next playable content slice remains the proposed Human Pinball capstone, with a concrete bounded collision payoff to review before implementing new combat behavior.

## Verification

Native `-loadoutReview` passed **2,541 assertions**, covering projections, fusion, exact destinations, input handlers, pairing, resizing, comparison overlap and the new defensive hints at 720p, 1080p and ultrawide. The 101-definition presentation review also passed. Inspected the archived Drain Brand, Reclaimer and Counterguard comparisons, plus legacy rarity-mismatch and combat captures. Hints are visible near the top; longer effects remain scrollable, and rarity borders/drop guidance retain their existing roles.

The final regression passed **14/15 core survival fixtures**, all **163 progression assertions** and all **520 loadout model checks**. Every core case passed its 973 mechanics assertions. The known scripted `reroll-1741` death during encounter three remains a failed survival result; draft/model/manual checks, sequence order, spawn visibility and kill attribution passed. The runner exits nonzero and preserves it in `work-core.json.gz`; it is not relabeled as success. Installation provenance is recorded separately in `delivery.json`.

## Reproduction

```
python -X utf8 QA/defensive-choices/run.py --mode pilot --out <fresh directory>
python -X utf8 QA/defensive-choices/run.py --mode matrix --out <fresh directory>
python -X utf8 QA/defensive-choices/run.py --mode confirm --out <fresh directory>
python -X utf8 QA/defensive-choices/run.py --mode pivot --out <fresh directory>
python -X utf8 QA/defensive-choices/run.py --mode core --out <fresh directory>
```

`confirm` and `pivot` use one worker. Keep the staging assembly immutable while any runner can still launch a player. The compressed `work-*.json.gz` files preserve choices, kits, contribution counters, failures and exact assembly hashes; working profiles/logs remain ignored. `analyze.py` archives and summarizes specified batch directories without deleting initial evidence.

# v0.11.1 — Blade sequence clarity and build investigation

November 28, 2026. Implements the approved checkpoint preview, simulation drafter improvements, matched Samurai boss comparisons and reroll-1741 investigation. No weapon, ability, gear, enemy, rarity or reward-odds balance changes were applied. Human Pinball's next capstone and challenge contracts remain future proposals.

## Playable change

With Blade Dancer equipped, the existing five-slot checkpoint bar shows **1/3, 2/3, SLASH, RESET and PAIRED/LOCKED**. Neutral white markers identify contributing actions without taking over rarity borders. The forecast explicitly assumes landed hits and shows the first pass. A later-lap payoff is identified; empty slots and the ultimate do not break the chain. Matching paired swords and locked two-handed attacks count once.

Selecting or dragging an item over an exact destination previews the resulting sequence in the existing comparison panel. It uses detached production receive/move/fusion rules; hovering never changes the live build, RNG, ranks or saved data. There is no additional required panel or confirmation.

The simulation-only Sever policy now recognizes all blade identities, total multi-hit damage, bounded katana crescents and attainable rig cadence. It considers grouping blades or separating one-handed swords around a cutting ability, while retaining pairing when estimated throughput is better. These are heuristics for themed simulation strategies, not player damage formulas or recommendations. `-originalBladeDraft` preserves the preceding projected policy for same-binary comparison.

## 72 matched boss fights

Four weapon layouts × two seeds (1741/4319) × Common/Rare/Legendary × all three district bosses. Every kit has Gravity Well, Crescent Draw, Petal Flurry, Surveyor, Duelist, Recovery Treads, Blade Dancer and Thousand Cuts at the same rarity. No augments, normal starting health, full initial ultimate cooldown, actual approaches and reinforcements, Full PhysX. Only weapons and the paired/separated sequence differ.

**72/72 defeated the boss; no timeout, sequence-order error or visible spawn.** Each table entry averages six fights.

| Layout | Common seconds / damage taken | Rare seconds / damage taken | Legendary seconds / damage taken |
|---|---:|---:|---:|
| Paired katanas | 48.1 / 39.7 | 34.2 / 16.5 | 24.7 / 6.7 |
| Separated katanas | 51.4 / 43.5 | 37.9 / 19.6 | 26.3 / 6.5 |
| Greatsword | 46.5 / 37.1 | 34.2 / 15.9 | 25.9 / 6.4 |
| Paired Edge Swords | 48.0 / 45.2 | 33.2 / 16.8 | 24.0 / 7.1 |

Mean out-of-reach waiting is **9.3–10.4 seconds** across groups; arrival and obstruction waits are zero in these boss fixtures. This includes the visible boss approach. It is not a Samurai-specific waiting regression. Rig damage is nonzero in every group. Damage dealt, rig damage and separate wait reasons are in `summary.json`; longer fights can admit more reinforcements, so total damage dealt is not boss DPS.

**Recommendation: keep current sword damage, range, the three-action rig trigger and paired/locked counting.** Separating katanas costs 1.6–3.7 seconds versus pairing in these samples, consistent with adding a turn. There is no basis here for compensating with a global sword buff or changing sequence rules. These strong fixed support kits and two seeds do not establish natural-run win rates or isolated rig/ultimate strength.

## Ordinary loot: eight complete simulations, including losses

Same seed/pool under old versus new projected policy, with production combat and no supplied items. A loss is a valid result, not a passing victory. Earlier choices can change later eligible offers; this is a paired-seed policy comparison, not an identical-offer replay after the first divergent choice.

| Pool / seed | Old policy | New policy |
|---|---|---|
| Fresh / 1741 | Cleared 21; 340 HP; fists, two Breakers, Reaping Cut | Cleared 21; 130 HP; paired Edge Swords, Breaker, two Reaping Cuts |
| Legacy / 1741 | Cleared 21; 280 HP; wraps/fist, two Breakers, Reaping Cut | Cleared 21; 315 HP; paired Epic Siphon Blades, two Breakers, Reaping Cut |
| Unlocked / 1741 | Cleared 21; 320 HP; fists, Gravity, Breaker, Arc Bolt | Cleared 21; 328 HP; katana/Edge pair, Gravity, Breaker, Reaping Cut |
| Unlocked / 4319 | Died at 19; eventually paired pistols | Died at 6; Siphon/fist, Arc Bolt, Reaping Cut, Petal Flurry |

The new unlocked-1741 katana dealt 6,981 damage. The losing unlocked-4319 Flurry dealt 2,328; its effect worked, but that does not prove its selection was safe. At the first checkpoint the new policy chose Flurry over Breaker and a Siphon Blade, losing the old policy's stagger-heavy sequence. Multiple decisions differ, so the loss cannot be assigned to Flurry alone. Both policies lacked early armor. No ordinary journey assembled Blade Dancer; only unlocked-1741 saw the rig.

**Recommendation: next isolate Flurry versus Breaker and sword-versus-fist choices on seed 4319, retaining identical other items, before changing either ability.** The policy is better at representing swords, not universally better at survival. Keep this losing seed as a regression specimen. Do not infer a need to weaken every early wave.

## Fast access audit: 128 drafts, not 128 games

64 matched seeds per policy, unlocked pool, Sever preference, actual acquisition/placement/fusion and the journey reward schedule. No combat, events, death, or survival constraint; fixed seeded reward emphasis. Completed in 51 seconds with two hidden workers. This audits access/assembly, not balance.

| Measure | Old / 64 | New / 64 |
|---|---:|---:|
| Ended with at least one of the five Samurai items equipped | 31 | 53 |
| Offered Blade Dancer at least once | 14 | 21 |
| Claimed Blade Dancer | 8 | 8 |
| Ever assembled a working Blade Dancer chain | 0 | 5 |
| Ended with a working chain | 0 | 3 |

The offer-count difference comes from choices changing the eligible pool; odds were not edited. The new policy uses the content more plausibly, but a full rig build remains uncommon.

**Next proposal, not applied:** test replacing one card in a late existing mixed draft with a compatible setup/payoff candidate when the player already owns a blade build. Keep the number of rewards, rarity roll and checkpoint-three ultimate unchanged. Review the exact eligibility and off-build opportunity cost before implementing; the current data does not justify guaranteed rig drops or general rarity increases.

## Reroll-1741 diagnosis

The original smoke script again dies in wave 3 after ending waves 1/2 at **171.2 / 110.4 HP**. It takes Common Vector Tether instead of an offered Uncommon Steel Jab, then Vector Sling instead of Counterguard, and later passes over a Rare greatsword. It has Pile Knuckles/fists, Tether, Sling and Rare Arc Bolt at death. All 973 mechanic assertions and draft/model/manual/order/visibility checks pass; survival fails.

The opt-in projected Pinball diagnostic uses the same seed and exhausts the same reroll budgets, but chooses and arranges legal rewards. It opens with Uncommon Steel Jab and Common Breaker, later takes Rare Reaping Cut, and clears the three-wave fixture with **172.7 HP**, having ended waves 1/2 at **276.8 / 248.0 HP**. The first offered set is identical; subsequent owned-item filtering changes some offers. No gear, health or combat buff is injected.

This demonstrates an available successful draft path. It supports improving the smoke strategy/clarity rather than a global early-wave nerf, but is not an exhaustive proof that every offered combination is viable. The original losing fixture and nonzero result are retained, not rewritten to make the suite green.

## Validation and provenance

Final assembly: `432125d9c46e44ddff35ccadb81d5c492715fcf19438317398c60e03a99e34ef`.

- 2,547 constellation assertions, including direct production-contact/turn-completion checks against forecasted first slashes across repeat boundaries.
- 508 detached workbench checks; 2,493 native workbench assertions with real mouse drag/drop and text metrics. Inspected blocked, proposed and completed chains at 720p, 1080p and ultrawide. The normal checkpoint geometry and rarity borders remain intact.
- 151 progression/save checks passed. All 50 variety scenarios and the full-variety run passed. Core results are 14/15, with 973 production-mechanic assertions passing in every case. The complete final batch is **68/69 successful jobs** and exits nonzero for the original scripted reroll survival loss. Results are retained in `final-regression.json.gz`; this is not an entirely green suite.
- Draft audit uses the final assembly. Boss/policy/reroll comparisons use `aabb76a162cbbee73c1024566afb817e1f41aad092c23de6eb0aebd17672a216`. Subsequent changes only added later-lap preview wording, native/production forecast checks and draft-audit telemetry; combat values, effects and the compared drafting policy were unchanged.

Initial checks rejected a test assumption that separating swords must always be better when it unlocks a rig payoff. That assumption was incorrect: paired throughput can legitimately win. The corrected checks verify actual payoff value and valid sequencing without forcing an inferior rearrangement. Both original failure logs are retained in `initial-failures.txt`.

Reproduce with `run-comparisons.py --out <fresh>` for the boss/journey/reroll matrix, `--audit-only` for the 128-draft audit, and `--checks-only` for forecast/policy checks. All profiles are isolated. No real Office unlocks, Sparks or saved journey were modified.

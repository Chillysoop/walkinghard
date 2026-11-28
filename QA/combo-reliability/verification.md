# v0.9.5 — Combo reliability

November 28, 2026. Applied the two approved v0.9.4 recommendations after matched tests. Reward odds, item ownership, unlock costs, sequence order and actual stun durations are unchanged.

## Implemented rules

- **Static Shroud:** Common barrier 6 → 8. Common through Legendary capacities are 8 / 9.2 / 10.4 / 11.6 / 12.8. A loop must successfully mark a nearby living target. Duration remains three seconds; refresh does not stack, and all barriers share the existing 90-point cap.
- **Breach Salvo:** still 28 base damage and +50% against an actively staggered target. It now also qualifies for 1.5 combat seconds from a confirmed stagger application, even after that stun ends. The timer refreshes rather than accumulates. A displacement-only effect does not qualify, and Salvo cannot prime its own initial hit. Other stagger consumers retain their existing rules.
- Updated reward, sequence, detail and synergy text. Added actual bonus-target diagnostics, including recent-stagger-only targets.
- Checkpoint schema 14 preserves each enemy's recent-stagger deadline. Earlier checkpoints default that new field to zero. Current-format missing fields and invalid deadlines are rejected before replacing live state.

## Controlled comparisons

The same tested executable ran the previous rules through [baseline.json](baseline.json), then the authored candidate with no override. Both sides used identical kits, rarity, sequence, seeds and worker assignments. The fixtures use eight waves, no additional loot, base health 280 plus actual equipment stats, and the normal checkpoint-three ultimate gate. They measure assembled kits; their clear rates are not human journey win rates.

**268 valid runs:** 128 Fast per side and six Full PhysX per side. No invalid, missing, duplicate or timed-out cases. The 96 overlapping old-rule Fast cases reproduce v0.9.4 gameplay outcomes exactly; see [baseline determinism](baseline-determinism.json). Full PhysX results use this paired cohort, not an assumption of byte-identical results across differently scheduled older batches.

| Comparison | Before → after | Interpretation |
| --- | --- | --- |
| Fast Rare Storm, normal order, eight seeds | 4.88 → 5.38 mean waves cleared; 0/8 clears both | Better survival, still weak in this fixed-kit test. |
| Fast Rare Ballistics, normal order, eight seeds | 5.75 → 6.38 waves; bonus targets 0/692 → 395/767 | The stagger interaction now survives the intervening weapon actions. |
| Fast Rare Ballistics, Volley next to Salvo | 0/8 → 1/8 clears; 5.88 → 6.50 waves | Preserves useful sequence differences. |
| Full Rare Storm, two seeds | 0/2 → 1/2 clears | Direction supports the barrier increase; too few seeds to claim broad balance. |
| Full Rare Ballistics, two seeds | 2/2 clears both; mean final health 53.9 → 136.7 | Better payoff reliability without changing base damage. |
| Full Common Storm / Ballistics, one seed each | Still defeated after four / three cleared waves | These modest changes do not solve all low-rarity weaknesses. |

The Grounding armor control is unchanged. The Common Tether-first Storm order falls slightly from 2.12 to 2.00 mean waves, so the buff is not a universal outcome improvement. Legendary kits already clear all four tested seeds. Mixed Impact gains one Rare clear; mixed Sever retains all Rare/Legendary clears with small health differences. There is no demonstrated new runaway mixed build in this sample, but its size cannot rule one out.

**Decision:** retain both approved changes. Do not raise further numbers or alter loot odds from this evidence. Storm remains a candidate for a later encounter-by-encounter investigation.

[All grouped outcomes](engine-summary.md) · [machine-readable summary](summary.json) · [268 raw samples](engine-results.jsonl.gz) · [Fast cases](fast-cases.json) · [Full cases](full-cases.json). `analyze.py` rebuilds the summaries from the local simulation output folders.

## Verification

- Windows Unity build succeeded. Tested Assembly-CSharp SHA-256: `14730e94810d377a225c8d8afbc3a85a7d7a9661c841f6e4cacff5c812c19846`.
- **66/66 regressions passed:** 15 core, 50 build-variety and one full-physics case, each with 962 mechanics assertions. [Manifest](regression.json).
- Added 33 mechanics assertions covering all rarities, target-specific deadlines, exact expiry, actual damage, refresh, long stun, displacement, dead targets and graph migration.
- **140 progression/save checks passed**, including a real checkpoint round trip with recent eligibility, schema-13 migration without invented history, and rejection of a negative deadline before replacing state. The logged `Invalid recent-stagger time` is an intentional rejection probe. [Checks](progression-checks.txt).
- Constellation review passed **1,984 headless** and **2,037 native** assertions. [Headless](constellation-headless.json) · [native](constellation-native.json).
- Native branch presentation completed successfully. Inspected Salvo/Shroud checkpoint captures at 1280, 1920 and 2560 widths, including the new timing description, concise reward/sequence lines and scrollable details. Inspected an actual Rare Shroud barrier in combat. [Salvo](salvo-checkpoint-1280.png) · [Shroud](shroud-checkpoint-1280.png) · [combat](shroud-combat.png).
- Three ordinary Full PhysX journeys, isolated fresh/legacy/unlocked pools, seed 1741, all finished with valid results and no engine errors. Fresh died on encounter six with a rifle/Drain Brand/Breaker/Reaping Cut build. Legacy completed 21 with fists and Breakers; unlocked completed 21 with Siphon Blades, Steel Jab, Breaker and Counterguard. These are workflow checks, not three Storm runs: the projected drafter's Storm preference did not assemble a Storm kit. [Summary](journey-summary.json) · [full drafts and results](journey-results.json.gz).
- No real player profile was funded or rewritten by these tests. No compiled-code edits followed the tested build. Installation provenance is recorded in `delivery.json` after copying that exact assembly through the normal launcher installer.

The larger content roadmap in [EXPANSION_DESIGN.md](../../EXPANSION_DESIGN.md) is a proposal. No additional encounters, capstones, contracts or alternate district are included in this build.

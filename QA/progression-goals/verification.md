# v0.9.4 — Progression goals, discovery and build diagnostics

## Player-visible changes

- Pin an astral-chart node without spending currency. Its entire prerequisite path stays highlighted while inspecting other nodes. The chart shows the remaining Spark budget across unpaid ancestors and any outstanding Foreman seal requirement.
- The results screen shows Sparks earned this run, the actual banked wallet, the pinned goal and a **View Goal** shortcut that focuses that node. A completed goal remains visible until cleared or replaced.
- Each chart branch includes a short example combination. Ballistics uses Dead Letter Pistol + Vent Greaves: an actual reload restores health. It does not promise a stagger bonus that the current timing cannot reliably deliver.
- Newly purchased patterns carry a **NEW PATTERN** label in reward cards until first acquired, including into storage or through shops/events. Browsing, rerolling or a rejected equip/purchase does not acknowledge them. Existing saved journeys retain their original unlock pool.
- Checkpoint wallet labels now show banked Sparks rather than the current run's earnings.

No item values, unlock prices, rarity odds, draft weights, automatic ordering, physical simulation settings or 4× behavior change in this update. The following balance ideas are recommendations only.

## Comparison design

The draft audit uses production drafts, acquisition, fusion and automated placement, with 24 matched seeds × six drafting preferences × three pools: **432 traces**, each receiving all 25 journey picks. Fresh has no Office unlocks; partial owns the six Foundations plus the entry weapon and ability in each branch (18 total, valid prerequisites); unlocked owns all 36. Ultimate eligibility follows the production draft gate. Mixed-pick emphasis rotates across seeds. No rerolls, events, shops, combat or survival attrition are modeled in these traces.

An exact-copy card matches an owned identity and rarity. A fusion-ready card would reach three copies. A linked pick has at least one concrete relationship to equipped items according to the production synergy rules. Relationships describe potential interactions, not successful combat activations; the final link count can count a pair from both ends.

Controlled combat uses 96 Fast cases and 12 Full PhysX cases. Within each rarity, comparisons hold seed, weapons and non-tested slots fixed; the variants below change only their stated items/order. Base integrity is 280 before the equipped gear's actual bonuses. Rare Shroud starts at 310 integrity and Grounding at 280 with its own resistance; ending HP includes zero for deaths and is not normalized across those gear stats. Full uses two Rare seeds per kit. These are fixed eight-wave kits, without new draft rewards, with the ultimate withheld until checkpoint three. They establish specific interactions, not ordinary-journey or human win rates.

- **Storm baseline:** Storm Lash → Arc Carbine's grouped attacks → Arc Bolt → Vector Tether. The sequence variant moves Tether first. The alternative changes only Static Shroud to Grounding.
- **Ballistics baseline:** Suppressive Volley → paired pistols → Breach Salvo → Vector Tether. The sequence variant moves Salvo immediately after Volley. The alternative replaces Volley with Breaker in that adjacent order. Alternative versus sequence isolates that replacement; alternative versus baseline changes two factors.

Eighteen ordinary-loot Full PhysX journeys compare the same two seeds and three adaptive drafting preferences across all three pools. One additional legacy-pool Storm journey at seed 1741 checks the original six-unlock pool. Their actual equipment and pivots are retained. A preference called “Storm” does not imply that a Storm kit assembled. Small samples and different reward streams cannot establish pool-level difficulty or human pacing.

The QA-only observer records actual mark applications, refreshes, overwrites, discharges, prior-stagger Salvo targets and barrier capacity/absorption. It performs no random draws or gameplay decisions. All 32 overlapping Fast baseline cases matched the prior v0.9.3 candidate's gameplay fields exactly; see [determinism evidence](v093-determinism.json).

## Findings and recommendations

The [generated tables](engine-summary.md), [aggregate data](summary.json), compressed raw outcomes and exact case inputs accompany this report.

1. **Keep reward odds unchanged.** Across guaranteed 25-pick traces, fresh/partial/unlocked pools averaged 4.05 / 4.54 / 4.08 actual fusions and 18.65 / 18.28 / 18.15 linked picks. Fully unlocked traces saw 12.88 distinct new identities and claimed 3.26, on average. Partial traces saw 7.26 but claimed only 0.67. This suggests investigating automated choice valuation before adding more forced discoveries; it does not show a collapse in assembly or fusion opportunities.
2. **Test a recent-stagger eligibility window for Breach Salvo; keep damage at 28.** Baseline Salvo received no prior-stagger bonus in either rarity's Fast sample. Putting it directly after Volley enabled 342/821 target bonuses at Rare, but still 0/397 at Common. A candidate would allow its existing +50% bonus for 1.5 seconds after a confirmed stagger application, without extending stun or changing the player's order. This is a proposed mechanic and needs its own matched test before application.
3. **Test Static Shroud's Common barrier at 8 instead of 6.** Keep rarity scaling, the successful-loop-mark requirement, three-second duration, refresh behavior and shared 90-point cap. Full baseline Shroud absorbed about 82% of the capacity it created, yet lost both seeds; swapping only to Grounding won both. Normalized absorption was roughly 0.63 versus 1.29 per combat second. A modest capacity experiment is better supported than extending duration or increasing general Storm damage. Neither a Shroud buff nor a Grounding nerf is applied here.

Full Ballistics completed all six trials: baseline averaged 106.5 remaining HP, adjacent Volley/Salvo 81.7, and adjacent Breaker/Salvo 74.3. Actual stagger-bonus targets were 0/252, 84/265 and 37/224, respectively. The stronger bonus participation did **not** establish better survival. Breaker also increased average reach-wait time from 31.5 to 69.8 seconds relative to adjacent Volley. Do not automatically reorder players' builds or broadly increase Ballistics damage from this evidence.

Moving Tether first reduced Full Storm's reach-wait time from 26.4 to 18.5 seconds, but both versions still lost both trials after clearing seven waves. Grounding cleared eight with 228.5 mean remaining HP. In Fast, Rare Shroud won 0/8 and Grounding 6/8. This supports a defensive follow-up experiment, not a claim that the two armors are otherwise equivalent.

Adaptive journey wins must not be mistaken for new-kit wins. For example, the unlocked “Storm” preference at seed 1741 finished with paired Siphon Blades, Steel Jab, Breaker and Counterguard. At seed 4319 it finished with paired Pile Knuckles, Breaker and two Arc Bolts. Both completed, but neither assembled the fixed Storm Lash/Arc Carbine/Shroud kit tested above.

All 19 ordinary journeys were valid, with no timeouts, order errors, visible spawns or actor/kill-accounting failures. Fresh completed 3/6; partial 5/6; fully unlocked 6/6; the one legacy compatibility sample also completed. Average fusions were 4.17 / 4.33 / 4.50 for fresh/partial/unlocked. Those final values include unequal survival exposure and event/service rewards. The partially unlocked group finished with only 0.50 new identities equipped on average across all six runs, versus 2.67 in the fully unlocked group; access did not force the drafter to use a new weapon or archetype.

## Validation and provenance

Implementation, comparison and final-build validation manifests are retained beside this report. Review profiles are isolated from the player's Office and journey saves. Native captures use synthetic funded profiles and recap state; they demonstrate layout, not measured earnings or completed playthroughs.

- Initial and final builds each pass all 15 core scenarios, each containing 929 production-effect assertions. [Final core manifest](final-core.json).
- Final goal reviews pass **29 headless and 32 rendered assertions**, including old-profile loading, real pin/select handlers, full-path budget/seal gates, frozen saved pools, failed equip/purchase, storage, event/shop acquisition, disk persistence and observer probes. [Headless](goals-headless-final.json) / [native](goals-native-final.json).
- Constellation review passes 1,951 headless and 2,004 native assertions initially; the final native review again passes **2,004**, covering all 36 nodes and 30 new item effects. [Final native report](constellation-native-final.json).
- Checkpoint model/native reviews pass 472 / 2,322 assertions. Progression compatibility passes 137. Item presentation confirms all 96 catalog identities; fusion, rarity mismatch, augment, icon key and combat captures were inspected. [Initial validation](initial-validation.json).
- The final build reruns all **96 Fast cases** with exact matching gameplay output and diagnostic counters, excluding wall time. [Determinism](final-determinism.json) / [batch manifest](final-fast-manifest.json).
- Native goal, discovery, recap and all seven branch layouts were inspected at 1280×720, 1920×1080 and 2560×1080. Representative [discovery cards](captures/new-patterns-1280.png), [pinned path](captures/pinned-chart-1920.png), [goal details](captures/goal-detail-1280.png), [recap](captures/goal-recap-1920.png) and [Ballistics example](captures/ballistics-example-1280.png) are retained. Full capture sets remain in ignored `QA/v094-*` folders.
- No initial engine validation failures occurred. Expected rejection/corrupt-save probes are recorded as successful negative tests. Defeats in balance runs are valid gameplay outcomes, not test failures.

The comparison assembly is `5d55b035ae7de7e08d7c7a86d8a3a22b3d26114cfe0f99da14d83f998c3a958b`. The final assembly is `f6e3285ce0974bf5dfb3074249b37f56fec7c230a7fe5b806cbdb47fb3c23972`. Final-build follow-ups correct wallet labels, replace the Ballistics example and acknowledge discoveries in legacy events and shops. They do not change combat or rewards. Final provenance and installation checks are recorded in `delivery.json`.

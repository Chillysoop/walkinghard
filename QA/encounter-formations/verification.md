# v0.10.0 — First three authored formations

November 28, 2026. Freight Crossing, Split Procession and Broken Convoy replace one duplicate ordinary encounter in each new journey's district roster. Their eight-arrival cycles specify entry, lane, role and rest together. New glyphs, a persistent combat heading and a concise checkpoint NEXT label identify them. Final forks retain existing boss escorts. Saved journeys retain their exact itinerary.

The game still has 21 encounters and the same reward counts, checkpoint-three ultimate, five-action sequence, physical bodies, collision limits and 4x behavior. The other three proposed formations and suspended freight interaction are not included.

## Matched full-physics comparisons

**72/72 valid encounters:** three formations, six fixed builds, two seeds (1741/4319), each against its previous encounter. Greatsword, hammer, rifle, pistols, Storm and sustain kits use Rare weapons, Uncommon supporting items, normal maximum health, no augments and a full ultimate countdown. All builds reached the checkpoint on both sides. A checkpoint may carry survivors; this is not a clean-kill rate or a human journey win rate.

| Formation | Mean remaining health, old → new | Mean carried survivors, old → new | Finding |
| --- | --- | --- | --- |
| Freight Crossing | 290.4 → 294.9 | 4.1 → 2.2 | Gentler. Its authored rests replace the old fight-three extra-arrival bursts: 46 → 36 arrivals in these cases. |
| Split Procession | 292.2 → 295.9 | 2.8 → 1.5 | Gentler, despite shield/repair interactions. The two group pulses replace random specialists and shooters. |
| Broken Convoy | 288.0 → 288.4 | 5.2 → 6.6 | Similar health pressure, more surviving screen units. Gunners average 8.2 → 7.9 per encounter; the four-alive cap remains. |

Multiple melee, ranged and control/sustain kits work. Freight comparisons record actual lateral crossing movement, not just assignment of a destination. No case had visible creation, ordering errors, timeouts or broken body accounting. Keep these as approachable encounter variations; these samples do not justify buffing enemies or changing weapon/item balance. Ranged screen-clearing and ordinary draft outcomes merit continued observation.

[Grouped outcomes](engine-summary.md) · [individual comparisons](comparison-cases.json) · [summary and actual journey loadouts](summary.json) · [raw validation results](validation-results.json.gz).

## Validation and native review

Final Assembly-CSharp SHA-256: `1fe5653805b94db05ae2dc62bed85764607f0baef0201bb3401a35fb43e391f5`.

- 829 formation mechanics assertions: 100 seeded itineraries, district placement, original-roster mode, preserved boss forks, real concealed arrivals, role/crowd caps, interruption, saved destinations/timers/cursor, schema-14 migration and invalid-state rejection.
- 862 native formation assertions. Inspected combat, physical fork signs and checkpoint previews at 720p, 1080p and ultrawide, including reduced motion. The final checkpoint captures visibly include the NEXT formation name.
- Six isolated native 1080p frame samples, three seconds each, covering every formation at 1x and 4x: approximately 16.7 ms median and a maximum 16.74 ms p95. These were modest encounter-sized crowds, not a maximum-density stress test; no general 4x performance improvement is claimed. [Native report](native-review.json).
- All 15 core regression scenarios passed with 962 mechanics assertions each.
- District mechanics and rendered review passed 713 assertions each; all 24 existing fixed-kit boss comparisons passed. Boss controls and reveal are preserved. [Rendered report](district-rendered.json).
- 140 progression/save checks passed. Inventory projection checks and 2,322 native workbench assertions passed; hover, dragging, storing, grouping and fusion still work. [Native inventory checks](loadout-rendered-checks.txt).
- Three ordinary-loot Full PhysX journeys, seed 1741, all produced valid engine results. Fresh reached encounter 19 before defeat; legacy and fully unlocked pools completed all 21. The fresh run assembled fists/Breaker/Reaping Cut, legacy used wraps/fists/Breaker/Arc Bolt, and unlocked used Siphon Blades/Steel Jab/Breaker/Counterguard. The drafter's Storm preference is not evidence of a Storm build. No actual player profile was funded or changed by the review.

The initial district review failed an old assertion that the roster was unchanged. It now asserts the authorized substitutions, while independent checks preserve old itinerary IDs and boss escorts. An initial native capture exposed a mixed-encoding separator; the affected source was normalized to UTF-8. Both issues were corrected before final validation. [Initial issues](initial-issues.json). Logged invalid-timing/invalid-crossing errors in rejection probes are expected tests, not ignored game failures.

## Reproduce and delivery

Build with `Build Windows.ps1`. Run `python QA/encounter-formations/run-validation.py --out <fresh path>`, then run `Validate Formations.ps1 -Mode Rendered`, `Validate Districts.ps1 -Mode Rendered`, and the native `-loadoutReview` against isolated profiles. Rendered frame sampling must run without competing players. `run-comparisons.py` runs just the paired encounter matrix. Do not rebuild a player while any runner can launch it.

The verified player is installed through the existing launcher helper; `delivery.json` records its source commit and hash. The source is submitted as a draft PR, with no main release implied.

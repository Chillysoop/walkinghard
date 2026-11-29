# Floodworks preview verification — v0.13.0

The menu preview contains three authored encounters and four Rare presets, with an editable workbench between fights. It preserves the player's saved journey, Sparks, normal reward counts, ultimate progression and 21-encounter itinerary. No existing item, damage, enemy-health, or reward tuning was changed.

## Controlled comparisons

[Raw summary](balance-summary.json) and `work-matrix` / `work-course` in [the evidence archive](evidence.zip) record the exact kits, seeds, assembly and results. One immutable Unity player was used: `603ee899153354375f0595c99d6911d5dc1d85b0eee356ad8ed932a2c75c79ae`.

48 matched pairs (96 Full PhysX encounters) use seeds 1741 and 4319 at Common and Rare. Each Floodworks fight is compared with the existing Split Procession roster under the same preview duration, health scale, kit, seed and starting position. The control isolates roster/arrival differences; it is **not a replay of Bell Foundry's normal journey difficulty**, because the preview pacing and health scale apply to both variants. All 96 reached a checkpoint/end without an order, visible-spawn, or body-accounting violation. The four parallel comparison workers completed in approximately 62 seconds while a separate regression batch also ran; this is not a performance benchmark.

Sixteen additional continuous courses retain health and surviving enemies between fights. The table shows two seeds per cell; percentages are mean ending health, not a population win-rate estimate.

| Build | Common courses | Common ending health | Rare courses | Rare ending health |
| --- | ---: | ---: | ---: | ---: |
| Samurai | 2/2 clear | 100% | 2/2 clear | 100% |
| Human Pinball | 2/2 clear | 90.5% | 2/2 clear | 99.2% |
| Deadeye | 0/2 clear; defeated in fight 2 | 0% | 2/2 clear | 31.9% |
| Siphon | 2/2 clear | 94.0% | 2/2 clear | 100% |

Deadeye's isolated Floodworks fights finish at 50.1% health at Common and 80.5% at Rare, versus 84.8% / 100% in the Procession control. Its Common first fight carries 14–19 living enemies forward; its final isolated fight carries 27–28. Mean out-of-reach wait is only about 3.9 seconds at Common and 3.8 at Rare. This points toward damage coverage and accumulated pressure, rather than a target-wait stall. Native Rare courses also all cleared, with Deadeye consistently taking substantially more damage.

Samurai, Pinball and Siphon are very safe with complete synergistic kits in this small crowd-focused preview. This does not isolate any one item's strength, prove whole-journey balance, or cover drafting/access constraints. Siphon can end full while taking and healing real damage; ending health alone is not damage prevention.

## Recommendations — not applied

1. **Test Deadeye's preset order first:** Vector Tether → Suppressive Volley → linked Rifle attacks → Breach Salvo. The current preset places the rifle before Volley. Moving Volley earlier gives the rifle a recent stagger to exploit through Rangefinder, while retaining the paired two-handed block. Compare both orders with the same seeds and rarities before changing the default. Player-authored sequences remain untouched.
2. **Keep Rail Rifle damage at 42 and retain current healing/ward values.** These kit-level results do not justify a global rifle buff or Samurai/Siphon nerf. Prior rifle-buff comparisons also did not support that change.
3. **If Deadeye still fails after the order comparison, test one local pacing change:** Lock Gates' two long gaps from 3.0× to 3.5× the base interval. This lengthens each eight-arrival cycle from 8× to 9× (about 11% less average arrival pressure) while retaining the same roles and burst spacing. It targets the surviving crowd carried into Pump Crew. Compare unchanged and candidate courses before applying; no blanket health/damage reduction is approved.
4. For the full district, include a long-lane encounter that rewards ranged reach as well as dense packs that reward AoE. Keep the full journey at 21 encounters. A Floodworks boss, events, rewards and Bell Foundry alternative remain future work.

## Native presentation

The preview passed 139 assertions, plus 36 recorded combat encounters: all four Rare builds through all three fights at 1280×720, 1920×1080 and 2560×1080. The 720p course uses reduced motion. Captures were inspected for chooser/workbench fit, HUD overlap, shields and repair crews, weapon visibility, physical arrivals and crowd readability. Selected screenshots are in [screenshots](screenshots).

The preview tests exercise the real menu-selection and workbench-confirm handlers, movable action order and two-handed adjacency, checkpoint freeze, full ultimate countdown, zero added scenery colliders, visible gate lifts and actual attack windups. They preserve an isolated existing saved journey byte-for-byte and resume its original 21-encounter progression. Leaving the old Foreman preview cannot introduce a boss into Floodworks.

Short native 1080p samples at 1× and 4× each recorded a median/p95 near 6.95ms with v-sync on this 144Hz display. They contain only 120 frames and 14–18 enemies / 6–11 bodies; they are **not crowded-fight or full-journey performance evidence**. No other game or Unity worker ran during those samples. The requested 4× behavior is unchanged.

## Initial failures retained

The first Floodworks check incorrectly included the dormant Common fallback fists in its “all supplied kit items are Rare” assertion. The check now excludes that unused fallback; equipped items and occupied sequence are still checked. The initial report remains archived. A mode-switch review also identified and fixed the old Foreman practice flag leaking into this separate preview.

The regression's known `core-reroll-1741` scripted survival loss remains visible. The fixture passes 973 production-effect assertions, order, and hidden-spawn checks. Prior installed-build reproductions and the legal projected-drafter comparison are documented in [v0.12 verification](../contracts/verification.md). No tuning change was made to force this scripted draft to survive.

The existing broad suite finished **68/69**: all 50 variety scenarios, the eight-wave full-variety run, constellation, progression and loadout model checks passed; core was 14/15 with the known scripted loss above. Separate contract checks passed 52 assertions, formation mechanics 829, and district mechanics 713. Existing formation comparisons completed 72 encounters and district boss comparisons 24, all valid. An unlocked-pool ordinary Pinball journey (seed 1741) completed all 21 encounters at 340 health; this single sample is a compatibility check, not a win-rate estimate.

Rendered regressions passed: tutorial **2,092** assertions, workbench **2,564**, formations **862**, districts **713**, and combat-feel fixtures **74**. Current captures were inspected alongside the preview captures. Headless and native evidence all use the same final assembly; no post-validation code changes were made.

Full counts are in [acceptance.json](acceptance.json); installation provenance is in [installation.json](installation.json).

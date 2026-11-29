# Walking Hard — build-variety contract

Revision 40, November 28, 2026. Includes defensive crossover clarity alongside the constellation, progression and combo systems. Historical implementation sections remain below. Numerical values are balance hypotheses, not a claim of equal build strength. Encounter evidence is in QA/encounter-formations/verification.md; earlier measurements remain in their versioned QA reports.

## Defensive crossover clarity (0.11.2)

Existing checkpoint comparisons lead with up to two distinct setup/payoff explanations and name an equipped partner. Drain Brand and Siphon Blade explain that subsequent damage to marked enemies heals; Reclaimer explains damage-based healing and its below-half-health bonus. Barrier, control and other existing relationships use the same position. An explicit drop uses the projected equipment, so a removed partner is not claimed. Details remain scrollable; no new panel, color system or automatic player reordering is introduced.

These additional explanations are presentation-only. The original synergy lookup still governs reward curation, preserving current reward rules and rarity odds. Damage, healing caps, barriers and enemy pressure are unchanged.

The automated drafter adds bounded estimates for sustain, barriers and control based on equipped actions and compatible triggers. It discounts target coverage/overkill, shares the normal healing budget across paired attacks, does not sum duplicate mark rates, and gives defensive stacking diminishing returns. These are simulation heuristics, not displayed combat predictions or optimal-play claims. Archetype preferences remain. `-originalDefenseDraft` preserves the preceding evaluator for same-binary comparisons; it is independent of `-originalBladeDraft`.

## Blade sequence clarity (0.11.1)

Equipping Blade Dancer adds first-pass chain markers directly to the existing checkpoint sequence: 1/3, 2/3, SLASH, PAIRED/LOCKED and RESET. White underlines identify contributing blade actions; item borders still indicate rarity. The header states that hits are required, paired attacks count once, and ultimates are neutral. A chain can carry across the repeat boundary; empty slots do not reset it. This is a conditional forecast, not a promise that targets will remain alive or in range.

Dragging or selecting an item and hovering its exact destination shows the proposed chain in the existing comparison. It uses the detached acquisition/movement/fusion projection and never rearranges the player's sequence. A blocked chain is called out without changing combat rules.

The simulation-only Sever drafter recognizes all sword/blade identities, estimates multi-target cuts using their total damage, and values Blade Dancer only at its attainable sequence cadence. It considers grouping blade actions and separating one-handed swords around a cut; throughput can still favor pairing. Reward odds, unlock gates, combat values and the player's chosen order are unchanged. `-originalBladeDraft` preserves the v0.11 projected drafter for same-binary comparisons; it is distinct from the much older `-legacyDraftPolicy`.

## Blade Dancer: Sever offshoot (0.11.0)

Five additive unlocks extend Sever. Windcutter Katana costs 4 Sparks after Rivet Sabre; Crescent Draw and Blade Dancer Rig cost 6 each after the katana; Petal Flurry costs 8 after Crescent Draw; Thousand Cuts costs 10 after the rig. Existing costs and gates are unchanged. Total chart: 41 nodes / 262 Sparks. Child nodes retain the Completion Seal gate. Existing profiles and frozen run pools remain compatible.

| Identity | Common behavior | Build role |
| --- | --- | --- |
| Windcutter Katana | One-handed sword, 21 base damage / 0.52s / 3.2m. First contact each owned-host action sends an 8-damage crescent through two other foes in a 4.2m, 64-degree sector. | Fast cleave with short follow-through reach; matching paired katanas retain independent targeting. |
| Crescent Draw | 28 damage / 0.8s / 3.8m. One 200-degree frontal cut, at most five foes. | Wide frontal coverage; excludes the rear. |
| Petal Flurry | 39 **total** damage / 1.05s / 3.1m. Three circular cuts, at most three targets per beat. | Close surround coverage; targets can leave before later beats. |
| Blade Dancer Rig | Third consecutive landed blade action releases 18 cutting damage within 3.5m, at most five targets. | Sequence payoff for sword basics, Reaping Cut, Razor Fan and the new cuts. |
| Thousand Cuts | 96 **total** damage / 1.6s / 5.2m; 18s recharge. Four circular cuts, at most eight targets per beat. | Repeated close-area clear; retains ultimate Auto/Manual and next-action queue. |

Rarity scales direct damage with the existing rarity curve. Katana crescent and rig power grow 15% per rarity step; their reach grows 0.15m per step. Existing sword rarity milestones remain. Crescent Draw/Petal Flurry support Focused (one target, +40% damage) and Echo (weaker initial action, one delayed primary hit). Multi-beat damage is labeled TOTAL; SLASHING uses the existing timed-delay bar. Cuts use real severed ragdolls, shared effect budgets and item-owned kill attribution.

The rig counts an entire paired or locked two-handed attack once. Non-blade sequence actions and misses reset its chain; ultimates neither advance nor break it. Extra cuts cannot charge the rig. The chain resets each encounter and on changing the equipped rig. No new global resource meter, movement control, archetype color system or save currency is introduced. Each item has its own neutral procedural glyph, the normal category icon and its rarity outline.

Suggested order: Gravity Well → paired katana basics → Crescent Draw → Petal Flurry. Gathering sets up the three blade actions; Duelist, Spur Treads and existing Sever passives can supply crossover defense/control. A greatsword can replace the pair while keeping its locked two-slot group. The Samurai practice preset is available without purchasing or altering the player's Office profile.

## Authored district formations (0.10.0)

New journeys replace one duplicate ordinary formation per district with Freight Crossing, Split Procession or Broken Convoy. Each seeded district roster places its new formation after that district's first two fights. An ordinary combat fork may also offer it; selected routes can replace an upcoming planned formation as before. Final forks retain the existing boss-escort options. The journey remains 21 encounters, with the same bosses, nine forks, reward counts, checkpoint-three ultimate and equipment workflow.

| Formation | Arrival pattern | Existing counterplay |
| --- | --- | --- |
| Freight Crossing / Cinderworks | Eight-arrival cycle: two escorts cross from each side's covered doorway while a Freight Brute and raiders approach from the horizon. | Stagger/launch releases the crossing approach. Interrupt the brute, spend the available bodies on collisions, or cut down the escort. |
| Split Procession / Bell Foundry | Left and right horizon groups arrive in pulses, with shield bearers preceding a repair crew. A longer gap separates the groups. | Stagger opens shields; piercing/cuts/gathering hit the formation; control interrupts repair links. |
| Broken Convoy / Last Dispatch | Shield/heavy screens precede one gunner per eight arrivals, with side-door raiders and explicit reinforcement gaps. | Clear or launch the screen, reach the gunner, or sustain through the front. Existing visibility, repositioning and rear death-line rules still apply. |

Every cycle's interval multipliers average one; ordinary district arrival scaling still applies. The old extra-arrival bursts on fights 3/6 are suppressed for these authored formations so they cannot skip their rests. Roles replace random role selection in these encounters. At most three supporting crews and four gunners are alive; denied specialist roles become ordinary raiders. Stats, attack rules and caps of the existing roles are unchanged. Crossing movement lasts at most six seconds after leaving cover, ends near the player or its destination, and yields to interruption, repositioning and road navigation. Bodies and collisions remain physical.

Combat headings, checkpoint previews and existing route signs identify the formation. Each new fork option has a distinct neutral glyph; rarity colors are not used to encode these encounters. Freight Crossing and Broken Convoy keep an ability reward emphasis; Split Procession keeps equipment emphasis. No reward is added.

Schema 15 saves crossing destinations/timers and the existing arrival cursor. Older checkpoints restore no crossing movement and retain their exact saved itinerary rather than gaining new formations. Invalid crossing state is rejected before replacing the live run. `-originalFormations` generates the previous roster for comparisons; it does not rewrite resumed runs. The other three proposed encounters and suspended-freight interaction remain future work.

## Combo reliability (0.9.5)

Static Shroud's successful-loop barrier is 8 / 9.2 / 10.4 / 11.6 / 12.8 across the five rarities. Its three-second duration, requirement to actually mark a nearby foe, same-host refresh and shared 90-point cap remain.

Breach Salvo retains 28 base damage, a 0.8s action, three targets and its 50% conditional damage bonus. The bonus applies while the target is staggered or within 1.5 combat seconds of a confirmed stagger application. This eligibility window does not extend movement/attack interruption, alter other stagger consumers or reorder actions. Displacement without stagger and rejected control do not create eligibility. A new stagger refreshes the window rather than adding time. The target is checked before Salvo applies its own hit/control.

Schema 14 checkpoints persist each enemy's recent-stagger deadline on the combat clock. Earlier schemas restore a missing deadline as zero; active saved stun still qualifies under the existing rule. Invalid new timing state is rejected before replacing the live run. Reward pools, progression costs, rarity odds, rifle/Rivet damage, body persistence and 4× behavior are unchanged. Future scope proposals are tracked separately in EXPANSION_DESIGN.md.

## Progression goals and discoveries (0.9.4)

A player may pin one chart node. The goal's full ancestor path remains highlighted while inspecting other nodes. Remaining cost is the sum of all unowned nodes on that path; Sparks still needed subtract the current wallet once. Completion Seal requirements remain separate. Pinning never buys, changes a reward pool, grants stats or affects random rolls. Buying the target marks the goal reached until it is cleared or replaced.

Run results show Sparks earned in that journey, the current banked wallet and progress toward the pinned goal. View Goal opens the chart with that node selected. Each branch supplies an illustrative producer/payoff combination in its details. These are examples, not promises that all pieces will appear or optimal automated build recommendations.

Newly purchased patterns carry a New pattern reward label until their first successful acquisition, including storage, a shop purchase or an event prize. Hovering, failed equips/purchases, rerolls and saved-run inspection do not acknowledge discovery. Only identities in that journey's frozen pool are eligible for the label. Optional Office fields preserve pins and outstanding discoveries; profiles from older versions keep their existing ownership and have no fabricated new-item history. Marker state does not influence rarity, rewards or combat.

No v0.9.4 numerical tuning is applied. QA/progression-goals/verification.md records matched pool and combat observations and separates recommendations from implemented rules.

## Astral chart and approved branch balance (0.9.3)

The Office displays all 36 permanent pattern unlocks in one spatial chart: Foundations near the hub and six outward branching constellations. Solid links represent actual item prerequisites. Dotted hub links represent open entry nodes, not extra purchases. The existing 228-Spark total, parent/Completion Seal gates and profile schema are unchanged. Unlocking expands the next journey’s loot pool; it does not equip an item or edit a saved journey’s frozen pool.

Drag empty chart space to pan. Scroll zooms around the pointer; +/− zoom at center. Branch shortcuts focus a region without filtering away the rest of the graph. Fit Chart / Home restores the overview. Tab / Shift+Tab cycles nodes. Circular node hit areas agree with their visual bounds; edges clip inside the map. Selection shows the real prerequisite path and a persistent detail panel. A check means owned, a cost badge means affordable, and a lock means blocked; neutral/cyan states do not repurpose rarity colors. Inspecting, hovering, panning and zooming cannot spend currency. Only Unlock purchases the selected node. Reduced motion removes the expanding purchase pulse.

Static Shroud still marks 2/2/3/3/4 nearby foes at loop completion. Only a successful mark grants its three-second barrier: 6 / 6.9 / 7.8 / 8.7 / 9.6 by rarity. Refresh the same host’s barrier rather than stacking it; retain the shared 90-point barrier cap. Empty/out-of-range loops and consumed-origin mark rejections grant no barrier. Barrier absorption is attributed to the armor and feeds the existing guard interactions.

Breach Salvo base damage is 28 (previously 25). Its 0.8-second action, three-target lane and 50% prior-stagger bonus are unchanged. Rivet Pistol stays 20 and rifle 42. The 156 matched outcomes improve Storm endurance but do not establish a reliable Salvo survival gain. No further tuning is implied by this version.

## Durability and live combat feedback

Preserve fragile enemies as body supply. From journey fight three, health relative to an ordinary enemy in that encounter is 2× for Linebreakers, 3× for Enforcers/Freight Brutes, and 1.5× for repair crews/Bellkeepers. Other nonboss roles retain their previous base health; district multipliers are unchanged. Preserve the first two fights' earlier health values. These are health ratios, not guaranteed hit counts or damage gates. Existing saved actors retain their saved health; new actor state is optional when decoding older checkpoints.

Each eligible Elite Shift (fight 3 onward, never a boss encounter) introduces one 5.5× district champion and one repair escort through concealed entries. Elite reinforcement frequency shifts from one forced heavy in two arrivals to one in five, retaining ordinary random rolls and plenty of fragile bodies. The first district's shuffled champion formation cannot occupy either opening fight. The champion has enlarged reinforced shoulders, a rank plate, permanent health readout, labeled pressure and separate repair protection.

While braced, positive stagger adds pressure but does not cancel its wind-up or apply stun. One originating action, including paired/derived contacts, contributes only its largest pressure amount; later body impact can upgrade it. Launch immediately opens the brace and retains the normal heavy body's impulse, stun and shared collision budget. Pressure reaching full also opens it. The Freight Champion opens naturally after eight visible seconds; the Captain and Interceptor open after their committed attacks. Exposure lasts three seconds, allows ordinary control and increases damage taken by 25%; armor plates open and reveal a cyan core. There is no extra braced damage reduction. Ordinary specialists remain interruptible by light stagger.

Normal encounter timeout remains eight seconds after arrivals. An elite cannot advance while its champion survives; arrivals cease and the Walker holds position during cleanup so the target stays reachable. A legitimate recent player displacement can ring it out; merely walking past it cannot delete it. Base four salvage and the champion's extra six are paid at completion, once, before the next route changes. Escorts/ordinary survivors may carry forward under existing rules. The champion cannot. Bosses, weapons, augments, lifesteal caps and reward rarity rules are unchanged.

The right combat sidebar toggles with I or its header; kills, damage, assists and healing toggle independently. Rows stay in sequence order and follow item identity through moves/fusion/save restoration. Two separate paired weapons remain distinct; the same shared fist/2H owner is shown once with both positions. Ultimate credit is separate. Other gear and stored-item history have an aggregate row; environmental kills are included in run kills and explicitly labeled. Damage counts actual health removed including collisions, healing counts actual source-item healing, and assists are confirmed setup payoffs rather than duplicate kill credit. Metric preferences persist locally. Minimum display scaling, scrolling, and reserved fork input bounds keep the panel readable without intercepting road choices.

## Single Play journey, Office and constellation

Play opens the Dead Letter Office. New runs use `continuance-1`: three districts with seven encounters each, nine walking forks and bosses at 7, 14 and 21. Cinderworks recovers the completion seal; the Bell Foundry confronts the command to restart the shift; the Last Dispatch delivers the order to stop. District names, seven-step combat progress and checkpoint story lines explain the journey. Quick Run and practice previews have no player-facing menu entries. How to Play returns to the Office.

The pacing target is roughly 30 minutes at 1x, including decisions, not a minimum-duration gate. Normal arrivals last 40/45/50 seconds by district, followed by the existing eight-second cleanup limit. Boss fights end on defeat, with no timed padding. Hit stop and player decision time add to simulation time; speed controls remain available. Timing evidence and the assumptions behind estimates belong in QA/long-journey-verification.md.

Each district shuffles six combat formations. Junctions at local encounters 2, 4 and 6 offer repair/copy versus combat, a random lore event versus elites, then repair/copy versus combat. Sides vary. Event stakes retain seeded odds and push-your-luck rules. Events/services resolve at the checkpoint; combat destinations change the next encounter. A selected route biases its mixed reward, retaining a wildcard. Twenty ordinary item picks and five augment picks include opening drafts and boss rewards. Item identities, rarity odds, three-copy fusion, augment rules and paired/two-handed contracts are unchanged.

Clicking a branch's actual collider or its sign selects that road. Selected-only cyan floor arrows, cyan edge lights and FOLLOWING agree with the stored choice. A/D and arrow keys use the same operation. Six combat seconds later, the selected road locks; pause freezes selection and the deadline. UI clicks and pointer movement cannot select roads underneath. In the longer journey, branch headings stay forward and unchosen corridors terminate beyond the junction to prevent nine choices from folding through previous walls. Selected roads retain independent floors, walls and concealed entrances.

| Enemy | Readable threat | Response / limit |
| --- | --- | --- |
| Linebreaker | Twin ram prongs; red lane; 1.2-second charge countdown, then a 0.65-second dash along its locked aim | Stagger or launch cancels the wind-up/dash; one swept hero hit, 6-second cooldown |
| Cinderlobber | Twin mortar chimneys; orange fixed 2.2m blast footprint and source tether; 1.7-second countdown | Interrupt before blast; target does not follow the Walker; world line of sight, 6-second cooldown |
| Bellkeeper | Raised bell frame; gold 5.5m rally footprint and tethers; 1.8-second countdown | Interrupt the channel; readies at most three ordinary allies, retains ordinary wind-ups and simultaneous-attacker cap, 8-second cooldown |

Specialists enter gradually: Linebreaker first, Cinderlobber after encounter 3, Bellkeeper in district two. Ordinary spawning allows at most two specialists at once; boss calls use their existing three-crew limit; existing crew population limits also apply where relevant. All enter from concealed doors/horizon and cancel attacks out of view, through walls, during launch or under stagger. Their state and distinct equipment survive checkpoints. The Bell Foreman adds Linebreaker/Bellkeeper reinforcement calls and a bell crown to the established pressure/vent/slam fight. The Pursuer remains the final boss, with its camera reveal and reverse approach.

District gates restore 25% maximum integrity and open a salvage bench. Optional repairs cost salvage; recovery is a route decision, not an automatic full heal at every fight. Sparks bank immediately: one per ordinary fight and four per district boss, 30 for a complete journey. First Foreman victory opens the completion seal; only encounter 21 records a journey victory. Defeat keeps banked Sparks and rescued workers.

| Constellation branch | Inner star: 3 Sparks | Outer star: 5 Sparks |
| --- | --- | --- |
| Equipment | Conductor Wraps | Execution Greatsword |
| Passives (equippable gear) | Relay Coil | Salvage Magnet |
| Ultimates | Harvest | Redline |

These six original stars form the Foundations page and still cost 24 Sparks total. An outer star requires its earlier star and the completion seal. The expansion below adds thirty new identities. Purchases unlock items in future runs, without permanent combat stats. Each run snapshots its allowed pool. Office schema 1 retains persistent currency, rescued workers, seal, victories and monotonic run receipts; buying or replaying older checkpoints cannot repay currency. Successful rescues add once per success across multiple events, not merely the largest single-event count.

### Constellation expansion 0.9.0

Each of six new branches contains five stars. Its entry weapon costs 4 Sparks and needs no seal. The ability and first passive each cost 6 and require that weapon plus the Completion Seal. The ability leads to an 8-Spark passive; the first passive leads to a 10-Spark capstone. Each branch costs 34; the complete 36-star graph costs **228 Sparks**. A full journey still earns 30, so the total represents 7.6 victorious journeys' earnings before considering defeat income. This is progression budgeting, not a measured human completion time.

| Branch | Entry weapon · 4 | Ability · 6 | First passive · 6 | Ability path · 8 | Passive path · 10 |
| --- | --- | --- | --- | --- | --- |
| Impact | Pile Knuckles | Vector Sling | Impact Lens | Counterweight Boots | Freight Train ultimate |
| Storm | Arc Carbine | Storm Lash | Switchboard Helm | Static Shroud | Storm Capacitor rig |
| Sever | Rivet Sabre | Razor Fan | Execution Hood | Spur Treads | Guillotine Array ultimate |
| Ballistics | Dead Letter Pistol | Breach Salvo | Ballistic Vest | Vent Greaves | Rangefinder Relay rig |
| Siphon | Leech Grips | Reclaim Pulse | Mercy Lens | Reservoir Coat | Blood Circuit ultimate |
| Guard | Bastion Maul | Repulsor Guard | Warden Visor | Return Spring rig | Last Bastion ultimate |

The constellation expansion brought the catalog to 77 non-module identities; the two control weapons in 0.9.1 bring the current total to 79, plus the existing 17 augments. Previously available items stay available. New ability IDs append to the saved enum; Office schema and string IDs remain compatible. A purchase cannot insert a reward into an ongoing saved journey.

The Office keeps branch navigation, a connected five-star graph and an inspectable detail pane in one tablet screen. Each star names its category, short effect, cost and availability. Hover previews; clicking selects; a separate button purchases. The detail pane previews each rarity and scrolls independently. Unlock feedback uses a border pulse, static under reduced motion. Original procedural etched glyphs identify category and branch, with the same icons in rewards, storage, sequence and statistics. Colored weapon rails distinguish the new variants without changing physics geometry.

**Weapons.** Pile Knuckles trade punch damage for a launch on the first already-staggered survivor per host/action. Leech Grips trade damage for Siphon applied before contact. Both retain Kinetic's two-contact and shockwave rarity milestones. Rivet Sabre adds an 8 × effect-scale cutting hit to its first wounded survivor. Dead Letter Pistol has four rounds; its first round adds a three-target stagger pulse, retaining pistol ricochets. Arc Carbine uses both mounts, pierces with native rifle milestones and consumes one Conductive mark per action; that discharge can feed Grounding. Bastion Maul uses both mounts, retains native hammer launches and grants a 6 × effect-scale barrier on first contact, with lower base damage than Impact Hammer. Matching one-handed hosts still attack together and each owns its proc/socket; a two-handed item owns one shared proc/socket. Passive gear procs are shared across the originating action.

**Abilities.** Vector Sling gathers three targets toward a point ahead, launching the primary only with prior stagger. Storm Lash marks four targets along a narrow corridor. Razor Fan cuts five targets in a narrow ranged fan. Breach Salvo hits three aligned targets and deals 50% more against prior stagger; it is not a reload or gun-contact trigger. Reclaim Pulse deals 60% more to Siphon-marked targets, allows this hit to heal, then expires those marks. Repulsor Guard provides an 18-point Common barrier for three seconds, repelling on break/expiry without Counterguard's stored weapon bonus. Focused narrows the five offensive actions to one target with stronger payoff. Echo supports Storm Lash, Razor Fan and Breach Salvo using existing weaker opening/repeat rules. Discharge replaces Repulsor's repel with the existing bounded absorbed-damage burst. No additional augment types are introduced.

**Passives.** Impact Lens adds damage on the first real body collision; Counterweight turns a launch into protection. Switchboard spreads one new mark after discharge; Static Shroud marks 2/2/3/3/4 nearby foes on loop completion; Storm Capacitor staggers neighbors after discharge. Execution Hood cuts a wounded survivor; Spur Treads turns a sever into nearby stagger. Ballistic Vest guards after a gun hit from at least five metres; Vent Greaves heal after real ammo replenishment; Rangefinder adds gun damage against prior stagger. Mercy Lens marks wounded survivors for later Siphon; Reservoir converts the first actual heal each action into a capped barrier. Warden Visor interrupts an attacker after actual absorption; Return Spring pushes it away. Existing heavy control resistance applies. Effects have per-action limits, attributed owners and visible marks, pulses, tethers or guard feedback. Rarity previews show their actual power, reach, duration and target-count changes.

**Ultimates.** Freight Train launches up to five living targets and three other fallen bodies down a fixed forward lane, sharing one six-hit cascade; targets killed by its opening impact launch only once. Guillotine Array cuts a long narrow lane with a 60% wounded-target bonus. Blood Circuit chains six Siphon hits and uses the normal shared 1% maximum-health healing cap rather than Harvest's special pulse budget. Last Bastion grants a large barrier, then repels on break/expiry, dealing no initial damage. The first three recharge in 18 seconds; Bastion in 20. Each has distinct procedural charge/release audio and an effect footprint matching its actual lane, chain or guard behavior.

All new effects reuse the twelve-derived-hit action budget, six-hit cascade budget, global 90-point barrier cap and normal lifesteal limits. Same-host generated barriers refresh instead of stacking. No permanent stats, new resource, reward count, fusion rule, rarity odds or public difficulty mode is added.

When at least one new pattern is available in a run, a dedicated ability draft keeps one of Steel Jab, Breaker, Arc Bolt or Reaping Cut among its first three options when an unowned one is eligible; the other two remain discoveries. Mixed rewards retain their owned-copy and wildcard slots, preferring an explicit equipped-item interaction for support. Fresh and Foundations-only pools retain previous rules. `-originalPatternOffers` permits matched QA comparisons in one binary. Neither safeguard changes rarity rolls, unlock gates or the number of picks.

Distant bodies older than 30 seconds (or already sleeping) can leave active physics when over 55m away and outside the combat view. Their actors, IDs, cuts, poses and velocities remain saved; approaching within 45m wakes the same bodies. Nearby bodies and projectiles retain ordinary physics.

Checkpoint schema 6 stores the 21-encounter definition, nine-fork itinerary, specialists and complete physical state. The only public resume path is the current journey. Prior short-run checkpoint files are moved intact into `RetiredRuns`; permanent Office progress and records are untouched. Corrupt saves are preserved and cannot load into an incompatible public mode. Legacy schemas remain readable by explicit developer review fixtures. The original six-fight chapter tests now exercise compatibility only; JourneyReview covers the player-facing flow.

The sections below retain historical implementation/balance evidence. Their old run lengths and menu entries are superseded by this section.

## Cinderworks destination and event variety (previous eight-wave pass)

New Expeditions generate and save an itinerary from an independent seeded RNG. At the wave-two physical fork, a shield/repair/freight combat route competes with an auction, pressure, rescue or existing Overtime event. At the wave-five fork, salvage service competes with an elite, reclaimer, volatile or different event destination. Sides vary; a service is always offered, and the same event type is not offered twice. Existing six-combat-second selection, automatic highlighted choice, pause behavior and independent walled roads remain. Events/services resolve at the reward stop after the selection wave; combat routes modify the following wave. The selected road's small icon, name and short benefit identify the choice.

Reusable encounter definitions describe entry patterns, crew role, heavy-screen cadence, preview copy and reward emphasis. Repairs lead wave two, freight wave three, reclaimers wave four; waves five and seven vary among these formations. A selected combat destination overrides that wave's definition. Repair lines place heavy screens ahead of support; freight patterns bring door packs that supply bodies through combat; reclaimers retrieve those bodies. Elite Shift reinforces the Foreman with more heavies, shields and repair workers, paying six extra salvage once on wave completion. It still uses the Foreman's normal reward checkpoint. Thirteen ordinary item choices and two augment choices remain; auction prizes are additional event acquisitions, not another draft slot.

| Event | Decision and reward | Cost, risk and limits |
| --- | --- | --- |
| The Unclaimed Lot | Bid for one displayed item and rarity, selected from eligible owned identities; ordinary fusion and sockets apply. A stronger bid adds 25 percentage points to the chance. | One bid. Small bid costs 6–10 salvage at 35–50% success; strong bid costs 4–6 more. The bid is spent on either result. Pass is free. No eligible item falls back to a Common Edge Sword. |
| The Pressure Dividend | Start with 4–8 unbanked salvage. Controlled taps add 8–14 initially; override doubles the gain at 20 percentage points lower success. Bank at any decision. | First controlled chance 72–86%; failure loses the entire haul and initially 2.5–5% maximum integrity, rounded up. Override doubles injury. After success, chance falls 8–14 points, gain rises 3–7 and injury rises by 1.5% max integrity rounded up. At most four taps; lethal risk is blocked. Banked salvage is safe. |
| The Last Attendance | Three independent rescue attempts. Each success immediately secures 4–7 salvage and repairs up to 3.5–6% maximum integrity. Earlier rewards cannot be lost. | Tools cost 5–8 salvage on either result, with 76–91% success and no injury on failure. Force is free, loses 30 percentage points of success and risks 4–6.5% max integrity. Each worker has separately rolled stakes. Lethal attempts are blocked; leaving is always available. |

All event choices show exact current odds, payment, success payoff and failure consequence before selection. Outcome screens show the actual roll and prevent a second charge. New props and gavel/gauge/person icons distinguish event types; costs and consequences use high-contrast text at 720p. Story variants change the framing as well as the rolled stakes. Each new event contributes a persistent record, bringing the archive to six entries across two pages; records have no stat bonuses. Original Overtime records remain reachable through its inclusion in the new event pool.

Schema 4 stores the complete itinerary, selected destinations and new event fields. Schemas 1–3 migrate to a legacy itinerary so a resumed run keeps its established destinations and formations; start a new Expedition for the new plan. Offers, payments, event RNG, rescue progress and rolls survive reload. Quick Run uses its existing route rules. The current scope is variety inside eight waves, not the proposed multi-act campaign or hub. See QA/cinderworks-variety-verification.md for ordinary-draft comparisons and limitations.

## Shift Foreman encounter

Expedition wave six is a regional boss encounter after the second route/service choice. The Walker holds position while the Foreman approaches through a concealed entrance. Wave seven and the wave-eight Pursuer follow normally; the thirteen item choices and two augment choices are unchanged. Quick Run retains its original sixth wave. FOREMAN is the eighth practice encounter.

The Foreman wears a furnace suit on the existing eleven-bone skeleton. Planted supports and closed shutters indicate bracing; pressure lamps fill amber. At full pressure the shutters open, exposing a cyan core for four seconds. The HUD labels health, damage reduction/bonus, pressure and the current vent/slam countdown. A floor warning precedes his press slam. Reduced Motion retains the shutters, footprint and written cues.

Bracing takes 65% ordinary damage; an open vent takes 135%. Pressure fills naturally in nine visible braced seconds. Stagger adds 0.06 + 0.12 per stun second, capped at 0.22 per originating action. Launch/body-impact pressure is 0.28. Simultaneous hands, follow-ups and collision descendants share the maximum contribution of their originating action; a later impact upgrades an earlier stagger contribution. Pressure breaks cancel the slam. Braced control does not cancel it by itself; attacks and damage still work. The Foreman resists displacement and closes physics-created gaps so short melee actions can reach him. He cannot be removed by the rear boundary.

Initial tuning: 752 health at default enemy health; 1.5-second slam warning, 2.1-second total action, 2.2-second recovery, and 2.5x ordinary enemy damage within 3.8m. Visibility and wall checks gate attacks. Reinforcements enter every 1.25 seconds for up to 30 seconds with at most twelve living enemies including the boss. Repair, freight and reclaimer roles replace ordinary arrivals after 4/12/20 seconds, respecting the three-crew cap. Killing the Foreman opens the existing wave-six rewards; other bodies and surviving enemies retain their identities.

The snapshot stores Foreman phases, anchor, timers and pressure attribution (introduced in schema 3). Schema-1 and schema-2 checkpoints migrate with no Foreman on previously saved actors. The loader also restores nested impact-reaction values before assigning them to actors. Five-seed matched Full-physics tests cover eight equipped builds, with/without crews in ordinary and boss encounters. This establishes functional coverage, not balanced draft win rates; damage pressure remains a playtesting question. See QA/shift-foreman-verification.md.

## Cinderworks roads and work crews

Expedition now uses the Cinderworks environment throughout its existing eight-wave run. Furnace bays, freight rails, heat shields and pressure vessels follow each physical road's position and rotation, including a second turn. The split retains clear approaches and two separately walled roads. Regional decoration is noncolliding; existing floors, walls, concealed entrances and eleven-bone actor physics retain their geometry. Reusable material-batched meshes keep the architecture inexpensive to create at forks. Iven's bench has a white canopy and repair sign; Overtime has a pressure press. Quick Run retains its ordinary world, and the regional practice preview remains available.

Three enemy roles replace some ordinary arrivals during Expedition waves 2–7. They use the same arrival cadence and concealed entries, consume no additional spawn RNG, and are limited to three living crew members. Wave 2 introduces repairs, wave 3 throws, wave 4 retrieval; waves 5–7 mix the roles. Existing shield and volatile routes remain available, without combining their modifiers onto a crew actor. No new crew is added during the Pursuer finale.

| Role | Visible identity and action | Counterplay and limits |
| --- | --- | --- |
| Repair crew | White cross pack, beacon and welder. A green tether and 1.4-second REPAIRING countdown identify the target. | Completion grants one nearby ally 18 temporary absorption for six seconds, then a six-second cooldown. It cannot heal, stack protection, protect itself, another repair crew or the boss. Stagger or launch interrupts the channel; ordinary damage breaks protection. PATCHED shows the remaining absorption. |
| Freight brute | Heavy body, shoulder pistons and lifting forks. An amber corridor and 1.3-second THROWING countdown show the locked throw direction. | Throws one existing corpse at 12m/s for up to 1.4 seconds, then waits seven seconds. A payload can damage the Walker once for 1.5× ordinary enemy damage, using normal defenses, and hit at most two other enemies for 18 damage and 0.45-second stagger. Walls block contacts. Enemy throws never start a player cascade or award item credit. Interrupt the brute, launch its reserved body first, or relaunch its flying body to take ownership. |
| Reclaimer | Tall retrieval boom, hook and cable drum. A lavender tether and two-second RETRIEVING countdown show the body being moved. | Physically pulls one fallen body behind the worker, then waits six seconds. It creates no extra body, resurrection, corpse resource or damage event. Stagger the worker or launch the reserved body to interrupt retrieval. Bodies and severed pieces remain in the world with their original identities. |

Channels require a visible, nearby, unobstructed source and target; entering/offscreen workers cannot begin them. Two workers cannot reserve the same corpse, and player-controlled flights are unavailable to them. Interrupted channels wait 2.5 seconds before trying again. Workers pause their normal movement and attack while channeling, then resume ordinary combat. No manual aiming or dodge input is required. Countdown labels expand only during actions or interruption feedback; idle role labels stay compact, with overlap avoidance and leader lines where needed. Color is paired with silhouettes, names, target links and a throw footprint.

Checkpoint data preserves crew roles, target reservations, protection, channel clocks and hostile payload ownership/hit budgets. Existing schema-1 Expedition checkpoints remain loadable; previously saved enemies receive neutral crew defaults. The longer act graph and persistent hub remain proposed. Original crew verification and limitations: QA/cinderworks-crews-verification.md.

## Expedition stops and checkpoint saves

The title screen keeps Quick Run and adds New Expedition / Resume. This Expedition slice uses eight waves, thirteen item choices, two augment choices, the wave-six Foreman and the Pursuer finale. The longer act structure, hub and additional catalog remain proposals in EXPANSION_DESIGN.md.

Expedition begins with 8 salvage and grants 4 once per completed nonfinal wave, plus the Elite Shift bonus described above. Schemas 1–3 retain the original fixed forks: Shields versus Overtime during wave 2, Salvage versus Volatiles during wave 5. New runs use the saved itinerary described above. Choosing a stop opens it at the following frozen reward checkpoint, before ordinary picks. The special routes have an unbiased mixed reward; the combat routes retain their two emphasized offers. Quick Run retains its original two combat choices at both forks. No extra timed decision is added to a stopped event.

**Overtime** is one push-your-luck event with three lore variants. Per run it rolls a variant, a free starting haul of 6–12 salvage, a success chance of 74–88%, an additional payout of 10–18, and failure damage of 3–5.5% of maximum integrity (rounded up). Before rolling, show the entire unbanked haul, exact success probability, payout, failure cost and attempts used. Cash out immediately or risk the haul. A success adds the payout; failure removes the entire unbanked haul and the stated integrity, leaving banked salvage untouched. A risk that could kill the Walker is unavailable. The revealed die roll is compared explicitly against the shown chance.

Success pauses on a result screen with cash-out and inspect-next-risk actions. Inspecting the next risk lowers chance by 9–15 percentage points (floor 25%), raises payout by 4–9 salvage and raises damage by 1.5–2.5% maximum integrity (rounded up). Inspecting is not a roll. Four attempts maximum; a fourth success banks the haul and ends the event. Leaving, including after failure, records that variant's fragment permanently. Overtime contributes three of the archive's six fragments, with no statistical bonuses. Lore is consistent; probability and stakes vary.

**Iven's salvage bench** permits one repair and one item-copy purchase, each optional. Repair costs 12 salvage, restores up to 25% maximum integrity, clamps to missing health and cannot be bought at full health. Up to three distinct owned item definitions are offered, prioritizing equipped items and each definition's highest owned eligible rarity. Copy prices Common through Epic are 12 / 18 / 26 / 36. Basic actions, starter fists, modules and Legendary copies are excluded. A purchased copy follows existing three-identical-same-rarity fusion, including host/module ownership and contribution transfer. Stock is fixed for the visit; no service rerolls. These prices and event ranges are initial tuning, not a proven economy.

Expedition saves atomically at frozen checkpoints and after reward, equipment, module, reroll, event and purchase changes. Save & main menu is available at checkpoints/stops. Leaving during combat resumes the last reward checkpoint. Starting a new Expedition replaces the stored run; Quick Run does not. Victory or defeat clears that run's checkpoint; recovered records persist. Saved random positions preserve event rolls and offers, so ordinary reloads cannot reroll them. The versioned snapshot restores item identities, shared ownership, counters, selected roads, actor/bone poses, severed joints, motion and queued impulses. PhysX is not promised bit-identical across sessions or hardware. Failed writes keep the previous file; unsupported or corrupt saves are rejected without consuming them. Native verification is documented in QA/expedition-stops-verification.md.

## Deadeye additions and synergy clarity

The reward flow now shows one contextual **With [equipped item]** explanation. A white effect badge and underline identify that partner when its tile is visible. These use explicit producer/consumer rules, not matching theme tags. Stored items, incompatible replacements and displaced partners do not count. The character-sheet hover adds up to three equipped relationships. Rarity borders and cyan valid-drop guidance retain their separate meanings.

Actual Conductive discharges, gathering follow-ups, collision damage, lifesteal, reload guards and stored haste can show a small combat payoff panel. Only one cue is visible, for 1.6 real seconds; at least 1.9 seconds separate cues, with a five-second repeat limit per message. No event queue accumulates. These cues do not alter targeting, damage or action order and are disabled during simulations.

**Suppressive Volley — ability.** Common: 12 damage, 13m range, 0.75s action, 0.70s stagger, three targets in a 12-degree half-angle fan aimed at the chosen reachable target. No knockback. Damage follows normal rarity multipliers; each rarity step adds 0.15m reach, two degrees of half-angle and 15% of the base stagger. Focused reduces coverage to one target for 50% longer stagger. Echo uses the existing weaker opening and one weaker primary-target repeat. It neither consumes ammunition nor requires a gun.

**Recoil Harness — armor.** +20 integrity at Common, rarity-scaled. Actual ammunition replenishment arms one shared block across both hands; full magazines do not qualify. Common block capacity and subsequent bonus shot are both 12, following normal rarity multipliers. The guard lasts six seconds, plus 0.6 seconds per rarity step. Other barriers absorb first. Actual absorption spends the entire guard and primes one later gun hit; remaining block capacity is lost. A refill refreshes rather than stacks; paired refills arm once. Melee and ability damage do not consume the shot. A lethal base gun hit preserves both the charge and that originating action's proc allowance: the next surviving gun target can consume it, including a piercing or ricochet contact, the other hand, or a later action. It spends once, with damage and kills attributed to the armor.

These are initial authored values. The approved charge-preservation recommendation from `QA/v076-balance-review.md` is implemented in 0.7.7; matched before/after results are in `QA/v077-balance-review.md`. Volley, Recoil's numbers and all other defenses retain their 0.7.6 values. Further numerical tuning requires evidence and approval.

## Final stand: the Pursuer

After the wave-seven checkpoint, the Walker stops, turns 180 degrees and holds his ground. A 6.5-second reveal slowly orbits the camera behind his new facing, revealing a giant approaching along the corridor he just crossed. The implication is that it has been following him; the actor is created out of view immediately before this scene, with no actor or simulation cost during earlier waves.

The giant uses a 4.5× armored silhouette. Twelve initial followers are staged, concealed, behind it before the camera turns. The giant is already lumbering forward from the first reveal frame; its stride phase carries straight into combat without restarting. The giant and these followers animate and advance during the reveal while gameplay clocks, attacks, health and ultimate recharge remain frozen. Pause/resume and restarting work during the reveal. Headless runs skip the real-time presentation delay while reproducing its final actor positions.

The Walker remains anchored for the entire fight; the five-slot sequence and independent ultimate retain their existing behavior. The giant approaches at 1.05m/s before physical friction and stops within fist range. Its heavy strike has a 1.5s windup, 2.4s total action and 2.2s recovery, using the previous boss's 1.8× enemy damage. Boss health remains 24× base enemy HP with the wave multiplier. The existing 2.5s control window every eight seconds is retained; ordinary damage, stagger, healing and kill attribution still apply.

Reinforcements arrive only from the distant horizon behind the giant, in groups of three every 1.6s during the arrival period, within the existing live-enemy cap. They spread across the corridor and steer around the giant toward the Walker. There are no finale side-door arrivals. The corridor extends backward far enough to keep these concealed arrivals on physical ground. The camera, ordinary-enemy repositioning and rear death boundary reverse together; the boss is excluded from rear-boundary deaths. Defeating the giant completes the run.

This replaces the ordinary Warden spawn in wave eight. Checkpoint previews say "Final Stand" without spoiling the reveal. The combat HUD shows the final stand and boss health rather than a cleanup countdown. Other item tuning, reward counts, route choices and ultimate progression remain unchanged.

## Branching encounters

During waves 2 and 5, the corridor ends at a literal Y-junction. Two roads diverge by 32 degrees to either side, each with its own physical floor, walls and covered entrances. They stay separate. The next fork extends whichever road was selected. Walking and fighting continue. Short signs show simple icons and **Shields / More gear** or **Volatiles / More abilities**. A/D, left/right arrows or a click changes the highlighted road until the six-combat-second deadline. The left road starts highlighted and is taken automatically if no input is given. Selection can be changed freely before the deadline; the lock is final and cannot reroll rewards.

The junction is prepared 16 meters ahead at the start of the wave. Its countdown starts when the Walker reaches the approach (six seconds of maximum walking speed plus one meter before the split), rather than at a fixed wave time. The camera widens to show both exits, then turns and returns to its normal framing along the chosen road. Enemy entrances, navigation, corpse shoves, rear boundaries and the Pursuer use the road's direction. Existing actors and bodies stay in world space; the original corridor ends at the junction. During the ten seconds from countdown activation, 2x/4x play temporarily runs at 1x; the saved speed resumes afterward. 0.5x and pause remain available, and pause freezes the deadline. Hitstop also pauses combat time. A checkpoint waits for the decision if necessary. Practice and tutorial encounters do not offer forks. The larger multi-act destination graph and save/resume remain future work.

At the following reward checkpoint, Shield Line emphasizes equipment (weapons, armor or rigs); Volatile Breach emphasizes abilities. Two distinct offers match the emphasis and the third is an unlocked wildcard. An owned upgrade bundle is preferred in the emphasized pair when available. Rerolls retain the emphasis and ordinary rarity odds. The choice grants no additional item picks or rerolls. Other checkpoint drafts remain unchanged: 13 item picks and two augment picks per completed run, with the first ultimate drafted after wave 3.

The route affects the upcoming wave only (3 or 6), then ordinary formations return. Roughly one in four eligible non-shooter arrivals becomes the route's enemy type. Shield-line special arrivals favor the horizon; volatile arrivals favor side doors. All actors still enter concealed; shooter frequency and base spawn cadence are unchanged.

- **Shield bearer:** visible shield reduces frontal damage by 50%. Any successful stagger or launch opens the guard for two seconds; subsequent hits deal full damage. The first staggering hit still meets a closed guard. Rear hits bypass it. No immunity or special required item.
- **Volatile carrier:** amber canisters identify a launch opportunity. Launching a living enemy or corpse arms it. First valid impact (body or world) or the 1.3-second flight timeout detonates it once, killing the carrier if still alive. Up to four nearby enemies within 3.5m receive 26 damage scaled by flight energy plus knockback/stagger. The blast cannot launch another carrier. It shares the original six-hit cascade budget and twelve-derived-hit action budget, retains the launching item's credit, and does not hurt the hero.

Ordinary simulation policies alternate routes deterministically by seed/checkpoint to cover both paths. Fixed-loadout controlled experiments intentionally retain the standard encounter schedule for comparable balance evidence; they do not model drafting or route difficulty. Rifle remains at 42 damage. Duelist now guards three damaging hits, following approval of the paired comparison. Fixed experiments may explicitly select a route; ordinary drafting and route rewards retain their rules.

## Run and sequence

The Walker advances automatically, viewed from behind and above. A run has eight waves with frozen checkpoints. Entrances remain concealed side doors and the horizon. The level extends beyond the full run so later horizon arrivals remain over physical ground. Three-wave QA remains available with `-vectorQA`; add `-qaFullRun` for eight waves.

The five freely reorderable positions contain two persistent weapon basics and three drafted abilities. Empty positions are skipped; an occupied action waits for a reachable target. There is no sequence Auto toggle, mana system, injury action, or longer sequence.

Basic 1 uses mount 1; Basic 2 uses mount 2. Empty mounts share one owned starter-fist item. Matching adjacent one-handed families (fists, swords, hammers, guns) attack together, including position 5 → 1. Guns includes pistol and scattergun; a rifle occupies both mounts. A linked pair starts only when each hand can reach a target, prefers independent targets, and completes before progression. One target may serve both hands if both can reach it. Reversing pistol/scattergun order cannot spend the shorter weapon's turn out of range. Separating the basics permits independent turns and longer-range opening fire. Different families execute separately. Ordinary paired weapon damage is not halved.

A two-handed item occupies both mounts, groups the two basics adjacently, and executes once. Drag either basic to move the locked group. Both attacks cannot carry separate sockets on that one item. Equipping a one-handed replacement stores the two-handed item and frees the other mount. Weapons remain visible in their mounted hands throughout ability and ultimate casts.

Runs start with an empty ultimate mount. Ultimates are excluded from all early item offers and rerolls. Checkpoint three (after wave three) replaces its mixed item reward with a choose-one-of-three ultimate draft using the normal rarity odds, then retains its separate augment draft. Opening this dedicated draft unlocks ultimates in later equipment/discovery offers. Equipping the first ultimate starts its full countdown. Ultimate Auto/Manual remains separate. U toggles; F queues a ready manual ultimate. A queued ultimate waits until the current turn and preparation finish, preserves the next sequence position, and resets its timer on completion. Changing the equipped ultimate at a checkpoint starts a full countdown. Recharge periods are 12 / 16 / 15 / 18 seconds for Singularity / Tempest / Cyclone / Redline.

Queued ultimate eligibility uses the item's actual rarity-scaled range. Tempest's first contact uses that same range; subsequent jumps keep their existing reach and target cap. Common ultimates do not receive higher-rarity reach.

## Rewards and checkpoint editing

| Point | Required drafts |
| --- | --- |
| Opening | Two separate pick-one-of-three abilities |
| After wave 1 | Third ability, then weapon |
| After wave 2 | Mixed, equipment |
| After wave 3 | Ultimate, augment |
| After wave 4 | Mixed, equipment |
| After wave 5 | Mixed, augment |
| After wave 6 | Mixed, equipment |
| After wave 7 | Mixed |

Total: **13 item choices plus 2 augment choices**. No random augment drops are inserted elsewhere. Every pick is claimed exactly once. Pending drafts are shown before Let's fight. Edit after pick keeps the character sheet open after a claim; otherwise a valid direct equip/storage drop advances automatically. Both flows preserve all required drafts.

Ordinary mixed rewards provide an owned-item duplicate bundle, a limited tag-based build-support candidate, and a distinct discovery item. These are opportunities, not guarantees. Equipment drafts can support an empty armor slot and never contain modules. Rerolls bank; one is granted at each new checkpoint, not every extra draft. Each offered item's rarity rolls independently: Common 55%, Uncommon 27%, Rare 12%, Epic 5%, Legendary 1%.

Ordinary checkpoints use one persistent workbench: three compact rewards above the walker with six equipment mounts and named storage cells; there is no reserved suggestion column, and the five-action sequence and separate ultimate always stay below. No Manage Build toggle is needed. Hover highlights compatible destinations; select an item and hover a compatible slot for its exact before/after, then click that slot or drag to commit. A compact comparison appears on destination hover after selecting an item. It stays readable while the pointer enters it, with scrollable mechanics, socket changes and synergies; it closes on leaving. Reward hover only highlights compatible destinations. Hover details fit into unused portrait space when needed so they never cover reward cards, equipment mounts, stored items or sequence targets. Replaced items are named under TO STORAGE. Two-handed comparisons show both existing hands and mark both mounts and affected attacks with the incoming item's name. Storage has category filters, full rarity labels and twelve named items per page at 720p. Rewards select on single or double click; the explicit primary action and Enter use the same selected-source rules. Owned items keep their quick double-click action. Invalid destinations cannot execute a different action from their preview.

The workbench is an in-universe Dead Letter Office field tablet. A graphite bezel surrounds teal diagnostic glass for the walker, warm woven cargo panels for storage, and brushed blue metal for the sequence. Filled item cells and recessed icon wells separate contents from the section material. Rarity uses its existing colors on the left rail and written labels; cyan outlines mark interactions, and the primary equip/continue action has a solid cyan fill. Small text is brightened for contrast on filled panels. The generated four-material atlas has no baked text or controls: nine-slicing keeps corner sizes fixed while the live layout scales from a 1280x720 reference. Taller displays add storage rows (12 to 24 cells per page) and distribute equipment mounts vertically; ultrawide displays widen the two panels. Character, storage and sequence stay visible together, and there is no permanent suggestion panel.

Fusion previews execute the real receive/move rules on a detached item graph, preserving live items, sockets, events, RNG and saves. Cards show the final rarity (including chained fusion); affected slots and consumed visible copies highlight. Three matching copies still fuse automatically, including when choosing Store. The result merges three icons into one on the taken reward card and pulses the upgraded slot; reduced motion uses a static result. Mixed rarities never produce a false upgrade callout, Legendary never fuses, shared starter fists count once, and bundles retain their promoted keeper plus lower-rarity spare. This is presentation and input clarification, not a change to equipment, balance or fusion rules. The guided tutorial retains its full-sheet coach and shares the production placement handlers. Keep editing / Continue after pick retains the player's existing preference.

After a completed wave, Last wave details is available directly in the checkpoint header. It contains damage, healing, prevented damage, collision kills, per-item results, reload/target/readying delays and recorded synergy triggers. Repeated target-wait warnings remain beside the persistent sequence. The snapshot remains unchanged while equipping or fusing at that checkpoint; new runs clear it. Blocks include passive resistance in the total, with individual effect blocks in the table. Paired reload timers overlap and are not additive wall-clock delay. Repair motes count as healing. Edit after pick retains its existing behavior.

Three identical items of the same rarity fuse to the next tier. Power factors are 1 / 1.2 / 1.5 / 1.9 / 2.5. Legendary is capped. The keeper is the earliest equipped copy, with the shared starter fists preferred; kills and contributions merge. Fusion feedback compares actual before/after rarity and stats. Modules are the exception: no module rarity, currency, or fusion.

## Item identities

All identities function at Common. Higher rarity improves relevant stats and the authored effect. Weapon augments use the single socket as their primary opportunity cost; ability augments retain explicit conversions/tradeoffs. Profiles and signature identifiers live in `LoadoutCatalog.cs`; `AuthoredActions.cs` and `CombatSignatures.cs` execute them. Family membership is compatibility, not an identical attack definition.

| Slot | Item | Common identity / trigger | Tradeoff / limit | Rarity direction |
| --- | --- | --- | --- | --- |
| Ability | Arc Bolt | Chain a discharge through nearby targets; stagger adds damage. | Jumps require nearby reachable targets. | Damage and the authored control, area, mark, launch or barrier profile. |
| Ability | Breaker | A broad palm strike that staggers the front crowd. | Limited reach; rear enemies are outside the cone. | Damage and the authored control, area, mark, launch or barrier profile. |
| Ability | Conductive Brand | Mark a group for later lightning discharges. | Low immediate damage; requires a later consumer. | Damage and the authored control, area, mark, launch or barrier profile. |
| Ability | Counterguard | Create a barrier; absorbed damage empowers the next basic turn. | Only absorbed damage charges the payoff; one capped bank. | Damage and the authored control, area, mark, launch or barrier profile. |
| Ability | Force Push | Repel nearby enemies and fallen bodies. | Can push targets beyond the next melee action. | Damage and the authored control, area, mark, launch or barrier profile. |
| Ability | Gravity Well | Pull nearby enemies toward one gathering point. | Gathering does not guarantee a subsequent hit. | Damage and the authored control, area, mark, launch or barrier profile. |
| Ability | Mass Driver | Aim one body through a bounded collision cascade. | Needs a close primary target; limited shared collision budget. | Damage and the authored control, area, mark, launch or barrier profile. |
| Ability | Reaping Cut | A projected cutting arc; weakened targets take extra damage and lethal hits sever. | Slower commitment; bonus is damage, never automatic execution. | Damage and the authored control, area, mark, launch or barrier profile. |
| Ability | Steel Jab | Quick interrupt; bonus impact against an attacking enemy. | Short reach; one target. | Damage and the authored control, area, mark, launch or barrier profile. |
| Ability | Vector Tether | Pull targets into a narrow forward corridor. | Long thin setup instead of a compact cluster. | Damage and the authored control, area, mark, launch or barrier profile. |
| Armor | Bulwark Plate | Completing a sequence arms a guard. The next hit is absorbed and releases stagger. | One guard per completed loop. | More guard capacity and pulse coverage. |
| Armor | Duelist Jacket | A reload or sever guards three damaging hits; only the first staggers. | Ward lasts 6s at Common; refresh replaces charges, fully blocked hits preserve them. | More mitigation and retaliation duration. |
| Armor | Grounding Mantle | Lightning/body impacts generate a capped barrier; attackers hitting it become Conductive. | Requires lightning or body impacts. | More barrier capacity and mark duration. |
| Armor | Reactive Shell | Three nearby enemies trigger a barrier. Its break/expiry repels the crowd. | 8s cooldown; repulsion can disrupt a gathered crowd. | More barrier capacity and repulsion reach. |
| Boots | Arcstep Boots | Two kills from one turn mark nearby survivors Conductive. | Requires a multi-kill; once per originating turn. | More marked targets and wider coverage. |
| Boots | Loader Greaves | Shorter preparation/reloads. Replenishing ammo sends a nearby stagger pulse. | Pulse is local; a paired reload triggers it once. | Faster preparation and a wider/longer pulse. |
| Boots | Momentum Soles | Launching a body accelerates your next non-weapon ability. | One stored boost; weapons do not consume it. | Stronger acceleration and longer storage. |
| Boots | Recovery Treads | The first kill of a turn drops a repair mote. Walk near it to collect healing. | Distant kills can leave motes out of reach. | More healing and pickup reach. |
| Helmet | Capacitor Crown | A direct hit against stagger applies Conductive, once per turn. | Marks need a later discharge or Relay Coil impact. | Longer marks and stronger discharges. |
| Helmet | Salvager Visor | A launch or sever primes the next basic to pull a fallen body toward its impact. | Needs a fallen body and a later basic. | More retrieval reach and force. |
| Helmet | Surveyor Visor | Multi-target turns echo a weaker hit on the last surviving target. | Requires two different direct-hit targets; once per turn. | Stronger echo and wider splash. |
| Helmet | Tactician Visor | Hits against staggered targets transfer stagger to one neighbor, once per turn. | Requires an already-staggered target. | More stagger transfer reach/duration and direct power. |
| Rig | Amplifier | Abilities bank charge; the next basic releases one impact burst. | Requires setup before a basic; paired basics spend it once. | Larger charge bank and burst. |
| Rig | Fault Line | First body impact in a turn emits a stagger aftershock. | Requires body impacts; one aftershock per originating turn. | More collision power and aftershock coverage. |
| Rig | Overclock | Successive turns ramp tempo within the loop; wrapping resets it. | Early turns have no ramp; no ultimate recharge speed. | Stronger tempo ramp, capped at 40%. |
| Rig | Relay Coil | Body impacts consume Conductive to discharge lightning. | Needs a mark and a later body impact; arcs cannot repeat the trigger. | One extra arc at Common, two at Rare, three at Legendary; more reach. |
| Rig | Salvage Magnet | A direct sever propels the body/fragments into one follow-up collision chain. | Once per turn, with one shared hit budget and enemy identity. | More retrieval reach and launch impulse. |
| Ultimate | Razor Cyclone | 15s recharge; radial cutting burst, lethal hits sever. | Local radius; no automatic executions. | Damage and radius. |
| Ultimate | Redline | 18s recharge; refill equipped guns and accelerate six sequence turns. | No damage; a full magazine is not a reload. | Haste 20% at Common, +3 percentage points per rarity. |
| Ultimate | Singularity Burst | 12s recharge; radial damage and up to six body launches sharing a cascade. | Needs nearby bodies; shared six-hit cascade budget. | Damage, launch force and reach. |
| Ultimate | Tempest Array | 16s recharge; 52 Common damage, seven linked targets; consumes Conductive and benefits from stagger. | Requires targets within 6m jump reach. | Damage, jump reach; eight targets at Rare, nine at Legendary. |
| Weapon / 1H | Breach Hammer | A light hammer staggers and knocks the first target forward. | Less force and splash than Impact Hammer. | Longer stagger; stronger controlled launch. |
| Weapon / 1H | Compact Scattergun | Three rounds; a short cone of knockback pellets. | Short reach; small magazine. | Wider useful coverage and better pellet retention. |
| Weapon / 1H | Conductor Wraps | Fist contacts apply Conductive for later lightning. | Lower direct impact/stagger than Kinetic Fists. | Longer marks and stronger discharges. |
| Weapon / 1H | Edge Sword | Broad cuts; lethal hits sever at the waist. | Less concentrated impact than a two-handed blade. | Wider reach/arc; Rare+ launches severed bodies. |
| Weapon / 1H | Kinetic Fists | Quick close strikes with reliable stagger. | Short reach and limited area. | Uncommon: two contacts. Rare+: stagger shockwave; higher rarity improves coverage. |
| Weapon / 1H | Pulse Pistol | Six rounds; quick ranged shots. | Reload delays the next weapon turn. | Uncommon: one ricochet. Rare+: two, with better retention/reach. |
| Weapon / 2H | Execution Greatsword | A broad heavy cleave; lethal contacts sever and shove bodies. | Slow single swing; both mounts. | Wider cleave, greater reach and follow-through force. |
| Weapon / 2H | Impact Hammer | One crushing launch using both mounts. | Slow commitment and both weapon mounts. | Uncommon: area stagger. Rare+: up to three launches sharing one cascade. |
| Weapon / 2H | Rail Rifle | Four rounds; pierce aligned targets using both mounts. | Needs alignment; four-round reload and both mounts. | More pierced targets and a final-target launch from Rare. |

### Initial numeric profiles

Weapon damage / action seconds / reach / magazine at Common: Kinetic Fists 19 / .36 / 2.7m / none; Wraps 15 / .40 / 2.7m / none; Edge Sword 34 / .74 / 3.7m / none; Greatsword 59 / 1.18 / 4.1m / none; Breach Hammer 29 / .66 / 3.1m / none; Impact Hammer 48 / 1.12 / 3.5m / none; Pistol 24 / .48 / 10m / 6; Rifle 42 / .90 / 13m / 4; Scattergun 31 / .75 / 6m / 3. Weapon range adds .12m per rarity step. Kinetic Fists add a second contact at Uncommon (native duration .54s); Wraps retain their own mark behavior.

Abilities at Common (damage / action seconds / range): Jab 24 / .40 / 2.6m; Breaker 30 / .68 / 3.2m; Push 20 / .95 / 5.3m; Driver 28 / .82 / 3.5m; Gravity 14 / .80 / 6.5m; Arc 28 / .65 / 9m; Brand 7 / .60 / 7m; Tether 10 / .80 / 8m; Reaping 28 / .85 / 4.5m; Counterguard 0 / .55 / 8m. Ability range adds .15m per rarity step.

Unless an explicit milestone overrides it, effect scale S = 1 + .15 × (rarity − 1), separately from damage/stat power. Gear radius adds .15m per rarity step and gear duration adds 10% per step. Do not apply module rarity scaling: there is none. Extra weapon/ability hits use the already-scaled host damage and their authored effect coefficient once.

- Conductive: 4S seconds; discharge 10 × rarity power, modified by Focused/Afterfield as described below. Consumption clears the mark before damage. The same origin cannot reapply and consume it repeatedly.
- Counterguard: 25 × rarity power barrier for 2.5S seconds; normal conversion 80% of absorbed damage, capped at 45S. One stored next-basic payoff, no accumulation. All simultaneous barriers share a 90-point cap. This is the first isolated balance change after the 1,000-game screening run; duration, conversion and other items are unchanged.
- Tactician: +6% direct damage × rarity power; +6 damage × rarity power against stagger. One nearby stagger transfer per turn: .25s, 3m at Common.
- Surveyor: two distinct direct targets permit one 9S echo on the last surviving target, plus a .7m weak splash with at most two neighbors.
- Salvager: launch/sever primes one retrieval within 5m at Common. Retrieved body uses normal collision limits.
- Capacitor: +4% damage × rarity power, and one direct stagger-hit mark per turn.
- Bulwark: +40 HP and 8% resistance × rarity power. Loop completion arms one guard, absorbing up to 14S; .4s stagger / 2.6m pulse at Common.
- Reactive: +25 HP × rarity power. Three targets within 3m trigger an 18S barrier; 8s cooldown, 3s life; expiry/break repels nearby living targets.
- Grounding: 5% resistance × rarity power. The first lightning hit or real body impact per originating turn converts 20% of damage × S into a barrier capped at 18S for 4s. A launch alone does not qualify. Barrier attackers receive Conductive.
- Duelist: +20 HP × rarity power. Reload/sever arms three ward charges for 6s at Common; each damaging hit is mitigated by 45% × S, capped at 65%. Only the first staggers; refresh replaces charges.
- Recovery: +4% speed × rarity power. First kill per turn drops a 3S repair mote; 3m pickup, 10s lifetime, at most 24 motes. A brief visible drop precedes pickup; no passive regeneration.
- Momentum: +3% speed × rarity power. Launch arms 18% × S next-ability haste, capped at 40%, expiring after 5s at Common; no stacking.
- Loader: +2% speed × rarity power. Preparation/reload reduction 16% × S, capped at 40%; qualifying reload releases one .35s / 2.4m pulse for a paired turn.
- Arcstep: +3% speed × rarity power. Second kill of an origin marks up to 2 / 2 / 3 / 3 / 4 nearby survivors, once.
- Fault Line: +10S collision damage; one .4s / 2m aftershock per originating turn, never recursive.
- Overclock: +6% × S tempo per completed turn within a loop; reset on traversal wrap. Initial cap grows from 25% by four percentage points per rarity step, capped at 40%. No ultimate recharge bonus.
- Amplifier: one 6S charge per ability turn, up to three charges; next successful basic turn spends the bank on a 2.1m burst at Common, max five targets.
- Relay: consumes an impact target's Conductive, then arcs to 1 / 1 / 2 / 2 / 3 additional targets. 10S arc damage, 3m at Common; no arc-generated impact triggers.
- Salvage Magnet: first sever per turn launches that death identity; fragments do not create extra kills or triggers. Uses a shared six-hit cascade.

## Augment ownership and budgets

A distinct owned ability or weapon (including fists) has one socket. Armor, rigs and ultimates do not. The module stays attached to the host through sequence reordering, hand swaps and storage. Replacing/removing a module returns it to storage. A module can occupy one host only. On fusion, the keeper retains its module; consumed hosts' modules return to storage.

Both empty mounts reference the same starter fists: one host, one socket, one added module activation combining the two paired shares. Separate owned fists have separate sockets. Two-handed weapons receive one full module budget once. Distinct simultaneous one-handed hosts each receive their full module effect. Shared starter fists still own only one socket/effect. Native damage is preserved. Shared collision and per-origin derived-hit limits still apply.

Augment drafts offer one compatible ability module, one compatible weapon module and one distinct compatible option from either. Every offer has an owned compatible host. Livewire additionally requires an equipped, independently startable Conductive source; Grounding plus Livewire alone is not sufficient. Another copy is eligible only when compatible owned host count exceeds owned copies of that module. Matching module copies still obey pair budgets.

Drag modules onto highlighted compatible equipped or stored hosts. Drag the installed module icon into storage to remove. Double-click attaches only with one unambiguous compatible destination; otherwise it leaves selection pending and highlights destinations. The installed module icon is also shown on the corresponding basic. Two-handed positions share the socket presentation.

| Module | Hosts | Benefit at Common | Persistent cost and limits |
| --- | --- | --- | --- |
| Follow-through | Jab, Breaker, Volley, Conductive Brand, Drain Brand | Next-weapon contact: 0.4S stagger (2.2m, max5), 3 Conductive marks, or 2/2/3/3/4 Siphon marks | Immediate stagger 55%; Brand 2 immediate marks; Drain 1. One shared preparation; replace, never stack; preserve until living targets qualify |
| Focused | Breaker, Arc, Brand, Reaping, Drain, Volley, Push, Tether | Stronger concentrated native effect; Push force +50%; Tether reach +2m | Narrower native coverage/mark counts; Volley 1 target; Push 35-degree half arc for living enemies and corpses; Tether 30% narrower corridor |
| Echo | Jab, Arc, Reaping, Volley | One primary-only repeat, .35S of host damage; +.22s | Opening ×.8; never repeats whole cleave/chain |
| Afterfield | Gravity, Tether, Brand, Arc, Reaping, Drain | Fixed 2s area; six distinct targets. Support ticks every .4s; damage pulses at .65s and 1.3s for 17.5% host damage | Opening damage 65%; pull and Drain strength 65%. Arc max3 contacts/pulse; Reaping max6, native weak-target bonus/severs, no repeat stagger. One field/owned host; recast replaces |
| Split Payload | Driver | Up to two launches, one shared six-hit/exclusion budget | Each impulse ×.65; still executes with one eligible target |
| Backwash | Push | Surviving affected living targets return 45% toward original positions over .32s | Outward ×.65; return ends before advancement; no corpse/untouched return |
| Discharge | Counterguard | 55% absorption converted on barrier break/expiry, cap 30S, 4m forward cone, max 5 | Replaces 80% next-basic bank; no simultaneous bank |
| Anchor | Gravity, Tether | .25S-second stagger only after at least .25m actual movement | Pull ×.7; resistant/blocked targets may not qualify |
| Flurry | Fists | Two .15S follow-up contacts in the normal action | Full opening damage; no extra action time; same primary and origin |
| Palm Drive | Fists | First contact shoves with 6 + .6 per rarity step | Full native damage; spacing can change; no cascade |
| Crosscut | Swords | .35S return cut; max 4 targets | Full opening damage and normal timing; shared death identity and proc limits |
| Hooked Edge | Swords | Pull the first surviving struck enemy inward with force 8S | Native reach and cleave retained; no untouched/corpse retrieval |
| Groundbreaker | Hammers | 4m ground wave; max 3 extra targets, .45S stagger | Full native launch force; descendants cannot emit waves |
| Piledriver | Hammers | Primary launch gains .35S extra impulse | Native splash/additional launches retained; normal shared collision caps |
| Bore Rounds | Guns | Bounded line penetration added to native ricochets/scatter; rifle adds penetration | No focusing delay; native scatter cone retained; line cap 2–4 (rifle max6) |
| Breach Load | Guns | Real refill arms one .4S stagger burst, 2m + .15m per rarity step, max5 | Normal 1.2s reload before Loader; one armed burst, consumed once |
| Livewire | All fists, swords, hammers, guns | A surviving direct-contact target discharges its existing Conductive mark at full strength; can feed Grounding | One discharge per owned weapon per action. Distinct paired hosts get one each; shared fists / two-handed host gets one. No native damage or timing penalty; needs a mark; lethal/unmarked contacts preserve eligibility |

Shared next-basic payoffs, Amplifier, Overclock and gear triggers treat a pair as one turn. Sequence lead resolves first, then its partner: this stable ordering determines primary shared payoff and mark consumption. Follow-ups remain within their origin; derived effects cannot generate recursive copies of themselves. Additional derived hits share a per-origin budget of twelve. A paired reload triggers Loader once. Redline only arms Breach if it actually restores ammo.

Afterfields retain the original action's attribution, twelve-derived-hit cap, and shared healing budget. They do not repeat a complete chain, grant another sequence turn, or refill Amplifier/Overclock. Arc uses the first target's original position and a 2.8m radius. Reaping retains its original cone; Drain uses a 2.8m circle. The Walker moving does not move these fields. Surveyor may complete its one multi-target echo when a later field hit reaches a second distinct target.

Gravity/Tether and their fields move Recovery Treads motes through the scene; healing still requires actual pickup. Gathering earns an assist only after a moved mote restores health. Salvager keeps a preparation until a body is available, spends on an actual retrieval, and cannot rearm from that retrieval. Follow-through prioritizes unmarked neighbors, preserves ability ownership/rarity, and shows MARKS / SIPHON / STAGGER READY on the receiving weapon.

## Encounters, information and physical rules

Wave previews correspond to the actual formation mix: dense packs; ranged crossfire; heavy front; side-door flankers; horizon lanes with ranged support; paired side-door breach packs; mixed pressure; Final Stand. Waves have authored horizon/door patterns. Waves 4–7 schedule three intervals at 0.75× followed by one at 1.75×; the four-interval mean stays unchanged. Opening waves retain steady timing; the finale retains its own pressure rules. A brief formation banner introduces each ordinary wave. Shooters carry a visible gun and use an aimed windup and distance check. The Pursuer has 2.5 seconds of full control susceptibility every eight seconds; otherwise displacement/stagger is reduced to 22%, not immune. Heavy enemies retain 65% control susceptibility. Boss health/control state is visible.

Stance changes take .28s before Loader; native reload 1.2s. Pair delays complete before attack progression. Amber tile bars show real RELOADING, READYING and WAITING FOR PAIR time. ECHO and BACKWASH show their actual extension. Weapon follow-ups fit inside the native turn and do not add a delay. Unbounded target/range waits have no invented countdown. Small armed and consumed states explain the next-basic payoffs.

Stagger uses target intent interruption, Conductive uses a persistent lightning shape, barriers use a local outline, and geometry footprints correspond to real cones/corridors. Pull paths and physical movement identify gathering. Outgoing and return cuts use different direction/color. Reload bursts occur once at the real impact. Icons and labels supplement color. Native frame sequences and simulation traces are review aids, not a substitute for player readability testing.

Fixed-step time, speed (.5/1/2/4), pause and checkpoints retain their contracts. Ragdolls and authored waist fragments persist until a new run. Walking capsules ignore settled bodies, with one-way shoves; launched bodies temporarily collide. Cascades have six shared hits, an exclusion set, at most two extra hops and declining energy. One enemy identity produces one kill across all fragments.

Kills and contributions belong to owned items and follow storage/movement/fusion. The recap includes direct/collision damage, control, absorption/repair, reload/preparation/range waiting, augment damage and setup assists. Gather/pull assistance requires a follow-up within three seconds; assists do not add kills. Counted interaction explanations cover Conductive consumption, Counterguard/Amplifier/Follow-through payoffs and reload-armed Breach Load.

Combo scoring is unchanged: 100 base points (200 heavy), three-second banking window, bulk/chain/streak bonuses up to ×10. Checkpoints and run end bank once.

## Archetypes and remaining hypotheses

Iron Saint uses stagger, guards and fists; Vector Savant arranges targets and bodies; Storm Conductor prepares and consumes Conductive; Sever Artist creates and reuses severed bodies; Wrecking Saint concentrates impacts and collision chains; Deadeye Engine uses lines, magazines and reload payoffs. These are overlapping combinations, never classes, set bonuses or equipment restrictions.

Required hybrid fixtures include Human Pinball, Thunder Freight, Shrapnel Ballet, Ballistic Funnel, Cut & Carry and Close Quarters. Matched-rarity comparisons cover distinct modules, identical modules, one augmented partner, shared fists, separated basics and two-handed swords/hammers/guns. Read the measured results before claiming balance. More targets, raw damage and control are different benefits; reward investment and reload exposure matter.

Normal enemy damage is initially 3.2, HP 40 with +3.5% per wave; heavies multiply HP by 1.9. The Pursuer uses ×24 HP before the wave multiplier. Grounding conversion, paired DPS, two-handed opportunity costs, high-rarity crowd control and eight-wave pacing remain tuning hypotheses. Procedural models, authored cuts and animations remain prototype art. Arbitrary mesh slicing and permanent progression are outside this update.

## Engine-only balance experiments

Headless batches run the production fixed-step combat and PhysX code with cosmetic rendering disabled. Each worker reuses its process but resets all run actors, ownership and combat state. Random, balanced and four synergy-weighted drafting policies exercise different builds; these are test agents, not optimal players. CSV/JSON output separates defeats from invalid runs and timeouts, records per-item contributions, and supports matched-seed before/after comparisons. Optional balance JSON overrides numerical hypotheses without recompiling. See SIMULATIONS.md for commands and limits. Full ragdoll physics remains CPU-intensive; three-wave sweeps are faster, while eight-wave runs exercise both augment choices and the boss. Simulation results cannot establish visual quality or enjoyment.


### Item identity and fusion readability (0.6.2)

Three copies of the exact same definition at the same rarity fuse automatically across equipped gear and storage. Different rarities do not contribute to that set. Each physical item counts once, including a two-handed weapon or the shared fallback Fists. Legendary is the cap. Augments retain the approved host-scaled, non-fusing contract.

Every definition has stable artwork. Rarity changes the border and written tier, not the artwork; category glyphs have one meaning across all surfaces. Stored cards show their tier initial and matching-copy count. Reward previews include incoming copies, show when they will fuse and retain leftover-copy information in the detail panel. Hover details list other-rarity copies separately, and matching owned copies highlight together. Storage sorts by type, item and rarity without altering ownership or fusion priority.

The optional Icon Key explains item types, rarity progression and labeled synergy symbols. A shared symbol means a shared synergy concept, not a promise that every item creates or consumes it in the same way; the effect description states the actual interaction. No balance, rarity odds, fusion thresholds or augment mechanics change in this presentation update.


### Visible effects and combat HUD (0.6.3)

Each pick-three card shows one plain-language effect line below its art/stats and above fusion progress. Both checkpoint and combat sequences show the same concise effect copy; basic cards resolve their equipped weapon or fallback fists, and augmented hosts describe the modified action. Full numerical rules and tradeoffs remain in hover details. Empty equipment mounts show their slot label and empty status without artwork; empty weapon mounts explain that basics use fists.

Combat UI uses 80% of the previous scale with 66%-opaque panels and a lighter sequence backing. Checkpoint, pause and recap scales remain unchanged. An empty ultimate mount shows the checkpoint-three milestone instead of a countdown or usable controls.


### Enemy pressure and rear boundary (0.6.4)

Ranged opponents use a 15% chance on waves 2/5/8 and 7.5% on other eligible waves, after the heavy-enemy roll. Wave one has no shooters. This halves the previous odds. Attacks require visibility within the combat view; the bottom 20% is reserved for the action HUD. Enemies outside view or more than 1.8m behind the walker stop attacking and walk toward a forward flank, preserving separation and physics. They rejoin normal movement once visible and forward again. Ranged windups require a clear world line to the walker; loss of visibility cancels before damage. Fast sims retain their documented world-occlusion approximation.

Primary target selection first considers reachable enemies with at least two damaging hits in the last six combat seconds. Among them it prefers decayed damage pressure; otherwise it chooses nearest, with stable ID tie-breaking. Actual health damage records pressure; fully absorbed hits do not. Range, world visibility and independent paired targets remain constraints. Chain jumps and area geometry retain their authored rules.

The rear death boundary follows the camera's bottom floor intersection with a further 3m cushion, and is never closer than 8m behind the walker. Only enemies beyond it and fully outside the camera (including airborne heads) die. Entry passages are excluded. Living enemies remain threatening in the rear cushion and walk back into view. Boundary deaths use ordinary ragdolls, scoring and on-kill rules. The latest displacement source owns the kill, including fusion resolution; no artificial damage is added to its contribution. Unattributed environmental deaths are counted separately, never assigned to a random weapon. Each enemy dies only once.

The 1,000-game final screening improved first-three-wave survival from 58.5% to 82.8% against released 0.6.3. Proposed Counterguard duration and Duelist ward changes remain unapplied; see QA/v064-balance-review.md.


## Impact identity — implemented in 0.6.5

Every damaging contact has a source, contact point and direction. Living reactions are pose overlays; authored damage, health, cadence, ammo, cooldowns and stun durations are unchanged. Defeated bodies receive localized physical impulses and angular motion. More expressive corpse motion can change Full-mode collisions; this is not a claim that physical balance is identical.

| Family | Physical/presentation response |
| --- | --- |
| Kinetic Fists, Steel Jab | Directional torso/head snap, concentrated contact sparks and punch sound. |
| Edge Sword, Reaping Cut | Diagonal cut trail; lethal hits disconnect the nearest anatomical joint at the contact. |
| Execution Greatsword, Razor Cyclone | Broad blade plane can detach up to three crossed joints, splitting waist/head/arms/legs into persistent pieces. |
| Impact Hammer, Breach Hammer, Breaker, body impacts | Torso folds down, knees buckle while alive, lethal bodies tumble with localized torque; debris and a ground impact ring. Existing launch/cascade budgets remain. |
| Pulse Pistol, Rail Rifle, Compact Scattergun | Shooting-arm recoil, directional impact sparks, localized ragdoll kick following the shot. Existing ricochets, penetration and pellet cones remain. |
| Conductor Wraps, Arc Bolt, Conductive Brand, Tempest, conductive discharges | Jagged arcs, bounded live limb jitter and short death spasms; no additional stun or damage from the presentation. |
| Gravity Well, Vector Tether | Body leans into the actual gathering/pull direction. |
| Force Push, Mass Driver, Singularity | Body snaps with the actual force; existing launches carry bodies into physical cascades. |
| Counterguard | A visible hexagonal shield appears on creation and flashes when it absorbs a hit. |
| Redline | Hands/weapons vent orange charge at activation and during its six empowered turns. |

Severing uses the current mannequin's anatomical seams (waist, neck, shoulders, elbows, hips, knees). It is not arbitrary runtime mesh slicing or soft-body crushing. A two-handed blade chooses extra cuts by plane intersection, not random body-part rolls. All pieces retain the original enemy identity, kill credit, corpse lifetime and walking collision rules. Rarity modestly strengthens visual/death reaction intensity. Reduced Motion reduces jitter and suppresses added camera shake/hit stops.


## Defensive tuning — 0.6.6

Counterguard's base lifetime is 2.5 seconds, scaled by its existing rarity/effect factor. Common capacity remains 25; bank conversion remains 80%, with the existing bank and total-barrier caps. Its action duration is unchanged.

A qualifying reload or lethal sever refreshes Duelist Jacket to three ward charges for six seconds at Common, with the existing rarity scaling. Each charge reduces a damaging hit by 45% at Common, capped at 65% with rarity. Only the first mitigated hit staggers its attacker. Fully blocked hits preserve both the charge and first-hit stagger. Refreshing replaces the charge count, never adds to it; a full magazine does not qualify as a reload. The combat status shows remaining ward hits, and item descriptions include charges, duration, mitigation and refresh behavior.

## Siphon and weapon-augment balance (0.6.7)

Approved implementation: weapon augments add effects without weakening native attacks. Paired one-handed hosts retain full augment budgets; shared fists/two-handed weapons still have one socket. Ability-module conversions remain explicit. Focused also fits Drain Brand: two marks with 40% stronger bonus Lifesteal. Offers show a compatible host icon, effect sentence and before/after tooltip; installed sockets show the module art.

Counterguard retains its 25-point Common barrier, 2.5-second base duration and 80% bank conversion. The stored bank hits one enemy at 100% and up to four others at 25%, retaining the existing radius and caps. Amplifier's separate contribution remains full on every target. Discharge remains a separate conversion.

Lifesteal returns a percentage of actual damage to living enemies as health. Sources add together; overkill/corpse damage never heals. Ordinary actions, simultaneous pairs, follow-ups and all delayed collision descendants share a 1% maximum-health healing budget by originating action. Healing cannot exceed missing health or recursively generate damage. Harvest has its own displayed budget. Character-sheet Lifesteal includes equipped sources and Reclaimer's current low-health bonus; conditional enemy marks are explained in item details.

| Item | Common identity | Rarity progression |
| --- | --- | --- |
| Siphon Blade / 1H sword | 30 damage / .74s; 4% Lifesteal from this blade's own damage. Cuts apply Siphon; one sever per action spreads it within 3m. | Lifesteal and mark bonus 4/5/6/8/10%; damage uses normal rarity; longer marks, wider spread/cleave. |
| Drain Brand / ability | 8 damage / .65s; marks 3 targets for +4% Lifesteal against them for 4s. | 3/3/4/4/5 targets; bonus 4/5/6/8/10%; duration uses effect scaling. Strongest active mark refreshes, never stacks. |
| Reclaimer Armor | +20 HP and +3% global Lifesteal; this armor's contribution is multiplied by 1.5 below half health. | Normal HP rarity scaling; Lifesteal 3/4/5/6/7% before the 1.5x low-health bonus. |
| Predator Boots | +2% action speed. Actual healing stores 12% haste for the next ability. | Normal speed scaling and effect-scaled haste. One charge; no stacking or overheal triggers; weapons/ultimates preserve it. |
| Harvest / ultimate | 38 damage, 7m pulse, 16s recharge; heals 20% of actual damage up to 8% max HP. | Damage/range/effect scaling; healing limit 8/9/10/11/12% max HP. |

All five use normal rarity odds and three-identical-same-rarity fusion. Harvest remains excluded until the checkpoint-three ultimate draft. Siphon uses a crimson droplet-plus symbol; category icons and rarity borders retain their existing meanings. Five distinct raster artworks and shared summaries cover every UI surface. Healing contribution is reported separately from damage prevention.

The catalog now contains 10 weapons, 11 abilities, 14 armor pieces, five rigs, five ultimates and 16 augment modules: 61 identities including modules. No global enemy damage, health, spawn cadence, ultimate unlock or rarity odds change in this pass. See QA/v067-balance-review.md for measured results and limitations.


### Controlled sustain balance (0.6.8)

Siphon Blade no longer grants global Lifesteal. Only damage credited to that blade (including augment follow-ups and delayed collisions) gets its native drain. Each paired blade uses its own rarity; an offhand blade does not donate its percentage to another weapon. Blade-applied marks still allow any later damage to drain the marked target. Reclaimer is the persistent global Lifesteal source, with 3/4/5/6/7% by rarity and a 1.5x contribution below half health. The shared 1% max-HP originating-action budget is unchanged; percentages are potential healing before this limit and missing-health clipping. The character sheet explicitly labels global Lifesteal.

Redline now accelerates six sequence turns, retaining its 18-second recharge, ammo-refill behavior and 20/23/26/29/32% haste. The ultimate activation consumes no charge; a paired action consumes one. Harvest stays at 16 seconds and an 8/9/10/11/12% max-HP pulse budget. See QA/v068-balance-review.md for isolated changes, matched controls, normal-draft retests and the limits of Fast physics.

## Target waiting and combat flow (development after 0.8.0)

Every continuous target wait of at least 0.5s counts as one pause. After 0.35s, the combat bar identifies the limiting action as OUT OF REACH, PATH BLOCKED or AWAITING ENEMIES; its linked partner shows WAITING FOR PAIR. These untimed states never invent a countdown. A visible out-of-range opponent gets a quiet amber distance marker and the waiting action's reach outline. Concealed entrances and offscreen opponents receive no marker. The cue clears on action start and is hidden while paused. Reduced motion retains the same static outline.

Item attribution separates actual out-of-reach time, obstruction time and arrival lulls. The existing serialized `rangeWait` remains total target waiting; `outOfReachWait` and `obstructedWait` classify it, and the remainder is arrival time. Only actual out-of-reach time can trigger a checkpoint build warning: at least 3s and 10% of the wave, plus two target-wait episodes or at least 6s out of reach. A paired wait belongs to the limiting weapon once. Snapshots remain frozen during checkpoint edits and fusion preserves the classification totals. The order always stays where the player put it.

The Pursuer approaches a 2.4m stopping point (about 2.43m after full-physics floor friction), with capsule clearance and margin inside Common Steel Jab's 2.6m reach. This replaces the old 2.55m desired stop / approximately 2.58m settled gap. The stationary hero, boss attack timing, speed, control windows, displacement and authored weapon ranges are preserved. Knockback can still deliberately create a gap. This pass does not change ordinary enemy orbit radii, add automatic skips, or introduce a new combat resource.

## Onboarding and shared drop guidance (0.7.3)

Play enters the Office and starts the current journey. How to Play is optional, with six tasks: pick an ability, equip a weapon, fuse three matching Common copies, attach Echo to Arc Bolt, reorder the sequence, then watch a 16-second practice fight. Players use production inventory controls. The two-handed choice teaches moving the locked pair before placing an ability first. Each task waits for completion; Escape exits. Practice can finish after eight seconds and three casts. Starting a real run resets its equipment, counters, enemies and drafts, restoring the player's previous speed and edit-after-pick preference. No tutorial rewards carry over.

The same destination guidance runs in ordinary checkpoints. A dedicated ability draft outlines the sequence and its empty targets without requiring hover. Hover, selection or drag narrows the glow to compatible destinations: basics/hand mounts for weapons, the correct armor/rig/ultimate slot, or compatible host/socket for an augment. Storage is a secondary destination where the draft permits it. Invalid destinations stay unlit. An augment with no compatible host says Store for later and its primary action stores it; ambiguous hosts require an explicit socket choice.

UI semantics: neutral category icons plus written type; rarity colors only on rarity borders, labels and fusion tiers; cyan for interaction and progress. Existing item artwork and in-world VFX retain their authored colors. Short effect sentences are shared by cards and both sequence views. Exact mechanics, scaling, limits and tradeoffs appear in compact hover details at ordinary checkpoints; combat and tutorial retain delayed hover details.


## Combat record and progression review (0.8.2)

The existing results screen begins with the final damaging hit, leading incoming-damage sources, the final encounter (or largest start-to-end integrity drop on victory), and damage dealt in the final fight (or current-sequence run damage on victory). Its scrollable record includes integrity entering/leaving each encounter, lowest integrity, damage after protection, and survivors entering/leaving. The unfinished fatal encounter is retained. Incoming damage excludes absorbed damage and overkill; stop-event losses have named sources. A bounded recent-hit buffer reports the last 12 combat seconds, explicitly saying "at least" if the buffer cannot cover the whole interval. Item contribution details and existing run totals remain available below.

Checkpoint schema 7 persists this record. Earlier compatible saves resume with a clearly partial history instead of fabricated earlier damage. The new automated full-journey policy and progression reports are test tools; they do not choose the player's loadout or add another menu. Evidence and tuning decisions are recorded in QA/progression/verification.md.

## Weapon discovery (0.8.3)

The existing mixed rewards after encounters 2, 9 and 16 reserve their third card for a weapon. Select the least recently offered eligible weapon identity, breaking ties with a seeded hash independent of the reward RNG. Exclude the first two cards. Identity is per catalog item, so Kinetic Fists / Conductor Wraps and 1H / 2H sword or hammer choices remain distinct. All reward-screen weapon offers update this run's history, including passed cards and paid rerolls; shops do not. This improves access without guaranteeing a set or an upgrade.

The first two cards retain owned-copy, synergy and route-emphasis behavior. Keep the three-card choice, current reward counts, rarity roll weights, fusion rules, pair timing and 2H budgets. The discovery card contains one copy. Rerolling retains its purpose and costs the usual charge. If an unusually restricted pool has no weapon beyond the first two cards, retain the original third card without the discovery label.

The existing tablet labels the card WEAPON DISCOVERY and explains it in one line. It uses the same hover, equip, storage and fusion preview flow. Schema 8 persists offer history and the marked card; older compatible checkpoints retain their offered rewards and start history with their next reward generation.

Committed weapon test policies now accompany adaptive drafts. They constrain actual mounts to guns, 1H sword + 1H hammer, or fists + 1H gun, using starter fists until a missing component drops. These constraints apply only to automated tests. Per-encounter reports preserve both weapons, ranks, damage, target waits, reload delays and the fatal fight. Evidence and tuning decisions are in QA/weapon-discovery/verification.md.

New physical forks move forward when needed to retain complete occupied entrance rooms and place their split at least six metres from nearby entry centers. Spawn selection requires a clear champion-sized capsule passage from the room to its exit. This prevents junction walls from trapping arrivals and blocking champion completion. Saved fork origins reconstruct exactly; new placement clearance applies when preparing subsequent forks. The six-second decision window and champion completion requirement remain unchanged. No teleport or automatic enemy removal is used.

## District identities and boss counterplay (0.8.4)

New journeys shuffle six ordinary formations per district. Cinderworks weights Freight Yard twice, the Bell Foundry weights Reclaimers twice, and the Last Dispatch weights Volatile Breach twice; each retains an Elite Shift. The first two encounters still exclude Elite Shift. Fork offers use the same district roster. Old saved itineraries retain their actual choices. Existing specialist arrival limits remain two at once; the foundry favors Bellkeepers, while Dispatch mixes ranged pressure and Linebreakers. Ordinary shooter chance is 6%, 9%, then 18%, with a four-shooter cap. These are conditional spawn rolls, not guaranteed encounter composition.

From encounter four onward, four-gap arrival patterns average exactly one: Cinderworks .8/.8/.8/1.6, Foundry .6/.6/.6/2.2, Dispatch .65/1.35/.65/1.35. Every fourth ordinary Dispatch arrival requests a nearby rear door, except during an undecided fork. The door must be concealed, have champion-sized passage clearance, and exit less than three metres behind the Walker; otherwise use the normal concealed fallback. Arrival durations, cleanup rules, champion completion, boss HP, rewards and item budgets stay authored.

The Shift Foreman retains its existing pressure/vent fight. It alternates a single press and a double press; below half health it uses doubles. The double lands at 1.5s and 2.25s for 1.25 times base damage each, retaining the old single strike's combined 2.5 multiplier. Breaking pressure between beats cancels the remainder. The HUD counts 1/2 and 2/2, and the arm pose resets for the second press.

The Bell Foreman is a conductor with a three-bell crown, rather than another furnace suit. A 3.8-second command links up to three visible, eligible escorts. Gold tethers and illuminated bells show those links. Clearing or interrupting every originally linked escort silences the command; damage totaling 9% of boss maximum HP or sufficient stagger/impacts can also disrupt it. Control contributions share one maximum budget per originating action, including paired and derived hits. Damage always works, with no braced damage reduction. A completed command readies linked escorts' existing attacks and telegraphs a 1.6-second toll: base damage times (1 + .65 per remaining link). Escort attacks still use ordinary limits. A broken command opens 3.5 seconds of +25% damage and full control; a completed toll gets 2.6 seconds of ordinary recovery. Removing some links weakens the toll even if the command completes. This deliberately supports focused damage, crowd control and crowd clearing without requiring a particular weapon.

The Pursuer plants for a fixed-direction 2-second sweep (1.6 seconds below half health), then follows through for .65 seconds. Small basic staggers do not cancel the committed attack, but physics displacement remains possible. Its existing 1.8-times damage and 2.4m approach stopping point are preserved. A 3.2-second recovery opens the chest shutters, turns the core cyan, grants +25% damage and full control. Body impacts extend that window by .5 seconds per originating action, capped at two extra seconds. Orange ground shapes and countdowns identify the threat; the named recovery bar identifies the opportunity. Offscreen bosses cannot continue their committed attack into an invisible hit.

Each district changes the road palette, ambient light and non-colliding architecture: furnace machinery, hanging brass bells, then blue/ivory registry stacks. A district transition restyles the current road network; it does not change collision geometry. Cyan fork guides and selected-road arrows keep their interaction meaning. Escort labels avoid the boss's silhouette so its crown and armor openings remain visible. Reduced-motion mode retains static shapes, phase labels and equipment-state changes.

Checkpoint schema 9 persists boss cycles and contribution budgets. Older compatible saves keep existing actors on their original behavior, then create the new bosses at future encounters. No saved itinerary is rerolled. Native mechanics and fixed-kit fixtures verify rules; ordinary-loot journeys measure progression separately. Automated combat time excludes human drafting/reading time and does not establish a 30-minute human run. See QA/district-bosses/verification.md.


## Journey pacing and measurement (0.8.5)

Bell command disruption from damage now fills at 18% of maximum health, replacing 9%. Damage and control still combine in the same visible meter. Per-origin control budgets, linked-escort clearing, the 3.8-second command, 1.6-second toll and 3.5-second silenced opening remain intact. There is no mandatory uninterruptible toll or required ability. Strong clearing/control builds may still silence every command.

Ordinary arrival intervals multiply the existing district pattern by 1.00 / 1.08 / 1.16. This keeps the relative packet rhythm while reducing nominal arrival rates by about 0% / 7.4% / 13.8%. It does not extend encounter duration or change boss reinforcements. Champion requirements, fragile bodies, health, damage, rewards and equipment budgets are retained. This is a modest pacing adjustment, with measured limits in QA/journey-pacing/verification.md.

Actual journey time is a separate real-time clock: combat/travel (including reveals and hit stop), equipment decisions, events/services, paused, and unfocused/background time. Active play sums only the first three. Road-choice time and accelerated combat are overlapping subsets of combat, never additional duration. Results/menu time does not count. Schema 10 saves a detached timing/pressure snapshot alongside the unchanged combat graph. Older compatible saves start explicitly partial timing; resuming starts a fresh session clock without counting offline time. Returning to an earlier checkpoint also returns to that checkpoint's recorded time. Automated reviews never contribute measured human time.

The existing recap displays this breakdown. Each combat also records actual formation, simulation duration, classified sequence waiting, cleanup, crowd peaks, arrivals, carryover, and a rolling five-second incoming-damage peak. Stop-event costs remain in run-wide named damage sources but cannot change a completed combat pressure row. The latest finished journey is retained locally for later pacing review. These measurements are intended to validate the roughly 30-minute target with real play, not to pad encounters until an automated clock reaches it.


## District champions (0.8.6)

Eligible Elite Shifts use Freight Champion / Shield Captain / Dispatch Interceptor in Cinderworks / Foundry / Dispatch respectively. Existing health ratios, heavy physics envelope, single-origin pressure limits, launch/collision rules, fragile escorts, elite completion requirement and the one-time +6 salvage bonus remain. These threats use the sequence’s existing control and damage tools. No movement input or new player resource is introduced.

- **Shield Captain:** stops within 3.1m and projects 35% damage reduction to up to two nearby, visible escorts for 4.5 seconds. Gold tethers and separate protection labels identify its current links; the Captain never shields itself. Killing or interrupting both linked escorts opens it early. Links cannot jump to replacements mid-cycle. If no escort was available, it still proceeds. A 1.2-second orange circle warns of one bash within 3.1m, then the plates open for three seconds. Launch/brace pressure cancels the guard and bash. The reduction applies before frontal guard and repair patches, so damage/healing credit still uses actual health removed.
- **Dispatch Interceptor:** starts a 1.5-second fixed-lane warning within 7m. The lane predicts normal forward walking once; it does not track subsequent movement. An actual rigidbody charge lasts up to 0.85 seconds, with a single swept contact at most, then three seconds exposed. Walls stop it, launch or filled brace pressure interrupts it, and unseen/obstructed attacks cannot continue toward an invisible hit. Committed champion phases bypass ordinary junction steering; collision physics remains active. This is a sequence/setup threat, not a request to manually dodge.
- **Freight Champion:** keeps its body throw and eight-visible-second natural opening. Existing saved Freight Champions retain that identity even when resumed in a later district. New spawns use their district’s role.

The Captain has tall gold shield projectors and a shield crest; the Interceptor has red shoulder rams, a forward ram and swept fins. Both reuse the existing cyan core/pressure/exposed language. Countdown labels and ground attack shapes remain in reduced-motion mode. The sign uses a shield, freight clamp or charge-chevron icon with a short champion name and +6 SALVAGE. A combat road immediately before a boss instead says BOSS ESCORT; an Elite Shift there says HEAVY ESCORT and does not promise a champion bonus that cannot be earned. Clicking and the six-second highlighted-route deadline are unchanged.

Schema 11 checkpoints preserve each champion’s phase, aim, guard links and one-hit flag. Schema 10 and earlier default the absent state to the existing Freight behavior. QA comparison switches are isolated runner options, not player settings. Balance evidence and limitations belong in QA/district-champions/verification.md.


## District events and equipment decisions (0.8.7)

New journey plans offer one of two local events at the middle fork of each district. The opposing road remains Elite Shift. The other forks retain their salvage/combat choices; combat roster RNG, encounter count, ordinary drafts, rarity weights and three-copy fusion are unchanged. Existing saved itineraries are retained. Already-open legacy events keep their original terms; future arrivals use the new event rules.

| District | Event | Decision |
| --- | --- | --- |
| Cinderworks | The Pressure Dividend | Bank 2–4 salvage, or make up to three taps. Controlled taps begin at 72–86% for +4–7 salvage. Override doubles the gain and failed-tap injury, with 20 percentage points less success. Each further tap lowers the odds and raises both stakes. Failure loses the unbanked haul; banked salvage is safe. |
| Cinderworks | The Last Attendance | Up to three independent rescues. Tools cost 4–6 salvage even on failure, with 82–92% success and no injury. Force is free with 30 percentage points less success and 3–5% maximum-integrity injury on failure. Each success immediately secures 2–4 salvage, 5–8% repair and an Office worker record. |
| Bell Foundry | The Unclaimed Lot | Choose a matching-copy lot or an unfamiliar eligible identity, then bid once. A small bid costs 40% of shop-copy price (minimum 4), for 40–50% success. A strong bid adds 30% of copy price (minimum 3) and 25 percentage points. Rounded prices are displayed exactly; bids are spent either way. The discovery lot uses ordinary rarity weights; the matching lot retains the owned rarity. |
| Bell Foundry | The Reclamation Press | Choose a stored, unaugmented item and pay 1 + its rarity rank in salvage. Receive one of two displayed, distinct replacements at the same rarity, 50% each. The replacements share a category and exclude the surrendered identity. Equipped items, fallback fists and augment modules cannot be consumed. One exchange; no eligible input means a free exit. |
| Last Dispatch | The Unfinished Orders | Take 3–5 salvage, or surrender that alternative and spend integrity for a 70–85% chance at the displayed matching copy. Cost is 3–5% maximum integrity plus two percentage points per rarity above Common, paid on either outcome. One attempt. |
| Last Dispatch | The Dead Letter Cache | Take 4–6 salvage, or give it up for a 52–68% chance to open the cache. On opening, 75% gives the displayed Uncommon weapon and 25% the displayed Rare ultimate. Overall and conditional odds are both shown. Banked salvage is safe. One attempt. |

All item rewards use the current run's unlock snapshot, ultimate gate and production acquisition/fusion rules. The cache falls back to another eligible weapon if no ultimate is available. A matching-copy event with no eligible owned identity offers an eligible Common weapon. Offers, prices and odds are fixed before browsing; viewing or changing the selected lot consumes no random draw. Restoring a checkpoint repeats its next outcome rather than rerolling it.

Events use the existing visual language: cyan choices, rarity borders, actual item art, short effect text and explicit costs on success/failure. Cards forecast the final fusion tier and effect, storage/equipped/fallback destination, and any second weapon mount consumed by fusion. Fusion highlights pulse unless reduced motion is enabled. New equipment is stored; fusion may update an equipped keeper. Two-handed ownership, paired attacks and socket retention follow ordinary rules. The new press, cache and work-order signs use simple code-drawn symbols and non-colliding world props. Event play remains paused.

Schema 12 saves event lots, surrendered-item references, selected offers, awarded item identity, receipts and random state. Earlier saves migrate without changing an open event. Exchanged gear retains its own contribution history in live totals, later lingering-effect feedback and the final recap; it is labeled EXCHANGED and never credited to its replacement. Fusion predecessors still count only through their surviving keeper. Two additional archive fragments record the press and cache.

The shop still guarantees an exact copy or 25% repair for 12 salvage. Champion victory still adds six salvage to the normal four. Event economies and ordinary-loot comparisons are documented in QA/district-events/verification.md; sampled value is not a promise of optimal or human play.


## Combat feel and presentation (0.8.8)

Weapon impacts have separate original sound profiles; armor damage and a full block have different cues. Boss press, bell and sweep warnings are emitted at actual visible phase starts. Exposed windows confirm with a short cue; five ultimates have their own charge/release sounds. Twelve reusable voices and per-cue wall-clock cooldowns limit overlap. Warnings attenuate ordinary impacts; higher-priority cues can replace them. Pause and mute stop playing voices. No audio callback changes gameplay state.

A confirmed payoff highlights its source in the existing sequence with a white effect symbol/underline. Separate paired weapons retain their source; two-handed/shared ownership highlights the same grouped host. Counterguard/Amplifier bursts use the existing rate-limited payoff notice. Ultimate CHARGING / RELEASE / RECOVERING labels reflect native action progress. Blade and hammer visuals reach contact at the existing 44% action point.

Presentation geometry reuses 128 ordinary lines, 16 reserved threat lines and 64 debris objects, plus the existing 160 soft particles. Threat lines have foreground rendering priority and keep their authored footprint. Secondary contacts are quieter; reduced motion keeps static threat boundaries and reduces debris travel. Existing bodies, physics, controls, proc limits, numerical balance and saves remain intact. Native performance evidence and its limits belong in QA/combat-feel/verification.md.

Walking-body shove processing snapshots actor positions and bone centers once before each PhysX step. Reuse is confined to that stage, where AddForce changes pending velocity rather than position. Actor/bone order, applied impulses, physics frequency, solver settings and retained-body rules stay the same.


## Control weapons (0.9.1)

Two new one-handed weapons extend existing loadout rules. These are initial authored values, not approved follow-up balance adjustments.

| Weapon | Common attack | Unique effect | Rarity effect |
| --- | --- | --- | --- |
| Hookblade / Sword | 28 damage, 0.74s, 3.7m, 25-degree half arc | Cuts and pulls its surviving primary target. No pull inside 1.8m; force is capped for nearby survivors. Secondary cleave targets and killing blows do not pull. | Standard damage, reach and arc scaling; pull force 6 / 6.9 / 7.8 / 8.7 / 9.6. |
| Rivet Pistol / Pistol | 20 damage, 0.50s, 10m, six rounds | Slows voluntary forward movement without knockback or interrupting attacks. Lateral movement, retreat, impulses, hidden entrances and committed charges remain intact. Bosses ignore it; heavy enemies resist it. | Slow 40 / 45 / 50 / 55 / 60%, lasting 1.4 / 1.6 / 1.8 / 2 / 2.2 seconds, plus standard weapon stat scaling. |

Hooked Edge adds 25% to Hookblade's one pull; it does not add a second pull. Rivet with Bore Rounds slows each directly pierced target. The strongest active Rivet slow wins; a weaker shot cannot extend a stronger slow. Each hand retains its own ammo, identity and attribution. Matching adjacent weapon families continue to fire together. Three identical copies at the same rarity fuse under the existing rules.

Shared body filters express the existing physical policy: resting corpses ignore walking capsules, active body projectiles can strike enemies, and corpses never block the hero. Walking shoves, world/body contacts, self-ragdoll exclusions, CCD, solver quality, body persistence and cascade budgets remain unchanged. `-originalBodyFilters` provides the previous per-collider exclusions for same-player comparisons. Schema 13 adds the saved Rivet state and accepts prior checkpoints.


## Human Pinball capstone (0.11.3)

Ricochet Core is an Impact rig unlocked after Impact Lens for 6 Sparks and the existing Completion Seal. It enters future journey pools, uses the normal five rarity tiers and same-rarity fusion, and replaces the equipped rig. It is an alternative to Fault Line, Relay Coil and Salvage Magnet.

A qualifying launched body's collision redirects that same body toward the nearest visible, living, unhit enemy with a clear world-space path. One successful rebound is allowed per originating action, shared across its bodies. Bosses/champions cannot be redirected. No eligible target means no rebound or bonus. Direction changes use a physics impulse; there is no teleport or second OnLaunch trigger.

The existing cascade retains its six-contact budget, hit identities, original action credit and 1.3-second flight lifetime. Redirect consumes one hop, scales retained energy by 0.75, and never exceeds two hops. It arms bonus damage for a later physical contact, not another contact already queued in the same physics step. A missed/expired flight yields no bonus. Base collision credit remains with its launcher; the rig owns only its bonus damage/kills, which also spend the existing derived-hit budget.

Initial authored values (not follow-up tuning):

| Rarity | Next-contact bonus | Target search radius |
| --- | ---: | ---: |
| Common | 8 | 5m |
| Uncommon | 9.2 | 5.15m |
| Rare | 10.4 | 5.3m |
| Epic | 11.6 | 5.45m |
| Legendary | 12.8 | 5.6m |

The white directional streak and REBOUND cue explain the trigger. The Impact chart, pick cards, equipment and tooltips share its etched rebound glyph. Combat Preview's HUMAN PINBALL preset equips Gravity Well, Impact Hammer, Mass Driver, Breaker, Ricochet Core, Impact Lens, Counterweight Boots, Bulwark Plate and Freight Train at Rare. Preview is isolated from purchases and saves.

Checkpoint schema 16 retains pending rebound ownership, amount and eligibility time. Schema 15 and earlier migrate with no invented rebound bonus. Existing journey unlock snapshots, rarity odds, reward counts, enemy balance and player sequence order remain intact.


## Optional challenge contracts — v0.12

The main menu offers three optional modifiers for the existing 21-encounter journey. The ordinary Journey remains available. Contracts preserve the run's unlocked-pattern snapshot, routes, reward counts, checkpoint-three ultimate, five ordered actions, and separate ultimate control. Boss encounters and their reinforcements use their normal rules.

| Contract | Ordinary-encounter rule | Build opportunity |
| --- | --- | --- |
| Rush Hour | Three 0.2× gaps followed by one 3.4× gap, using the base arrival interval and district arrival scale. Replaces formation-specific gap timing and early bonus arrivals; it does not replace the formation's roles or entrances. | Group control and area attacks. |
| Heavy Freight | Normal arrival intervals ×1.55; suppress early bonus arrivals. Every second eligible ordinary frontliner becomes a heavy. Ranged units, champions, specialist crew and authored shield/carrier roles are retained; normal route equipment still applies after role selection. | Focused damage, stagger and sustained defense. |
| Live Cargo | Normal arrival cadence. Every third eligible frontliner becomes an existing volatile carrier. Ranged units, champions, shields, crew and already-carriers are excluded from the count. | Launch carriers into crowds; explosions retain existing bounded budgets. |

Contracts add no raw enemy damage multiplier, new explosion recursion, or reward multiplier. This first version uses separate personal records, not a claim that the three challenges are equally difficult.

Checkpoint schema 17 stores the contract ID, rule revision, starting game version, and per-encounter counters. Older saves remain standard journeys. Unknown contract data is rejected before replacing the current run; Unity's empty nested-record representation is normalized explicitly. Retry retains the chosen contract; starting an ordinary journey clears it.

`contracts.json` stores separate best score, deepest cleared encounter and completion for each contract/rule/game version. Best-score provenance includes seed, run ID and frozen unlock snapshot. Depth may come from a different run than the best score. Recording the same result is idempotent. Atomic writes retain a backup; unreadable records are preserved. Cross-version resumes are recorded separately and excluded from the current version's best. Normal Sparks and unlock purchases are unchanged.


## The Floodworks preview — v0.13

A standalone three-encounter practice slice is selected from the main menu. Choose one of four complete Rare kits: Samurai, Human Pinball, Deadeye or Siphon. Each uses the existing five-action sequence, locked two-handed group where applicable, and separate ultimate timer. The ultimate starts with a full recharge. The normal journey still starts without an ultimate and drafts it after encounter three.

Before the first fight and after fights one and two, the existing workbench opens without reward offers. Reorder, equip, or store existing items, then explicitly select Let's Fight. Health, corpses and surviving enemies carry forward. No healing reset, reward selection, Sparks, permanent unlock or checkpoint write is added. Exiting practice preserves the previous saved journey byte-for-byte.

| Fight | Pressure | Existing mechanics |
| --- | --- | --- |
| Lock Gates | Alternating side-door packs, with horizon followers | Heavy frontliners and raiders; short intrapack gaps followed by a breather |
| Pump Crew | A repair crew behind shielded frontliners | Existing interruptible repair links, directional shields and limited gunners |
| Spillway Rush | Tightly spaced horizon lanes and door reinforcements | Crowd control, slashing, body launches and chained damage |

Arrivals last 36 combat seconds per encounter, followed by the existing cleanup window. Initial authoring uses middle-district health scaling (1.2, 1.225, 1.25) and a constant 0.5 pressure interpolation. The exact eight-beat rosters and intervals live in FloodworksPreview.cs. This is initial preview content, not an approved retune of the existing journey or items.

The reservoir architecture, moving gates, grilles and pumps are project-authored modular geometry. They add no collision shapes. Enemy creation still uses the existing covered doors and verified off-camera horizon. Gates rise on an actual door arrival and stay raised while entrants cross. Repair tanks and heavy mantles attach to existing bones; hit volumes and damage timing stay unchanged. Pale ground chevrons appear only during an undelivered enemy attack windup and disappear on interruption or death. Small pooled ground responses distinguish slashes, heavy impacts, force and bullets. Existing electricity, healing and weapon effects retain their meanings. Reduced motion stops flywheel rotation; gameplay and four-times speed behavior are preserved.

### The Sluicekeeper — v0.13.1

A second tab in Floodworks Preview offers one separate boss fight using the same editable Rare presets. The three-fight course remains intact. This adds no journey encounter, reward, currency, save migration, or permanent unlock. The player holds ground; the guardian and its escorts enter beyond the visible horizon.

The initial authored boss has 1,600 health. It approaches to melee range, builds pressure for seven seconds, marks a fixed 14 m by 10 m surge corridor for 1.8 seconds, releases once, then exposes its valves for four seconds. Closed armor takes 35% less damage; exposed valves take 35% more. Stagger, launch and body-impact pressure can interrupt charging or windup and open the valves early. Existing per-action disruption budgets prevent paired hands or derived contacts from multiplying one action's contribution. An off-screen boss cancels its attack and must give a fresh warning on return.

The surge deals one 9.6-point raw direct hit to the player in its corridor, then pushes at most 24 nearby living enemies/ragdolls diagonally aside. Environmental motion does not create player launch/collision budgets, trigger player on-launch benefits, or inherit stale weapon kill credit. Existing player-owned flying bodies retain their trajectory and ownership. Bodies remain governed by the normal persistence rules.

Escorts arrive in groups of three from the horizon until 48 seconds, with at most 12 living enemies including the boss. Most are ordinary raiders, with occasional shield bearers and gunners. Shutters, valve spokes, reservoir tanks, warning sounds and a pale release wave distinguish the guardian from the Foreman while reusing existing physics bones. Reduced-motion presentation retains the warning and opening information. The boss status panel sits below the ultimate; Live Stats uses the left side during this preview.

These are initial preview values, not final district balance. Deadeye's alternate order exists only in the comparison harness: Vector Tether → Suppressive Volley → linked Rail Rifle attacks → Breach Salvo. The production preset and rifle's 42 base damage remain unchanged. See QA/sluicekeeper/verification.md for matched comparisons and pending recommendations.

The mixed-kit review exposed a duplicated launch during Singularity: a newly killed enemy could be launched in the live-target pass and then again in the corpse sweep before PhysX integrated either impulse. The corpse sweep now skips identities already in that cascade. A single burst cannot stack another pending impulse or repeat an on-launch effect on the same body. Existing ragdoll joints, body persistence, save format and collision budgets retain their rules; no damage value or velocity cap was changed.

The full alternate district remains future work: the preview boss and event prototypes are not integrated into its journey roster, rewards or selection against Bell Foundry. The eventual journey remains 21 encounters unless separately approved. Controlled comparisons must precede any follow-up balance changes.


### Floodworks variety — v0.13.2

The main-menu preview now has four modes: the unchanged three-fight course, Sluicekeeper, Drainage Run, and Event Previews. All use the four editable Rare kits. Drainage Run is one 36-second arrival phase plus cleanup, at the same middle-district health/pressure scale. Eight-beat cycles approach from concealed horizon lanes (-4, +4, centre), in separated trios followed by a short central pair. One of eight authored arrivals is a gunner, with the existing simultaneous-shooter limit. A heavy and shield bearer provide focus targets. Lanes converge through normal steering; no new targeting exception, collider, invulnerability or on-screen creation is added.

Event Previews starts with 30 temporary salvage and the selected Rare kit. It opens **Recovered Cargo**, then **Pressure Tap**, then the ordinary paused workbench for Drainage Run. No reward is equipped automatically except a production fusion updating an already equipped identity. The player can equip stored items and reorder before clicking Let's Fight. ESC leaves the current event; it never triggers combat.

| Event | Choice and terms | Result |
| --- | --- | --- |
| Recovered Cargo | Select a same-rarity owned copy or unfamiliar weapon/gear. Pay the normal copy price (12/18/26/36/99 by rarity). One guaranteed purchase, or pass freely. | Production storage/fusion acquisition. Unknown gear uses ordinary rarity odds and the eligible pool; no extra roll on browsing. If no eligible owned copy exists, offer a Common weapon. |
| Pressure Tap | One displayed eligible item, ordinary rarity odds. 75% success; 25% failure costs ceil(8% max integrity). No salvage cost. Leave freely. | Success awards the item without injury. Failure costs only the shown integrity and awards nothing. Block the attempt if failure would kill the player. One attempt. |

Both events freeze combat, label the category and rarity, give a short effect description, and preview final fusion stats and any second hand consumed. Matching requires identical identity and rarity; equipped items retain kill history through fusion. The preview does not claim Office discovery, write a checkpoint, grant Sparks or change the normal ultimate gate. Its wallet, items and event state are discarded when leaving practice. These are prototypes, not new reward opportunities in the 21-fight journey.

Two comparison-only switches test Lock Gates' long gaps at 3.5× instead of 3× and Sluicekeeper surge at 5× instead of 3× enemy damage (16 versus 9.6). In v0.13.2 both were disabled for normal play. v0.14 adopts the 16-damage surge; the gap candidate remains review-only and clears on restart. Neither comparison changes the rifle, item stats, sequence order or existing district events. See [comparison evidence](QA/floodworks-variety/verification.md) before adopting any tuning.


## Floodworks as an alternate district — v0.14

After fight 7, an explicit district screen pauses the checkpoint before its service and reward picks. Choose Bell Foundry or Floodworks once. The cards describe threats and possible events. Both use the existing six ordinary fights plus guardian, three physical forks, checkpoint reward schedule, 25% district-clear healing and continuation to the Last Dispatch. The first ultimate remains the fight-three draft; the Pursuer reveal remains fight 21. No new items, permanent stats or reward picks are added.

Floodworks shuffles six authored formations into fights 8–13. Combat forks can substitute a formation; the middle fork offers an event versus a Dredger encounter. The final fork offers a salvage bench versus a shield escort for the Sluicekeeper. Route reward emphasis steers existing rewards. Environment modules follow the actual branching roads; decorative gates and pumps add no collision geometry.

| Formation | Threat | Useful answers |
| --- | --- | --- |
| Lock Gates | Alternating side-door packs behind heavies | Stagger the lead, cleave the group, launch into the pack |
| Pump Crew | Shield/repair screen with limited gun support | Interrupt repair, pierce or gather the screen |
| Spillway Rush | Closely spaced arrivals followed by a breathing gap | AoE slashes, chain kills, collision cascades, Siphon |
| Drainage Run | Two long horizon lanes merging into melee | Ranged reach and piercing, gather at the merge |
| Drowned Convoy | Shields and heavies protect a freight thrower | Disrupt the thrower, steal its payload, pierce the screen |
| Pressure Runners | Two short volatile-carrier rushes per cycle | Launch carriers, control the rush, chain kills |

Dredger uses the existing champion health, brace/pressure, launch and +6 salvage rules. It reserves a visible nearby corpse, spends two seconds retrieving it, then marks a fixed 1.3-second throw lane. Taking the body away with a player launch cancels the attack and opens its existing three-second +25% damage window. A completed throw uses the shared hostile freight-body sweep: one hero hit, at most two enemy contacts, no player kill or lifesteal credit. Offscreen or obstructed pickups cancel; post-throw recovery opens the champion. Saved pickup targets and phases retain their identity.

The Sluicekeeper replaces the Bell Foreman at fight 14 on this route. It retains its tested 1,600 base health, concealed approach, horizon escorts, 7-second pressure charge, 1.8-second visible surge warning and four-second exposed recovery. The approved surge rises from 9.6 to **16 base damage**. Closed shutters reduce damage 35%; exposed valves increase it 35%. Stagger and body impacts share the existing per-action disruption budget. The live rifle remains 42; preview Deadeye ordering and Lock Gates' three-unit long gaps remain unchanged.

Recovered Cargo offers one guaranteed purchase: an eligible owned copy at matching rarity (Common weapon fallback if none), or unfamiliar weapon/gear/rig rolled with ordinary rarity odds. Prices use existing copy costs. Pressure Tap freezes one eligible item and rarity, 75% success, and a failure cost of **ceil(8% maximum integrity)**. Success costs no integrity or salvage; failure yields no item. The player may leave freely and cannot take a potentially lethal risk. Both use production acquisition, fusion and reward gating. Event rewards enter storage unless fusion updates an equipped item, and fusion may consume a second mounted copy.

Schema 18 saves the district in the itinerary; existing saved event records retain their shown terms. Pre-18 journeys keep Bell Foundry without regenerating their waves, forks, loot or outcomes. Pending district selection and selected-but-unfinished checkpoints can be resumed. Practice state remains separate from journey state.

Pressure Tap's 16% failure cost is a **tested candidate only**. Matching fight-11 continuations showed temporary damage differences but no changed clears or final checkpoint resources. Keep 8% pending injured-entry comparisons; no candidate becomes a live default without approval. Evidence: [v0.14 verification](QA/floodworks-district/verification.md).

The v0.14.1 injured-entry follow-up also retains **8%**: all 36 continuations cleared, but 16% substantially reduced the low-health cushion and one Sever case ended below full integrity. It corrected the automated event buyer and QA survival drafting. Its Cargo and Deadeye recommendations were subsequently approved and applied in v0.14.2 below. See [v0.14.1 evidence](QA/floodworks-balance/verification.md).

### Approved Cargo and Deadeye changes — v0.14.2

When Recovered Cargo opens, it keeps an affordable original matching-copy offer. If that offer is too expensive, it substitutes an affordable owned identity at the matching rarity when one exists, using the existing copy price. The unfamiliar lot and future event RNG do not change. No affordable eligible copy means the original offer stays; there is no discount or free reward. Terms freeze when opened and remain exact after browsing or resume, including older saved offers. Event practice uses the same fallback.

New Deadeye practice kits use **Force Push → Basic 1 + Basic 2 (rifle group) → Suppressive Volley → Breach Salvo**. Equipment, rarity, ultimate, rifle damage 42 and the relative positions of all other actions stay unchanged. Existing saved loadouts and ordinary draft choices are not rewritten. The explicit historical comparison keeps the prior Tether kit for reproducibility. [Integration verification](QA/floodworks-approved/verification.md).

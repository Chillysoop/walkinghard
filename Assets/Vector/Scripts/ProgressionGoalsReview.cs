using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        internal static string[] ReviewPool(string pool)
        {
            if (pool == "fresh") return Array.Empty<string>();
            if (pool == "legacy") return ConstellationContent.BranchItems[0];
            if (pool == "partial") return ConstellationContent.BranchItems[0].Concat(ConstellationContent.BranchItems.Skip(1).SelectMany(ids => ids.Take(2))).ToArray();
            if (pool == "unlocked") return Constellation.Nodes.Select(n => n.item).ToArray();
            throw new ArgumentException("Unknown reward pool: " + pool);
        }
        [Serializable] sealed class GoalReviewReport { public bool passed; public string version; public int assertions; public List<string> checks = new List<string>(); }
        IEnumerator ReviewProgressionGoals(string output, bool render)
        {
            var report = new GoalReviewReport { version = Application.version };
            void Require(bool ok, string name) { if (!ok) throw new InvalidOperationException("GOALS: " + name); report.assertions++; report.checks.Add(name); }
            IEnumerator Shot(string name)
            {
                if (!render) yield break;
                yield return new WaitForEndOfFrame(); var image = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(output, name + ".png"), image.EncodeToPNG()); Destroy(image);
            }
            AtomicWrite(OfficePath, "{\"schema\":1,\"sparks\":19,\"seal\":true,\"rescued\":3,\"victories\":1,\"unlocks\":[\"wraps\"],\"receipts\":[]}"); LoadOffice();
            Require(Sparks == 19 && PinnedGoal == "" && office.newPatterns.Count == 0 && HasConstellation("wraps"), "old profile retains progress without fabricated new-item badges");
            Require(ReviewPool("partial").Length == 18 && ReviewPool("partial").Distinct().Count() == 18, "partial chart has 18 distinct unlocks");
            Require(ReviewPool("partial").All(id => Constellation.Nodes.First(n => n.item == id).parent == null || ReviewPool("partial").Contains(Constellation.Nodes.First(n => n.item == id).parent)), "partial chart respects every parent prerequisite");
            office = new OfficeProfile { sparks = 7 }; SaveOffice(office); OpenOffice();
            Require(!PinConstellation("missing"), "unknown goal rejected");
            hud.SelectOfficeBranch(2);
            int target = Array.FindIndex(Constellation.Nodes, n => n.item == "staticshroud");
            Require(hud.HandleOfficePointer(EventType.MouseDown, hud.OfficeStar(target, 1280, 720).center, 1280, 720) && hud.OfficeSelection == target, "select goal node through production pointer handler");
            Require(hud.HandleOfficePointer(EventType.MouseDown, hud.OfficePinButton(1280, 720).center, 1280, 720), "pin button uses production handler");
            Require(PinnedGoal == "staticshroud" && Sparks == 7 && ConstellationOwned == 0, "pinning spends nothing");
            Require(GoalPath.Select(n => n.item).SequenceEqual(new[] { "arccarbine", "StormLash", "staticshroud" }) && GoalCost == 18 && GoalSparksRemaining == 11 && GoalNeedsSeal, "goal includes all unpaid ancestors and seal gate");
            LoadOffice(); Require(PinnedGoal == "staticshroud" && GoalSparksRemaining == 11, "goal persists across disk reload");
            forcedSeed = true; tuning.seed = 1741; StartChapter(); var frozen = chapterRun.unlocks.ToArray();
            Require(SaveCheckpoint(), "pre-purchase checkpoint saves"); OpenOffice();
            var funded = CopyOffice(); funded.sparks = 20; funded.seal = true; SaveOffice(funded);
            Require(!BuyConstellation("staticshroud") && BuyConstellation("arccarbine") && GoalCost == 14, "pinning never bypasses prerequisite purchases");
            Require(BuyConstellation("StormLash") && GoalCost == 8 && Sparks == 10 && GoalSparksRemaining == 0, "purchased path and wallet are counted once");
            Require(BuyConstellation("staticshroud") && GoalReached && Sparks == 2 && office.newPatterns.Count == 3, "goal reaches completion and purchases become discoverable");
            Require(ResumeExpedition() && chapterRun.unlocks.SequenceEqual(frozen) && !NewPattern(LoadoutCatalog.Find("staticshroud")), "saved run keeps its pool and cannot advertise unavailable patterns");
            OpenOffice(); Require(PinConstellation("staticshroud") && PinnedGoal == "", "completed goal can be cleared");
            Require(PinConstellation("stormcapacitor"), "new target can replace a completed goal");
            StartChapter(); OpeningPicks = 2; TutorialOffers(DraftKind.Mixed, "staticshroud", "StormLash", "arccarbine");
            Require(Deck.Offers.All(o => NewPattern(o.def)), "new journey marks all three unclaimed pattern types");
            string offers = string.Join("|", Deck.Offers.Select(o => o.def.id + o.rank));
            Require(!ClaimReward(0, PlaceKind.Sequence, 2, false) && NewPattern(Deck.Offers[0].def), "failed equip does not acknowledge discovery");
            Require(string.Join("|", Deck.Offers.Select(o => o.def.id + o.rank)) == offers && SaveCheckpoint(), "discovery display preserves offer identities and ranks");
            Require(ResumeExpedition() && NewPattern(Deck.Offers[0].def), "unclaimed discovery survives save and resume");
            if (render)
            {
                foreach (var size in new[] { new Vector2Int(1280,720), new Vector2Int(1920,1080), new Vector2Int(2560,1080) })
                {
                    Screen.SetResolution(size.x, size.y, false); for (int f = 0; f < 12; f++) yield return null;
                    yield return Shot("new-patterns-" + size.x);
                }
            }
            Require(ClaimReward(0, PlaceKind.Inventory, 0, false) && !NewPattern(LoadoutCatalog.Find("staticshroud")) && !office.newPatterns.Contains("staticshroud"), "storing a reward acknowledges that exact pattern");
            LoadOffice(); Require(!office.newPatterns.Contains("staticshroud") && office.newPatterns.Contains("StormLash"), "acknowledgement persists without clearing other items");
            if (render)
            {
                foreach (var size in new[] { new Vector2Int(1280,720), new Vector2Int(1920,1080), new Vector2Int(2560,1080) })
                {
                    Screen.SetResolution(size.x, size.y, false); for (int f = 0; f < 12; f++) yield return null;
                    OpenGoalChart(); hud.FitOfficeChart(); yield return Shot("pinned-chart-" + size.x);
                    Require(hud.OfficeSelection == Array.FindIndex(Constellation.Nodes, n => n.item == PinnedGoal), "goal shortcut selects the pinned node / " + size.x);
                    hud.FocusOfficeGoal(); yield return Shot("goal-detail-" + size.x);
                    StartChapter(); OpeningPicks = 2; chapterRun.cleared = 2; SyncChapterProgress(); State = RunState.Defeated;
                    yield return Shot("goal-recap-" + size.x);
                }
            }
            StartChapter();
            GrantEventItem(new RewardOffer(LoadoutCatalog.Find("StormLash")));
            Require(!office.newPatterns.Contains("StormLash"), "legacy event acquisition acknowledges its pattern");
            Stop = new ExpeditionStop { kind = EncounterRoute.SalvageStop, stock = new[] { new RewardOffer(LoadoutCatalog.Find("arccarbine")) } }; Salvage = 0;
            Require(!BuyCopy(0) && office.newPatterns.Contains("arccarbine"), "failed shop purchase retains discovery");
            Salvage = 100;
            Require(BuyCopy(0) && !office.newPatterns.Contains("arccarbine"), "successful shop purchase acknowledges its pattern");
            LoadOffice(); Require(!office.newPatterns.Contains("StormLash") && !office.newPatterns.Contains("arccarbine"), "event and shop discoveries persist");
            OpenOffice(); funded = CopyOffice(); funded.sparks = 20; SaveOffice(funded); BuyConstellation("wraps"); StartChapter();
            Stop = new ExpeditionStop { kind = EncounterRoute.Auction, districtEvent = new DistrictEventState() };
            ReceiveDistrictPrize(new RewardOffer(LoadoutCatalog.Find("wraps")));
            Require(!office.newPatterns.Contains("wraps") && Deck.Items.Any(i => i.def.id == "wraps"), "district event acquisition acknowledges its pattern");
            if (buildDiagnosticsEnabled)
            {
                ProbeReset(); var host = ProbeHost(LoadoutCatalog.Find("StormLash")); var enemy = ProbeEnemy(0, 2);
                MarkEnemy(enemy, host); MarkEnemy(enemy, host); ConsumeMark(enemy);
                var row = BuildDiagnostics().Single(d => d.id == "StormLash");
                Require(row.marks == 2 && row.refreshes == 1 && row.discharges == 1 && row.triggered == 1, "observer distinguishes mark refresh from actual discharge");
                ProbeReset(); host = ProbeHost(LoadoutCatalog.Find("BreachSalvo")); enemy = ProbeEnemy(0, 2); enemy.stun = 1; actionTarget = enemy; Resolve(activeCard);
                row = BuildDiagnostics().Single(d => d.id == "BreachSalvo"); Require(row.deliveries == 1 && row.targets == 1 && row.priorStagger == 1, "observer measures actual prior-stagger targets");
            }
            report.passed = true; File.WriteAllText(Path.Combine(output, "report.json"), JsonUtility.ToJson(report, true));
            Debug.Log("PROGRESSION_GOALS_SUCCESS / " + report.assertions);
        }
        [Serializable] sealed class LootPoolTrace
        {
            public int bladeOffers,bladeClaims,bladeRigOffers,bladeRigClaims,firstBladeChainPick=-1;public bool bladeChain;public string[] equipped;public string bladeDraft;
            public string pool, policy, loadout; public int seed, picks, copyOffers, fusionOffers, fusions, linkedPicks, newOffers, newClaims, uniqueNewOffers, uniqueNewClaims, links, firstLinkPick;
            public string[] seen, claimed;
        }
        IEnumerator AuditLootPools(string output)
        {
            string path = Path.Combine(output, "loot-traces.jsonl"); if (File.Exists(path)) throw new IOException("Use fresh audit output");
            var args = Environment.GetCommandLineArgs(); int at = Array.IndexOf(args, "-auditSeeds"); int count = at < 0 ? 24 : int.Parse(args[at + 1]);
            string[] Filter(string key,string[] all){int pos=Array.IndexOf(args,key);if(pos<0)return all;string value=args[pos+1];if(!all.Contains(value))throw new ArgumentException("Unknown audit filter: "+value);return new[]{value};}
            foreach (string pool in Filter("-auditPool",new[] { "fresh", "partial", "unlocked" })) foreach (string style in Filter("-auditPolicy",new[] { "pinball", "storm", "sever", "gun", "close", "siphon" }))
            for (int seed = 94000; seed < 94000 + count; seed++)
            {
                var unlocked = new HashSet<string>(ReviewPool(pool));
                var deck = new AbilityDeck(seed) { RewardFilter = d => !Constellation.Nodes.Any(n => n.item == d.id) || unlocked.Contains(d.id) };
                var row = new LootPoolTrace { pool = pool, policy = style, seed = seed, firstLinkPick = -1 };
                var seen = new HashSet<string>(); var claimed = new HashSet<string>();
                for (int wave = 0; wave <= 21; wave++) foreach (var kind in wave == 0 ? new[] { DraftKind.Ability, DraftKind.Ability } : LongJourney.Encounters[wave - 1].rewards)
                {
                    deck.Open(kind, true, (RewardEmphasis)(seed % 3), LongJourney.WeaponDiscoveryAfter(wave));
                    var exactCopies = deck.Offers.Where(o => o.rank < 5 && deck.Copies(o.def, o.rank) > 0).ToArray();
                    row.copyOffers += exactCopies.Length; row.fusionOffers += exactCopies.Count(o => deck.Copies(o.def, o.rank) + o.copies >= 3);
                    var newItems = deck.Offers.Where(o => ConstellationContent.IsNew(o.def.id)).ToArray();
                    row.newOffers += newItems.Length; foreach (var offer in newItems) seen.Add(offer.def.id);
                    var choice = AutomatedLoadoutPolicy.Choose(deck, style); var selected = deck.Offers[choice.offer];
                    row.bladeOffers+=deck.Offers.Count(o=>BladeDancerContent.Contains(o.def.id));row.bladeRigOffers+=deck.Offers.Count(o=>o.def.id=="bladedancer");
                    if(BladeDancerContent.Contains(selected.def.id))row.bladeClaims++;if(selected.def.id=="bladedancer")row.bladeRigClaims++;
                    if (BuildSynergies.Find(deck, selected.def).Any(l => !l.text.StartsWith("Needs", StringComparison.Ordinal))) row.linkedPicks++;
                    bool ok = deck.ClaimTo(choice.offer, choice.host == null ? choice.place : PlaceKind.Inventory, choice.index);
                    if (!ok) throw new InvalidOperationException("Audit claim rejected");
                    if (choice.host != null && !deck.Attach(deck.Inventory.Last(i => i.def == selected.def), choice.host)) throw new InvalidOperationException("Audit augment attach rejected");
                    if (ConstellationContent.IsNew(selected.def.id)) { row.newClaims++; claimed.Add(selected.def.id); }
                    AutomatedLoadoutPolicy.EquipStored(deck, style); row.picks++;
                    row.bladeChain=deck.Rig?.def.id=="bladedancer"&&BladeSequencePlan.Read(deck).Possible;
                    if(row.bladeChain&&row.firstBladeChainPick<0)row.firstBladeChainPick=row.picks;
                    row.links = BuildSynergies.Equipped(deck).Sum(i => BuildSynergies.Find(deck, i.def, i, i).Count(l => !l.text.StartsWith("Needs", StringComparison.Ordinal)));
                    if (row.links > 0 && row.firstLinkPick < 0) row.firstLinkPick = row.picks;
                }
                row.fusions = deck.Fusions; row.uniqueNewOffers = seen.Count; row.uniqueNewClaims = claimed.Count; row.seen = seen.OrderBy(x => x).ToArray(); row.claimed = claimed.OrderBy(x => x).ToArray(); row.loadout = deck.Loadout;
                row.equipped=BuildSynergies.Equipped(deck).Select(i=>i.def.id).ToArray();row.bladeDraft=AutomatedLoadoutPolicy.OriginalBlades?"v0.11":"sequence-aware";
                File.AppendAllText(path, JsonUtility.ToJson(row) + Environment.NewLine);
                if ((seed - 94000) % 4 == 0) yield return null;
            }
            Debug.Log("LOOT_POOL_AUDIT_SUCCESS");
        }
    }
}

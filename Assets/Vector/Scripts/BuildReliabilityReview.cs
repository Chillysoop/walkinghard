using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class AbilityDeck
    {
        // Research-only shadow of a possible support card. Never called by Roll,
        // ordinary play, save migration, or the normal simulation draft policy.
        internal bool ResearchBladeCompatible(ItemDefinition d)=>BladeDancerContent.Blade(d)||d.id=="GravityWell"||
            BuildSynergies.Find(this,d).Any(l=>l.key=="sever"&&BladeDancerContent.Blade(l.partner.def)&&!l.text.StartsWith("Needs",StringComparison.Ordinal));
        internal RewardOffer ResearchBladeSupport(int wave)
        {
            if((wave!=8&&wave!=15)||Draft!=DraftKind.Mixed||Offers.Length!=3||Offers[1].def.kind==ItemKind.Augment)return null;
            if(BuildSynergies.Equipped(this).Where(i=>BladeDancerContent.Blade(i.def)).Select(i=>i.def.id).Distinct().Count()<2)return null;
            bool Wanted(ItemDefinition d)=>Emphasis==RewardEmphasis.None||Emphasis==RewardEmphasis.Abilities&&d.kind==ItemKind.Ability||
                Emphasis==RewardEmphasis.Equipment&&(d.kind==ItemKind.Weapon||d.kind==ItemKind.Rig||LoadoutCatalog.IsArmor(d.kind));
            uint Tie(ItemDefinition d){unchecked{uint hash=(uint)((CheckpointRandom)random).Seed^(uint)wave*2654435761u;foreach(char c in d.id)hash=(hash^c)*16777619u;return hash;}}
            var candidate=LoadoutCatalog.All.Where(d=>RewardAvailable(d)&&Wanted(d)&&d.kind!=ItemKind.Ultimate&&d.kind!=ItemKind.Augment&&
                !Items.Any(i=>i.def==d)&&!Offers.Any(o=>o.def==d)&&ResearchBladeCompatible(d)).OrderBy(Tie).FirstOrDefault();
            return candidate==null?null:new RewardOffer(candidate,Offers[1].copies,Offers[1].rank){owned=Copies(candidate,Offers[1].rank)};
        }
    }
    public sealed partial class VectorEncounter
    {
        [Serializable] sealed class SupportOpportunity
        {public int wave,rank,copies;public string removed,added,bestBefore,bestAfter;public float removedGain,addedGain;public bool applied;}
        [Serializable] sealed class ReliabilityDraft
        {
            public int seed,picks,changes,rigOffers,rigClaims,firstChain=-1;public string variant,pool,policy,loadout;public string[] equipped;
            public bool chain;public List<SupportOpportunity> opportunities=new List<SupportOpportunity>();
        }
        [Serializable] sealed class DefenseReplay
        {
            public bool valid;public string ability,weapon,order,support,healthMode,result,loadout,route,initialLoadout;
            public int startKills,kills,carried,orderErrors,visibleSpawns,wave,rank;public float startHealth,health,maxHealth,damage,healing,absorption,seconds,reachWait,initialElapsed;
            public ContributionReport[] items;
        }
        IEnumerator ReviewBuildReliability(string output)
        {
            var args=Environment.GetCommandLineArgs();string Arg(string key,string fallback){int at=Array.IndexOf(args,key);return at<0?fallback:args[at+1];}
            string mode=Arg("-reliabilityMode","draft");
            if(mode=="defense"){yield return ReviewDefenseReplay(output,Arg);yield break;}
            if(mode=="checks"){CheckReliabilityOffers(output);yield break;}
            if(mode!="draft")throw new ArgumentException("Unknown reliability review mode");
            int start=int.Parse(Arg("-auditStart","94000")),count=int.Parse(Arg("-auditSeeds","32"));string variant=Arg("-supportVariant","baseline"),pool=Arg("-auditPool","unlocked"),policy=Arg("-auditPolicy","sever");
            if(count<1||count>256||!new[]{"baseline","once","twice","guarded"}.Contains(variant)||!new[]{"sever","gun"}.Contains(policy)||!new[]{"fresh","unlocked"}.Contains(pool))throw new ArgumentException("Invalid draft review arguments");
            string path=Path.Combine(output,"drafts.jsonl");if(File.Exists(path))throw new IOException("Use a fresh audit output");
            for(int seed=start;seed<start+count;seed++)
            {
                var unlocked=new HashSet<string>(ReviewPool(pool));
                var deck=new AbilityDeck(seed){RewardFilter=d=>!Constellation.Nodes.Any(n=>n.item==d.id)||unlocked.Contains(d.id)};
                var row=new ReliabilityDraft{seed=seed,variant=variant,pool=pool,policy=policy};
                for(int wave=0;wave<=21;wave++)foreach(var kind in wave==0?new[]{DraftKind.Ability,DraftKind.Ability}:LongJourney.Encounters[wave-1].rewards)
                {
                    deck.Open(kind,true,(RewardEmphasis)(seed%3),LongJourney.WeaponDiscoveryAfter(wave));
                    var support=deck.ResearchBladeSupport(wave);
                    if(support!=null)
                    {
                        var old=deck.Offers[1];float score=AutomatedLoadoutPolicy.Score(deck,policy);int before=AutomatedLoadoutPolicy.Choose(deck,policy).offer;
                        var op=new SupportOpportunity{wave=wave,removed=old.def.id,added=support.def.id,rank=old.rank,copies=old.copies,bestBefore=deck.Offers[before].def.id,
                            removedGain=AutomatedLoadoutPolicy.Evaluate(deck,old,policy).score-score,addedGain=AutomatedLoadoutPolicy.Evaluate(deck,support,policy).score-score};
                        op.applied=variant=="twice"||variant=="once"&&wave==8||variant=="guarded"&&!deck.ResearchBladeCompatible(old.def);if(op.applied){deck.Offers[1]=support;row.changes++;}
                        op.bestAfter=deck.Offers[AutomatedLoadoutPolicy.Choose(deck,policy).offer].def.id;row.opportunities.Add(op);
                    }
                    row.rigOffers+=deck.Offers.Count(o=>o.def.id=="bladedancer");
                    var choice=AutomatedLoadoutPolicy.Choose(deck,policy);var selected=deck.Offers[choice.offer];
                    if(selected.def.id=="bladedancer")row.rigClaims++;
                    if(!deck.ClaimTo(choice.offer,choice.host==null?choice.place:PlaceKind.Inventory,choice.index))throw new InvalidOperationException("Research draft claim rejected");
                    if(choice.host!=null&&!deck.Attach(deck.Inventory.Last(i=>i.def==selected.def),choice.host))throw new InvalidOperationException("Research socket rejected");
                    AutomatedLoadoutPolicy.EquipStored(deck,policy);row.picks++;
                    row.chain=deck.Rig?.def.id=="bladedancer"&&BladeSequencePlan.Read(deck).Possible;if(row.chain&&row.firstChain<0)row.firstChain=row.picks;
                }
                row.equipped=BuildSynergies.Equipped(deck).Select(i=>i.def.id).ToArray();row.loadout=deck.Loadout;File.AppendAllText(path,JsonUtility.ToJson(row)+Environment.NewLine);
                if((seed-start)%4==0)yield return null;
            }
            Debug.Log("RELIABILITY_DRAFT_SUCCESS "+count);
        }
        void CheckReliabilityOffers(string output)
        {
            var checks=new List<string>();void Require(bool okay,string name){if(!okay)throw new InvalidOperationException("RELIABILITY_CHECK "+name);checks.Add(name);}
            for(int seed=0;seed<90;seed++)foreach(var emphasis in new[]{RewardEmphasis.None,RewardEmphasis.Abilities,RewardEmphasis.Equipment})
            {
                var d=BladeSequenceChecks.Fixture(seed:seed);d.Open(DraftKind.Mixed,true,emphasis);var original=d.Offers.ToArray();var rng=(CheckpointRandom)typeof(AbilityDeck).GetField("random",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(d);int draws=rng.Draws;
                var offer=d.ResearchBladeSupport(8);Require(d.Offers.SequenceEqual(original)&&rng.Draws==draws,"shadow leaves all offers and RNG unchanged");
                if(offer!=null)
                {
                    Require(offer.rank==original[1].rank&&offer.copies==original[1].copies,"candidate retains rarity and copy count");
                    Require(!d.Items.Any(i=>i.def==offer.def)&&!original.Any(o=>o.def==offer.def)&&offer.def.kind!=ItemKind.Ultimate&&offer.def.kind!=ItemKind.Augment,"candidate is missing, distinct, non-ultimate and non-augment");
                    Require(emphasis!=RewardEmphasis.Abilities||offer.def.kind==ItemKind.Ability,"ability route emphasis retained");
                    Require(emphasis!=RewardEmphasis.Equipment||offer.def.kind!=ItemKind.Ability,"equipment route emphasis retained");
                    d.RewardFilter=def=>def!=offer.def;Require(d.ResearchBladeSupport(8)?.def!=offer.def,"frozen unlock filter retained");
                }
                Require(d.ResearchBladeSupport(3)==null&&d.ResearchBladeSupport(9)==null&&d.ResearchBladeSupport(16)==null,"ultimate and weapon-discovery checkpoints untouched");
                d.Open(DraftKind.Ultimate,false);Require(d.ResearchBladeSupport(8)==null,"only mixed rewards are eligible");
            }
            var fists=new AbilityDeck(4);fists.Open(DraftKind.Mixed,false);Require(fists.ResearchBladeSupport(8)==null,"uncommitted fists do not receive blade steering");
            File.WriteAllText(Path.Combine(output,"checks.txt"),checks.Count+" assertions passed\n"+string.Join("\n",checks));
        }
        IEnumerator ReviewDefenseReplay(string output,Func<string,string,string> Arg)
        {
            string ability=Arg("-defenseAbility","PetalFlurry"),weapon=Arg("-defenseWeapon","siphonblade"),order=Arg("-defenseOrder","original"),hp=Arg("-defenseHealth","saved");
            string support=Arg("-defenseSupport","none");if(!new[]{"none","baseline","harvest","reaping-first","drain-common","drain-rare"}.Contains(support))throw new ArgumentException("Invalid support factor");
            if(!new[]{"PetalFlurry","Breaker"}.Contains(ability)||!new[]{"siphonblade","fists"}.Contains(weapon)||!new[]{"original","first"}.Contains(order)||!new[]{"saved","full"}.Contains(hp))throw new ArgumentException("Invalid replay factor");
            forcedSeed=true;if(!ResumeExpedition()||Wave!=5||State!=RunState.Drafting||!Deck.RewardClaimed)throw new InvalidOperationException("Replay requires claimed checkpoint-five fixture");
            var row=new DefenseReplay{ability=ability,weapon=weapon,order=order,support=support,healthMode=hp,initialLoadout=Deck.Loadout,initialElapsed=Elapsed};
            var source=Deck.Slots.Single(i=>i?.def.id=="PetalFlurry");int slot=Array.IndexOf(Deck.Slots,source);row.rank=source.rank;
            if(ability!="PetalFlurry")
            {var replacement=Deck.Acquire(LoadoutCatalog.Find(ability),source.rank);if(!Deck.Move(replacement,PlaceKind.Sequence,slot))throw new InvalidOperationException("Replay replacement rejected");if(source.augment!=null)throw new InvalidOperationException("Unexpected focal module");source=replacement;}
            if(weapon=="fists")Deck.Move(Deck.Fists,PlaceKind.Weapon,0);
            if(order=="first")
            {var ordered=new[]{source}.Concat(Deck.Slots.Where(i=>i!=source)).ToArray();for(int i=0;i<5;i++)Deck.Move(ordered[i],PlaceKind.Sequence,i);}
            if(support!="none")
            {
                if(support=="harvest")Deck.Move(Deck.Acquire(LoadoutCatalog.Find("harvest"),Deck.Ultimate.rank),PlaceKind.Ultimate);
                if(support=="reaping-first"||support.StartsWith("drain-",StringComparison.Ordinal))
                {
                    var setup=Deck.Slots.Single(i=>i?.def.id=="ReapingCut");int at=Array.IndexOf(Deck.Slots,setup);
                    if(support.StartsWith("drain-",StringComparison.Ordinal)){setup=Deck.Acquire(LoadoutCatalog.Find("DrainBrand"),support=="drain-rare"?3:1);Deck.Move(setup,PlaceKind.Sequence,at);}
                    var ordered=new[]{setup}.Concat(Deck.Slots.Where(i=>i!=setup)).ToArray();for(int i=0;i<5;i++)Deck.Move(ordered[i],PlaceKind.Sequence,i);
                }
                // Equal initial timer phase for the ultimate-swap/control comparison.
                UltimateRemaining=UltimateCooldown;ultimateDue=Elapsed+UltimateCooldown;ultimateRequested=false;
            }
            if(hp=="full")Health=MaxHealth;
            row.startHealth=Health;row.maxHealth=MaxHealth;row.startKills=Kills;row.loadout=Deck.Loadout;
            float damage=RunHistory.sources.Sum(s=>s.damage),healing=contributions.Sum(p=>p.Value.healing),absorption=contributions.Sum(p=>p.Value.absorption),wait=contributions.Sum(p=>p.Value.outOfReachWait);
            ConfirmDraft();if(Wave!=6||State!=RunState.Running)throw new InvalidOperationException("Replay did not advance directly to encounter six");
            row.route=RegionalRoute(Wave).ToString();float started=Time.realtimeSinceStartup;
            while(State==RunState.Running&&row.seconds<150&&Time.realtimeSinceStartup-started<150)
            {for(int i=0;i<90&&State==RunState.Running;i++){AdvanceCombat(1f/60);row.seconds+=1f/60;if(RoutePending)ChooseRoute(SimulationExpeditionRoute());}yield return null;}
            row.wave=Wave;row.result=State==RunState.Drafting?"Checkpoint":State==RunState.Defeated?"Defeat":"Timeout";row.health=Health;row.kills=Kills-row.startKills;row.carried=enemies.Count;
            row.damage=RunHistory.sources.Sum(s=>s.damage)-damage;row.healing=contributions.Sum(p=>p.Value.healing)-healing;row.absorption=contributions.Sum(p=>p.Value.absorption)-absorption;row.reachWait=contributions.Sum(p=>p.Value.outOfReachWait)-wait;
            row.orderErrors=OrderErrors;row.visibleSpawns=VisibleSpawns;row.items=ContributionReports();
            row.valid=row.result!="Timeout"&&OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills;
            File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(row,true));if(!row.valid)throw new InvalidOperationException("Invalid defense replay");
        }
    }
}

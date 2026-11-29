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
        [Serializable] sealed class FloodBalanceCase
        {
            public string variant,policy,encounter,result,before,loadout,sources,eventReceipt;
            public int seed,rank,wave,kills,carried,salvageBefore,salvageAfter,fusions,selected,price;
            public float startHealth,health,maxHealth,seconds,damage,healing,wait,reachWait,blockedWait,shieldSeconds,closedShieldSeconds,minHealth;
            public bool valid,purchased,blocked;public ContributionReport[] items;public WaveReport[] fights;
        }
        [Serializable] sealed class CargoSample
        {
            public int seed,wallet,copyPrice,gearPrice,selected,selectedPrice,fusions;public string variant,copy,gear,received;
            public bool affordableCopy,affordableGear,purchased,missedAffordable;
        }
        [Serializable] sealed class FloodBalanceReport
        {
            public string mode,failure;public bool passed;public int assertions;
            public List<string> checks=new List<string>();public List<FloodBalanceCase> cases=new List<FloodBalanceCase>();public List<CargoSample> samples=new List<CargoSample>();
        }
        // Candidate-only fallback: preserve an affordable original offer and the
        // unfamiliar lot. A separate seeded stream avoids changing future loot RNG.
        void ReviewAffordableCargo(int seed)
        {
            if(!IsolatedProfile)throw new InvalidOperationException("Cargo candidate requires an isolated profile");
            var lot=Stop.districtEvent.lots[0];if(lot.price<=Salvage)return;
            var eligible=Deck.Items.Where(i=>i!=Deck.Fists&&i.rank<5&&Deck.EventRewardAllowed(i.def)).GroupBy(i=>i.def.id)
                .Select(g=>g.OrderByDescending(i=>i.rank).First()).Where(i=>CopyCost(i.rank)<=Salvage).OrderBy(i=>i.def.id,StringComparer.Ordinal).ToArray();
            if(eligible.Length==0)return;var copy=eligible[new System.Random(seed^0x14ca690).Next(eligible.Length)];
            lot.first=new RewardOffer(copy.def,1,copy.rank);lot.price=CopyCost(copy.rank);
        }
        IEnumerator ReviewFloodBalance()
        {
            enabled=false;qa=simulation=false;FastSimulation=false;fx.muted=true;SetCombatSpeed(1);
            if(!IsolatedProfile)throw new InvalidOperationException("Balance review requires isolated saves");
            var args=Environment.GetCommandLineArgs();string Arg(string k,string d){int i=Array.IndexOf(args,k);return i<0?d:args[i+1];}
            string mode=Arg("-balanceMode","deadeye"),policy=Arg("-journeyPolicy","gun"),output=Path.GetFullPath(Arg("-reviewOutput","FloodBalanceReview"));Directory.CreateDirectory(output);
            int seed=int.Parse(Arg("-seed","1741")),rank=int.Parse(Arg("-trialRank","1"));var report=new FloodBalanceReport{mode=mode};
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            void Check(bool ok,string rule){if(!ok){report.failure=rule;Write();throw new InvalidOperationException("FLOOD_BALANCE: "+rule);}report.assertions++;report.checks.Add(rule);}
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){report.failure=m;Write();Application.Quit(3);}};
            void New(){MainMenu();office=new OfficeProfile{seal=true,unlocks=ReviewPool("unlocked").ToList()};forcedSeed=true;tuning.seed=seed;SimulationMiddleDistrict=2;simulationPolicy=policy;policyRandom=null;Check(StartChapter(),"start isolated journey");}
            string source=mode=="deadeye"?null:File.ReadAllText(Path.GetFullPath(Arg("-source","")));
            void Restore(){New();AtomicWrite(SavePath,source);Check(ResumeExpedition()&&Wave==11&&FloodworksJourney,"restore exact middle checkpoint");progressionDrafts=null;}
            float shields=0,closed=0,minimum=0;
            void Step()
            {
                shields+=enemies.Count(e=>e.shieldBearer)/60f;closed+=enemies.Count(e=>e.shieldBearer&&e.shieldOpenUntil<=Elapsed)/60f;
                AdvanceCombat(1f/60);minimum=Mathf.Min(minimum,Health);if(RoutePending)ChooseRoute(SimulationExpeditionRoute());
            }
            IEnumerator Continue(int finish)
            {
                float wall=Time.realtimeSinceStartup;int loops=0;
                // Resume the real physics snapshot once, then avoid serializing
                // every intermediate draft. These trials do not test disk saves.
                bool priorLoading=loadingCheckpoint;loadingCheckpoint=true;
                try
                {
                while(State!=RunState.Complete&&State!=RunState.Defeated&&Elapsed<2100&&Time.realtimeSinceStartup-wall<1000)
                {
                    if(State==RunState.Drafting){if(Wave==finish)break;if(StopOpen)SimulationExpeditionStop();else SimulationDraft();}
                    else if(State==RunState.Revealing)StepFinaleReveal(RevealDuration);
                    else for(int i=0;i<90&&State==RunState.Running;i++)Step();
                    if(++loops%100==0)Debug.Log("BALANCE_PROGRESS "+mode+" "+policy+" wave="+Wave);yield return null;
                }
                }
                finally{loadingCheckpoint=priorLoading;}
            }
            FloodBalanceCase Begin(string variant,string encounter)
            {
                shields=closed=0;minimum=Health;
                return new FloodBalanceCase{variant=variant,policy=policy,encounter=encounter,seed=seed,rank=rank,startHealth=Health,salvageBefore=Salvage,before=Deck.Loadout};
            }
            void Record(FloodBalanceCase row)
            {
                row.result=State.ToString();row.wave=Wave;row.health=Health;row.maxHealth=MaxHealth;row.seconds=Elapsed;row.kills=Kills;row.carried=enemies.Count;row.salvageAfter=Salvage;row.loadout=Deck.Loadout;
                row.damage=RunHistory.sources.Sum(s=>s.damage);row.healing=contributions.Sum(c=>c.Value.healing);row.wait=contributions.Sum(c=>c.Value.rangeWait);row.reachWait=contributions.Sum(c=>c.Value.outOfReachWait);row.blockedWait=contributions.Sum(c=>c.Value.obstructedWait);
                row.shieldSeconds=shields;row.closedShieldSeconds=closed;row.minHealth=minimum;row.items=ContributionReports();row.fights=Waves.ToArray();row.sources=JsonUtility.ToJson(RunHistory);
                row.valid=(State==RunState.Drafting||State==RunState.Defeated)&&OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills&&itemKills.Sum(p=>p.Value)+EnvironmentalKills==Kills&&float.IsFinite(Health);
                report.cases.Add(row);Check(row.valid,"combat integrity / "+row.variant+" / "+row.encounter);Write();Debug.Log("BALANCE_RESULT "+row.variant+" "+row.result+" health="+Health);
            }
            void Cargo(bool candidate,int offerSeed,bool overrideRandom)
            {
                Stop=new ExpeditionStop{kind=EncounterRoute.RecoveredCargo};if(overrideRandom)eventRandom=new CheckpointRandom(offerSeed);PrepareDistrictEvent();
                string other=JsonUtility.ToJson(Stop.districtEvent.lots[1]);if(candidate)ReviewAffordableCargo(offerSeed);
                Check(JsonUtility.ToJson(Stop.districtEvent.lots[1])==other,"candidate preserves unfamiliar gear");
            }
            CargoSample Buy(string variant,int sample)
            {
                var lots=Stop.districtEvent.lots;int fusion=Deck.Fusions;var row=new CargoSample{variant=variant,seed=sample,wallet=Salvage,copy=lots[0].first.def.id+":"+lots[0].first.rank,gear=lots[1].first.def.id+":"+lots[1].first.rank,copyPrice=lots[0].price,gearPrice=lots[1].price,affordableCopy=lots[0].price<=Salvage,affordableGear=lots[1].price<=Salvage};
                SimulationDistrictEvent();row.selected=Stop.districtEvent.selected;row.selectedPrice=lots[row.selected].price;row.purchased=Stop.districtEvent.reward!=null;row.received=Stop.districtEvent.reward?.def.id??"";row.fusions=Deck.Fusions-fusion;
                row.missedAffordable=!row.purchased&&(row.affordableCopy||row.affordableGear);
                Check(!row.missedAffordable,"automated Cargo buyer considers affordable alternatives");
                if(!Stop.closed)CashOutStop();return row;
            }
            QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;for(int i=0;i<4;i++)yield return null;
            if(mode=="deadeye")
            {
                string[] variants=args.Contains("-pilot")?new[]{"baseline"}:new[]{"baseline","gravity","push","counterguard","duelist"};
                foreach(var variant in variants)foreach(var route in new[]{EncounterRoute.FloodConvoy,EncounterRoute.EliteShift})
                {
                    New();var kit=FloodworksKit(2,rank);
                    if(variant=="gravity"||variant=="push"){kit.abilities[0]=variant=="gravity"?"GravityWell":"ForcePush";kit.sequence[0]=kit.abilities[0];}
                    if(variant=="counterguard"){kit.abilities[2]="Counterguard";kit.sequence[4]="Counterguard";}
                    if(variant=="duelist")kit.armor="duelist";
                    EquipDistrictComparison(kit);expeditionPlan.middleDistrict=2;FloodworksDistrict.Apply(expeditionPlan,Seed);Wave=10;expeditionPlan.waves[9]=route;BeginWave();var row=Begin(variant,route.ToString());
                    float wall=Time.realtimeSinceStartup;while(State==RunState.Running&&WaveElapsed<180&&Time.realtimeSinceStartup-wall<240){for(int i=0;i<90&&State==RunState.Running;i++)Step();yield return null;}Record(row);
                }
            }
            else if(mode=="cargo")
            {
                Restore();var budget=CaptureFloodDraft();loadingCheckpoint=true;
                for(int n=1;n<=1000;n++)foreach(bool candidate in new[]{false,true})
                {
                    RestoreFloodDraft(budget);Cargo(candidate,n,true);report.samples.Add(Buy(candidate?"affordable":"baseline",n));if(candidate&&n%100==0){Write();yield return null;}
                }
                loadingCheckpoint=false;
                foreach(bool candidate in new[]{false,true})
                {
                    Restore();Cargo(candidate,seed,false);var row=Begin(candidate?"affordable":"baseline","cargo-to-guardian");var purchase=Buy(row.variant,seed);
                    row.purchased=purchase.purchased;row.fusions=purchase.fusions;row.selected=purchase.selected;row.price=purchase.selectedPrice;row.eventReceipt=JsonUtility.ToJson(purchase);
                    yield return Continue(14);Record(row);
                }
            }
            else if(mode=="tap")
            {
                Restore();Stop=new ExpeditionStop{kind=EncounterRoute.PressureTap};PrepareDistrictEvent();Check(Stop.harm==Mathf.CeilToInt(MaxHealth*.08f),"live tap remains eight percent");
                string frozen=JsonUtility.ToJson(CaptureCheckpoint());
                foreach(float healthFraction in new[]{.25f,.5f})foreach(float risk in new[]{0,.08f,.16f})
                {
                    New();AtomicWrite(SavePath,frozen);Check(ResumeExpedition(),"restore identical prepared tap");Health=MaxHealth*healthFraction;var row=Begin("hp"+Mathf.RoundToInt(healthFraction*100)+"-risk"+Mathf.RoundToInt(risk*100),"tap-to-guardian");
                    eventRandom=new CheckpointRandom(Enumerable.Range(1,1000).First(n=>new System.Random(n).Next(1,101)>75));
                    if(risk>0)
                    {
                        Stop.harm=Mathf.CeilToInt(MaxHealth*risk);row.price=Stop.harm;float hp=Health;
                        row.blocked=!CanResolveDistrictEvent(0);if(!row.blocked)Check(ResolveDistrictEvent(0)&&Stop.failed&&Mathf.Abs(Health-(hp-Stop.harm))<.01f,"paired failure exact charge");
                    }
                    else eventRandom.Next(1,101); // Match the failed tap's RNG consumption without charging health.
                    CashOutStop();minimum=Mathf.Min(minimum,Health);yield return Continue(14);Record(row);
                }
                Restore();Stop=new ExpeditionStop{kind=EncounterRoute.PressureTap};PrepareDistrictEvent();foreach(float risk in new[]{.08f,.16f}){Stop.harm=Mathf.CeilToInt(MaxHealth*risk);Health=Stop.harm;Check(!ResolveDistrictEvent(0)&&Stop.attempt==0,"lethal boundary remains blocked");}
            }
            else throw new InvalidOperationException("Unknown balance mode");
            report.passed=true;Write();Debug.Log("FLOOD_BALANCE_PASS "+report.assertions);Application.Quit(0);
        }
    }
}

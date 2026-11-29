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
        [Serializable] sealed class RiverRun
        {
            public string variant,policy,pool,result,loadout;public int seed,district,wave,kills,salvage,itemChoices,augmentChoices,drafts;
            public float health,maxHealth,seconds,damage,healing;public bool valid;
            public WaveReport[] fights;public EventAudit[] events;public ContributionReport[] items;
        }
        [Serializable] sealed class TapBudget
        {
            public string policy,offer;public int seed,rank,salvage,harm,samples,successes,blocked;
            public float health,maxHealth,risk,healthLost;public int copyCost,discoveryCost;
        }
        [Serializable] sealed class RiverReview
        {
            public string version,mode,failure;public bool passed;public int assertions;
            public List<FloodFrames> performance=new List<FloodFrames>();public List<string> checks=new List<string>();public List<RiverRun> runs=new List<RiverRun>();public List<TapBudget> budgets=new List<TapBudget>();
        }
        IEnumerator ReviewFloodDistrict()
        {
            enabled=false;qa=simulation=false;FastSimulation=false;fx.muted=true;SetCombatSpeed(1);
            if(!IsolatedProfile)throw new InvalidOperationException("Floodworks district checks require an isolated profile");
            var args=Environment.GetCommandLineArgs();string Arg(string k,string d){int i=Array.IndexOf(args,k);return i<0?d:args[i+1];}
            bool render=!args.Contains("-nographics");string mode=Arg("-riverMode","mechanics"),policy=Arg("-journeyPolicy","gun"),pool=Arg("-pool","unlocked");
            int seed=int.Parse(Arg("-seed","1741")),district=int.Parse(Arg("-middleDistrict","2"));
            string output=Path.GetFullPath(Arg("-reviewOutput","FloodDistrictReview"));Directory.CreateDirectory(output);
            var report=new RiverReview{version=Application.version,mode=mode};
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            void Require(bool ok,string rule){if(!ok){report.failure=rule;Write();throw new InvalidOperationException("FLOOD_DISTRICT: "+rule);}report.assertions++;report.checks.Add(rule);}
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){report.failure=m;Write();Application.Quit(3);}};
            IEnumerator Shot(string name){if(!render)yield break;yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),t.EncodeToPNG());Destroy(t);}
            IEnumerator TextCheck(){if(!render)yield break;hud.eventTextAudit=()=>Require(hud.DistrictEventTextFits(),"event text fits / "+Stop.kind+" / "+Screen.width+" / "+Stop.reveal);float end=Time.realtimeSinceStartup+3;while(hud.eventTextAudit!=null&&Time.realtimeSinceStartup<end)yield return null;Require(hud.eventTextAudit==null,"native text check completed");}
            bool Integrity()=>OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills&&itemKills.Sum(p=>p.Value)+EnvironmentalKills==Kills&&float.IsFinite(Health);
            void Record(string variant)
            {
                var row=new RiverRun{variant=variant,policy=policy,pool=pool,seed=seed,district=expeditionPlan.middleDistrict,wave=Wave,kills=Kills,salvage=Salvage,itemChoices=ItemChoices,augmentChoices=AugmentChoices,drafts=progressionDrafts?.Count??0,health=Health,maxHealth=MaxHealth,seconds=Elapsed,damage=RunHistory.sources.Sum(s=>s.damage),healing=contributions.Sum(c=>c.Value.healing),loadout=Deck.Loadout,result=State.ToString(),fights=Waves.ToArray(),events=eventAudits.ToArray(),items=ContributionReports()};
                row.valid=Integrity()&&(State==RunState.Complete||State==RunState.Defeated||(mode=="balance"||variant.StartsWith("tap-failure-")&&Wave==14)&&State==RunState.Drafting);
                if(State==RunState.Complete)row.valid&=Wave==21&&Waves.Count==21&&ItemChoices==20&&AugmentChoices==5;
                report.runs.Add(row);Write();Require(row.valid,"run integrity / "+variant);Debug.Log("RIVER_RESULT "+variant+" "+policy+" "+seed+" "+row.result+" wave="+Wave);
            }
            void NewJourney(){MainMenu();office=new OfficeProfile{seal=pool!="fresh",unlocks=pool=="fresh"?new List<string>():ReviewPool(pool).ToList()};forcedSeed=true;tuning.seed=seed;SimulationMiddleDistrict=district;simulationPolicy=policy;policyRandom=null;Require(StartChapter(),"start isolated journey");}
            string middle=null;var resumed=new HashSet<int>();
            IEnumerator Journey(bool saveChecks,int stopAfter=21)
            {
                float wall=Time.realtimeSinceStartup;int progress=0;
                while(State!=RunState.Complete&&State!=RunState.Defeated&&Elapsed<2100&&Time.realtimeSinceStartup-wall<1200)
                {
                    if(State==RunState.Drafting)
                    {
                        if(Wave==stopAfter&&stopAfter<21)break;
                        if(saveChecks&&new[]{7,11,14}.Contains(Wave)&&resumed.Add(Wave))
                        {
                            Require(SaveCheckpoint(),"save journey at "+Wave);string before=JsonUtility.ToJson(CaptureCheckpoint().graph);int route=expeditionPlan.middleDistrict;var audits=eventAudits.ToArray();
                            Require(ResumeExpedition()&&expeditionPlan.middleDistrict==route&&before==JsonUtility.ToJson(CaptureCheckpoint().graph),"exact journey resume / "+Wave);eventAudits.AddRange(audits);
                            if(Wave==11)middle=File.ReadAllText(SavePath);
                        }
                        if(StopOpen)SimulationExpeditionStop();else SimulationDraft();
                    }
                    else if(State==RunState.Revealing)StepFinaleReveal(RevealDuration);
                    else for(int i=0;i<90&&State==RunState.Running;i++){AdvanceCombat(1f/60);if(RoutePending)ChooseRoute(SimulationExpeditionRoute());}
                    if(Wave!=progress){progress=Wave;Debug.Log("RIVER_PROGRESS "+policy+" seed="+seed+" district="+expeditionPlan.middleDistrict+" wave="+Wave+" health="+Health);}
                    yield return null;
                }
            }
            QualitySettings.vSyncCount=0;Application.targetFrameRate=render?60:-1;for(int i=0;i<5;i++)yield return null;
            if(mode=="journey"||mode=="risk")
            {
                if(mode=="journey"){NewJourney();progressionDrafts=new List<DraftOpportunity>();yield return Journey(true);Record("ordinary-loot");}
                else {NewJourney();middle=File.ReadAllText(Path.GetFullPath(Arg("-riskSource","")));}
                if(district==2&&middle!=null&&(args.Contains("-riskComparison")||mode=="risk"))
                {
                    AtomicWrite(SavePath,middle);Require(ResumeExpedition(),"restore actual middle-act budget");
                    Stop=new ExpeditionStop{kind=EncounterRoute.RecoveredCargo};PrepareDistrictEvent();int copy=Stop.districtEvent.lots[0].price,discovery=Stop.districtEvent.lots[1].price;
                    // Freeze the same displayed offer, post-fight bodies, loadout and RNG.
                    AtomicWrite(SavePath,middle);Require(ResumeExpedition(),"reset before risk preparation");Stop=new ExpeditionStop{kind=EncounterRoute.PressureTap};PrepareDistrictEvent();
                    string baseTap=JsonUtility.ToJson(CaptureCheckpoint());File.WriteAllText(Path.Combine(output,"risk-source.json"),baseTap);var budget=CaptureFloodDraft();var offer=CurrentEventLot.first;float tapMaximum=MaxHealth;
                    foreach(float risk in new[]{.08f,.16f})
                    {
                        var row=new TapBudget{policy=policy,seed=seed,offer=offer.def.id,rank=offer.rank,health=budget.health,maxHealth=tapMaximum,salvage=budget.salvage,risk=risk,harm=Mathf.CeilToInt(tapMaximum*risk),copyCost=copy,discoveryCost=discovery};
                        for(int n=1;n<=1000;n++)
                        {
                            RestoreFloodDraft(budget);Stop=new ExpeditionStop{kind=EncounterRoute.PressureTap,harm=row.harm,districtEvent=new DistrictEventState{lots=new List<EventLot>{new EventLot{first=offer,chance=75}}}};
                            eventRandom=new CheckpointRandom(n);float hp=Health;loadingCheckpoint=true;
                            if(!CanResolveDistrictEvent(0))row.blocked++;else{Require(ResolveDistrictEvent(0)&&!ResolveDistrictEvent(0),"risk resolves once / "+risk+" / "+n);if(!Stop.failed)row.successes++;else row.healthLost+=hp-Health;}
                            loadingCheckpoint=false;row.samples++;if(n%100==0)yield return null;
                        }
                        report.budgets.Add(row);Write();
                        AtomicWrite(SavePath,baseTap);Require(ResumeExpedition(),"restore frozen risk continuation");Stop.harm=row.harm;
                        // Stress the consequence, not the lottery: both branches fail the same
                        // visible tap. This is a paired diagnostic, never a live tuning switch.
                        int failSeed=Enumerable.Range(1,1000).First(n=>new System.Random(n).Next(1,101)>75);eventRandom=new CheckpointRandom(failSeed);eventAudits.Clear();
                        if(CanResolveDistrictEvent(0))Require(ResolveDistrictEvent(0)&&Stop.failed,"forced failure charged displayed risk");
                        else Require(Health<=Stop.harm,"dangerous risk correctly blocked");
                        CashOutStop();progressionDrafts=null;yield return Journey(false,14);Record("tap-failure-"+Mathf.RoundToInt(risk*100));
                    }
                }
            }
            else if(mode=="balance")
            {
                int rank=int.Parse(Arg("-trialRank","1"));
                for(int build=0;build<4;build++)foreach(var route in new[]{EncounterRoute.FloodConvoy,EncounterRoute.FloodCarriers,EncounterRoute.EliteShift})
                {
                    NewJourney();EquipDistrictComparison(FloodworksKit(build,rank));expeditionPlan.middleDistrict=2;FloodworksDistrict.Apply(expeditionPlan,Seed);Wave=10;OpeningPicks=2;expeditionPlan.waves[9]=route;BeginWave();
                    float wall=Time.realtimeSinceStartup;while(State==RunState.Running&&WaveElapsed<180&&Time.realtimeSinceStartup-wall<240){for(int i=0;i<90&&State==RunState.Running;i++)AdvanceCombat(1f/60);yield return null;}
                    policy=Floodworks.Builds[build];Record(route+" / rank "+rank);
                }
            }
            else
            {
                foreach(int n in new[]{1741,4319,6229})
                {
                    var old=LongJourney.Plan(n);var alternate=LongJourney.Plan(n);FloodworksDistrict.Apply(alternate,n);alternate.middleDistrict=2;
                    Require(alternate.Valid()&&alternate.waves.Length==21&&alternate.left.Length==9,"valid alternate itinerary / "+n);
                    Require(old.waves.Take(7).SequenceEqual(alternate.waves.Take(7))&&old.waves.Skip(14).SequenceEqual(alternate.waves.Skip(14)),"other districts unchanged / "+n);
                    Require(alternate.waves.Skip(7).Take(6).Distinct().Count()==6&&alternate.waves.Skip(7).Take(6).All(r=>FloodworksDistrict.Formations.Any(f=>f.id==r)),"six distinct Floodworks formations / "+n);
                    Require(alternate.left.Skip(3).Take(3).Concat(alternate.right.Skip(3).Take(3)).Contains(EncounterRoute.EliteShift),"Dredger branch exists / "+n);
                }
                foreach(var formation in FloodworksDistrict.Formations)
                {
                    NewJourney();ProbeReset();Wave=8;OpeningPicks=2;expeditionPlan.middleDistrict=2;FloodworksDistrict.Apply(expeditionPlan,Seed);expeditionPlan.waves[7]=formation.id;BeginWave();
                    for(int n=0;n<formation.beats.Length;n++){var beat=formation.Beat(n);SpawnEntry(beat.entry);Require(VisibleSpawns==0,"concealed formation entry / "+formation.name+" / "+n);}
                    Require(enemies.Count(e=>e.volatileCarrier)==formation.beats.Count(b=>b.role==FormationRole.Volatile),"authored carriers / "+formation.name);
                    Require(enemies.Count(e=>e.shooter)<=formation.beats.Count(b=>b.role==FormationRole.Gunner),"authored ranged cap / "+formation.name);
                    if(render){spawnTimer=10000;for(int i=0;i<600&&State==RunState.Running;i++)AdvanceCombat(1f/60);yield return Shot("formation-"+formation.id);}
                }
                NewJourney();Wave=7;OpeningPicks=2;OpenCheckpoint();Require(MiddleDistrictChoiceOpen&&WaveCount==21,"district modal opens after Cinderworks");
                var draft=Deck.Offers.ToArray();var rewardIds=draft.Select(o=>o.def.id+"/"+o.rank).ToArray();ConfirmDraft();Reroll();Require(MiddleDistrictChoiceOpen&&draft.SequenceEqual(Deck.Offers),"modal blocks underlying picks and combat");
                Require(SaveCheckpoint(),"pending district choice saves");Require(ResumeExpedition()&&MiddleDistrictChoiceOpen,"pending district choice resumes");
                yield return Shot("district-choice");Require(hud.HandleMiddleDistrictPointer(EventType.MouseDown,hud.MiddleDistrictRect(1,1280,720).center,1280,720)&&!MiddleDistrictChoiceOpen,"native district choice commits once");
                Require(!ChooseMiddleDistrict(1)&&expeditionPlan.middleDistrict==2&&Deck.Offers.Select(o=>o.def.id+"/"+o.rank).SequenceEqual(rewardIds),"chosen district cannot be switched and rewards are retained");
                // Resume graph identity rather than object references after a real load.
                Require(ResumeExpedition()&&expeditionPlan.middleDistrict==2&&Wave==7,"selected district and pending rewards resume");
                var legacy=CaptureCheckpoint();legacy.schema=17;legacy.itinerary=LongJourney.Plan(seed);AtomicWrite(SavePath,JsonUtility.ToJson(legacy));Require(ResumeExpedition()&&expeditionPlan.middleDistrict==1&&!MiddleDistrictChoiceOpen,"schema 17 retains Bell Foundry");
                foreach(var size in render?new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1080)}:new[]{new Vector2Int(1280,720)})
                {
                    if(render){Screen.SetResolution(size.x,size.y,false);for(int i=0;i<10;i++)yield return null;}
                    NewJourney();Wave=7;OpeningPicks=2;OpenCheckpoint();ReducedMotion=size.x==1280;yield return Shot("choice-"+size.x);ChooseMiddleDistrict(2);Wave=11;Stop=new ExpeditionStop{kind=EncounterRoute.RecoveredCargo};PrepareDistrictEvent();Salvage=100;
                    int wallet=Salvage;var lot=CurrentEventLot;for(int i=0;i<10;i++){SelectEventLot(1);SelectEventLot(0);}Require(ReferenceEquals(lot,CurrentEventLot),"browsing preserves offers");
                    yield return TextCheck();yield return Shot("cargo-"+size.x);
                    var blade=LoadoutCatalog.Find("sword");var first=Deck.Acquire(blade);var second=Deck.Acquire(blade);Deck.Move(first,PlaceKind.Weapon,0);Deck.Move(second,PlaceKind.Weapon,1);itemKills[first]=4;itemKills[second]=3;
                    Stop.districtEvent.lots[0]=lot=new EventLot{first=new RewardOffer(blade),price=12,chance=100};yield return TextCheck();yield return Shot("cargo-fusion-preview-"+size.x);
                    Require(ResolveDistrictEvent(0)&&Salvage==wallet-lot.price&&!ResolveDistrictEvent(0),"guaranteed cargo spends exactly once");
                    Require(Stop.districtEvent.awardedRank==2&&KillsFor(Stop.districtEvent.reward)==7&&Deck.Weapons.Count(w=>w?.def==blade)==1,"integrated cargo fusion preserves kills and shows consumed mount");
                    yield return TextCheck();yield return Shot("cargo-fused-"+size.x);CashOutStop();
                    Stop=new ExpeditionStop{kind=EncounterRoute.PressureTap};PrepareDistrictEvent();Require(Stop.harm==Mathf.CeilToInt(MaxHealth*.08f)&&CurrentEventLot.chance==75,"live risk remains 8 percent / 75 percent success");
                    var fingerprint=JsonUtility.ToJson(Stop);Require(SaveCheckpoint()&&ResumeExpedition()&&fingerprint==JsonUtility.ToJson(Stop),"displayed tap terms survive resume");yield return TextCheck();yield return Shot("tap-"+size.x);
                    Health=Stop.harm;Require(!ResolveDistrictEvent(0)&&Stop.attempt==0,"lethal risk cannot be selected");Health=MaxHealth;
                    eventRandom=new CheckpointRandom(Enumerable.Range(1,1000).First(n=>new System.Random(n).Next(1,101)>75));float hp=Health;Require(ResolveDistrictEvent(0)&&Stop.failed&&Health==hp-Stop.harm&&Stop.districtEvent.reward==null,"tap failure charges integrity without reward");
                    yield return TextCheck();yield return Shot("tap-failed-"+size.x);CashOutStop();
                }
                NewJourney();ProbeReset();Wave=10;OpeningPicks=2;expeditionPlan.middleDistrict=2;expeditionPlan.waves[9]=EncounterRoute.EliteShift;BeginWave();WaveElapsed=5;SpawnEntry(2);spawnTimer=10000;
                var dredger=enemies.Single(e=>e.durability?.champion==true);Require(dredger.districtChampion?.kind==3&&VisibleSpawns==0,"concealed Dredger production spawn");
                dredger.rig.Root.position=HeroPosition+RoadForward*5;dredger.physics.Motor.position=dredger.rig.Root.position;dredger.rig.Root.rotation=Quaternion.LookRotation(-RoadForward);dredger.entering=false;dredger.stun=0;dredger.health=dredger.maxHealth=4000;
                var payload=ProbeEnemy(1,3,1);Spawned++;KillEnemy(payload,Vector3.zero,false);cameraRig.transform.position=HeroPosition+tuning.cameraOffset;AimCamera();Physics.SyncTransforms();
                void DredgeFrames(int count){for(int n=0;n<count;n++){Elapsed+=1f/60;StepDredger(dredger,1f/60);Physics.SyncTransforms();Physics.Simulate(1f/60);fx.Step(1f/60);}}
                DredgeFrames(45);Require(dredger.districtChampion.phase==1&&dredger.crewTarget==payload.id,"Dredger claims a visible corpse");yield return Shot("dredger-pickup");
                State=RunState.Drafting;Deck.Open(DraftKind.Mixed,false);var graph=JsonUtility.ToJson(CaptureCheckpoint().graph);Require(SaveCheckpoint()&&ResumeExpedition()&&graph==JsonUtility.ToJson(CaptureCheckpoint().graph),"Dredger pickup and claimed body resume exactly");
                dredger=enemies.Single(e=>e.districtChampion?.kind==3);payload=corpses.Single();State=RunState.Running;
                currentCredit=new KillCredit{item=Deck.Fists,action=++actionSerial};Launch(payload);DredgeFrames(1);Require(dredger.districtChampion.phase==3&&payload.freightLeft==0&&flights.Any(f=>f.body==payload),"stealing a body interrupts pickup and retains player ownership");
                flights.Clear();payload.physics.LinearVelocity=Vector3.zero;payload.rig.Root.position=HeroPosition+RoadForward*3;payload.physics.Motor.position=payload.rig.Root.position;dredger.durability.exposedUntil=0;dredger.durability.pressure=0;SetChampionPhase(dredger,0,0);Physics.SyncTransforms();
                DredgeFrames(125);Require(dredger.districtChampion.phase==2,"retrieval advances to marked throw wind-up");yield return Shot("dredger-windup");
                DredgeFrames(80);Require(dredger.districtChampion.attacks==1&&payload.freightLeft>0&&payload.freightSource==dredger.id,"retrieved body becomes a bounded hostile projectile");
                Require(dredger.districtChampion.phase==3,"throw ends in an exposed recovery");
                NewJourney();Wave=14;expeditionPlan.middleDistrict=2;BeginWave();Require(SluicekeeperEncounter&&Sluicekeeper!=null&&WaveCount==21,"middle guardian preserves journey length");
                var boss=Sluicekeeper;boss.rig.Root.position=HeroPosition+RoadForward*2.5f;boss.physics.Motor.position=boss.rig.Root.position;cameraRig.transform.position=HeroPosition+tuning.cameraOffset;AimCamera();Physics.SyncTransforms();SluicePhase(boss,2);float beforeHit=Health;ReleaseSluiceSurge(boss);Require(Mathf.Abs(beforeHit-Health-16)<.01f,"approved surge deals 16 before mitigation");yield return Shot("journey-sluicekeeper");
                State=RunState.Drafting;Deck.Open(DraftKind.Mixed,false);Require(SaveCheckpoint()&&ResumeExpedition()&&Sluicekeeper?.sluice.phase==3,"Sluicekeeper state and appearance resume");
                Wave=21;Require(PursuerWave&&!SluicekeeperEncounter&&WaveCount==21,"final reveal remains fight 21");
            }
            if(render)
            {
                if(Arg("-nativeSource",null) is string nativeSource)
                {
                    AtomicWrite(SavePath,File.ReadAllText(Path.GetFullPath(nativeSource)));Require(ResumeExpedition()&&FloodworksJourney&&roads.Forks.Count>=3,"native ordinary-loot branching checkpoint resumes");
                    Screen.SetResolution(1280,720,false);for(int i=0;i<10;i++)yield return null;yield return Shot("ordinary-branch-checkpoint");
                    for(int i=0;i<30&&State==RunState.Drafting;i++){SimulationDraft();yield return null;}
                    Require(State==RunState.Running,"ordinary branching checkpoint resumes combat");
                    for(int i=0;i<120;i++){AdvanceCombat(Time.unscaledDeltaTime);yield return null;}yield return Shot("ordinary-branch-combat");
                }
                foreach(float speed in new[]{1f,4f})
                {
                    NewJourney();EquipDistrictComparison(FloodworksKit(1,3));expeditionPlan.middleDistrict=2;Wave=10;OpeningPicks=2;expeditionPlan.waves[9]=EncounterRoute.FloodConvoy;BeginWave();
                    for(int i=0;i<600&&State==RunState.Running;i++)AdvanceCombat(1f/60);
                    SetCombatSpeed(speed);var frames=new List<float>();
                    for(int i=0;i<150;i++){yield return null;if(i>=30)frames.Add(Time.unscaledDeltaTime*1000);if(State==RunState.Running)AdvanceCombat(Time.unscaledDeltaTime);}
                    frames.Sort();report.performance.Add(new FloodFrames{speed=speed,frames=frames.Count,medianMs=frames[frames.Count/2],p95Ms=frames[(int)(frames.Count*.95f)],enemies=enemies.Count,bodies=corpses.Count});
                    Require(Integrity(),"native 1x / 4x combat integrity");yield return Shot("native-speed-"+speed);
                }
            }
            report.passed=true;Write();Debug.Log("FLOOD_DISTRICT_PASS "+report.assertions);Application.Quit(0);
        }
    }
}

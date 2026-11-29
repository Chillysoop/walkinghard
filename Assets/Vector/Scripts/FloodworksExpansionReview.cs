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
        [Serializable] sealed class FloodExpansionCase
        {
            public string build,encounter,variant,result,loadout;
            public int seed,rank,wave,kills,spawned,carried,orderErrors,visibleSpawns,surges,breaks,left,right,horizon;
            public float startHealth,health,maxHealth,seconds,damage,healing,reachWait;
            public bool valid;public ContributionReport[] items;
        }
        [Serializable] sealed class FloodDraftSource
        {
            public string policy,pool,result,loadout;public int seed,wave,drafts;public bool valid,reachedMiddle,reachedBoss;
            public float health;public DraftOpportunity[] choices;
        }
        [Serializable] sealed class FloodEconomy
        {public string choice;public int samples,successes,fusions;public float salvageSpent,healthLost;public int[] ranks=new int[6];}
        [Serializable] sealed class FloodExpansionReport
        {
            public string version,assembly,mode,failure,scope;
            public bool passed;public int assertions;
            public List<string> checks=new List<string>();
            public List<FloodExpansionCase> cases=new List<FloodExpansionCase>();
            public List<FloodDraftSource> sources=new List<FloodDraftSource>();
            public List<FloodEconomy> economy=new List<FloodEconomy>();
            public List<FloodFrames> performance=new List<FloodFrames>();
        }
        sealed class FloodDraftSnapshot
        {
            public AbilityDeck deck;public float health,ultimate;public int salvage;
            public Dictionary<LoadoutItem,int> ammo;
        }
        FloodDraftSnapshot CaptureFloodDraft()
        {
            var copy=Deck.PreviewChange(null,null,PlaceKind.Inventory);copy.after.RewardFilter=Deck.RewardFilter;
            return new FloodDraftSnapshot{deck=copy.after,health=Health,ultimate=UltimateRemaining,salvage=Salvage,ammo=ammunition.Where(p=>copy.Copy(p.Key)!=null).ToDictionary(p=>copy.Copy(p.Key),p=>p.Value)};
        }
        void RestoreFloodDraft(FloodDraftSnapshot source)
        {
            var copy=source.deck.PreviewChange(null,null,PlaceKind.Inventory);Deck=copy.after;Deck.Fused+=MergeKillCounts;Deck.RewardFilter=source.deck.RewardFilter;
            Health=Mathf.Min(source.health,MaxHealth);UltimateRemaining=source.ultimate;ultimateDue=Elapsed+source.ultimate;Salvage=source.salvage;
            ammunition.Clear();foreach(var pair in source.ammo)if(copy.Copy(pair.Key)!=null)ammunition[copy.Copy(pair.Key)]=pair.Value;
            Deck.OpenWorkbench();hero.Equipment(Deck.Has(AbilityId.MassDriver),Deck.Pinball);
        }
        IEnumerator ReviewFloodExpansion()
        {
            enabled=false;qa=simulation=false;FastSimulation=false;fx.muted=true;SetCombatSpeed(1);
            if(string.IsNullOrEmpty(saveDirectoryOverride))throw new InvalidOperationException("Floodworks expansion review needs an isolated profile");
            var args=Environment.GetCommandLineArgs();string Arg(string key,string fallback){int at=Array.IndexOf(args,key);return at<0?fallback:args[at+1];}
            string mode=Arg("-floodMode","mechanics"),output=Path.GetFullPath(Arg("-reviewOutput","FloodExpansionReview"));Directory.CreateDirectory(output);
            bool render=!args.Contains("-nographics");int seed=int.Parse(Arg("-seed","1741")),rank=int.Parse(Arg("-trialRank","3"));
            var report=new FloodExpansionReport{version=Application.version,mode=mode,scope="Full PhysX. Tuning candidates are isolated review flags; production defaults remain unchanged. Fixed kits are not human win rates. Natural samples use actual journey drafts, carried integrity, ammunition and ultimate countdown; each shadow encounter starts on a fresh map without prior bodies or temporary combat buffs. Source deaths are retained. Events are preview-local prototypes, not added journey rewards."};
            using(var hash=System.Security.Cryptography.SHA256.Create())report.assembly=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(typeof(VectorEncounter).Assembly.Location))).Replace("-","");
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            void Require(bool ok,string rule){if(!ok){report.failure=rule;Write();throw new InvalidOperationException("FLOOD_EXPANSION: "+rule);}report.assertions++;report.checks.Add(rule);}
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){report.failure=m;Write();Application.Quit(3);}};
            IEnumerator Shot(string name){if(!render)yield break;yield return new WaitForEndOfFrame();var shot=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),shot.EncodeToPNG());Destroy(shot);}
            IEnumerator TextCheck(string name){if(!render)yield break;hud.eventTextAudit=()=>Require(hud.FloodEventTextFits(),"native event text / "+name);float end=Time.realtimeSinceStartup+3;while(hud.eventTextAudit!=null&&Time.realtimeSinceStartup<end)yield return null;Require(hud.eventTextAudit==null,"text audit completed / "+name);}
            bool Integrity()=>float.IsFinite(Health)&&OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills&&itemKills.Sum(p=>p.Value)+EnvironmentalKills==Kills;
            IEnumerator Fight(){float start=Time.realtimeSinceStartup;while(State==RunState.Running&&WaveElapsed<180&&Time.realtimeSinceStartup-start<240){for(int n=0;n<(render?8:90)&&State==RunState.Running;n++)AdvanceCombat(1f/60);yield return null;}}
            void Record(string build,string encounter,string variant,float initial,Enemy boss=null)
            {
                var row=new FloodExpansionCase{build=build,encounter=encounter,variant=variant,seed=Seed,rank=rank,wave=Wave,loadout=Deck.Loadout,result=State==RunState.Running?"Timeout":State.ToString(),startHealth=initial,health=Health,maxHealth=MaxHealth,seconds=Elapsed,kills=Kills,spawned=Spawned,carried=enemies.Count,orderErrors=OrderErrors,visibleSpawns=VisibleSpawns,surges=boss?.sluice.surges??0,breaks=boss?.sluice.breaks??0,left=LeftEntries,right=RightEntries,horizon=HorizonEntries,damage=RunHistory.sources.Sum(s=>s.damage),healing=contributions.Sum(p=>p.Value.healing),reachWait=contributions.Sum(p=>p.Value.outOfReachWait),items=ContributionReports(),valid=Integrity()&&State!=RunState.Running};
                report.cases.Add(row);Write();Require(row.valid,"combat integrity / "+build+" / "+encounter+" / "+variant);
            }
            void SetupKit(int build,string encounter,bool candidate)
            {
                if(encounter=="boss")BeginSluicekeeper(Mathf.Min(build,3),rank,seed);else if(encounter=="drainage")BeginDrainage(Mathf.Min(build,3),rank,seed);else BeginFloodworks(Mathf.Min(build,3),rank,seed);
                if(build>=4){Deck=new AbilityDeck(seed);Deck.Fused+=MergeKillCounts;EquipDistrictComparison(SluiceMixedKit(build,rank));Deck.OpenWorkbench();}
                reviewLockGap=candidate&&encounter=="course";reviewLegacySurgeDamage=!candidate&&encounter=="boss";
            }
            QualitySettings.vSyncCount=0;Application.targetFrameRate=render?60:-1;for(int i=0;i<5;i++)yield return null;
            if(mode=="balance")
            {
                for(int build=0;build<8;build++)foreach(string encounter in new[]{"course","boss","drainage"})foreach(bool candidate in encounter=="drainage"?new[]{false}:new[]{false,true})
                {
                    SetupKit(build,encounter,candidate);float initial=Health;Enemy boss=null;
                    for(int fight=0;fight<(encounter=="course"?3:1);fight++){ContinueFloodworks();if(SluicekeeperActive)boss=Sluicekeeper;yield return Fight();if(State!=RunState.Drafting)break;}
                    Record(SluiceBuilds[build],encounter,encounter=="boss"?(candidate?"live-16":"legacy-9.6"):(candidate?"candidate":"default"),initial,boss);
                }
            }
            else if(mode=="natural")
            {
                string policy=Arg("-journeyPolicy","gun"),pool=Arg("-pool","unlocked");Require(ArchetypePolicies.Contains(policy),"known natural draft policy");
                office=new OfficeProfile{seal=pool!="fresh",unlocks=pool=="fresh"?new List<string>():ReviewPool(pool).ToList()};
                forcedSeed=true;tuning.seed=seed;simulationPolicy=policy;policyRandom=null;progressionDrafts=new List<DraftOpportunity>();weaponJourneyEncounters=new List<WeaponJourneyEncounter>();
                Require(StartChapter(),"start real draft source");FloodDraftSnapshot middle=null,bossEntry=null;float wallStart=Time.realtimeSinceStartup;int progress=0;
                while(State!=RunState.Defeated&&State!=RunState.Complete&&Elapsed<1600&&Time.realtimeSinceStartup-wallStart<1000)
                {
                    if(State==RunState.Running&&Wave==8&&middle==null)middle=CaptureFloodDraft();
                    if(State==RunState.Running&&Wave==14){bossEntry=CaptureFloodDraft();break;}
                    if(State==RunState.Drafting){if(StopOpen)SimulationExpeditionStop();else SimulationDraft();}
                    else if(State==RunState.Revealing)StepFinaleReveal(RevealDuration);
                    else for(int i=0;i<90&&State==RunState.Running;i++){AdvanceCombat(1f/60);if(RoutePending)ChooseRoute(SimulationExpeditionRoute());}
                    if(Wave>progress){progress=Wave;Debug.Log("FLOOD_DRAFT_PROGRESS "+policy+" "+seed+" wave="+Wave+" health="+Health);}
                    yield return null;
                }
                report.sources.Add(new FloodDraftSource{policy=policy,pool=pool,seed=seed,wave=Wave,result=bossEntry!=null?"ReachedBoss":State==RunState.Defeated?"Defeated":"Timeout",reachedMiddle=middle!=null,reachedBoss=bossEntry!=null,health=Health,loadout=Deck.Loadout,drafts=progressionDrafts.Count,choices=progressionDrafts.ToArray(),valid=Integrity()&&(bossEntry!=null||State==RunState.Defeated)});Write();Require(report.sources.Last().valid,"ordinary-loot source integrity");progressionDrafts=null;
                // The captured graphs are detached; later source drafts cannot change these trials.
                foreach(string encounter in new[]{"course","drainage","boss"})
                {
                    var source=encounter=="boss"?bossEntry:middle;if(source==null)continue;
                    foreach(bool candidate in encounter=="drainage"?new[]{false}:new[]{false,true})
                    {
                        SetupKit(0,encounter,candidate);RestoreFloodDraft(source);float initial=Health;Enemy boss=null;
                        for(int fight=0;fight<(encounter=="course"?3:1);fight++){ContinueFloodworks();if(SluicekeeperActive)boss=Sluicekeeper;yield return Fight();if(State!=RunState.Drafting)break;}
                        Record(policy+" / "+pool,encounter,candidate?"natural-candidate":"natural-default",initial,boss);
                    }
                }
            }
            else if(mode=="economy")
            {
                BeginFloodEvents();
                foreach(string choice in new[]{"matching-copy","unfamiliar-gear","pressure-tap"})
                {
                    var row=new FloodEconomy{choice=choice};report.economy.Add(row);
                    for(int n=1;n<=1000;n++)
                    {
                        Deck=new AbilityDeck(n);var sword=Deck.Acquire(LoadoutCatalog.Find("sword"));Deck.Move(sword,PlaceKind.Weapon,0);Salvage=100;Health=180;eventRandom=new CheckpointRandom(n);PrepareFloodEvent(choice=="pressure-tap"?1:0);if(choice=="unfamiliar-gear")SelectFloodLot(1);
                        var offer=FloodLot.first;float hp=Health;int wallet=Salvage;Require(Deck.EventRewardAllowed(offer.def)&&offer.def.kind!=ItemKind.Ultimate,"fresh event reward pool / "+choice+" / "+n);
                        Require(ResolveFloodEvent()&&!ResolveFloodEvent(),"single resolution / "+choice+" / "+n);row.samples++;if(!FloodEvent.failed){row.successes++;row.ranks[FloodEvent.rewardRank]++;if(FloodEvent.rewardRank>offer.rank)row.fusions++;}row.salvageSpent+=wallet-Salvage;row.healthLost+=hp-Health;
                        if(n%100==0)yield return null;
                    }
                }
            }
            else
            {
                forcedSeed=true;tuning.seed=seed;Require(StartChapter()&&SaveCheckpoint(),"preserve an existing journey");string saved=File.ReadAllText(SavePath);int sparks=Sparks;MainMenu();
                BeginDrainage();Require(WaveCount==1&&Deck.Offers.Length==0&&CurrentFormation==Floodworks.Drainage,"separate drainage workbench");
                ContinueFloodworks();Require(Spawned==0,"no visible opening formation");for(int i=0;i<1800&&State==RunState.Running;i++)AdvanceCombat(1f/60);
                Require(LeftEntries==0&&RightEntries==0&&HorizonEntries>5&&VisibleSpawns==0,"staggered lanes use only concealed horizon entrances");
                Require(RangedSpawned<=Mathf.CeilToInt(Spawned/8f)&&Integrity(),"bounded ranged roster and body accounting");yield return Shot("drainage-combat");
                BeginFloodworks();reviewLockGap=true;routeSpawn=4;Require(Mathf.Abs(FormationInterval()-3.5f)<.001f,"candidate changes only long Lock Gates gaps");routeSpawn=1;Require(Mathf.Abs(FormationInterval()-.3f)<.001f,"candidate retains intrapack spacing");BeginFloodworks();routeSpawn=4;Require(FormationInterval()==3&&!reviewLegacySurgeDamage,"normal restart clears tuning candidates");
                BeginFloodEvents();Require(FloodEventOpen&&Salvage==30&&!ExpeditionActive&&WaveCount==1,"temporary event wallet and separate practice mode");
                var lot=FloodLot;string offered=lot.first.def.id+"/"+lot.first.rank;for(int i=0;i<20;i++){SelectFloodLot(1);SelectFloodLot(0);}Require(offered==FloodLot.first.def.id+"/"+FloodLot.first.rank,"browsing never rerolls terms");
                int wallet=Salvage;float hp=Health,elapsed=Elapsed;ContinueFloodworks();for(int i=0;i<60;i++)StepFloodworks(1f/60);Require(State==RunState.Drafting&&Elapsed==elapsed&&Health==hp,"event blocks fight start and freezes combat");
                Salvage=0;Require(!ResolveFloodEvent()&&!FloodEvent.resolved,"unaffordable purchase leaves choice open");Salvage=wallet;
                Require(hud.HandleFloodEventPointer(EventType.MouseDown,hud.FloodBuyRect(1280,720).center,1280,720)&&Salvage==wallet-lot.price&&!ResolveFloodEvent(),"native purchase spends once");
                Require(Deck.Items.Contains(FloodEvent.reward)&&FloodEvent.rewardRank>=lot.first.rank,"reward uses production acquisition");
                LeaveFloodEvent();Require(FloodEvent.stage==1&&!FloodEvent.resolved,"leave advances to pressure tap");
                hp=Health;Health=FloodEvent.harm;Require(!CanResolveFloodEvent&&!ResolveFloodEvent(),"cannot choose a lethal failure risk");Health=hp;
                void ForceRoll(bool pass){int s=Enumerable.Range(1,10000).First(n=>(new System.Random(n).Next(1,101)<=75)==pass);eventRandom=new CheckpointRandom(s);}
                ForceRoll(false);int harm=FloodEvent.harm;wallet=Salvage;Require(ResolveFloodEvent()&&FloodEvent.failed&&Health==hp-harm&&Salvage==wallet&&FloodEvent.reward==null,"failed tap loses only displayed integrity");
                Require(LeaveFloodEvent()&&!FloodEventOpen&&!LeaveFloodEvent()&&State==RunState.Drafting,"event exit opens editable workbench once");Require(hud.ConfirmWorkbench()&&State==RunState.Running&&DrainageActive,"Let's Fight tests event loadout in Drainage Run");
                BeginFloodEvents();LeaveFloodEvent();ForceRoll(true);hp=Health;Require(ResolveFloodEvent()&&!FloodEvent.failed&&Health>=hp&&FloodEvent.reward!=null,"successful tap awards item without injury");
                BeginFloodEvents();var def=LoadoutCatalog.Find("sword");var first=Deck.Acquire(def,1);var second=Deck.Acquire(def,1);Deck.Move(first,PlaceKind.Weapon,0);Deck.Move(second,PlaceKind.Weapon,1);itemKills[first]=4;itemKills[second]=3;
                FloodEvent.lots[0]=new EventLot{first=new RewardOffer(def),price=12,chance=100};
                var projection=Deck.PreviewChange(FloodLot.first,null,PlaceKind.Inventory);Require(projection.fusionRanks.SequenceEqual(new[]{2})&&projection.after.Weapons.Count(w=>w?.def==def)==1,"fusion preview accounts for consumed second hand");
                Require(ResolveFloodEvent()&&FloodEvent.rewardRank==2&&KillsFor(FloodEvent.reward)==7&&Deck.Weapons.Count(w=>w?.def==def)==1,"event fusion preserves item kills and mount consequences");
                BeginFloodEvents();var protectedItem=Deck.Acquire(def,3);Deck.Move(protectedItem,PlaceKind.Weapon,0);Deck.Acquire(def,1);FloodEvent.lots[0]=new EventLot{first=new RewardOffer(def),price=12,chance=100};Require(ResolveFloodEvent()&&protectedItem.rank==3&&FloodEvent.rewardRank==1,"different rarities never combine");
                MainMenu();Require(File.ReadAllText(SavePath)==saved&&Sparks==sparks&&ResumeExpedition()&&WaveCount==21,"all previews preserve saved journey and Office");MainMenu();
                if(render)
                {
                    hud.ParkReviewPointer();
                    foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1080)})
                    {
                        Screen.SetResolution(size.x,size.y,false);for(int i=0;i<12;i++)yield return null;ReducedMotion=size.x==1280;fx.SetReducedMotion(ReducedMotion);
                        MainMenu();OpenFloodworksMenu();float scale=Mathf.Min(size.x/1280f,size.y/720f),w=size.x/scale,h=size.y/scale;
                        Require(hud.HandleFloodMenu(EventType.MouseDown,hud.FloodModeRect(3,w,h).center,w,h)&&FloodworksMode==3,"native event tab / "+size.x);yield return Shot("menu-"+size.x);
                        Require(hud.HandleFloodMenu(EventType.MouseDown,hud.FloodBuildRect(0,w,h).center,w,h)&&FloodEventOpen,"native event build / "+size.x);yield return TextCheck("cargo");yield return Shot("cargo-"+size.x);
                        Require(hud.HandleFloodEventPointer(EventType.MouseDown,hud.FloodLotRect(1,w,h).center,w,h)&&FloodEvent.selected==1,"native alternate lot / "+size.x);
                        if(CanResolveFloodEvent){ResolveFloodEvent();yield return TextCheck("purchase");yield return Shot("purchase-"+size.x);}LeaveFloodEvent();yield return TextCheck("tap");yield return Shot("tap-"+size.x);
                        ForceRoll(false);ResolveFloodEvent();yield return TextCheck("failure");yield return Shot("failure-"+size.x);LeaveFloodEvent();yield return Shot("workbench-"+size.x);
                        float nativeHealth=Health;Require(hud.ConfirmWorkbench()&&State==RunState.Running,"native fight confirmation / "+size.x);for(int i=0;i<1440&&State==RunState.Running;i++){AdvanceCombat(1f/60);if(i%8==0)yield return null;}yield return Shot("lanes-"+size.x);yield return Fight();Record("native event build","drainage","default",nativeHealth);
                        BeginFloodEvents();first=Deck.Acquire(def);second=Deck.Acquire(def);Deck.Move(first,PlaceKind.Weapon,0);Deck.Move(second,PlaceKind.Weapon,1);FloodEvent.lots[0]=new EventLot{first=new RewardOffer(def),price=12,chance=100};yield return TextCheck("fusion before");yield return Shot("fusion-before-"+size.x);ResolveFloodEvent();yield return TextCheck("fusion after");yield return Shot("fusion-after-"+size.x);
                    }
                    Screen.SetResolution(1920,1080,false);for(int i=0;i<12;i++)yield return null;ReducedMotion=false;fx.SetReducedMotion(false);
                    foreach(float speed in new[]{1f,4f})
                    {
                        BeginDrainage(1);ContinueFloodworks();for(int i=0;i<900;i++){AdvanceCombat(1f/60);if(i%8==0)yield return null;}SetCombatSpeed(speed);var frames=new List<float>();
                        for(int i=0;i<240;i++){yield return null;frames.Add(Time.unscaledDeltaTime*1000);if(State==RunState.Running)AdvanceCombat(Time.unscaledDeltaTime);}
                        frames.Sort();report.performance.Add(new FloodFrames{speed=speed,frames=frames.Count,medianMs=frames[frames.Count/2],p95Ms=frames[(int)(frames.Count*.95f)],enemies=enemies.Count,bodies=corpses.Count});Write();
                    }
                }
            }
            MainMenu();report.passed=true;Write();Application.Quit(0);
        }
    }
}

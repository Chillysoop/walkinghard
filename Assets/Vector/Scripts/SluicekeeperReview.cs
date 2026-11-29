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
        [Serializable] sealed class SluiceTrial
        {
            public string build,variant,result,loadout,timeout;
            public int seed,rank,wave,spawned,kills,carried,orderErrors,visibleSpawns,surges,breaks,bodiesMoved,escorts;
            public float seconds,health,maxHealth,bossHealth,damage,healing,wait,reachWait,guardedDamage,exposedDamage;
            public bool valid;public ContributionReport[] items;
        }
        [Serializable] sealed class SluiceReport
        {
            public bool passed;public int assertions;public string assembly,version,failure,scope;
            public List<string> checks=new List<string>();public List<SluiceTrial> cases=new List<SluiceTrial>();public List<FloodFrames> performance=new List<FloodFrames>();
        }
        void ArrangeDeadeyeComparison()
        {
            var tether=Deck.Slots.Single(i=>i?.def.id=="VectorTether"||i?.def.id=="ForcePush");var volley=Deck.Slots.Single(i=>i?.def.id=="SuppressiveVolley");var salvo=Deck.Slots.Single(i=>i?.def.id=="BreachSalvo");
            Deck.Move(Deck.Basics[0],PlaceKind.Sequence,2);Deck.Move(tether,PlaceKind.Sequence,0);Deck.Move(volley,PlaceKind.Sequence,1);Deck.Move(salvo,PlaceKind.Sequence,4);
            if(!Deck.Slots.SequenceEqual(new[]{tether,volley,Deck.Basics[0],Deck.Basics[1],salvo}))throw new InvalidOperationException("Deadeye comparison order failed");
        }
        static readonly string[] SluiceBuilds={"SAMURAI","HUMAN PINBALL","DEADEYE","SIPHON","MIXED SWORD + PISTOL","MIXED HAMMER + DRAIN","MIXED RIFLE + MELEE","MIXED FISTS + PISTOL"};
        ControlledCase SluiceMixedKit(int index,int rank)
        {
            int n=index-4;string[][] weapons={new[]{"sword","pistol"},new[]{"hammer",""},new[]{"rifle",""},new[]{"fists","pistol"}};
            string[][] actions={new[]{"ForcePush","ArcBolt","Counterguard"},new[]{"GravityWell","ArcBolt","DrainBrand"},new[]{"GravityWell","SteelJab","ForcePush"},new[]{"DrainBrand","Breaker","ReapingCut"}};
            return new ControlledCase{rank=rank,baseRank=rank,weapons=weapons[n],abilities=actions[n],helmet="visor",armor=new[]{"plate","reclaimer","plate","duelist"}[n],boots="treads",rig=n%2==0?"relay":"amplifier",ultimate=n==1?"tempest":n==2?"redline":"singularity",sequence=new[]{actions[n][0],"basic0","basic1",actions[n][1],actions[n][2]}};
        }
        void BeginSluiceComparison(int build,int rank,int seed)
        {
            BeginSluicekeeper(build<4?build:0,rank,seed);
            if(build>=4)
            {
                // Fresh mixed loadout; no complete archetype's items remain in storage.
                Deck=new AbilityDeck(seed);Deck.Fused+=MergeKillCounts;EquipDistrictComparison(SluiceMixedKit(build,rank));Deck.OpenWorkbench();
            }
            ContinueFloodworks();
        }
        IEnumerator ReviewSluicekeeper()
        {
            enabled=false;qa=simulation=false;FastSimulation=false;fx.muted=true;SetCombatSpeed(1);
            if(string.IsNullOrEmpty(saveDirectoryOverride))throw new InvalidOperationException("Sluicekeeper review requires an isolated profile");
            var args=Environment.GetCommandLineArgs();string Arg(string k,string fallback){int i=Array.IndexOf(args,k);return i<0?fallback:args[i+1];}
            bool render=!args.Contains("-nographics"),orders=args.Contains("-deadeyeOrders"),balance=args.Contains("-sluiceBalance");int seed=int.Parse(Arg("-seed","1741")),rank=int.Parse(Arg("-trialRank","3"));
            string output=Path.GetFullPath(Arg("-reviewOutput","SluicekeeperReview"));Directory.CreateDirectory(output);
            var report=new SluiceReport{version=Application.version,scope=orders?"Full PhysX matched Deadeye orders; complete three-fight course, no health resets. Same seed, rarity and items. No preset or balance changes applied.":balance?"Full PhysX, normal health and full ultimate countdown. Four complete archetypes and four deliberately mixed fixed kits at equal rarity. Mixed kits are authored controls, not natural-loot or human win-rate evidence.":"Mechanics use staged actors and elevated health. Native runs also record complete unmodified Rare fights; performance samples run separately at 1x/4x."};
            using(var hash=System.Security.Cryptography.SHA256.Create())report.assembly=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(typeof(VectorEncounter).Assembly.Location))).Replace("-","");
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            void Require(bool good,string rule){if(!good){report.failure=rule;Write();throw new InvalidOperationException("SLUICEKEEPER: "+rule);}report.assertions++;report.checks.Add(rule);}
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){report.failure=m+" / boss="+(Sluicekeeper==null?"none":JsonUtility.ToJson(Sluicekeeper.sluice))+" / loadout="+Deck.Loadout;Write();Application.Quit(3);}};
            IEnumerator Shot(string name){if(!render)yield break;yield return new WaitForEndOfFrame();var shot=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),shot.EncodeToPNG());Destroy(shot);}
            void TracePhysics()
            {
                if(!args.Contains("-sluiceTrace")||WaveElapsed<39||WaveElapsed>42)return;
                var e=byId.ContainsKey(13)?byId[13]:null;if(e==null||e.deathAge<0)return;
                var bone=e.rig.PhysicsBones[6].GetComponent<Rigidbody>();var joint=bone.GetComponent<CharacterJoint>();
                string line=Elapsed+" / age="+e.deathAge+" / hit="+e.reaction.kind+" / force="+e.reaction.strength+" / point="+e.reaction.point+" / bone="+bone.position+" / v="+bone.linearVelocity+" / angular="+bone.angularVelocity+" / parent="+(joint==null?"none":joint.connectedBody.name+" kin="+joint.connectedBody.isKinematic+" pos="+joint.connectedBody.position+" v="+joint.connectedBody.linearVelocity+" tr="+joint.connectedBody.transform.position+" connected="+joint.connectedAnchor)+" / anchor="+(joint==null?Vector3.zero:joint.transform.TransformPoint(joint.anchor)-joint.connectedBody.transform.TransformPoint(joint.connectedAnchor))+" / boss="+JsonUtility.ToJson(Sluicekeeper?.sluice);
                File.AppendAllText(Path.Combine(output,"physics-trace.txt"),line+Environment.NewLine);
            }
            IEnumerator Fight(){float started=Time.realtimeSinceStartup;while(State==RunState.Running&&WaveElapsed<180&&Time.realtimeSinceStartup-started<180){for(int i=0;i<(render?8:90)&&State==RunState.Running;i++){AdvanceCombat(1f/60);TracePhysics();}yield return null;}}
            void Record(int build,string variant,Enemy boss=null)
            {
                var row=new SluiceTrial{build=SluiceBuilds[build],variant=variant,seed=Seed,rank=rank,wave=Wave,result=State==RunState.Complete?"Complete":State==RunState.Drafting?"Checkpoint":State==RunState.Defeated?"Defeat":"Timeout",seconds=Elapsed,health=Health,maxHealth=MaxHealth,bossHealth=boss?.health??0,loadout=Deck.Loadout,items=ContributionReports(),spawned=Spawned,kills=Kills,carried=enemies.Count,orderErrors=OrderErrors,visibleSpawns=VisibleSpawns,surges=boss?.sluice.surges??0,breaks=boss?.sluice.breaks??0,bodiesMoved=boss?.sluice.bodiesMoved??0,escorts=boss?.sluice.escorts??0,guardedDamage=boss?.foreman.bracedDamage??0,exposedDamage=boss?.foreman.ventDamage??0,damage=RunHistory.sources.Sum(s=>s.damage),healing=contributions.Sum(p=>p.Value.healing),wait=contributions.Sum(p=>p.Value.rangeWait),reachWait=contributions.Sum(p=>p.Value.outOfReachWait)};
                row.timeout=row.result=="Timeout"?(WaveElapsed>=180?"combat limit":"wall limit"):"";row.valid=row.timeout!="wall limit"&&OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills;
                report.cases.Add(row);Write();Require(row.valid,"engine integrity / "+row.build+" / "+variant);
            }
            if(orders)
            {
                foreach(bool alternate in new[]{false,true})
                {
                    BeginFloodworks(2,rank,seed);if(alternate)ArrangeDeadeyeComparison();
                    for(int fight=0;fight<3;fight++){ContinueFloodworks();yield return Fight();if(State!=RunState.Drafting)break;}
                    Record(2,alternate?"stagger-first":"current-order");
                }
            }
            else if(balance)
            {
                for(int build=0;build<8;build++){BeginSluiceComparison(build,rank,seed);var boss=Sluicekeeper;yield return Fight();Record(build,"boss-fixed-kit",boss);}
            }
            else
            {
                forcedSeed=true;tuning.seed=seed;Require(StartChapter()&&SaveCheckpoint(),"create real isolated checkpoint");MainMenu();string saved=File.ReadAllText(SavePath);int sparks=Sparks;
                BeginSluicekeeper();Require(Deck.RewardClaimed&&Deck.Offers.Length==0&&UltimateRemaining==UltimateCooldown&&WaveCount==1,"separate boss workbench with full ultimate countdown");
                Require(hud.ConfirmWorkbench()&&State==RunState.Running&&ForemanPresent&&CurrentFormation==null,"Let's fight starts only the Sluicekeeper");
                var boss=Sluicekeeper;Require(boss!=null&&VisibleSpawns==0&&!InCombatView(boss.rig.Root.position)&&!EntryLayout.Concealed(cameraRig,HeroPosition),"boss approach is concealed while player remains visible");
                Require(boss.rig.Root.GetComponentsInChildren<Transform>().Any(t=>t.name=="Sluicekeeper / pumping harness")&&!boss.rig.Root.GetComponentsInChildren<Transform>().Any(t=>t.name=="Foreman furnace suit"),"distinct reservoir rig retains existing bones");
                var anchor=HeroPosition;for(int i=0;i<600;i++)AdvanceCombat(1f/60);Require((HeroPosition-anchor).sqrMagnitude<.01f,"Walker holds his ground through approach");
                Require(VisibleSpawns==0&&LeftEntries==0&&RightEntries==0&&HorizonEntries>1,"escorts use concealed horizon entrances");
                float phaseAge=boss.sluice.age,elapsed=Elapsed;var position=boss.rig.Root.position;TogglePause();for(int i=0;i<90;i++)StepFloodworks(1f/60);Require(Elapsed==elapsed&&boss.sluice.age==phaseAge&&position==boss.rig.Root.position,"pause freezes boss timers and physics");TogglePause();
                Enemy Setup()
                {
                    BeginSluicekeeper();ContinueFloodworks();var e=Sluicekeeper;spawnTimer=recovery=10000;Health=10000;e.health=e.maxHealth=100000;
                    e.physics.Motor.position=HeroPosition+RoadForward*2.4f;e.rig.Root.position=e.physics.Motor.position;Physics.SyncTransforms();SluicePhase(e,1);return e;
                }
                void Advance(int frames){for(int i=0;i<frames&&State==RunState.Running;i++)AdvanceCombat(1f/60);}
                boss=Setup();currentCredit=new KillCredit{item=Deck.Basics[0],weapon=Deck.Weapons[0],action=++actionSerial};AddForemanPressure(boss,.18f);AddForemanPressure(boss,.18f);Require(Mathf.Abs(boss.foreman.pressure-.18f)<.001f,"one control budget per originating action");AddForemanPressure(boss,.28f);Require(Mathf.Abs(boss.foreman.pressure-.28f)<.001f,"body contact upgrades same budget without double counting");
                SluicePhase(boss,2);Advance(65);Require(boss.sluice.surges==0&&boss.sluice.phase==2,"surge cannot release before its warning");yield return Shot("warning");
                boss.foreman.pressure=.9f;currentCredit.action=++actionSerial;AddForemanPressure(boss,.22f);Advance(70);Require(boss.sluice.phase==3&&boss.sluice.surges==0&&boss.sluice.breaks==1,"interrupt cancels a committed surge and exposes valves");
                Require(Mathf.Abs(ForemanDamage(boss,10)-13.5f)<.001f,"open valves receive 35 percent bonus damage");yield return Shot("valves-interrupted");
                SluicePhase(boss,1);Require(Mathf.Abs(ForemanDamage(boss,10)-6.5f)<.001f,"closed pressure armor receives 35 percent less damage");
                var corpse=ProbeEnemy(-1.7f,1.2f);Spawned++;KillEnemy(corpse,Vector3.zero,false);var living=ProbeEnemy(1.7f,1.2f);Spawned++;var launched=ProbeEnemy(0,1);Spawned++;
                Launch(launched);var owned=flights.Single(f=>f.body==launched);var priorCredit=owned.chain.credit;var priorVelocity=launched.physics.Velocity;int launches=Launches;SluicePhase(boss,2);
                float health=Health;ReleaseSluiceSurge(boss);Require(Health<health&&health-Health<=tuning.enemyDamage*5+.001f,"surge applies one bounded direct hit");

                Require(Launches==launches&&flights.Single(f=>f.body==launched)==owned&&owned.chain.credit==priorCredit&&launched.physics.Velocity==priorVelocity,"surge preserves owned projectiles and creates no player launch budget");
                Require(living.lastPushCredit==null&&corpse.lastPushCredit==null,"environmental shoves cannot retain stale weapon kill credit");
                health=Health;int surgeCount=boss.sluice.surges;ReleaseSluiceSurge(boss);Require(Health==health&&boss.sluice.surges==surgeCount,"a released surge cannot hit twice");
                Physics.SyncTransforms();Physics.Simulate(1f/60);Require(boss.sluice.bodiesMoved>=2&&living.physics.Velocity.magnitude>2&&corpse.physics.Velocity.magnitude>2,"surge physically moves living enemies and ragdolls after PhysX step");yield return Shot("surge");
                boss=Setup();SluicePhase(boss,2);boss.sluice.age=1.79f;boss.physics.Motor.position=HeroPosition+Vector3.right*50;boss.rig.Root.position=boss.physics.Motor.position;Physics.SyncTransforms();Advance(2);Require(boss.sluice.surges==0&&boss.sluice.phase==0,"off-screen attack cancels instead of hitting invisibly");
                boss=Setup();boss.health=1;Hurt(boss,1000,Vector3.zero,0);Advance(1);Require(State==RunState.Complete&&Sparks==sparks&&File.ReadAllText(SavePath)==saved&&!SaveCheckpoint(),"boss defeat completes practice without progression writes");
                RestartFloodworks();Require(SluicekeeperActive&&State==RunState.Drafting&&WaveCount==1,"retry retains boss mode");BeginFloodworks();Require(!SluicekeeperActive&&WaveCount==3,"course retains its three fights");MainMenu();Require(!FloodworksActive&&!SluicekeeperActive&&ResumeExpedition()&&WaveCount==21,"normal journey resumes unchanged");MainMenu();
                BeginSluicekeeper();ContinueFloodworks();ProbeReset();var burst=Deck.Acquire(LoadoutCatalog.Find("singularity"));Deck.Move(burst,PlaceKind.Ultimate);currentCredit=new KillCredit{item=burst,action=++actionSerial};
                var burstVictim=ProbeEnemy(1,2,1);int priorLaunches=Launches;ResolveUltimate();
                Require(burstVictim.deathAge>=0&&Launches==priorLaunches+1&&flights.Count(f=>f.body==burstVictim)==1,"Singularity launches a newly killed target once per burst");
                var burstChain=flights.Single(f=>f.body==burstVictim).chain;PushCorpses(8,burstChain);
                Require(Launches==priorLaunches+1,"same cascade cannot stack another pending impulse or on-launch effect");MainMenu();
                if(render)
                {
                    hud.ParkReviewPointer();
                    foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1080)})
                    {
                        Screen.SetResolution(size.x,size.y,false);for(int i=0;i<12;i++)yield return null;MainMenu();OpenFloodworksMenu();float scale=Mathf.Min(size.x/1280f,size.y/720f),w=size.x/scale,h=size.y/scale;
                        Require(hud.HandleFloodMenu(EventType.MouseDown,hud.FloodModeRect(true,w,h).center,w,h)&&SluicekeeperSelected,"native boss tab / "+size.x);yield return Shot("menu-"+size.x);
                        Require(hud.HandleFloodMenu(EventType.MouseDown,hud.FloodBuildRect(1,w,h).center,w,h)&&SluicekeeperActive,"native boss loadout choice / "+size.x);yield return Shot("workbench-"+size.x);
                        ReducedMotion=size.x==1280;fx.SetReducedMotion(ReducedMotion);boss=Setup();SluicePhase(boss,2);Advance(50);yield return Shot("warning-"+size.x);Advance(60);yield return Shot("surge-"+size.x);Advance(12);yield return Shot("valves-"+size.x);
                        Require(VisibleSpawns==0&&boss.sluice.surges==1&&boss.sluice.phase==3,"native one-shot surge and opening / "+size.x);
                        var stats=hud.LiveStatsRect(w/.8f,h/.8f);Require(!stats.Overlaps(new Rect(w/.8f-330,330,310,132))&&stats.y>=471&&stats.yMax<h/.8f-150,"live stats clear boss, barrier, synergy cue and sequence / "+size.x);
                        hud.liveStatsOpen=true;yield return Shot("stats-"+size.x);hud.liveStatsOpen=false;
                    }
                    ReducedMotion=false;fx.SetReducedMotion(false);rank=3;
                    for(int build=0;build<8;build++)
                    {
                        BeginSluiceComparison(build,rank,seed);boss=Sluicekeeper;for(int i=0;i<1200&&State==RunState.Running;i++){AdvanceCombat(1f/60);if(i%8==0)yield return null;}
                        yield return Shot("combat-"+build);yield return Fight();Record(build,"native-boss",boss);yield return Shot("result-"+build);
                    }
                    // Actual frame timing; no simulated timestep is used as a benchmark.
                    Screen.SetResolution(1920,1080,false);for(int i=0;i<12;i++)yield return null;QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
                    foreach(float speed in new[]{1f,4f})
                    {
                        BeginSluicekeeper(2);ContinueFloodworks();Health=10000;boss=Sluicekeeper;boss.health=boss.maxHealth=100000;
                        for(int i=0;i<1200;i++){AdvanceCombat(1f/60);if(i%8==0)yield return null;}
                        SetCombatSpeed(speed);var frames=new List<float>();
                        for(int i=0;i<240;i++){yield return null;frames.Add(Time.unscaledDeltaTime*1000);AdvanceCombat(Time.unscaledDeltaTime);}
                        frames.Sort();report.performance.Add(new FloodFrames{speed=speed,frames=frames.Count,medianMs=frames[120],p95Ms=frames[228],enemies=enemies.Count,bodies=corpses.Count});Write();
                    }
                }
            }
            MainMenu();report.passed=true;Write();Application.Quit(0);
        }
    }
}

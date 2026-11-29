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
        [Serializable] sealed class FloodTrial
        {
            public string build,formation,variant,result,loadout;
            public int seed,rank,wave,kills,spawned,carried,shooters,shields,repair,collisions,orderErrors,visibleSpawns,left,right,horizon;
            public float health,maxHealth,seconds,damage,healing,wait,reachWait;
            public bool valid;
        }
        [Serializable] sealed class FloodFrames{public float speed,medianMs,p95Ms;public int frames,enemies,bodies;}
        [Serializable] sealed class FloodReport
        {
            public bool passed;public int assertions;public string assembly,version,failure;
            public List<string> checks=new List<string>();public List<FloodTrial> cases=new List<FloodTrial>();public List<FloodFrames> performance=new List<FloodFrames>();
        }
        IEnumerator ReviewFloodworks()
        {
            enabled=false;qa=simulation=false;FastSimulation=false;fx.muted=true;SetCombatSpeed(1);
            if(string.IsNullOrEmpty(saveDirectoryOverride))throw new InvalidOperationException("Floodworks review requires an isolated saveDirectory");
            var args=Environment.GetCommandLineArgs();string Arg(string k,string fallback){int i=Array.IndexOf(args,k);return i<0?fallback:args[i+1];}
            string output=Path.GetFullPath(Arg("-reviewOutput","FloodworksReview"));Directory.CreateDirectory(output);
            bool render=!args.Contains("-nographics"),balance=args.Contains("-floodworksBalance"),course=args.Contains("-floodworksCourse");
            int seed=int.Parse(Arg("-seed","1741")),rank=int.Parse(Arg("-trialRank","3"));
            var report=new FloodReport{version=Application.version};using(var hash=System.Security.Cryptography.SHA256.Create())report.assembly=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(typeof(VectorEncounter).Assembly.Location))).Replace("-","");
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            void Require(bool ok,string rule){if(!ok){report.failure=rule;Write();throw new InvalidOperationException("FLOODWORKS: "+rule);}report.assertions++;report.checks.Add(rule);}
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){report.failure=m;Write();Application.Quit(3);}};
            IEnumerator Shot(string name){if(!render)yield break;yield return new WaitForEndOfFrame();var shot=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),shot.EncodeToPNG());Destroy(shot);}
            IEnumerator Fight(){float start=Time.realtimeSinceStartup;while(State==RunState.Running&&WaveElapsed<100&&Time.realtimeSinceStartup-start<180){for(int i=0;i<(render?4:90)&&State==RunState.Running;i++)AdvanceCombat(1f/60);yield return null;}}
            void Record(string variant)
            {
                var row=new FloodTrial{build=Floodworks.Builds[FloodworksBuild],formation=CurrentFormation.name,variant=variant,seed=Seed,rank=rank,wave=Wave,result=State==RunState.Drafting?"Checkpoint":State==RunState.Complete?"Complete":State==RunState.Defeated?"Defeat":"Timeout",loadout=Deck.Loadout,kills=Kills,spawned=Spawned,carried=enemies.Count,shooters=RangedSpawned,shields=ShieldBearersSpawned,repair=enemies.Concat(corpses).Count(e=>e.crew==CrewRole.Repair),collisions=CollisionHits,health=Health,maxHealth=MaxHealth,seconds=WaveElapsed,damage=RunHistory.sources.Sum(s=>s.damage),healing=contributions.Sum(c=>c.Value.healing),wait=contributions.Sum(c=>c.Value.rangeWait),reachWait=contributions.Sum(c=>c.Value.outOfReachWait),orderErrors=OrderErrors,visibleSpawns=VisibleSpawns,left=LeftEntries,right=RightEntries,horizon=HorizonEntries};
                row.valid=row.result!="Timeout"&&OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills&&!enemies.Any(e=>e.boss);
                report.cases.Add(row);Write();Require(row.valid,"valid combat / "+row.build+" / "+row.formation+" / "+variant);
            }
            if(balance)
            {
                foreach(int build in Enumerable.Range(0,4))foreach(int fight in Enumerable.Range(0,3))foreach(bool baseline in new[]{false,true})
                {
                    BeginFloodworks(build,rank,seed);floodBaseline=baseline;ContinueFloodworks();Wave=fight+1;BeginWave();
                    yield return Fight();Record(baseline?"procession-control":"floodworks");
                }
            }
            else if(course)
            {
                foreach(int build in Enumerable.Range(0,4))
                {
                    BeginFloodworks(build,rank,seed);
                    for(int fight=0;fight<3;fight++){ContinueFloodworks();yield return Fight();Record("continuous-course");if(State!=RunState.Drafting)break;}
                }
            }
            else
            {
                // A real saved journey in the isolated profile must survive practice byte-for-byte.
                forcedSeed=true;tuning.seed=seed;Require(StartChapter(),"create isolated journey");Require(SaveCheckpoint(),"save existing checkpoint");
                string checkpoint=File.ReadAllText(SavePath);int sparks=Sparks;MainMenu();
                BeginCombatPreview(7);BeginFloodworks();Require(!ForemanPractice&&!ForemanPresent,"leaving boss practice cannot introduce a Floodworks boss");MainMenu();
                for(int build=0;build<4;build++)
                {
                    BeginFloodworks(build,3,seed);Require(FloodworksActive&&!ExpeditionActive&&WaveCount==3&&Deck.Offers.Length==0&&Deck.RewardClaimed,"practice workbench / "+build);
                    Require(Deck.Items.Where(i=>i.def.kind!=ItemKind.Basic&&i!=Deck.Fists).All(i=>i.rank==3)&&Deck.Slots.All(i=>i!=null),"matching Rare kit / "+build);
                    Require(Deck.Ultimate!=null&&UltimateRemaining==UltimateCooldown&&UltimateRemaining>=10,"full ultimate countdown / "+build);
                    var order=Deck.Slots.ToArray();Require(MoveItem(Deck.Slots[4],PlaceKind.Sequence,0),"sequence can be reordered / "+build);
                    if(Deck.TwoHanded)Require(Array.IndexOf(Deck.Slots,Deck.Basics[1])==Array.IndexOf(Deck.Slots,Deck.Basics[0])+1,"two-hand group remains adjacent");
                    BeginFloodworks(build,3,seed);Require(hud.ConfirmWorkbench()&&State==RunState.Running&&Wave==1,"Let's fight starts first encounter / "+build);
                    Require(CurrentFormation==Floodworks.Fights[0]&&Spawned==0,"authored first entry replaces legacy opening trio");
                    for(int i=0;i<300;i++)AdvanceCombat(1f/60);
                    State=RunState.Drafting;Deck.OpenWorkbench();var positions=enemies.Select(e=>e.rig.Root.position).ToArray();float elapsed=Elapsed,hp=Health;int count=Spawned;
                    for(int i=0;i<120;i++)StepFloodworks(1f/60);
                    Require(Elapsed==elapsed&&Health==hp&&Spawned==count&&positions.SequenceEqual(enemies.Select(e=>e.rig.Root.position)),"checkpoint freezes combat and bodies / "+build);
                    // Force the boundary, not a result: transition must carry real live actors and health.
                    ContinueFloodworks();Require(Wave==2&&CurrentFormation==Floodworks.Fights[1]&&Health==hp&&Spawned==count,"second encounter carries health and crowd / "+build);
                    Require(Sparks==sparks&&File.ReadAllText(SavePath)==checkpoint&&!SaveCheckpoint(),"practice cannot overwrite checkpoint or currency / "+build);
                    MainMenu();Require(!FloodworksActive&&!CombatPreviewActive&&!floodWorld.Visible&&File.ReadAllText(SavePath)==checkpoint,"exit restores menu and original save / "+build);
                }
                Require(ResumeExpedition()&&JourneyActive&&WaveCount==21&&Deck.Ultimate==null,"saved normal journey resumes with its original progression");MainMenu();
                if(render)
                {
                    hud.ParkReviewPointer();
                    foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1080)})
                    {
                        Screen.SetResolution(size.x,size.y,false);for(int i=0;i<12;i++)yield return null;MainMenu();yield return Shot("main-"+size.x);OpenFloodworksMenu();yield return Shot("builds-"+size.x);
                        float scale=Mathf.Min(size.x/1280f,size.y/720f),w=size.x/scale,h=size.y/scale;
                        Require(!hud.HandlePlayPointer(EventType.MouseDown,hud.PlayButtonRect(w,h).center,w,h),"build chooser blocks Play click-through / "+size.x);
                        Require(hud.HandleFloodMenu(EventType.MouseDown,hud.FloodBuildRect(0,w,h).center,w,h)&&FloodworksActive,"native build choice / "+size.x);
                        for(int i=0;i<3;i++)yield return null;yield return Shot("workbench-"+size.x);
                        Require(floodWorld.Decoration.GetComponentsInChildren<Collider>(true).Length==0,"reservoir adds no collision geometry / "+size.x);
                        ReducedMotion=size.x==1280;fx.SetReducedMotion(ReducedMotion);rank=3;
                        for(int build=0;build<4;build++)
                        {
                            BeginFloodworks(build,3,seed);
                            for(int fight=0;fight<3;fight++)
                            {
                                ContinueFloodworks();for(int i=0;i<1080&&State==RunState.Running;i++){AdvanceCombat(1f/60);if(i%4==0)yield return null;}
                                yield return Shot("fight-"+fight+"-build-"+build+"-"+size.x);
                                Require(VisibleSpawns==0&&OrderErrors==0,"rendered order and concealed arrivals / "+build+" / "+fight+" / "+size.x);
                                yield return Fight();Record("rendered-course");
                                if(State!=RunState.Drafting)break;
                            }
                            if(size.x==1280)yield return Shot("result-"+build);
                            Require(floodWorld.GateLifts>0&&floodWindups>0,"native gate lifts and actual windups / "+build+" / "+size.x);
                        }
                    }
                    // Run alone: actual unscaled frame timings; 4x keeps its approved behavior.
                    Screen.SetResolution(1920,1080,false);for(int i=0;i<12;i++)yield return null;
                    foreach(float speed in new[]{1f,4f})
                    {
                        BeginFloodworks(1,3,seed);ContinueFloodworks();Wave=3;BeginWave();
                        for(int i=0;i<900;i++){AdvanceCombat(1f/60);if(i%4==0)yield return null;}
                        SetCombatSpeed(speed);var samples=new List<float>();
                        for(int frame=0;frame<120;frame++){yield return null;samples.Add(Time.unscaledDeltaTime*1000);if(State==RunState.Running)AdvanceCombat(Time.unscaledDeltaTime);}
                        samples.Sort();report.performance.Add(new FloodFrames{speed=speed,frames=samples.Count,medianMs=samples[samples.Count/2],p95Ms=samples[(int)(samples.Count*.95f)],enemies=enemies.Count,bodies=corpses.Count});Write();
                    }
                    ReducedMotion=false;fx.SetReducedMotion(false);
                }
            }
            MainMenu();report.passed=true;Write();Application.Quit(0);
        }
    }
}

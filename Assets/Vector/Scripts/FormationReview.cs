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
        [Serializable] sealed class FormationCase
        {
            public string formation,variant,build,result,loadout;
            public int seed,wave,kills,spawned,carried,shooters,shields,crews,left,right,horizon,collisions,peakCrowd,orderErrors,visibleSpawns,crossingSteps;
            public float seconds,wallSeconds,health,maxHealth,damage,wait;
            public bool valid;
        }
        [Serializable] sealed class FormationFrameSample
        {
            public string formation;public float speed,medianMs,p95Ms;public int frames,enemies,bodies;
        }
        [Serializable] sealed class FormationReport
        {
            public bool passed;public int assertions;public string version,assembly,scope,failure;
            public List<string> checks=new List<string>();
            public List<FormationCase> cases=new List<FormationCase>();
            public List<FormationFrameSample> performance=new List<FormationFrameSample>();
        }
        IEnumerator ReviewFormations()
        {
            enabled=false;qa=false;fx.muted=true;FastSimulation=false;SetCombatSpeed(1);
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception)Application.Quit(3);};
            var args=Environment.GetCommandLineArgs();bool balance=args.Contains("-formationBalance"),render=!args.Contains("-nographics");
            string Arg(string key,string fallback){int n=Array.IndexOf(args,key);return n<0?fallback:args[n+1];}
            if(string.IsNullOrEmpty(saveDirectoryOverride))throw new InvalidOperationException("Formation review needs an isolated saveDirectory");
            string output=Path.GetFullPath(Arg("-reviewOutput","FormationReview"));Directory.CreateDirectory(output);
            var report=new FormationReport{version=Application.version,scope="Full PhysX. Mechanics and rendered fixtures are separate from fixed-kit comparisons. Comparisons use normal health, Rare weapons / Uncommon supporting items, full ultimate countdown, no augments and one ordinary encounter. A reached checkpoint can carry survivors; this is not a journey win rate or human pacing test."};
            using(var hash=System.Security.Cryptography.SHA256.Create())report.assembly=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(typeof(VectorEncounter).Assembly.Location))).Replace("-","");
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            void Require(bool ok,string rule){if(!ok){report.failure=rule;Write();throw new InvalidOperationException("FORMATION_REVIEW: "+rule);}report.assertions++;report.checks.Add(rule);}
            void Setup(AuthoredFormation formation,string build,bool previous=false)
            {
                forcedSeed=true;tuning.seed=int.Parse(Arg("-seed","1741"));StartChapter();EquipForemanKit(build);
                Wave=formation.district*7+3;expeditionPlan.waves[Wave-1]=previous?formation.previous:formation.id;BeginWave();
            }
            IEnumerator Shot(string name)
            {
                if(!render)yield break;yield return new WaitForEndOfFrame();
                var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),t.EncodeToPNG());Destroy(t);
            }
            if(balance)
            {
                bool previous=Arg("-formationVariant","candidate")=="baseline";
                foreach(var formation in AuthoredFormations.All)
                foreach(string build in Arg("-formationBuilds","greatsword,hammer,rifle,pistols,storm,sustain").Split(','))
                {
                    Setup(formation,build,previous);float start=Time.realtimeSinceStartup;int crossingSteps=0;
                    while(State==RunState.Running&&WaveElapsed<110&&Time.realtimeSinceStartup-start<150)
                    {for(int i=0;i<90&&State==RunState.Running;i++){AdvanceCombat(1f/60);if(enemies.Any(e=>e.crossing!=null&&!e.entering&&Mathf.Abs(Vector3.Dot(e.physics.LinearVelocity,RoadVector(Vector3.right)))>.5f))crossingSteps++;}yield return null;}
                    var row=new FormationCase{formation=formation.name,variant=previous?"baseline":"candidate",build=build,seed=Seed,wave=Wave,result=State==RunState.Drafting?"Checkpoint":State==RunState.Defeated?"Defeat":"Timeout",loadout=Deck.Loadout,seconds=WaveElapsed,wallSeconds=Time.realtimeSinceStartup-start,health=Health,maxHealth=MaxHealth,kills=Kills,spawned=Spawned,carried=enemies.Count,shooters=RangedSpawned,shields=ShieldBearersSpawned,crews=enemies.Concat(corpses).Count(e=>e.crew!=CrewRole.None),left=LeftEntries,right=RightEntries,horizon=HorizonEntries,collisions=CollisionHits,peakCrowd=PeakCrowd,orderErrors=OrderErrors,visibleSpawns=VisibleSpawns,damage=RunHistory.sources.Sum(s=>s.damage),wait=contributions.Sum(p=>p.Value.rangeWait)};
                    row.crossingSteps=crossingSteps;row.valid=row.result!="Timeout"&&VisibleSpawns==0&&OrderErrors==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills;
                    report.cases.Add(row);Write();Require(row.valid,"valid engine state / "+formation.name+" / "+build);
                    Debug.Log("FORMATION_CASE "+row.variant+" / "+row.formation+" / "+build+" / "+row.result+" / HP="+Health);
                }
            }
            else
            {
                for(int seed=0;seed<100;seed++)
                {
                    var plan=LongJourney.Plan(seed);var old=LongJourney.Plan(seed,originalFormations:true);
                    Require(plan.Valid()&&old.Valid()&&JsonUtility.ToJson(plan)==JsonUtility.ToJson(LongJourney.Plan(seed)),"stable valid itinerary / "+seed);
                    Require(old.waves.All(r=>AuthoredFormations.Find(r)==null)&&old.left.Concat(old.right).All(r=>AuthoredFormations.Find(r)==null),"original comparison retains old formations / "+seed);
                    for(int district=0;district<3;district++)
                    {
                        var segment=plan.waves.Skip(district*7).Take(7).ToArray();var authored=AuthoredFormations.All[district];
                        Require(segment.Count(r=>r==authored.id)==1&&Array.IndexOf(segment,authored.id)>=2&&segment[6]==EncounterRoute.Standard,"one eligible formation, preserved boss / "+seed+" / "+district);
                        Require(AuthoredFormations.Find(plan.left[district*3+2])==null&&AuthoredFormations.Find(plan.right[district*3+2])==null,"boss forks retain existing escorts / "+seed+" / "+district);
                    }
                }
                foreach(var formation in AuthoredFormations.All)
                {
                    Require(Mathf.Abs(formation.beats.Sum(b=>b.gap)-8)<.001f&&formation.beats.All(b=>b.gap>0&&b.entry>=0&&b.entry<=2&&Mathf.Abs(b.lane)<5),"bounded entrances and unchanged mean gap / "+formation.name);
                    Require(RouteReward(formation.id)==RouteReward(formation.previous),"same existing reward emphasis / "+formation.name);
                    Setup(formation,"hammer");spawnTimer=10000;
                    for(int i=0;i<8;i++)SpawnEntry(NextFormationEntry());
                    Require(routeSpawn==8&&Spawned==8&&VisibleSpawns==0,"eight concealed production arrivals / "+formation.name);
                    Require(enemies.Count(e=>e.shooter)==formation.beats.Count(b=>b.role==FormationRole.Gunner)&&enemies.Count(e=>e.shieldBearer)==formation.beats.Count(b=>b.role==FormationRole.Shield),"authored screen and ranged count / "+formation.name);
                    Require(enemies.Count(e=>e.crew!=CrewRole.None)==(formation==AuthoredFormations.Convoy?0:1),"authored support count / "+formation.name);
                    if(formation==AuthoredFormations.Freight)
                    {
                        Require(enemies.Count(e=>e.crossing!=null)==4&&LeftEntries==2&&RightEntries==2&&HorizonEntries==4,"crossing escorts use both doors and freight uses the horizon");
                        var escort=enemies.First();escort.entering=false;escort.stun=.2f;
                        var normal=Vector3.forward;Require(FormationVelocity(escort,normal,1f/60,false)==normal&&escort.crossing==null,"stagger releases crossing movement immediately");
                    }
                    for(int i=8;i<32;i++)SpawnEntry(NextFormationEntry());
                    Require(enemies.Count(e=>e.crew!=CrewRole.None)<=3&&enemies.Count(e=>e.shooter)<=4,"crew and gunner caps / "+formation.name);
                    var savedPlan=JsonUtility.ToJson(expeditionPlan);var crossingBefore=string.Join("|",enemies.Select(e=>e.id+":"+JsonUtility.ToJson(e.crossing)));State=RunState.Drafting;
                    Require(SaveCheckpoint()&&ResumeExpedition()&&JsonUtility.ToJson(expeditionPlan)==savedPlan&&routeSpawn==32,"itinerary and arrival cursor survive actual resume / "+formation.name);
                    Require(enemies.All(e=>ValidCrossing(e.crossing))&&string.Join("|",enemies.Select(e=>e.id+":"+JsonUtility.ToJson(e.crossing)))==crossingBefore,"crossing goals and remaining times restore exactly / "+formation.name);
                }
                Setup(AuthoredFormations.Freight,"hammer");SpawnEntry(NextFormationEntry());State=RunState.Drafting;
                var legacy=CaptureCheckpoint();legacy.schema=14;foreach(var node in legacy.graph.objects.Where(n=>n.type==typeof(Enemy).FullName))node.fields.RemoveAll(f=>f.name=="crossing");
                AtomicWrite(SavePath,JsonUtility.ToJson(legacy));Require(ResumeExpedition()&&enemies.All(e=>e.crossing==null),"schema 14 migration invents no crossing movement");
                var untouched=LongJourney.Plan(73,originalFormations:true);expeditionPlan=untouched;
                Require(SaveCheckpoint()&&ResumeExpedition()&&JsonUtility.ToJson(expeditionPlan)==JsonUtility.ToJson(untouched),"old itineraries are not regenerated");
                enemies.First().crossing=new FormationCrossing{remaining=-1};AtomicWrite(SavePath,JsonUtility.ToJson(CaptureCheckpoint()));
                Require(!ResumeExpedition(),"invalid crossing state rejects resume");
                if(render)
                {
                    foreach(int width in new[]{1280,1920,2560})foreach(var formation in AuthoredFormations.All)
                    {
                        Screen.SetResolution(width,width==2560?1080:width*9/16,false);ReducedMotion=width==1280;fx.SetReducedMotion(ReducedMotion);for(int i=0;i<8;i++)yield return null;
                        Setup(formation,"hammer");Health=10000;
                        while(WaveElapsed<12){for(int i=0;i<30;i++)AdvanceCombat(1f/60);yield return null;}
                        Require(VisibleSpawns==0&&OrderErrors==0,"rendered physical entrances / "+formation.name+" / "+width);
                        yield return Shot(formation.id+"-"+width);
                        Setup(formation,"hammer");Wave=formation.district*7+2;int fork=formation.district*3;
                        expeditionPlan.left[fork]=formation.id;expeditionPlan.right[fork]=EncounterRoute.SalvageStop;
                        BeginWave();BeginWalkingFork();spawnTimer=10000;
                        for(int i=0;i<120;i++)AdvanceCombat(1f/60);
                        Require(RoutePending&&ForkLeft==formation.id,"formation offered at an ordinary fork / "+formation.name+" / "+width);
                        yield return Shot(formation.id+"-route-"+width);
                        ChooseRoute(formation.id);CommitWalkingFork();OpenCheckpoint();
                        Require(EncounterPreview.Contains(formation.name)&&RegionalRoute(Wave+1)==formation.id,"checkpoint previews the selected formation / "+formation.name+" / "+width);
                        yield return Shot(formation.id+"-checkpoint-"+width);
                    }
                    // Run this rendered phase alone. Its frame times include rendering,
                    // HUD, physical bodies and the actual speed setting, not headless throughput.
                    Screen.SetResolution(1920,1080,false);QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
                    for(int i=0;i<12;i++)yield return null;
                    foreach(var formation in AuthoredFormations.All)foreach(float speed in new[]{1f,4f})
                    {
                        Setup(formation,"hammer");ReducedMotion=false;fx.SetReducedMotion(false);
                        while(WaveElapsed<20){for(int i=0;i<30&&State==RunState.Running;i++)AdvanceCombat(1f/60);yield return null;if(State!=RunState.Running)break;}
                        SetCombatSpeed(speed);for(int i=0;i<6;i++){AdvanceCombat(1f/60);yield return null;}
                        float start=Time.realtimeSinceStartup,previous=start;var times=new List<float>();int alive=0,bodies=0;
                        while(Time.realtimeSinceStartup-start<3&&State==RunState.Running)
                        {
                            yield return null;float now=Time.realtimeSinceStartup,dt=now-previous;previous=now;
                            times.Add(dt*1000);AdvanceCombat(Mathf.Min(dt,.1f));alive=Math.Max(alive,enemies.Count);bodies=Math.Max(bodies,corpses.Count);
                        }
                        Require(times.Count>30&&VisibleSpawns==0&&OrderErrors==0,"native frame sample / "+formation.name+" / "+speed);
                        times.Sort();report.performance.Add(new FormationFrameSample{formation=formation.name,speed=speed,frames=times.Count,medianMs=times[times.Count/2],p95Ms=times[(int)(times.Count*.95f)],enemies=alive,bodies=bodies});
                        SetCombatSpeed(1);
                    }
                }
            }
            report.passed=true;Write();Debug.Log("FORMATION_REVIEW_SUCCESS "+report.assertions);Application.Quit(0);
        }
    }
}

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
        [Serializable] sealed class ContractTrial
        {public string contract,build,formation,result;public int seed,rank,spawned,kills,heavies,carriers,detonations,collisions,peak,orderErrors,visibleSpawns;public float health,maxHealth,wait;public bool valid;}
        [Serializable] sealed class ContractReviewReport
        {public bool passed;public string failure,assembly;public int assertions;public List<string> checks=new List<string>();public List<ContractTrial> cases=new List<ContractTrial>();}
        IEnumerator ReviewContracts()
        {
            enabled=false;qa=simulation=false;FastSimulation=false;fx.muted=true;SetCombatSpeed(1);
            if(string.IsNullOrEmpty(saveDirectoryOverride))throw new InvalidOperationException("Contract review needs an isolated profile");
            var args=Environment.GetCommandLineArgs();string Arg(string k,string fallback){int i=Array.IndexOf(args,k);return i<0?fallback:args[i+1];}
            string output=Path.GetFullPath(Arg("-reviewOutput","ContractReview"));Directory.CreateDirectory(output);bool render=!args.Contains("-nographics"),balance=args.Contains("-contractBalance");
            var report=new ContractReviewReport();using(var hash=System.Security.Cryptography.SHA256.Create())report.assembly=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(typeof(VectorEncounter).Assembly.Location))).Replace("-","");
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            void Require(bool good,string rule){if(!good)throw new InvalidOperationException("CONTRACT: "+rule);report.assertions++;report.checks.Add(rule);}
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){report.failure=m;Write();Application.Quit(3);}};
            IEnumerator Shot(string name){if(!render)yield break;yield return new WaitForEndOfFrame();var shot=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),shot.EncodeToPNG());Destroy(shot);}
            forcedSeed=true;tuning.seed=int.Parse(Arg("-seed","1741"));
            if(balance)
            {
                int rank=int.Parse(Arg("-trialRank","1"));
                foreach(var formation in AuthoredFormations.All)foreach(string build in new[]{"pinball","samurai","gun"})foreach(string contract in new[]{"standard","rush","freight","cargo"})
                {
                    StartChapter(contract=="standard"?null:contract);EquipContractKit(build,rank);Wave=formation.district*7+3;expeditionPlan.waves[Wave-1]=formation.id;BeginWave();float start=Time.realtimeSinceStartup;
                    while(State==RunState.Running&&WaveElapsed<110&&Time.realtimeSinceStartup-start<180)
                    {for(int i=0;i<90&&State==RunState.Running;i++)AdvanceCombat(1f/60);yield return null;}
                    var row=new ContractTrial{contract=contract,build=build,formation=formation.name,seed=Seed,rank=rank,result=State==RunState.Drafting?"Checkpoint":State==RunState.Defeated?"Defeat":"Timeout",spawned=Spawned,kills=Kills,heavies=enemies.Concat(corpses).Count(e=>e.heavy),carriers=VolatileCarriersSpawned,detonations=CarrierDetonations,collisions=CollisionHits,peak=PeakCrowd,health=Health,maxHealth=MaxHealth,wait=contributions.Sum(c=>c.Value.rangeWait),orderErrors=OrderErrors,visibleSpawns=VisibleSpawns};
                    row.valid=row.result!="Timeout"&&OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills;
                    report.cases.Add(row);Write();Require(row.valid,"valid formation / "+contract+" / "+build+" / "+formation.name);
                }
            }
            else
            {
                CheckContracts(Require);
                if(render)
                {
                    hud.ParkReviewPointer();hud.VerifyContractFit=true;
                    foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1080)})
                    {
                        Screen.SetResolution(size.x,size.y,false);for(int i=0;i<12;i++)yield return null;MainMenu();yield return Shot("menu-"+size.x);OpenContracts();yield return null;
                        float scale=Mathf.Min(size.x/1280f,size.y/720f),w=size.x/scale,h=size.y/scale;
                        foreach(int index in new[]{0,1,2})
                        {
                            Require(hud.HandleContractPointer(EventType.MouseDown,hud.ContractCard(index,w,h).center,w,h)&&ContractSelection==index,"production menu selection / "+index+" / "+size.x);yield return Shot("contract-"+index+"-"+size.x);Require(hud.ContractTextFits,"contract text fits / "+index+" / "+size.x);
                        }
                        Require(!hud.HandlePlayPointer(EventType.MouseDown,hud.PlayButtonRect(w,h).center,w,h),"Play cannot click through contract panel");
                        Require(hud.HandleContractPointer(EventType.MouseDown,hud.ContractStart(w,h).center,w,h)&&ActiveContract?.id=="cargo"&&!ContractsOpen,"native start enters selected contract");
                        for(int i=0;i<3;i++)yield return null;yield return Shot("checkpoint-"+size.x);
                        foreach(string id in new[]{"rush","freight","cargo"})
                        {
                            StartChapter(id);EquipContractKit("pinball",3);Wave=3;expeditionPlan.waves[2]=AuthoredFormations.Freight.id;BeginWave();
                            for(int frame=0;frame<750&&State==RunState.Running;frame++){AdvanceCombat(1f/60);if(frame%4==0)yield return null;}
                            Require(VisibleSpawns==0&&OrderErrors==0,"native concealed contract combat / "+id+" / "+size.x);yield return Shot(id+"-combat-"+size.x);
                        }
                        State=RunState.Defeated;Score.Bank();FinishExpeditionStorage();yield return Shot("contract-result-"+size.x);
                    }
                    hud.VerifyContractFit=false;
                }
            }
            report.passed=true;Write();Application.Quit(0);
        }
        void EquipContractKit(string build,int rank)
        {
            bool blade=build=="samurai",gun=build=="gun";
            string weapon=blade?"windkatana":gun?"rifle":"hammer",a=blade?"CrescentDraw":gun?"SuppressiveVolley":"MassDriver",b=blade?"PetalFlurry":gun?"BreachSalvo":"Breaker",gather=gun?"VectorTether":"GravityWell";
            EquipDistrictComparison(new ControlledCase{rank=rank,baseRank=rank,weapons=new[]{weapon,blade?weapon:""},abilities=new[]{gather,a,b},helmet=gun?"visor":blade?"surveyor":"impactlens",armor="plate",boots=gun?"ventgreaves":blade?"treads":"counterweight",rig=gun?"rangefinder":blade?"bladedancer":"ricochetcore",ultimate=gun?"redline":blade?"thousandcuts":"freighttrain",sequence=new[]{gather,"basic0","basic1",a,b}});
        }
    }
}

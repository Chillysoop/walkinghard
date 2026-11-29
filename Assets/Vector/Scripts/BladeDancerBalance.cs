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
        [Serializable] sealed class BladeBalanceCase
        {public string variant,formation,result,loadout;public int seed,rank,kills,carried,spawned,severs,orderErrors,visibleSpawns;public float health,maxHealth,seconds,wait;public bool valid;public ContributionReport[] items;}
        [Serializable] sealed class BladeBalanceReport
        {public string assembly;public bool passed;public List<BladeBalanceCase> cases=new List<BladeBalanceCase>();}
        IEnumerator ReviewBladeBalance()
        {
            enabled=false;qa=false;FastSimulation=false;fx.muted=true;SetCombatSpeed(1);
            if(string.IsNullOrEmpty(saveDirectoryOverride))throw new InvalidOperationException("Blade review requires an isolated saveDirectory");
            var args=Environment.GetCommandLineArgs();string Arg(string key,string fallback){int n=Array.IndexOf(args,key);return n<0?fallback:args[n+1];}
            string output=Path.GetFullPath(Arg("-reviewOutput","BladeBalance"));Directory.CreateDirectory(output);
            var report=new BladeBalanceReport();using(var hash=System.Security.Cryptography.SHA256.Create())report.assembly=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(typeof(VectorEncounter).Assembly.Location))).Replace("-","");
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){Write();Application.Quit(3);}};
            int rank=int.Parse(Arg("-bladeRank","3")),seed=int.Parse(Arg("-seed","1741"));
            foreach(var formation in AuthoredFormations.All)
            foreach(string variant in new[]{"baseline","katana","draw","flurry","rig","ultimate","samurai","heavy-samurai"})
            {
                forcedSeed=true;tuning.seed=seed;StartChapter();
                bool full=variant=="samurai"||variant=="heavy-samurai";
                string weapon=variant=="heavy-samurai"?"greatsword":full||variant=="katana"?"windkatana":"sword";
                string draw=full||variant=="draw"?"CrescentDraw":"ReapingCut",flurry=full||variant=="flurry"?"PetalFlurry":"RazorFan";
                var kit=new ControlledCase{rank=rank,baseRank=rank,weapons=new[]{weapon,weapon=="greatsword"?"":weapon},abilities=new[]{"GravityWell",draw,flurry},helmet="surveyor",armor="duelist",boots="treads",rig=full||variant=="rig"?"bladedancer":"amplifier",ultimate=full||variant=="ultimate"?"thousandcuts":"cyclone",sequence=new[]{"GravityWell","basic0","basic1",draw,flurry}};
                EquipDistrictComparison(kit);Wave=formation.district*7+3;expeditionPlan.waves[Wave-1]=formation.id;BeginWave();
                float start=Time.realtimeSinceStartup;
                while(State==RunState.Running&&WaveElapsed<110&&Time.realtimeSinceStartup-start<150)
                {for(int i=0;i<90&&State==RunState.Running;i++)AdvanceCombat(1f/60);yield return null;}
                var row=new BladeBalanceCase{items=ContributionReports(),variant=variant,formation=formation.name,seed=seed,rank=rank,loadout=Deck.Loadout,result=State==RunState.Drafting?"Checkpoint":State==RunState.Defeated?"Defeat":"Timeout",health=Health,maxHealth=MaxHealth,seconds=WaveElapsed,kills=Kills,carried=enemies.Count,spawned=Spawned,severs=Severs,orderErrors=OrderErrors,visibleSpawns=VisibleSpawns,wait=contributions.Sum(p=>p.Value.rangeWait)};
                row.valid=row.result!="Timeout"&&OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills;
                report.cases.Add(row);Write();if(!row.valid)throw new InvalidOperationException("Blade comparison invalid: "+variant+" / "+formation.name);
            }
            report.passed=true;Write();Application.Quit(0);
        }
    }
}

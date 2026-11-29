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
        [Serializable] sealed class CoreTrial
        {public string context,result;public int rank,seed,bonus,kills,carried,rebounds,landed;public float health,maxHealth,seconds,damage,wait,bossHealth;public bool valid;}
        [Serializable] sealed class CoreTrials {public string assembly,failure;public bool passed;public List<CoreTrial> cases=new List<CoreTrial>();}
        IEnumerator ReviewCoreBalance()
        {
            enabled=false;qa=simulation=false;FastSimulation=false;fx.muted=true;SetCombatSpeed(1);
            if(string.IsNullOrEmpty(saveDirectoryOverride))throw new InvalidOperationException("Core comparison needs an isolated profile");
            var args=Environment.GetCommandLineArgs();string Arg(string k,string fallback){int i=Array.IndexOf(args,k);return i<0?fallback:args[i+1];}
            string output=Path.GetFullPath(Arg("-reviewOutput","CoreBalance"));Directory.CreateDirectory(output);
            int seed=int.Parse(Arg("-seed","1741")),rank=int.Parse(Arg("-trialRank","1"));var report=new CoreTrials();
            using(var hash=System.Security.Cryptography.SHA256.Create())report.assembly=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(typeof(VectorEncounter).Assembly.Location))).Replace("-","");
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){report.failure=m;Write();Application.Quit(3);}};
            var authored=HumanPinballContent.Core.effect;
            foreach(string context in new[]{"convoy-low-health","procession-pressure","bell-boss","pursuer"})
            foreach(int bonus in new[]{8,10})
            {
                // Review-only mutation. Reach, lifetime, hops and normal authored power stay unchanged.
                HumanPinballContent.Core.effect=new EffectProfile(bonus,authored.radius,authored.seconds,authored.targets,authored.growth);
                forcedSeed=true;tuning.seed=seed;StartChapter();
                EquipDistrictComparison(new ControlledCase{rank=rank,baseRank=rank,weapons=new[]{"hammer",""},abilities=new[]{"GravityWell","MassDriver","Breaker"},helmet="impactlens",armor="plate",boots="counterweight",rig="ricochetcore",ultimate="freighttrain",sequence=new[]{"GravityWell","basic0","basic1","MassDriver","Breaker"}});
                Wave=context=="pursuer"?21:context=="bell-boss"?14:context=="procession-pressure"?10:17;
                if(context=="convoy-low-health")expeditionPlan.waves[Wave-1]=AuthoredFormations.Convoy.id;
                if(context=="procession-pressure")expeditionPlan.waves[Wave-1]=AuthoredFormations.Procession.id;
                BeginWave();Health=MaxHealth*(context=="convoy-low-health"?.35f:context=="procession-pressure"?.5f:1);
                if(State==RunState.Revealing)StepFinaleReveal(RevealDuration);var boss=JourneyBoss;
                float wall=Time.realtimeSinceStartup,seconds=0;
                while(State==RunState.Running&&seconds<180&&Time.realtimeSinceStartup-wall<240)
                {for(int i=0;i<90&&State==RunState.Running;i++){AdvanceCombat(1f/60);seconds+=1f/60;}yield return null;}
                int Notes(string k)=>InteractionNotes.TryGetValue(k,out int n)?n:0;
                var row=new CoreTrial{context=context,bonus=bonus,rank=rank,seed=seed,result=State==RunState.Defeated?"Defeat":State==RunState.Running?"Timeout":boss!=null?"Boss defeated":"Checkpoint",health=Health,maxHealth=MaxHealth,seconds=seconds,kills=Kills,carried=enemies.Count,rebounds=Notes("Ricochet Core rebound"),landed=Notes("Ricochet Core bonus hit"),damage=ContributionFor(Deck.Rig).collision,wait=contributions.Sum(p=>p.Value.rangeWait),bossHealth=boss==null?0:Mathf.Max(0,boss.health)};
                row.valid=Time.realtimeSinceStartup-wall<240&&OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills&&MaxCascadeHop<=2;
                report.cases.Add(row);Write();if(!row.valid)throw new InvalidOperationException("Invalid Core comparison / "+context);
            }
            HumanPinballContent.Core.effect=authored;report.passed=true;Write();Application.Quit(0);
        }
    }
}

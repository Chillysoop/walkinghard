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
        [Serializable] sealed class PinballCase
        {
            public string kit,rig,formation,result,loadout,mode;public int seed,rank,kills,spawned,carried,rebounds,bonusHits,collisionHits,maxHop,orderErrors,visibleSpawns;
            public float health,maxHealth,seconds,wait;public ContributionReport[] items;public bool valid;
        }
        [Serializable] sealed class PinballReport {public bool passed;public string assembly,failure;public List<PinballCase> cases=new List<PinballCase>();}
        IEnumerator ReviewHumanPinball()
        {
            enabled=false;qa=false;simulation=false;fx.muted=true;SetCombatSpeed(1);
            if(string.IsNullOrEmpty(saveDirectoryOverride))throw new InvalidOperationException("Pinball review requires an isolated profile");
            var args=Environment.GetCommandLineArgs();string Arg(string key,string fallback){int n=Array.IndexOf(args,key);return n<0?fallback:args[n+1];}
            string output=Path.GetFullPath(Arg("-reviewOutput","PinballReview"));Directory.CreateDirectory(output);var report=new PinballReport();
            using(var hash=System.Security.Cryptography.SHA256.Create())report.assembly=BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(typeof(VectorEncounter).Assembly.Location))).Replace("-","");
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){report.failure=m;Write();Application.Quit(3);}};
            bool render=!args.Contains("-nographics");FastSimulation=args.Contains("-pinballFast");
            if(render)
            {
                hud.ParkReviewPointer();
                foreach(var size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1080)})
                {
                    Screen.SetResolution(size.x,size.y,false);for(int i=0;i<12;i++)yield return null;
                    BeginCombatPreview(9);fx.muted=true;UltimateAutomatic=true;bool found=false;
                    for(int i=0;i<1800&&State==RunState.Running;i++)
                    {
                        AdvanceCombat(1f/60);if(i%3==0)yield return null;
                        if(InteractionNotes.ContainsKey("Ricochet Core rebound"))
                        {
                            found=true;for(int frame=0;frame<5;frame++)
                            {
                                yield return new WaitForEndOfFrame();var shot=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,"rebound-"+size.x+"-"+frame+".png"),shot.EncodeToPNG());Destroy(shot);
                                AdvanceCombat(1f/60);yield return null;
                            }
                            break;
                        }
                    }
                    if(!found||OrderErrors!=0)throw new InvalidOperationException("Native Human Pinball preset did not rebound in order / "+size.x);
                    State=RunState.Drafting;ActiveSlot=PairSlot=-1;Deck.Open(DraftKind.Equipment,false);
                    Deck.Offers[0]=new RewardOffer(HumanPinballContent.Core,1,3);Deck.Offers[1]=new RewardOffer(LoadoutCatalog.Find("faultline"),1,3);Deck.Offers[2]=new RewardOffer(LoadoutCatalog.Find("relay"),1,3);
                    yield return new WaitForEndOfFrame();var card=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,"checkpoint-"+size.x+".png"),card.EncodeToPNG());Destroy(card);
                }
            }
            else
            {
                int rank=int.Parse(Arg("-pinballRank","3")),seed=int.Parse(Arg("-seed","1741"));
                foreach(var formation in AuthoredFormations.All)
                foreach(string kit in new[]{"hammer","conductive","sever"})
                foreach(string rig in new[]{"ricochetcore",kit=="hammer"?"faultline":kit=="conductive"?"relay":"magnet"})
                {
                    forcedSeed=true;tuning.seed=seed;StartChapter();
                    string weapon=kit=="sever"?"greatsword":"hammer",third=kit=="conductive"?"ConductiveBrand":kit=="sever"?"ReapingCut":"Breaker";
                    EquipDistrictComparison(new ControlledCase{rank=rank,baseRank=rank,weapons=new[]{weapon,""},abilities=new[]{"GravityWell","MassDriver",third},helmet="impactlens",armor="plate",boots="counterweight",rig=rig,ultimate="freighttrain",sequence=new[]{"GravityWell","basic0","basic1","MassDriver",third}});
                    Wave=formation.district*7+3;expeditionPlan.waves[Wave-1]=formation.id;BeginWave();float start=Time.realtimeSinceStartup;
                    while(State==RunState.Running&&WaveElapsed<110&&Time.realtimeSinceStartup-start<150)
                    {for(int i=0;i<90&&State==RunState.Running;i++)AdvanceCombat(1f/60);yield return null;}
                    int NoteCount(string key)=>InteractionNotes.TryGetValue(key,out int count)?count:0;
                    var row=new PinballCase{mode=FastSimulation?"Fast":"Full",kit=kit,rig=rig,formation=formation.name,rank=rank,seed=seed,loadout=Deck.Loadout,result=State==RunState.Drafting?"Checkpoint":State==RunState.Defeated?"Defeat":"Timeout",health=Health,maxHealth=MaxHealth,seconds=WaveElapsed,kills=Kills,spawned=Spawned,carried=enemies.Count,rebounds=NoteCount("Ricochet Core rebound"),bonusHits=NoteCount("Ricochet Core bonus hit"),collisionHits=CollisionHits,maxHop=MaxCascadeHop,orderErrors=OrderErrors,visibleSpawns=VisibleSpawns,wait=contributions.Sum(p=>p.Value.rangeWait),items=ContributionReports()};
                    row.valid=row.result!="Timeout"&&OrderErrors==0&&VisibleSpawns==0&&Spawned==Kills+enemies.Count&&corpses.Count==Kills&&MaxCascadeHop<=2;
                    report.cases.Add(row);Write();if(!row.valid)throw new InvalidOperationException("Invalid pinball comparison / "+kit+" / "+rig+" / "+formation.name);
                }
            }
            report.passed=true;Write();Application.Quit(0);
        }
    }
}

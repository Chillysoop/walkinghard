using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        void CheckContracts(Action<bool,string> require)
        {
            MainMenu();OpenContracts();HandleJourneyKey(KeyCode.RightArrow);require(ContractSelection==1&&ContractsOpen,"keyboard changes selection only");HandleJourneyKey(KeyCode.T);require(!TutorialActive&&ContractsOpen,"tutorial shortcut cannot click through panel");HandleJourneyKey(KeyCode.Escape);require(!ContractsOpen&&State==RunState.Ready,"escape closes contract panel");
            require(!StartChapter("missing"),"unknown contract rejected");StartChapter();require(ActiveContract==null&&ContractInterval(.73f,1)==.73f,"ordinary journey keeps exact interval");
            foreach(string id in new[]{"rush","freight","cargo"})
            {
                require(StartChapter(id)&&ActiveContract.id==id&&chapterRun.Valid(),"new contract is valid / "+id);
                require(Deck.Ultimate==null&&OpeningPicks==0&&Deck.Offers.All(o=>o.def.kind==ItemKind.Ability),"opening draft and ultimate progression preserved / "+id);
                float sum=0;for(int i=0;i<4;i++)sum+=ContractInterval(1,1);
                require(Mathf.Abs(sum-(id=="freight"?6.2f:4))<.001f,"cadence totals / "+id);
                chapterRun.contract.arrivalBeat=5;chapterRun.contract.eligible=7;var pool=chapterRun.unlocks.ToArray();var offers=Deck.Offers.Select(o=>o.def.id).ToArray();string run=chapterRun.id;
                require(SaveCheckpoint(),"save contract / "+id);MainMenu();require(ResumeExpedition(),"resume contract / "+id);
                require(ActiveContract?.id==id&&chapterRun.id==run&&chapterRun.contract.arrivalBeat==5&&chapterRun.contract.eligible==7&&chapterRun.unlocks.SequenceEqual(pool)&&Deck.Offers.Select(o=>o.def.id).SequenceEqual(offers),"resume exact rule, phase, pool and offers / "+id);
                RestartJourney();require(ActiveContract?.id==id&&chapterRun.id!=run&&chapterRun.contract.arrivalBeat==0,"retry keeps contract and starts clean / "+id);
                Wave=7;bool heavy=false;ContractHeavy(ref heavy,false,false,CrewRole.None,null);require(!heavy&&ContractInterval(.73f,1)==.73f,"boss encounter keeps original roles and cadence / "+id);
                Wave=3;chapterRun.contract.eligible=0;
                if(id=="freight")
                {
                    int count=0;for(int i=0;i<10;i++){heavy=false;ContractHeavy(ref heavy,false,false,CrewRole.None,null);if(heavy)count++;}
                    require(count==5,"every second eligible frontliner becomes heavy");int eligible=chapterRun.contract.eligible;
                    ContractHeavy(ref heavy,true,false,CrewRole.None,null);ContractHeavy(ref heavy,false,true,CrewRole.None,null);ContractHeavy(ref heavy,false,false,CrewRole.Repair,null);
                    require(chapterRun.contract.eligible==eligible,"shooters, champions and specialist roles keep their identities");
                }
                if(id=="cargo")
                {
                    ProbeReset();int before=VolatileCarriersSpawned;
                    for(int i=0;i<9;i++){var e=ProbeEnemy(i,6);ContractCargo(e,false);}
                    require(enemies.Count(e=>e.volatileCarrier)==3&&VolatileCarriersSpawned==before+3,"carrier count and actual equipment agree");
                    var carrier=enemies.First(e=>e.volatileCarrier);int count=chapterRun.contract.eligible;ContractCargo(carrier,false);require(chapterRun.contract.eligible==count,"existing carrier cannot double-count");
                    Launch(carrier);DetonateCarrier(flights.Single(f=>f.body==carrier));require(carrier.detonated&&carrier.deathAge>=0&&CurrentTurn.extra>=0,"contract carrier uses bounded production detonation");
                }
            }
            StartChapter("rush");var saved=CaptureCheckpoint();saved.schema=16;saved.chapter.contract=null;string legacy=JsonUtility.ToJson(saved),emptyContract=",\"contract\":"+JsonUtility.ToJson(new ChallengeRun());
            require(legacy.Contains(emptyContract),"legacy fixture removes the new contract field");AtomicWrite(SavePath,legacy.Replace(emptyContract,""));require(ResumeExpedition()&&ActiveContract==null,"schema 16 checkpoint remains standard");
            StartChapter("cargo");saved=CaptureCheckpoint();saved.chapter.contract.id="invalid";AtomicWrite(SavePath,JsonUtility.ToJson(saved));var deck=Deck;
            require(!ResumeExpedition()&&Deck==deck,"bad contract rejected before replacing live deck");
            StartChapter("rush");saved=CaptureCheckpoint();saved.chapter.contract.version="older-build";AtomicWrite(SavePath,JsonUtility.ToJson(saved));require(ResumeExpedition()&&chapterRun.contract.mixedVersion,"cross-version resume is marked separately");
            Score.Kill(1000,1);Score.Bank();State=RunState.Defeated;require(SaveChallengeResult()&&BestContract("rush")==null&&challengeBook.records.Any(r=>r.contract=="rush"&&r.mixedVersion),"cross-version score cannot replace current-version best");
            StartChapter();require(ActiveContract==null,"standard start clears prior contract");
            void Result(string id,int points,int wave)
            {StartChapter(id);Score.Kill(points,1);Score.Bank();Wave=wave;State=RunState.Defeated;require(SaveChallengeResult(),"persist result / "+id);}
            Result("rush",100,4);int records=challengeBook.records.Count;require(SaveChallengeResult()&&challengeBook.records.Count==records,"recording same result is idempotent");
            Result("freight",200,5);require(BestContract("rush").score==100&&BestContract("freight").score==200,"contract high scores are separate");
            Result("rush",50,7);require(BestContract("rush").score==100&&BestContract("rush").depth==6,"lower score cannot overwrite best; depth progresses independently");
            LoadChallengeRecords();require(BestContract("rush").score==100,"high score survives disk reload");
            MainMenu();string valid=File.ReadAllText(ContractPath);AtomicWrite(ContractPath,valid);File.WriteAllText(ContractPath,"broken");LoadChallengeRecords();require(challengeStorageReady&&ContractMessage.Contains("backup"),"recover score backup");
            File.WriteAllText(ContractPath+".bak","broken");LoadChallengeRecords();require(!challengeStorageReady&&File.ReadAllText(ContractPath)=="broken"&&!StartChapter("cargo"),"unreadable records preserved; contract start disabled");
            require(StartChapter(),"ordinary journey remains available without contract records");AtomicWrite(ContractPath,valid);LoadChallengeRecords();MainMenu();
            StartChapter("cargo");State=RunState.Defeated;challengeStorageReady=false;MainMenu();OpenOffice();
            require(State==RunState.Defeated&&ActiveContract?.id=="cargo"&&!OfficeOpen&&!StartChapter(),"failed score save preserves result across all exit paths");
            challengeStorageReady=true;MainMenu();require(State==RunState.Ready,"result exit succeeds after score storage recovers");
        }
    }
}

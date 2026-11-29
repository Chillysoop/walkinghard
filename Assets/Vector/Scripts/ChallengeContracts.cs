using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed class ChallengeContract
    {
        public readonly string id,name,rule,tip;
        public ChallengeContract(string id,string name,string rule,string tip){this.id=id;this.name=name;this.rule=rule;this.tip=tip;}
        public const int Rules=1;
        public static readonly ChallengeContract[] All={
            new ChallengeContract("rush","Rush Hour","Arrivals bunch into bursts of four, with a longer gap between groups.","Gather a pack, then release your area attacks."),
            new ChallengeContract("freight","Heavy Freight","Arrivals are slower; every second eligible frontliner becomes a heavy.","Stagger and focused damage help break the heavy screen."),
            new ChallengeContract("cargo","Live Cargo","Every third eligible frontliner carries an explosive payload.","Launch a carrier into a packed group.")};
        public static ChallengeContract Find(string id)=>All.FirstOrDefault(c=>c.id==id);
    }
    [Serializable] public sealed class ChallengeRun
    {
        public string id,version;public int rules=ChallengeContract.Rules,arrivalBeat,eligible;public bool mixedVersion;
        public bool Empty=>string.IsNullOrEmpty(id)&&string.IsNullOrEmpty(version)&&(rules==0||rules==ChallengeContract.Rules)&&arrivalBeat==0&&eligible==0&&!mixedVersion;
        public bool Valid()=>ChallengeContract.Find(id)!=null&&rules==ChallengeContract.Rules&&!string.IsNullOrEmpty(version)&&version.Length<=40&&arrivalBeat>=0&&eligible>=0;
    }
    [Serializable] public sealed class ChallengeRecord
    {
        public string contract,version,run;public int rules,score,depth,seed;public bool complete,mixedVersion;public string[] unlocks;
    }
    [Serializable] sealed class ChallengeBook {public int schema=1;public List<ChallengeRecord> records=new List<ChallengeRecord>();}
    public sealed partial class VectorEncounter
    {
        string requestedContract;
        ChallengeBook challengeBook=new ChallengeBook();bool challengeStorageReady=true;
        public bool ContractsOpen {get;private set;}
        public int ContractSelection {get;private set;}
        public string ContractMessage {get;private set;}="";
        public bool ContractStartAvailable=>officeStorageReady&&challengeStorageReady;
        public ChallengeContract ActiveContract=>ChapterActive?ChallengeContract.Find(chapterRun.contract?.id):null;
        bool ContractEncounter=>ActiveContract!=null&&JourneyActive&&!ChapterEncounter.boss;
        string ContractPath=>Path.Combine(SaveDirectory,"contracts.json");
        public void OpenContracts(){if(State!=RunState.Ready||OfficeOpen)return;ContractsOpen=true;LoadChallengeRecords();}
        public void CloseContracts()=>ContractsOpen=false;
        public void SelectContract(int index)=>ContractSelection=Mathf.Clamp(index,0,ChallengeContract.All.Length-1);
        public bool StartSelectedContract()=>ContractsOpen&&StartChapter(ChallengeContract.All[ContractSelection].id);
        public ChallengeRecord BestContract(string id)=>challengeBook.records.FirstOrDefault(r=>r.contract==id&&r.rules==ChallengeContract.Rules&&r.version==Application.version&&!r.mixedVersion);
        static bool ValidChallengeRecord(ChallengeRecord r)=>r!=null&&ChallengeContract.Find(r.contract)!=null&&r.rules>0&&!string.IsNullOrEmpty(r.version)&&r.version.Length<=40&&Guid.TryParse(r.run,out _)&&r.score>=0&&r.depth>=0&&r.depth<=21&&(!r.complete||r.depth==21)&&r.unlocks!=null&&r.unlocks.Length<=Constellation.Nodes.Length&&r.unlocks.Distinct().Count()==r.unlocks.Length&&r.unlocks.All(id=>Constellation.Nodes.Any(n=>n.item==id));
        void LoadChallengeRecords()
        {
            challengeBook=new ChallengeBook();challengeStorageReady=true;ContractMessage="";
            if(!File.Exists(ContractPath))return;
            foreach(string path in new[]{ContractPath,ContractPath+".bak"})
            {
                try
                {
                    if(new FileInfo(path).Length>1000000)throw new InvalidOperationException("Oversized contract records");
                    var data=JsonUtility.FromJson<ChallengeBook>(File.ReadAllText(path));
                    if(data==null||data.schema!=1||data.records==null||data.records.Count>512||data.records.Any(r=>!ValidChallengeRecord(r))||data.records.Select(r=>r.contract+"/"+r.rules+"/"+r.version+"/"+r.mixedVersion).Distinct().Count()!=data.records.Count)throw new InvalidOperationException("Invalid contract records");
                    challengeBook=data;if(path!=ContractPath)ContractMessage="Recovered scores from backup.";return;
                }
                catch(Exception){ }
            }
            challengeStorageReady=false;ContractMessage="Contract scores could not be read. Saved files are preserved.";
        }
        bool SaveChallengeResult()
        {
            if(ActiveContract==null||State!=RunState.Complete&&State!=RunState.Defeated||qa||simulation)return true;
            if(!challengeStorageReady)return false;
            var c=chapterRun.contract;bool mixed=c.mixedVersion||c.version!=Application.version;
            var next=JsonUtility.FromJson<ChallengeBook>(JsonUtility.ToJson(challengeBook));
            var record=next.records.FirstOrDefault(r=>r.contract==c.id&&r.rules==c.rules&&r.version==c.version&&r.mixedVersion==mixed);
            bool won=State==RunState.Complete;int depth=won?21:Math.Max(0,Wave-1);
            if(record!=null&&record.score>=Score.Banked&&record.depth>=depth&&(!won||record.complete))return true;
            if(record==null){record=new ChallengeRecord{contract=c.id,version=c.version,rules=c.rules,mixedVersion=mixed};next.records.Add(record);}
            if(record.run==null||Score.Banked>record.score){record.score=Score.Banked;record.run=chapterRun.id;record.seed=Seed;record.unlocks=chapterRun.unlocks.OrderBy(x=>x,StringComparer.Ordinal).ToArray();}
            record.depth=Math.Max(record.depth,depth);record.complete|=won;
            try{AtomicWrite(ContractPath,JsonUtility.ToJson(next));challengeBook=next;ContractMessage=mixed?"Score saved separately for this resumed version.":"Contract score saved.";return true;}
            catch(Exception e){ContractMessage="Score could not be saved. Retry before leaving.";Debug.LogWarning("CONTRACT_SAVE: "+e.Message);return false;}
        }
        void BeginContractEncounter(){if(chapterRun?.contract!=null){chapterRun.contract.arrivalBeat=0;chapterRun.contract.eligible=0;}}
        float ContractInterval(float regular,float baseInterval)
        {
            if(!ContractEncounter)return regular;
            if(ActiveContract.id=="rush")return baseInterval*JourneyArrivalScale*(++chapterRun.contract.arrivalBeat%4==0?3.4f:.2f);
            return ActiveContract.id=="freight"?regular*1.55f:regular;
        }
        void ContractHeavy(ref bool heavy,bool shooter,bool champion,CrewRole crew,FormationBeat formation)
        {
            if(!ContractEncounter||ActiveContract.id!="freight"||champion||shooter||crew!=CrewRole.None||formation!=null&&formation.role!=FormationRole.Raider&&formation.role!=FormationRole.Heavy)return;
            if(++chapterRun.contract.eligible%2==0)heavy=true;
        }
        void ContractCargo(Enemy e,bool champion)
        {
            if(!ContractEncounter||ActiveContract.id!="cargo"||e.boss||champion||e.shooter||e.crew!=CrewRole.None||e.shieldBearer||e.volatileCarrier)return;
            if(++chapterRun.contract.eligible%3!=0)return;
            e.volatileCarrier=true;VolatileCarriersSpawned++;e.rig.EncounterEquipment(false,true);
        }
    }
}

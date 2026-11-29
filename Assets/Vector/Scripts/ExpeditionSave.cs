using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    [Serializable] public sealed class SavedRoadFork {public Vector3 origin;public int side;}
    [Serializable] public sealed class ExpeditionCheckpoint
    {
        public int schema=18;
        public JourneyPacingLog pacing;
        public string rules="continuance-1",tuning;
        public bool chapterMode;public ChapterRun chapter;
        public ExpeditionPlan itinerary;
        public int wave;
        public SavedGraph graph;
        public SavedBody hero;
        public List<SavedBody> actors=new List<SavedBody>();
        public List<SavedRoadFork> roads=new List<SavedRoadFork>();
        public Vector3 cameraPosition;public Quaternion cameraRotation;public float cameraFov;public bool muted;
    }
    [Serializable] public sealed class ExpeditionArchive {public List<int> records=new List<int>();}
    public sealed partial class VectorEncounter
    {
        const string CheckpointFields=@"
State Deck Seed Wave OpeningPicks UltimateAutomatic HoldCheckpointAfterPick UltimateRemaining UltimateCasts TempestHits ultimateDue ultimateDeadlines
PairedCasts IndependentTargets Severs Reloads MaxCascadeHop PairSlot ActionStatus Preparation WeaponHits Score itemKills fusedOwners actionSerial currentCredit
CombatSpeed CorpseShoves ArmorBonusHits ArmorPreventedDamage ArmorHealing ReducedMotion Health Elapsed WaveElapsed Kills Spawned Launches CollisionHits CollisionKills
Ragdolls PhysicsContacts WorldContacts LeftEntries RightEntries HorizonEntries VisibleSpawns PeakCrowd HitsTaken AbilityCasts OrderErrors ActiveSlot EventText EventAge CrowdNear SlotCasts Waves FusionHistory
enemies corpses byId flights contacts castTrace spawnRandom combatRandom cameraVelocity clock accumulator spawnTimer actionAge recovery hitStop shake flash heroReact
nextId entryTurn sequencePointer expectedSlot waveKills waveLaunches waveCollisions waveHits actionDelivered ultimateRequested bonusDelivered activeCard pairCard actionItem pairItem actionWeapon pairWeapon pairTarget actionDuration heldWeapon ammunition ultimateTimes actionTarget
pendingDrafts ItemChoices AugmentChoices bossSpawned RoutePending SelectedRoute routedWave routeSpawn ShieldBearersSpawned VolatileCarriersSpawned CarrierDetonations
ForkChoice forkWave forkAge forkStarted forkLockedAge forkOrigin roadCameraRotation
RangedSpawned RangedHits RangedDamage waveRangedSpawned waveRangedHits waveRangedDamage RearBoundaryKills EnvironmentalKills
pendingReloads preparationDuration preparationLabel nativeDuration turnSpeed extensionStep borePending returnPoints backwash reloadTimers
contributions turns breachArmed followBank counterBank amplifierBank tempo momentumUntil reactiveDue followOwner counterOwner salvagerOwner guardArmed redlineTurns
barriers marks setups InteractionNotes RecentPayoff payoffUntil fields anchors motes duelistUntil duelistHits duelistStaggerReady salvageChain followMarks followKind
drains predatorReady LifestealHealing recoilOwner recoilUntil recoilGuard recoilShot
LastWaveFeedback waveContributions waveItemKills waveNotes feedbackStart feedbackResistance feedbackCollisionKills feedbackKills
waitingItem waitingAge countedWait WaitingReason WaitingSlot WaitingPairSlot WaitingRange waitingEnemy waveEntryBeat
ExpeditionActive Salvage Stop eventRandom salvageWave RunHistory";
        bool loadingCheckpoint,checkpointEnded;
        string saveDirectoryOverride;
        public string SaveMessage {get;private set;}="";
        public string ResumeLabel {get;private set;}="";
        ExpeditionArchive archive=new ExpeditionArchive();
        public int ArchiveCount=>archive.records.Count;
        public bool HasOvertimeRecord(int index)=>archive.records.Contains(index);
        public static string OvertimeRecordTitle(int index)=>new[]{"THE UNFINISHED SHIFT","WAGES FOR THE DEAD","THE RESTORATION QUOTA","THE UNCLAIMED LOT","THE PRESSURE DIVIDEND","THE LAST ATTENDANCE","THE SECOND ASSIGNMENT","THE UNDELIVERED"}[index];
        public static string OvertimeRecord(int index)=>new[]{
            "The crew's final request was for a shorter shift. The Continuance granted it by dividing each worker into smaller assignments. The attendance ledger has never recorded an absence.",
            "The payroll office was ordered to keep wages flowing after the evacuation. When no workers remained, it began paying the furnaces. Every cylinder bears the name of someone still listed as employed.",
            "Restoration was measured in returned tools, not returned people. The bay learned to satisfy its quota by dismantling the patients. Someone scratched a new instruction into the shutters: BRING THEM HOME WHOLE.",
            "A tool is declared abandoned when its owner misses three collection appointments. The Registry schedules every appointment during mandatory work. Iven has been buying back names as well as equipment.",
            "The furnace's emergency valves were once paid for by a public fund. Their recoverable brass now counts toward private production targets. The repair crew keeps opening them anyway. Heat reaches the homes because someone ignores the ledger.",
            "The attendance register has no field for evacuation. Freed workers remain marked absent until their next shift. One of them carries a completion plate with its date still blank. There used to be a way to finish.",
            "The Reclamation Press has reassigned every tool in the Foundry. Its register still carries the first owner of each. Iven says the machine was designed to recover value. Someone else taught it to remember names.",
            "Dispatch refused the last evacuation because the recipients were already marked absent. The undelivered equipment outlived them. Mara has written a new address on the crate: whoever is still walking."
        }[index];
        string SaveDirectory=>saveDirectoryOverride??Path.Combine(Application.persistentDataPath,"Expedition");
        string SavePath=>Path.Combine(SaveDirectory,"checkpoint.json");
        public bool HasCheckpoint=>!retiredCheckpoint&&File.Exists(SavePath);
        void InitializeExpeditionStorage(string[] args)
        {
            int at=Array.IndexOf(args,"-saveDirectory");if(at>=0&&at+1<args.Length)saveDirectoryOverride=Path.GetFullPath(args[at+1]);
            try{string path=Path.Combine(SaveDirectory,"archive.json");if(File.Exists(path))archive=JsonUtility.FromJson<ExpeditionArchive>(File.ReadAllText(path))??new ExpeditionArchive();}
            catch(Exception){archive=new ExpeditionArchive();}
            archive.records=(archive.records??new List<int>()).Where(i=>i>=0&&i<8).Distinct().ToList();
            legacyReviewAccess=Array.Exists(args,a=>a.EndsWith("Review",StringComparison.Ordinal)||a=="-vectorQA");
            LoadOffice();LoadChallengeRecords();RetireOldCheckpoint();RefreshResumeLabel();
        }
        void RefreshResumeLabel()
        {
            ResumeLabel="";if(!HasCheckpoint)return;
            try{var saved=ReadCheckpoint();ResumeLabel="RESUME · "+(saved.chapter?.contract==null?"CHECKPOINT":ChallengeContract.Find(saved.chapter.contract.id).name.ToUpperInvariant())+" "+saved.wave;}
            catch(Exception){ResumeLabel="RESUME · CHECK SAVE";}
        }
        static void AtomicWrite(string path,string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));string temp=path+".tmp";
            using(var stream=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None))
            {var bytes=new System.Text.UTF8Encoding(false).GetBytes(text);stream.Write(bytes,0,bytes.Length);stream.Flush(true);}
            if(File.Exists(path))File.Replace(temp,path,path+".bak");else File.Move(temp,path);
        }
        ExpeditionCheckpoint ReadCheckpoint()
        {
            var info=new FileInfo(SavePath);if(info.Length>64000000)throw new InvalidOperationException("Checkpoint too large");
            var data=JsonUtility.FromJson<ExpeditionCheckpoint>(File.ReadAllText(SavePath));
            if(data==null||!(data.schema==1&&data.rules=="expedition-stops-1"||data.schema==2&&data.rules=="cinderworks-crews-1"||data.schema==3&&data.rules=="shift-foreman-1"||data.schema==4&&data.rules=="cinderworks-variety-1"||data.schema==5&&data.rules=="cinderworks-chapter-1"||(data.schema>=6&&data.schema<=18)&&data.rules=="continuance-1")||data.wave<1||data.wave>(data.schema>=6?21:7)||data.actors.Count>3000||data.roads.Count>(data.schema>=6?9:2))throw new InvalidOperationException("Unsupported checkpoint");
            // Unity serializes null nested records as empty objects; normalize only that exact sentinel.
            if(data.chapter?.contract?.Empty==true)data.chapter.contract=null;
            if(data.schema<17&&data.chapter?.contract!=null)throw new InvalidOperationException("Contract in legacy checkpoint");
            if(data.schema<18&&data.itinerary!=null)data.itinerary.middleDistrict=1;
            if(data.schema>=4&&(data.itinerary==null||!data.itinerary.Valid()))throw new InvalidOperationException("Invalid expedition itinerary");
            if(!data.chapterMode)data.chapter=null;
            if(data.chapterMode&&(data.chapter==null||!data.chapter.Valid()||data.wave>(data.chapter.definition==LongJourney.Id?21:6)))throw new InvalidOperationException("Invalid chapter checkpoint");
            if(data.chapterMode&&data.itinerary.waves.Length!=(data.chapter.definition==LongJourney.Id?21:8))throw new InvalidOperationException("Chapter itinerary differs");
            if(data.schema>=10&&(data.pacing==null||!data.pacing.Valid()))throw new InvalidOperationException("Invalid journey timing");
            return data;
        }
        CheckpointGraph GraphCodec()
        {
            var basics=new AbilityDeck(1);
            return new CheckpointGraph(typeof(VectorEncounter),CheckpointFields,id=>id=="basic0"?basics.Basics[0].def:id=="basic1"?basics.Basics[1].def:LoadoutCatalog.Find(id));
        }
        ExpeditionCheckpoint CaptureCheckpoint()
        {
            if(State!=RunState.Drafting||!ExpeditionActive||FastSimulation)throw new InvalidOperationException("Save requires an expedition checkpoint");
            var saved=new ExpeditionCheckpoint{pacing=CaptureJourneyPacing(),chapterMode=ChapterActive,chapter=chapterRun,wave=Wave,itinerary=expeditionPlan,tuning=JsonUtility.ToJson(tuning),graph=GraphCodec().Capture(this),hero=heroPhysics.CaptureBody(),cameraPosition=cameraRig.transform.position,cameraRotation=cameraRig.transform.rotation,cameraFov=cameraRig.fieldOfView,muted=fx.muted};
            foreach(var e in enemies.Concat(corpses))saved.actors.Add(e.physics.CaptureBody());
            foreach(var fork in roads.Forks)saved.roads.Add(new SavedRoadFork{origin=fork.Origin,side=roads.Path.Contains(fork.Left)?0:1});
            return saved;
        }
        public bool SaveCheckpoint()
        {
            if(!ExpeditionActive||loadingCheckpoint||State!=RunState.Drafting||FastSimulation||simulation||qa)return false;
            try{if(!SyncChapterProgress())return false;var data=CaptureCheckpoint();AtomicWrite(SavePath,JsonUtility.ToJson(data));retiredCheckpoint=false;ResumeLabel="RESUME · CHECKPOINT "+Wave;SaveMessage="Checkpoint saved";return true;}
            catch(Exception e){SaveMessage="Could not save checkpoint. Your previous save is kept.";Debug.LogWarning("CHECKPOINT_SAVE: "+e.Message);return false;}
        }
        public bool ResumeExpedition()
        {
            bool replacing=false;
            try
            {
                var saved=ReadCheckpoint();if((!saved.chapterMode||saved.chapter?.definition!=LongJourney.Id)&&!legacyReviewAccess){RetireOldCheckpoint();return false;}var codec=GraphCodec();codec.Decode(saved.graph,saved.schema==1,saved.schema<3,saved.schema<4,saved.schema<6,saved.schema<7,saved.schema<8,saved.schema<9,saved.schema<11,saved.schema<12,saved.schema<13,saved.schema<14,saved.schema<15,saved.schema<16);
                if((RunState)codec.Root("State")!=RunState.Drafting||!(bool)codec.Root("ExpeditionActive")||(int)codec.Root("Wave")!=saved.wave)throw new InvalidOperationException("Invalid checkpoint state");
                ValidateDistrictEvent((ExpeditionStop)codec.Root("Stop"),(AbilityDeck)codec.Root("Deck"));
                ValidateRebounds((List<Flight>)codec.Root("flights"));
                var savedEnemies=((List<Enemy>)codec.Root("enemies")).Concat((List<Enemy>)codec.Root("corpses")).ToArray();
                if(savedEnemies.Any(e=>!ValidCrossing(e.crossing)))throw new InvalidOperationException("Invalid formation approach");
                if(savedEnemies.Any(e=>!float.IsFinite(e.salvoStaggerUntil)||e.salvoStaggerUntil<0))throw new InvalidOperationException("Invalid recent-stagger time");
                if(savedEnemies.Length!=saved.actors.Count||savedEnemies.Select(e=>e.id).Distinct().Count()!=savedEnemies.Length||saved.actors.Select(e=>e.id).Distinct().Count()!=saved.actors.Count||savedEnemies.Any(e=>!saved.actors.Any(a=>a.id==e.id)))throw new InvalidOperationException("Invalid actor references");
                foreach(var body in saved.actors.Concat(new[]{saved.hero}))
                {
                    bool Finite(Vector3 v)=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z)&&v.sqrMagnitude<10000000;
                    if(body.bones==null||body.bones.Length!=11||!Finite(body.position)||!Finite(body.velocity)||body.bones.Any(b=>!Finite(b.position)||!Finite(b.velocity))||body.caps.Any(c=>c.bone<0||c.bone>=11))throw new InvalidOperationException("Invalid body snapshot");
                }
                replacing=true;loadingCheckpoint=true;ExpeditionActive=true;Begin(true);JsonUtility.FromJsonOverwrite(saved.tuning,tuning);codec.Apply(this);if(!saved.graph.roots.Any(r=>r.name=="RunHistory"))RunHistory=new RunHistoryData{complete=false};expeditionPlan=saved.schema<4?ExpeditionPlan.Create(Seed,true):saved.itinerary;chapterRun=saved.chapter;if(chapterRun?.contract!=null)chapterRun.contract.mixedVersion|=chapterRun.contract.version!=Application.version;chapterRequested=chapterRun!=null;BindChapterRewards();OfficeOpen=ContractsOpen=false;roads.ForwardOnly=JourneyActive;
                foreach(var map in saved.roads){var fork=roads.Split(map.origin,0);roads.Follow(fork,map.side);forkVisual=fork;}
                RefreshExpeditionRoads();
                Deck.Fused+=MergeKillCounts;
                hero.Equipment(Deck.Has(AbilityId.MassDriver),Deck.Pinball);hero.EquipWeapons(Deck.WeaponFor(Deck.Basics[0]).def.weapon,Deck.WeaponFor(Deck.Basics[1]).def.weapon,Deck.TwoHanded);hero.WeaponIdentity(Deck.WeaponFor(Deck.Basics[0]),Deck.WeaponFor(Deck.Basics[1]));heroPhysics.RestoreBody(saved.hero);
                foreach(var e in enemies.Concat(corpses))
                {
                    var body=saved.actors.Single(b=>b.id==e.id);e.rig=new FighterRig(body.name,actors,false,e.heavy,e.id^Seed);e.rig.Root.localScale=body.scale;
                    if(e.shooter)e.rig.RangedEquipment();if(e.boss&&body.scale.x>3)e.rig.PursuerArmor();e.rig.EncounterEquipment(e.shieldBearer,e.volatileCarrier);
                    e.rig.CrewEquipment(e.crew);
                    if(e.durability?.champion==true){if(e.districtChampion!=null){e.rig.DistrictChampionEquipment(e.districtChampion.kind);e.rig.DistrictChampionPose(e.districtChampion.kind,e.districtChampion.phase,e.durability.pressure,!ChampionBraced(e));}else{e.rig.ChampionEquipment();e.rig.ChampionPose(ChampionBraced(e),e.durability.pressure);}}
                    if(e.journeyBoss?.kind>0){var b=e.journeyBoss;e.rig.JourneyBossEquipment(b.kind);e.rig.JourneyBossPose(b.kind,b.links.Count,JourneyBossCommitted(e),b.phase==3&&(b.kind==2||b.broken));}
                    else if(e.sluice!=null){e.rig.SluicekeeperEquipment();e.rig.SluicekeeperPose(e.sluice.phase==3,e.foreman.pressure,e.sluice.phase==2?Mathf.Clamp01(e.sluice.age/1.8f):0);}
                    else if(e.foreman!=null){e.rig.ForemanEquipment();if(e.rig.Root.name.Contains("BELL FOREMAN"))e.rig.SpecialistEquipment(CrewRole.Bellkeeper);e.rig.ForemanPose(e.foreman.stage==1,e.foreman.stage==2,e.foreman.pressure);}
                    e.physics=new FighterPhysics(e.rig,e.id,this,false,e.heavy);e.physics.RestoreBody(body);if(FloodworksJourney)ConfigureFloodworksActor(e,null);
                }
                foreach(var body in corpses)if(body.rig.Root.gameObject.activeSelf)SetBodyWalkCollision(body,body.freightLeft>0||flights.Any(f=>f.body==body));
                cameraRig.transform.position=saved.cameraPosition;cameraRig.transform.rotation=saved.cameraRotation;cameraRig.fieldOfView=saved.cameraFov;fx.muted=saved.muted;fx.SetReducedMotion(ReducedMotion);
                RefreshFloodworksAppearance();ShowStopProp();Physics.SyncTransforms();checkpointEnded=false;loadingCheckpoint=false;RestoreJourneyPacing(saved.schema>=10?saved.pacing:null);hud?.RestoreFusionFeedback();SaveMessage="Checkpoint restored";return true;
            }
            catch(Exception e){loadingCheckpoint=false;if(replacing){ExpeditionActive=false;State=RunState.Ready;}SaveMessage="Could not load this checkpoint. The save and backup are kept.";Debug.LogWarning("CHECKPOINT_LOAD: "+e.Message);return false;}
        }
        public void SuspendExpedition()
        {
            if(!SaveCheckpoint())return;ExpeditionActive=false;State=RunState.Ready;OfficeOpen=chapterRun!=null;
        }
        void FinishExpeditionStorage()
        {
            if(!ExpeditionActive||checkpointEnded||State!=RunState.Complete&&State!=RunState.Defeated)return;
            if(!SyncChapterProgress()||!SaveChallengeResult())return;checkpointEnded=true;
            if(qa||simulation)return;SaveFinishedJourneyTiming();
            try{if(File.Exists(SavePath))File.Delete(SavePath);if(File.Exists(SavePath+".bak"))File.Delete(SavePath+".bak");ResumeLabel="";SaveMessage="Expedition ended";}
            catch(Exception e){Debug.LogWarning("CHECKPOINT_END: "+e.Message);}
        }
        void RecordOvertime(int variant)
        {
            if(archive.records.Contains(variant))return;archive.records.Add(variant);
            try{AtomicWrite(Path.Combine(SaveDirectory,"archive.json"),JsonUtility.ToJson(archive));}
            catch(Exception e){Debug.LogWarning("ARCHIVE_SAVE: "+e.Message);}
        }
        void OnApplicationQuit(){SaveCheckpoint();}
    }
}

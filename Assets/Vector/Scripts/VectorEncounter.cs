using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace VectorGame
{
    public sealed partial class VectorEncounter : MonoBehaviour
    {
        public enum RunState { Ready, Drafting, Running, Paused, Complete, Defeated, Revealing }
        public CombatTuning tuning;
        public RunState State {get;private set;}=RunState.Ready;
        public AbilityDeck Deck {get;private set;}
        public int Seed {get;private set;}
        public int Wave {get;private set;}=1;
        public int OpeningPicks {get;private set;}
        public bool OpeningDraft=>OpeningPicks<2;
        public bool UltimateAutomatic {get;private set;}=true;
        public bool HoldCheckpointAfterPick {get;set;}
        public float UltimateCooldown=>Deck?.Ultimate==null?0:LoadoutCatalog.Cooldown(Deck.Ultimate);
        public float UltimateRemaining {get;private set;}
        public bool UltimateQueued=>Deck.Ultimate!=null&&UltimateRemaining<=0&&(UltimateAutomatic||ultimateRequested);
        public int UltimateCasts {get;private set;}
        public int TempestHits {get;private set;}
        float ultimateDue;
        readonly List<float> ultimateDeadlines=new List<float>();
        public int PairedCasts {get;private set;}
        public int IndependentTargets {get;private set;}
        public int Severs {get;private set;}
        public int Reloads {get;private set;}
        public int MaxCascadeHop {get;private set;}
        public int PairSlot {get;private set;}=-1;
        public string ActionStatus {get;private set;}="";
        public float Preparation {get;private set;}
        public int[] WeaponHits {get;}=new int[6];
        public ComboScore Score {get;private set;}=new ComboScore();
        readonly Dictionary<LoadoutItem,int> itemKills=new Dictionary<LoadoutItem,int>();
        readonly Dictionary<LoadoutItem,LoadoutItem> fusedOwners=new Dictionary<LoadoutItem,LoadoutItem>();
        LoadoutItem KillOwner(LoadoutItem item){while(item!=null&&fusedOwners.TryGetValue(item,out var next))item=next;return item;}
        public int KillsFor(LoadoutItem item){item=KillOwner(item);return item!=null&&itemKills.TryGetValue(item,out int value)?value:0;}
        public int ActionKills(LoadoutItem item)=>KillsFor(item?.def.kind==ItemKind.Basic?Deck.WeaponFor(item):item);
        public float CombatSpeed {get;private set;}=1;
        public float EffectiveCombatSpeed=>ForkApproach?Mathf.Min(1,CombatSpeed):CombatSpeed;
        public int CorpseShoves {get;private set;}
        public int ArmorBonusHits {get;private set;}
        public float ArmorPreventedDamage {get;private set;}
        public float ArmorHealing {get;private set;}
        public int RetainedBodies=>corpses.Count;
        public void SetCombatSpeed(float speed){if(speed==.5f||speed==1||speed==2||speed==4)CombatSpeed=speed;}
        sealed class KillCredit {public LoadoutItem item,weapon;public int action,hop;public bool derived,augment;}
        KillCredit currentCredit;int actionSerial;
        public bool ReducedMotion {get;private set;}
        public bool Muted=>fx!=null&&fx.muted;
        public float Health {get;private set;}
        public float MaxHealth=>tuning.heroHealth+(Deck?.MaxHealthBonus??0);
        public float Elapsed {get;private set;}
        public float WaveElapsed {get;private set;}
        public bool CleaningUp=>WaveElapsed>=ArrivalDuration;
        public float WaveRemaining=>Mathf.Max(0,(CleaningUp?ArrivalDuration+tuning.cleanupWindow:ArrivalDuration)-WaveElapsed);
        public int Kills {get;private set;}
        public int Spawned {get;private set;}
        public int Launches {get;private set;}
        public int CollisionHits {get;private set;}
        public int CollisionKills {get;private set;}
        public int Ragdolls {get;private set;}
        public int PhysicsContacts {get;private set;}
        public int WorldContacts {get;private set;}
        public int LeftEntries {get;private set;}
        public int RightEntries {get;private set;}
        public int HorizonEntries {get;private set;}
        public int VisibleSpawns {get;private set;}
        public int PeakCrowd {get;private set;}
        public int HitsTaken {get;private set;}
        public int AbilityCasts {get;private set;}
        public int OrderErrors {get;private set;}
        public int ActiveSlot {get;private set;}=-1;
        public int NextSlot=>Deck?.NextOccupied(sequencePointer)??-1;
        public float ActionProgress=>ActiveSlot<0?0:Mathf.Clamp01(actionAge/Mathf.Max(.01f,actionDuration));
        public string EventText {get;private set;}="";
        public float EventAge {get;private set;}=99;
        public int EnemyCount=>enemies.Count;
        public int CrowdNear {get;private set;}
        public Vector3 HeroPosition=>hero.Root.position;
        public float DamageFlash=>flash;
        public readonly int[] SlotCasts=new int[5];
        public readonly List<WaveReport> Waves=new List<WaveReport>();
        public sealed class FusionResult {public ItemDefinition definition;public int before,after;}
        public readonly List<FusionResult> FusionHistory=new List<FusionResult>();
        public string NextThreat=>EncounterPreview;

        sealed class Enemy
        {
            public int id;public FighterRig rig;public FighterPhysics physics;
            public float salvoStaggerUntil;
            public FormationCrossing crossing;
            public float maxHealth,health,stun,cooldown,attack=-1,deathAge=-1,radius,orbit,phase,react;
            public RivetControl rivet;
            public ImpactReaction reaction;public float reactionLeft,reactionPulse;
            public bool engaged,heavy,delivered,entering,boss,shooter;
            public bool shieldBearer,volatileCarrier,detonated;
            public float shieldOpenUntil;
            public bool repositioning;
            public float pressure,lastDamageTime=-1000,previousDamageTime=-1000;
            public KillCredit lastPushCredit;
            public Vector3 doorway,cachedPosition;
            public CrewRole crew;
            public float crewClock,crewCooldown,crewVfx,crewNotice,crewGuard,crewGuardUntil,freightLeft;
            public int crewTarget,crewUses,freightSource;
            public Vector3 crewAim,crewOrigin,freightPrevious;
            public bool freightHitHero;
            public List<int> freightHits;
            public ForemanState foreman;public SluiceState sluice;public SpecialistState specialist;
            public DurabilityState durability;public JourneyBossState journeyBoss;public DistrictChampionState districtChampion;
        }
        sealed class Flight
        {
            public Enemy body;public float age,trail;public Vector3 previous;
            public Cascade chain;public int hop;public float energy=1;
            public LoadoutItem reboundOwner;public float reboundDamage,reboundAtAge;
        }
        sealed class Cascade {public KillCredit credit;public int remaining=6;public readonly HashSet<int> hit=new HashSet<int>();}
        struct Contact {public int source,target;public float speed;public Vector3 point;}
        readonly List<Enemy> enemies=new List<Enemy>();
        readonly List<Enemy> corpses=new List<Enemy>();
        readonly Dictionary<int,Enemy> byId=new Dictionary<int,Enemy>();
        readonly List<Flight> flights=new List<Flight>();
        readonly List<Contact> contacts=new List<Contact>();
        readonly List<int> castTrace=new List<int>();
        bool defaultArmoredStyle;
        FighterRig hero;FighterPhysics heroPhysics;CombatEffects fx;Camera cameraRig;Transform actors;
        System.Random spawnRandom,combatRandom;
        Vector3 cameraVelocity;
        SimulationMode previousSimulation;
        float clock,accumulator,spawnTimer,actionAge,recovery,hitStop,shake,flash,heroReact;
        int nextId,entryTurn,sequencePointer,expectedSlot,waveKills,waveLaunches,waveCollisions,waveHits;
        bool actionDelivered,qa,reported,forcedSeed,qaDraftChecks=true,qaManualChecks=true,ultimateRequested,bonusDelivered;
        AbilityCard activeCard,pairCard;
        LoadoutItem actionItem,pairItem,actionWeapon,pairWeapon;
        Enemy pairTarget;
        float actionDuration;
        WeaponKind heldWeapon=WeaponKind.Fists;
        readonly Dictionary<LoadoutItem,int> ammunition=new Dictionary<LoadoutItem,int>();
        readonly List<float> ultimateTimes=new List<float>();
        Enemy actionTarget;
        string qaPath,qaBuild="sequence";
        bool qaHoldCheckpoint,qaHolding;
        PrototypeHUD hud;
        CinderworksWorld regionalWorld;
        int qaManualPhase,qaHeldCasts;

        void Awake()
        {
            if(tuning==null)tuning=Resources.Load<CombatTuning>("CombatTuning");
            if(tuning==null)tuning=ScriptableObject.CreateInstance<CombatTuning>();
            var args=Environment.GetCommandLineArgs();originalFormations=Array.IndexOf(args,"-originalFormations")>=0;ConfigureSimulation(args);qa=simulation||Array.IndexOf(args,"-vectorQA")>=0;
            InitializeExpeditionStorage(args);
            if(qa)Application.logMessageReceived+=(message,trace,type)=>{if(type==LogType.Exception)Application.Quit(3);};
            qaHoldCheckpoint=qa&&Array.IndexOf(args,"-qaHoldCheckpoint")>=0;
            for(int i=0;i<args.Length-1;i++)
            {
                if(args[i]=="-qaOutput")qaPath=args[i+1];
                if(args[i]=="-qaBuild")qaBuild=args[i+1];
                if(args[i]=="-seed"&&int.TryParse(args[i+1],out int value)){tuning.seed=value;forcedSeed=true;}
            }
            tuning=Instantiate(tuning);tuning.waveCount=simulation?simulationWaves:qa&&Array.IndexOf(args,"-qaFullRun")<0?(qaBuild=="progression"?4:3):8;
            Seed=tuning.seed;Deck=new AbilityDeck(Seed);
            previousSimulation=Physics.simulationMode;Physics.simulationMode=SimulationMode.Script;
            Physics.defaultSolverIterations=12;Physics.defaultSolverVelocityIterations=8;
            Application.targetFrameRate=qa&&Application.isBatchMode?-1:60;QualitySettings.vSyncCount=qa&&Application.isBatchMode?0:1;
            VisualFactory.Initialize();
            defaultArmoredStyle=!FastSimulation&&Array.IndexOf(args,"-originalLook")<0&&!(Application.isBatchMode&&Array.IndexOf(args,"-nographics")>=0);
            VisualFactory.ArmoredStyle=defaultArmoredStyle;
            VisualFactory.CinderworksStyle=false;
            var world=VisualFactory.Node("Concourse and covered entry passages",transform,Vector3.zero);VisualFactory.World(world);
            regionalWorld=world.gameObject.AddComponent<CinderworksWorld>();
            roads=new PhysicalRoads(world);
            actors=VisualFactory.Node("Fighters",transform,Vector3.zero);
            hero=new FighterRig("The Walker",actors,true,lightweight:FastSimulation);heroPhysics=new FighterPhysics(hero,0,this,true);
            hero.Root.position=new Vector3(0,.04f,0);
            fx=new CombatEffects(VisualFactory.Node("Impacts",transform,Vector3.zero),qa);
            cameraRig=new GameObject("Elevated chase camera").AddComponent<Camera>();cameraRig.tag="MainCamera";
            cameraRig.transform.SetParent(transform);cameraRig.fieldOfView=tuning.cameraFov;cameraRig.nearClipPlane=.1f;cameraRig.farClipPlane=180;
            cameraRig.backgroundColor=new Color(.10f,.17f,.20f);cameraRig.clearFlags=CameraClearFlags.SolidColor;cameraRig.allowHDR=true;
            cameraRig.gameObject.AddComponent<AudioListener>();cameraRig.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            cameraRig.transform.position=HeroPosition+tuning.cameraOffset;AimCamera();
            fx.SetPresentation(defaultArmoredStyle);fx.SetReducedMotion(ReducedMotion);
            Health=tuning.heroHealth;hero.Pose(0,0,-1,0,0,false,0);Physics.SyncTransforms();
            if(!simulation||Array.IndexOf(args,"-fullRunReview")>=0){hud=gameObject.AddComponent<PrototypeHUD>();hud.game=this;}
            if(qa){if(!FastSimulation)CheckCombatMechanics();if(simulation){LoadoutChecks.Run();modelChecks=true;int balanceIndex=Array.IndexOf(args,"-simBalance");if(balanceIndex>=0&&balanceIndex+1<args.Length)BalanceOverrides.Apply(args[balanceIndex+1],tuning);}else{int healthIndex=Array.IndexOf(args,"-qaHealth");if(healthIndex>=0&&healthIndex+1<args.Length&&int.TryParse(args[healthIndex+1],out int qaHealth)&&qaHealth>0)tuning.heroHealth=qaHealth;}if(simulationExpedition)ExpeditionActive=true;Begin();}
            if(Array.IndexOf(args,"-mechanicReview")>=0)StartRequestedMechanicReview();
            if(Array.IndexOf(args,"-combatPreview")>=0)BeginCombatPreview();
            if(Array.IndexOf(args,"-bladeBalance")>=0)StartCoroutine(ReviewBladeBalance());
            if(Array.IndexOf(args,"-pinballReview")>=0)StartCoroutine(ReviewHumanPinball());
            if(Array.IndexOf(args,"-coreBalance")>=0)StartCoroutine(ReviewCoreBalance());
            if(Array.IndexOf(args,"-floodDistrictReview")>=0)StartCoroutine(ReviewFloodDistrict());
            if(Array.IndexOf(args,"-floodBalanceReview")>=0)StartCoroutine(ReviewFloodBalance());
            if(Array.IndexOf(args,"-floodApprovedReview")>=0)StartCoroutine(ReviewFloodApproved());
            if(Array.IndexOf(args,"-sluicekeeperReview")>=0)StartCoroutine(ReviewSluicekeeper());
            if(Array.IndexOf(args,"-floodExpansionReview")>=0)StartCoroutine(ReviewFloodExpansion());
            if(Array.IndexOf(args,"-floodworksReview")>=0)StartCoroutine(ReviewFloodworks());
            if(Array.IndexOf(args,"-floodworksPreview")>=0)OpenFloodworksMenu();
            if(Array.IndexOf(args,"-contractReview")>=0)StartCoroutine(ReviewContracts());
            if(Array.IndexOf(args,"-constellationReview")>=0)StartCoroutine(ReviewConstellation());
            if(Array.IndexOf(args,"-combatFeelReview")>=0)StartCoroutine(ReviewCombatFeel());
            if(Array.IndexOf(args,"-combatPreviewCheck")>=0)StartCoroutine(CheckCombatPreview());
            if(Array.IndexOf(args,"-cinderworksPreview")>=0)BeginCinderworksPreview();
            if(Array.IndexOf(args,"-cinderworksReview")>=0)StartCoroutine(ReviewCinderworks());
            if(Array.IndexOf(args,"-walkingForkReview")>=0)StartCoroutine(ReviewWalkingFork());
            if(Array.IndexOf(args,"-fullRunReview")>=0)StartCoroutine(ReviewFullRun());
            if(Array.IndexOf(args,"-combatFlowReview")>=0)StartCoroutine(ReviewCombatFlow());
            if(Array.IndexOf(args,"-expeditionReview")>=0)StartCoroutine(ReviewExpedition());
            if(Array.IndexOf(args,"-crewReview")>=0)StartCoroutine(ReviewCrews());
            if(Array.IndexOf(args,"-foremanReview")>=0)StartCoroutine(ReviewForeman());
            if(Array.IndexOf(args,"-varietyReview")>=0)StartCoroutine(ReviewExpeditionVariety());
            if(Array.IndexOf(args,"-journeyReview")>=0)StartCoroutine(ReviewJourney());
            if(Array.IndexOf(args,"-formationReview")>=0)StartCoroutine(ReviewFormations());
            if(Array.IndexOf(args,"-districtReview")>=0)StartCoroutine(ReviewDistrictBosses());
            if(Array.IndexOf(args,"-championReview")>=0)StartCoroutine(ReviewDistrictChampions());
            if(Array.IndexOf(args,"-districtEventReview")>=0)StartCoroutine(ReviewDistrictEvents());
            if(Array.IndexOf(args,"-chapterReview")>=0)StartCoroutine(ReviewChapter());
            if(Array.IndexOf(args,"-durabilityReview")>=0)StartCoroutine(ReviewDurability());
            if(Array.IndexOf(args,"-progressionGoalsReview")>=0||Array.IndexOf(args,"-lootPoolAudit")>=0||Array.IndexOf(args,"-progressionReview")>=0||Array.IndexOf(args,"-progressionChecks")>=0||Array.IndexOf(args,"-weaponDiscoveryChecks")>=0||Array.IndexOf(args,"-ragdollStress")>=0)StartCoroutine(ReviewProgression());
        }
        void OnDestroy(){Physics.simulationMode=previousSimulation;}
        void DisposeEnemy(Enemy e){e.rig.Root.gameObject.SetActive(false);Destroy(e.rig.Root.gameObject);byId.Remove(e.id);}
        public void Begin(bool repeatSeed=false)
        {
            if(ChapterActive&&!loadingCheckpoint&&!SyncChapterProgress())return;
            if(CombatPreviewActive&&!startingCombatPreview){BeginCombatPreview(CombatPreviewPreset,CombatPreviewStyle);return;}
            EndTutorial();
            foreach(var e in enemies)DisposeEnemy(e);foreach(var e in corpses)DisposeEnemy(e);
            enemies.Clear();corpses.Clear();byId.Clear();flights.Clear();contacts.Clear();castTrace.Clear();Waves.Clear();fx.Clear();
            if(!repeatSeed)Seed=qa||forcedSeed?tuning.seed:new System.Random(Environment.TickCount).Next(1,int.MaxValue);
            ResetSignatures();ResetRoutes();ResetFinale();ResetExpeditionRun();ResetExpeditionAppearance();checkpointEnded=false;ItemChoices=AugmentChoices=0;pendingDrafts.Clear();bossSpawned=false;Deck=new AbilityDeck(Seed);BindChapterRewards();Deck.Fused+=MergeKillCounts;spawnRandom=new CheckpointRandom(Seed);combatRandom=new CheckpointRandom(Seed^6179);
            Elapsed=WaveElapsed=clock=accumulator=hitStop=shake=flash=heroReact=0;Health=tuning.heroHealth;Wave=1;OpeningPicks=0;UltimateAutomatic=true;UltimateRemaining=UltimateCooldown;ultimateRequested=false;UltimateCasts=PairedCasts=IndependentTargets=Severs=Reloads=MaxCascadeHop=0;ammunition.Clear();ultimateTimes.Clear();ultimateDeadlines.Clear();ultimateDue=UltimateCooldown;TempestHits=0;heldWeapon=WeaponKind.Fists;Score=new ComboScore();itemKills.Clear();fusedOwners.Clear();actionSerial=0;
            Kills=Spawned=Launches=CollisionHits=CollisionKills=Ragdolls=PhysicsContacts=WorldContacts=LeftEntries=RightEntries=HorizonEntries=VisibleSpawns=PeakCrowd=HitsTaken=AbilityCasts=OrderErrors=0;
            CorpseShoves=ArmorBonusHits=0;ArmorPreventedDamage=ArmorHealing=0;FusionHistory.Clear();ResetWaveFeedback();RunHistory=new RunHistoryData();ResetJourneyPacing();
            RangedSpawned=RangedHits=RearBoundaryKills=EnvironmentalKills=0;RangedDamage=0;
            for(int i=0;i<5;i++){SlotCasts[i]=0;WeaponHits[i]=0;}
            nextId=entryTurn=sequencePointer=0;ActiveSlot=-1;recovery=0;reported=false;qaDraftChecks=qaManualChecks=true;qaManualPhase=0;
            // Replace the kinematic motor between runs: a pending MovePosition target must
            // never carry the previous run's world position into the next physics step.
            hero.Root.gameObject.SetActive(false);Destroy(hero.Root.gameObject);
            hero=new FighterRig("The Walker",actors,true,lightweight:FastSimulation);hero.Root.position=new Vector3(0,.04f,0);
            heroPhysics=new FighterPhysics(hero,0,this,true);
            currentCredit=null;actionTarget=pairTarget=null;actionItem=pairItem=actionWeapon=pairWeapon=null;
            pendingReloads.Clear();reloadTimers.Clear();backwash.Clear();returnPoints.Clear();salvageChain=null;
            hero.Equipment(false,false);hero.EquipWeapons(WeaponKind.Fists,WeaponKind.Fists,false);hero.Pose(0,0,-1,0,0,false,0);
            cameraRig.transform.position=HeroPosition+tuning.cameraOffset;cameraVelocity=Vector3.zero;AimCamera();Physics.SyncTransforms();
            State=RunState.Drafting;PairSlot=-1;Preparation=0;Deck.Open(DraftKind.Ability,true);if(simulation)simulationClock.Restart();
            SaveCheckpoint();
        }
        void MergeKillCounts(LoadoutItem keep,LoadoutItem[] consumed)
        {
            foreach(var item in consumed){var from=ContributionFor(item);var to=ContributionFor(keep);to.direct+=from.direct;to.collision+=from.collision;to.control+=from.control;to.absorption+=from.absorption;to.augment+=from.augment;to.healing+=from.healing;to.assists+=from.assists;to.reload+=from.reload;to.preparation+=from.preparation;to.rangeWait+=from.rangeWait;to.outOfReachWait+=from.outOfReachWait;to.obstructedWait+=from.obstructedWait;to.waitEpisodes+=from.waitEpisodes;itemKills[keep]=KillsFor(keep)+KillsFor(item);itemKills.Remove(item);fusedOwners[item]=keep;}
            if(Deck.Items.Contains(keep)&&keep.rank>1)FusionHistory.Add(new FusionResult{definition=keep.def,before=keep.rank-1,after=keep.rank});
        }
        public void SelectOffer(int index){if(State==RunState.Drafting&&!RoutePending&&!StopOpen&&!MiddleDistrictChoiceOpen)Deck.Select(index);}
        public void AssignSlot(int slot){if(State==RunState.Drafting&&!StopOpen&&!MiddleDistrictChoiceOpen)Deck.Assign(slot);}
        public void Reroll(){if(State==RunState.Drafting&&!RoutePending&&!TutorialActive&&!StopOpen&&!MiddleDistrictChoiceOpen){Deck.Reroll();SaveCheckpoint();}}
        public void SwapSlots(int a,int b){if(State==RunState.Drafting&&!StopOpen&&!MiddleDistrictChoiceOpen){Deck.Swap(a,b);SaveCheckpoint();}}
        public bool MoveItem(LoadoutItem item,PlaceKind place,int index=0)
        {
            if(State!=RunState.Drafting||StopOpen||MiddleDistrictChoiceOpen||!TutorialMoveAllowed(item,place,index))return false;var previous=Deck.Ultimate;float maxBefore=MaxHealth;
            bool moved=Deck.Move(item,place,index);
            Health=Mathf.Clamp(Health+MaxHealth-maxBefore,0,MaxHealth);
            if(previous!=Deck.Ultimate){UltimateRemaining=UltimateCooldown;ultimateDue=Elapsed+UltimateCooldown;ultimateRequested=false;}
            if(moved)SaveCheckpoint();return moved;
        }
        public bool ClaimReward(int offer,PlaceKind place,int index,bool continueImmediately=true)
        {
            if(State!=RunState.Drafting||RoutePending||StopOpen||MiddleDistrictChoiceOpen||!TutorialClaimAllowed(offer))return false;var previous=Deck.Ultimate;float maxBefore=MaxHealth;
            if(!Deck.ClaimTo(offer,place,index))return false;
            Health=Mathf.Clamp(Health+MaxHealth-maxBefore,0,MaxHealth);
            if(previous!=Deck.Ultimate){UltimateRemaining=UltimateCooldown;ultimateDue=Elapsed+UltimateCooldown;ultimateRequested=false;}
            ClaimNewPattern(Deck.Offers[offer].def);SaveCheckpoint();if(continueImmediately&&!TutorialActive)ConfirmDraft();return true;
        }
        public bool AutoEquip(LoadoutItem item)
        {
            if(State!=RunState.Drafting||StopOpen||MiddleDistrictChoiceOpen||item==null)return false;
            if(item.def.kind==ItemKind.Augment)
            {
                var hosts=System.Linq.Enumerable.ToArray(Deck.CompatibleHosts(item.def));
                bool attached=hosts.Length==1&&TutorialAttachAllowed(hosts[0])&&Deck.Attach(item,hosts[0]);if(attached)SaveCheckpoint();return attached;
            }
            Deck.SuggestedPlace(item.def,out var place,out int index);return index!=-2&&MoveItem(item,place,index);
        }
        public void AcceptSelectedReward(bool continueImmediately=true)
        {
            if(State!=RunState.Drafting)return;
            if(Deck.RewardClaimed){ConfirmDraft();return;}
            if(Deck.Selected<0)return;
            if(Deck.Offers[Deck.Selected].def.kind==ItemKind.Augment)
            {
                var hosts=System.Linq.Enumerable.ToArray(Deck.CompatibleHosts(Deck.Offers[Deck.Selected].def));
                if(hosts.Length==1){ClaimAugmentToHost(Deck.Selected,hosts[0],continueImmediately);return;}
            }
            Deck.SuggestedPlace(Deck.Offers[Deck.Selected].def,out var place,out int index);
            if(index==-2&&!System.Linq.Enumerable.Any(Deck.CompatibleHosts(Deck.Offers[Deck.Selected].def))){place=PlaceKind.Inventory;index=0;}
            if(index==-2)return;
            if(Deck.SelectedSlot>=0&&Deck.Offers[Deck.Selected].def.kind==ItemKind.Ability){place=PlaceKind.Sequence;index=Deck.SelectedSlot;}
            ClaimReward(Deck.Selected,place,index,continueImmediately);
        }
        public void ConfirmDraft()
        {
            if(FloodworksActive){ContinueFloodworks();return;}
            if(TutorialActive){TutorialNext();return;}
            if(State!=RunState.Drafting||RoutePending||StopOpen||MiddleDistrictChoiceOpen)return;
            if(!Deck.RewardClaimed){Deck.Claim();SaveCheckpoint();return;}
            SaveCheckpoint();CompleteDraft();SaveCheckpoint();
        }
        void BeginWave()
        {
            ResetBladeDancer();BeginContractEncounter();routeSpawn=waveEntryBeat=0;
            hero.EquipWeapons(Deck.WeaponFor(Deck.Basics[0]).def.weapon,Deck.WeaponFor(Deck.Basics[1]).def.weapon,Deck.TwoHanded);
            hero.WeaponIdentity(Deck.WeaponFor(Deck.Basics[0]),Deck.WeaponFor(Deck.Basics[1]));
            if(qa)QABeginWeapons();
            WaveElapsed=0;accumulator=0;spawnTimer=.65f;ActiveSlot=PairSlot=-1;Preparation=0;sequencePointer=0;expectedSlot=Deck.NextOccupied(0);recovery=.15f;
            waveKills=Kills;waveLaunches=Launches;waveCollisions=CollisionHits;waveHits=HitsTaken;
            waveRangedSpawned=RangedSpawned;waveRangedHits=RangedHits;waveRangedDamage=RangedDamage;
            BeginFeedbackWave();BeginIntegrityEncounter();State=RunState.Running;RefreshExpeditionRoads();
            if(ForemanWave){StartForeman();return;}
            if(PursuerWave&&!bossSpawned){StartFinaleReveal();return;}
            if(CurrentFormation!=null)Announce(CurrentFormation.name+" · "+CurrentFormation.cue);
            if(Wave==1&&!FloodworksActive){SpawnEntry(0);SpawnEntry(1);SpawnEntry(2);}
        }
        public void ToggleUltimate(){UltimateAutomatic=!UltimateAutomatic;if(!UltimateAutomatic)ultimateRequested=false;}
        public void RequestUltimate(){if(State==RunState.Running&&Deck.Ultimate!=null&&UltimateRemaining<=0)ultimateRequested=true;}
        public void TogglePause(){if(State==RunState.Running||State==RunState.Revealing){pausedReveal=State==RunState.Revealing;State=RunState.Paused;fx.Sound?.Stop();}else if(State==RunState.Paused)State=pausedReveal?RunState.Revealing:RunState.Running;}
        public void ToggleMotion(){ReducedMotion=!ReducedMotion;fx.SetReducedMotion(ReducedMotion);}
        public void ToggleSound(){fx.muted=!fx.muted;}
        public void Quit(){Application.Quit();}
        public void QueueContact(int source,int target,float speed,Vector3 point)
        {contacts.Add(new Contact{source=source,target=target,speed=speed,point=point});}
        void Announce(string text){EventText=text;EventAge=0;}
        float CombatRange(float min,float max)=>Mathf.Lerp(min,max,(float)combatRandom.NextDouble());
        float SpawnRange(float min,float max)=>Mathf.Lerp(min,max,(float)spawnRandom.NextDouble());
        void Update()
        {
            if(FloodworksMenuOpen){if(Input.GetKeyDown(KeyCode.Escape))CloseFloodworksMenu();return;}
            if(ContractsOpen){foreach(var key in new[]{KeyCode.Return,KeyCode.Escape,KeyCode.LeftArrow,KeyCode.RightArrow})if(Input.GetKeyDown(key))HandleJourneyKey(key);return;}
            if(TutorialActive){StepTutorial(Time.unscaledDeltaTime);return;}
            if(MechanicReview){StepMechanicReview(Time.unscaledDeltaTime);return;}
            if(CombatPreviewActive){StepCombatPreview(Time.unscaledDeltaTime);return;}
            if(!qa&&!OfficeOpen&&!StopOpen&&!MiddleDistrictChoiceOpen&&hud?.ExpeditionOverlayOpen!=true&&hud?.HandleOverlayInput()!=true)
            {
                if(Input.GetKeyDown(KeyCode.Return))HandleJourneyKey(KeyCode.Return);
                if(Input.GetKeyDown(KeyCode.R))HandleJourneyKey(KeyCode.R);
                if(Input.GetKeyDown(KeyCode.T))HandleJourneyKey(KeyCode.T);
                if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Escape))TogglePause();
                if(Input.GetKeyDown(KeyCode.U))ToggleUltimate();
                if(Input.GetKeyDown(KeyCode.F))RequestUltimate();
                if(Input.GetKeyDown(KeyCode.M))ToggleSound();
                if(Input.GetKeyDown(KeyCode.F8))Capture();
                if(Input.GetKeyDown(KeyCode.I)&&State==RunState.Running)hud?.ToggleLiveStats();
                if(RoutePending)
                {
                    if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow))ChooseRoute(ForkLeft);
                    if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow))ChooseRoute(ForkRight);
                }
                if(State==RunState.Drafting)
                {
                    if(Input.GetKeyDown(KeyCode.Alpha1))SelectOffer(0);
                    if(Input.GetKeyDown(KeyCode.Alpha2))SelectOffer(1);
                    if(Input.GetKeyDown(KeyCode.Alpha3))SelectOffer(2);
                    if(Input.GetKeyDown(KeyCode.Q))AssignSlot(0);
                    if(Input.GetKeyDown(KeyCode.W))AssignSlot(1);
                    if(Input.GetKeyDown(KeyCode.E))AssignSlot(2);
                    if(Input.GetKeyDown(KeyCode.D))AssignSlot(3);
                    if(Input.GetKeyDown(KeyCode.C))AssignSlot(4);
                    if(Input.GetKeyDown(KeyCode.Tab))Reroll();
                    if(Input.GetKeyDown(KeyCode.Return)){if(hud==null||!hud.ConfirmWorkbench())AcceptSelectedReward(!HoldCheckpointAfterPick);}
                }
            }
            if(State==RunState.Revealing)StepFinaleReveal(qa&&Application.isBatchMode?RevealDuration:Time.unscaledDeltaTime);
            else if(State==RunState.Running)
            {
                if(qa){for(int i=0;i<(FastSimulation?2048:Application.isBatchMode?8:1)&&State==RunState.Running;i++)AdvanceCombat(1f/60);}
                else AdvanceCombat(Time.unscaledDeltaTime);
            }
            if(qa&&!qaHolding&&State==RunState.Drafting){if(simulation)SimulationDraft();else QADraft();}
            if(qa&&!reported&&(State==RunState.Complete||State==RunState.Defeated))ReportQA();
            FinishExpeditionStorage();
            if(State==RunState.Ready){clock+=Time.deltaTime;hero.Pose(clock,0,-1,0,0,false,0);}
        }
        readonly long[] bodyMotionProfile=new long[3];
        void AdvanceCombat(float realDelta)
        {
            if(State!=RunState.Running)return;
            float budget=Mathf.Min(realDelta,.1f)*EffectiveCombatSpeed;
            if(hitStop>0){float used=Mathf.Min(hitStop,budget);hitStop-=used;budget-=used;}
            accumulator+=budget;
            const float dt=1f/60;
            while(accumulator+0.000001f>=dt&&State==RunState.Running)
            {
                accumulator=Mathf.Max(0,accumulator-dt);Step(dt);
                if(hitStop>0){float used=Mathf.Min(hitStop,accumulator);hitStop-=used;accumulator-=used;if(hitStop>0)break;}
            }
        }
        void Step(float dt)
        {
            if(Controlled!=null&&controlledMetrics!=null){controlledMetrics.missingHealthSeconds+=(MaxHealth-Health)*dt;if(Health<MaxHealth*.5f)controlledMetrics.lowHealthSeconds+=dt;}
            float restored=Mathf.Min(MaxHealth-Health,Deck.Regeneration*dt);Health+=restored;ArmorHealing+=restored;
            Score.Step(dt);clock+=dt;Elapsed+=dt;WaveElapsed+=dt;EventAge+=dt;flash=Mathf.Max(0,flash-dt*2);shake=Mathf.Max(0,shake-dt*2);heroReact=Mathf.Max(0,heroReact-dt*4);
            StepWalkingFork(dt);
            if(qaBuild=="manual"&&qa)QAManual();
            if(Deck.Ultimate!=null&&ActiveSlot!=5)UltimateRemaining=Mathf.Max(0,UltimateRemaining-dt);
            heroPhysics.MovePosition(finaleActive?finaleAnchor:Foreman is Enemy foreman?foreman.foreman.anchor:CleaningUp&&ChampionPresent?HeroPosition:ForkWalkingPosition(tuning.walkSpeed*dt*(ActiveSlot>=0?.62f:1)));
            spawnTimer-=dt;
            if(ForemanWave)ForemanReinforcements();
            else if(spawnTimer<=0&&(!CleaningUp||ChampionDue||ChampionEscort()!=null)&&enemies.Count<tuning.maximumEnemies)
            {
                if(finaleActive){for(int n=0;n<3;n++)SpawnEntry(2);}
                else {SpawnEntry(NextFormationEntry());if((!ContractEncounter||ActiveContract.id=="cargo")&&CurrentFormation==null&&(Wave==1||Wave==3||Wave==6)&&entryTurn%4==0)SpawnEntry(NextFormationEntry());}
                float pressure=FloodworksActive?.5f:((Wave-1)+Mathf.Clamp01(WaveElapsed/ArrivalDuration))/WaveCount;
                float baseInterval=finaleActive?0:Mathf.Lerp(tuning.firstSpawnInterval,tuning.finalSpawnInterval,pressure)*SpawnRange(.85f,1.1f);
                spawnTimer=finaleActive?1.6f:ContractInterval(baseInterval*FormationInterval()*JourneyArrivalScale,baseInterval);
            }
            long perf=System.Diagnostics.Stopwatch.GetTimestamp();StepSignatures(dt);ProfileSim(0,ref perf);StepEnemies(dt);ProfileSim(1,ref perf);StepHero(dt);ProfileSim(2,ref perf);if(qa&&!simulation)QACheckWeapons();if(FastSimulation)StepFastPhysics(dt);else{long m=System.Diagnostics.Stopwatch.GetTimestamp();ShoveWalkingBodies(dt);long n=System.Diagnostics.Stopwatch.GetTimestamp();bodyMotionProfile[0]+=n-m;Physics.SyncTransforms();long q=System.Diagnostics.Stopwatch.GetTimestamp();bodyMotionProfile[1]+=q-n;Physics.Simulate(dt);bodyMotionProfile[2]+=System.Diagnostics.Stopwatch.GetTimestamp()-q;}ProfileSim(3,ref perf);ProcessContacts();ProfileSim(4,ref perf);
            StepFreightBodies(dt);StepBodies(dt);fx.Step(dt);if(FloodworksEnvironment)StepFloodworksPresentation(dt);UpdateCamera(dt);ResolveRearBoundary();ProfileSim(5,ref perf);if(simulation)ValidateSimulationStep(dt);
            CrowdNear=0;foreach(var e in enemies)if(Vector3.Distance(e.rig.Root.position,HeroPosition)<6)CrowdNear++;
            PeakCrowd=Mathf.Max(PeakCrowd,CrowdNear);StepPressureEncounter(dt);
            if(Health<=0){Health=0;Score.Bank();EndTargetWait();CaptureWaveFeedback();FinishIntegrityEncounter(false);State=RunState.Defeated;Announce("OVERRUN");}
            else if(finaleActive&&bossSpawned&&!enemies.Exists(e=>e.boss))FinishWave();
            else if(ForemanWave&&!ForemanPresent)FinishWave();
            else if(CleaningUp&&(enemies.Count==0||WaveElapsed>=ArrivalDuration+tuning.cleanupWindow)&&!EliteBlocked&&!ForemanPresent&&!(PursuerWave&&enemies.Exists(e=>e.boss)))FinishWave();
        }
        void SpawnEntry(int kind,Vector3? stagedPosition=null,CrewRole? forcedCrew=null)
        {
            if(enemies.Count>=tuning.maximumEnemies)return;
            var formationBeat=stagedPosition==null&&forcedCrew==null?CurrentFormation?.Beat(routeSpawn):null;
            if(finaleActive)kind=2;
            if(ActiveRoute==EncounterRoute.ShieldLine&&routeSpawn%4==0)kind=2;
            else if(ActiveRoute==EncounterRoute.VolatileBreach&&routeSpawn%4==0)kind=entryTurn%2;
            bool routed=roads.Forks.Count>0;
            EntryLayout.Door door=kind==3?RearDistrictDoor():kind<2||ForkAwaitingChoice?(routed?roads.Entrance(kind==0?-1:1,HeroPosition,EncounterDirection,cameraRig):EntryLayout.Ahead(kind==0?-1:1,HeroPosition.z,EncounterDirection)):null;
            Vector3 Horizon(){float lane=SpawnRange(-6,6);if(formationBeat!=null)lane=formationBeat.lane;return routed?roads.Horizon(cameraRig,HeroPosition,lane,EncounterDirection):EntryLayout.Horizon(cameraRig,HeroPosition,lane,EncounterDirection);}
            Vector3 p=stagedPosition??(door!=null?door.origin:Horizon());
            Physics.SyncTransforms();
            if(!EntryLayout.Concealed(cameraRig,p)){door=null;p=Horizon();}
            if(!EntryLayout.Concealed(cameraRig,p))throw new InvalidOperationException("No concealed entrance was available.");
            bool boss=PursuerWave&&!bossSpawned&&!finaleActive;bool heavy=boss||(Wave>=3&&spawnRandom.NextDouble()<(Wave%3==0?.28:.16));bool shooter=!heavy&&Wave>=2&&spawnRandom.NextDouble()<CurrentShooterChance;if(boss)bossSpawned=true;
            bool champion=!boss&&ChampionDue;
            var crew=boss?CrewRole.None:champion?(SpawnChampionKind==0?CrewRole.Freight:CrewRole.None):forcedCrew??ChampionEscort()??(formationBeat!=null?FormationCrew(formationBeat):NextCrew());if(crew!=CrewRole.None){heavy=crew==CrewRole.Freight;shooter=false;}if(!boss)RegionalArrival(crew,ref heavy,ref shooter);if(champion){heavy=true;shooter=false;}
            if(formationBeat!=null){heavy=formationBeat.role==FormationRole.Heavy||crew==CrewRole.Freight;shooter=formationBeat.role==FormationRole.Gunner&&enemies.Count(e=>e.shooter)<4;}
            ContractHeavy(ref heavy,shooter,champion,crew,formationBeat);
            var e=new Enemy{id=++nextId,heavy=heavy,boss=boss,shooter=shooter,health=tuning.enemyHealth*(boss?24:EnemyRoleHealth(heavy,crew,champion))*EnemyHealthScale,cooldown=CombatRange(.3f,1.4f),radius=CombatRange(2.4f,3.6f),orbit=combatRandom.NextDouble()<.5?-1:1,phase=CombatRange(0,6.28f),entering=door!=null,doorway=door!=null?door.exit:Vector3.zero};
            if(IsSpecialist(crew))e.radius=crew==CrewRole.Linebreaker?6:7;
            if(shooter)e.radius=6.5f;e.maxHealth=e.health;e.rig=new FighterRig(boss?"Warden":shooter?"Shooter":heavy?"Enforcer":"Raider",actors,false,heavy,e.id^Seed,FastSimulation);e.rig.Root.position=p;if(boss)e.rig.Root.localScale*=1.4f;
            if(shooter)e.rig.RangedEquipment();
            e.crew=crew;e.crewCooldown=1.5f;if(crew==CrewRole.None&&!champion)ConfigureRouteEnemy(e);else e.rig.CrewEquipment(crew);ConfigureFormationActor(e,formationBeat,door);ContractCargo(e,champion);InitializeDurability(e,champion,champion?SpawnChampionKind:0);e.physics=new FighterPhysics(e.rig,e.id,this,false,heavy);enemies.Add(e);byId.Add(e.id,e);Spawned++;if(formationBeat!=null)routeSpawn++;
            if(FloodworksEnvironment)ConfigureFloodworksActor(e,door);
            if(shooter)RangedSpawned++;
            if(!FastSimulation)foreach(var body in corpses)if(body.rig.Root.gameObject.activeSelf)body.physics.IgnoreWalker(e.physics,body.freightLeft<=0&&!flights.Exists(f=>f.body==body));
            if(door==null)HorizonEntries++;else if(door.side<0)LeftEntries++;else RightEntries++;
            if(!EntryLayout.Concealed(cameraRig,p))VisibleSpawns++;
        }
        void StepEnemies(float dt)
        {
            int committed=0;foreach(var e in enemies){e.cachedPosition=e.rig.Root.position;if(e.engaged)committed++;}
            foreach(var e in enemies.ToArray())
            {
                if(e.foreman!=null){StepForeman(e,dt);continue;}
                if(finaleActive&&e.boss){StepPursuer(e,dt);continue;}
                Vector3 p=e.cachedPosition,delta=HeroPosition-p;delta.y=0;float distance=delta.magnitude;Vector3 inward=distance>.01f?delta/distance:Vector3.back;
                e.cooldown-=dt;e.stun=Mathf.Max(0,e.stun-dt);e.react=Mathf.Max(0,e.react-dt*3);
                StepChampion(e,dt);
                if(e.stun>0){e.engaged=false;e.attack=-1;}
                if(e.entering&&(routedDoorReached(e,p)))e.entering=false;
                UpdateEnemyRepositioning(e);
                bool canAttack=EnemyCanAttack(e);
                bool wasCommitted=e.engaged;bool crewBusy=StepCrew(e,dt)||DistrictChampionBusy(e);if(wasCommitted&&!e.engaged)committed--;if(crewBusy||e.districtChampion!=null)canAttack=false;
                if(!canAttack&&(e.engaged||e.attack>=0)){if(e.engaged)committed--;e.engaged=false;e.attack=-1;e.delivered=false;e.cooldown=Mathf.Max(e.cooldown,.35f);}
                if(canAttack&&!e.engaged&&e.stun<=0&&e.cooldown<=0&&distance<(e.shooter?9:3.3f)&&committed<tuning.simultaneousAttackers)
                {
                    bool opening=true;foreach(var other in enemies)if(other!=e&&other.engaged&&Vector3.Angle(other.cachedPosition-HeroPosition,p-HeroPosition)<34){opening=false;break;}
                    if(opening){e.engaged=true;committed++;}
                }
                Vector3 desired;
                if(e.stun>0||crewBusy)desired=Vector3.zero;
                else if(e.entering){var toward=e.doorway-p;toward.y=0;desired=toward.normalized*4.5f;}
                else if(e.repositioning)desired=RepositionVelocity(e);
                else if(distance>15)desired=inward*9f;
                else if(e.engaged)desired=inward*Mathf.Clamp((distance-(e.shooter?6.5f:1.3f))*4,-1.2f,tuning.enemySpeed);
                else if(distance>e.radius+.7f)desired=inward*tuning.enemySpeed;
                else desired=inward*Mathf.Clamp((distance-e.radius-.15f*Mathf.Sin(clock+e.phase))*2,-1.6f,1.6f)+new Vector3(-inward.z,0,inward.x)*e.orbit*.85f;
                if(e.heavy)desired*=.82f;
                desired=DistrictChampionVelocity(e,SpecialistVelocity(e,desired));
                desired=FormationVelocity(e,desired,dt,crewBusy);
                if(!e.entering&&e.stun<=0&&!DistrictChampionBusy(e)&&roads.Forks.Count>0&&roads.Navigation(p,HeroPosition,out var waypoint))
                {var toward=waypoint-p;toward.y=0;desired=toward.normalized*(distance>15?9:tuning.enemySpeed);e.engaged=false;e.attack=-1;}
                if(!e.entering&&e.stun<=0)
                {
                    foreach(var other in enemies){if(other==e)continue;Vector3 diff=p-other.cachedPosition;diff.y=0;float d=diff.magnitude;if(d>.001f&&d<1.1f)desired+=diff/d*(1.1f-d)*2;}
                    if(finaleActive)desired=FlowAroundPursuer(e,desired);
                    else if(ForemanPresent&&!crewBusy)desired=FlowAroundForeman(e,desired);
                }
                desired=RivetVelocity(e,desired,inward,dt);
                Vector3 velocity=e.physics.LinearVelocity;
                Vector3 flat=new Vector3(velocity.x,0,velocity.z);
                flat=Vector3.Lerp(flat,desired,1-Mathf.Exp(-(e.stun>0?1.4f:7)*dt));
                e.physics.LinearVelocity=new Vector3(flat.x,velocity.y,flat.z);
                Vector3 facing=e.districtChampion?.kind==2&&e.districtChampion.phase>0&&e.districtChampion.phase<3?e.districtChampion.aim-e.districtChampion.origin:e.entering?desired:inward;facing.y=0;
                if(e.stun<=0&&facing.sqrMagnitude>.01f)e.physics.MoveRotation(Quaternion.Slerp(e.rig.Root.rotation,Quaternion.LookRotation(facing),1-Mathf.Exp(-10*dt)));
                if(canAttack&&e.engaged&&distance<(e.shooter?9:tuning.attackRadius)&&e.attack<0){e.attack=0;e.delivered=false;}
                if(e.attack>=0)
                {
                    float duration=e.shooter?1.5f:e.heavy?1.25f:.95f;if(e.shooter&&!e.delivered&&e.attack>duration*.2f&&((int)(e.attack*10)!=(int)((e.attack-dt)*10)))fx.Arc(e.rig.RightHand.position,HeroPosition+Vector3.up,new Color(1,.4f,.2f));e.attack+=dt;
                    if(!e.delivered&&e.attack>=duration*.53f)
                    {
                        e.delivered=true;
                        if(e.stun<=0&&EnemyCanAttack(e)&&Vector3.Distance(e.rig.Root.position,HeroPosition)<(e.shooter?9:tuning.attackRadius+.25f))
                        {ReceiveDamage(e,tuning.enemyDamage*(e.heavy?1.8f:1));}
                    }
                    if(e.attack>=duration){e.attack=-1;e.engaged=false;e.cooldown=CombatRange(e.shooter?2:.9f,e.shooter?3:1.8f);}
                }
                e.rig.Pose(clock,flat.magnitude/tuning.enemySpeed,e.attack>=0?(e.shooter?5:1):-1,e.attack/(e.shooter?1.5f:e.heavy?1.25f:.95f),e.react,false,0);
                StepReaction(e,dt,true);
                e.rig.Telegraph(e.attack>=0&&!e.delivered,e.stun>0);
                if(e.shieldBearer)e.rig.ShieldGuard(e.shieldOpenUntil>Elapsed);
                if(e.districtChampion!=null)e.rig.DistrictChampionPose(e.districtChampion.kind,e.districtChampion.phase,e.durability.pressure,!ChampionBraced(e));
            }
        }
        [Serializable] public sealed class WaveReport
        {public int wave,kills,launches,collisions,carried,hitsTaken,shooters,rangedHits;public float health,rangedDamage;public string choice="",route="";}
        void FinishWave()
        {
            if(ForkAwaitingChoice||EliteBlocked)return;
            if(simulation)Debug.Log("SIM_WAVE seed="+Seed+" wave="+Wave+" elapsed="+Elapsed+" kills="+Kills+" enemies="+enemies.Count+" hero="+HeroPosition);
            Score.Bank();CaptureWaveFeedback();FinishIntegrityEncounter(true);
            foreach(var e in enemies)if(e.durability!=null)e.durability.carried++;
            AwardEncounterSalvage();
            Waves.Add(new WaveReport{wave=Wave,route=RouteName(ActiveRoute),kills=Kills-waveKills,launches=Launches-waveLaunches,collisions=CollisionHits-waveCollisions,carried=enemies.Count,hitsTaken=HitsTaken-waveHits,health=Health,shooters=RangedSpawned-waveRangedSpawned,rangedHits=RangedHits-waveRangedHits,rangedDamage=RangedDamage-waveRangedDamage});
            accumulator=0;ActiveSlot=PairSlot=-1;Preparation=0;
            ClearChapterEncounter();
            if(Wave>=WaveCount){State=RunState.Complete;return;}
            OpenCheckpoint();
        }
        void UpdateCamera(float dt)
        {
            roadCameraRotation=Quaternion.Slerp(roadCameraRotation,RoadRotation,1-Mathf.Exp(-4*dt));
            cameraRig.fieldOfView=Mathf.Lerp(cameraRig.fieldOfView,tuning.cameraFov+7*ForkCameraWeight,1-Mathf.Exp(-3*dt));
            cameraRig.transform.position=Vector3.SmoothDamp(cameraRig.transform.position,HeroPosition+(finaleActive?FinaleCameraOffset:roadCameraRotation*(tuning.cameraOffset+new Vector3(0,5,-6)*ForkCameraWeight)),ref cameraVelocity,.20f,100,dt);
            if(!ReducedMotion)cameraRig.transform.position+=new Vector3(Mathf.Sin(clock*59),Mathf.Sin(clock*71),0)*shake*.12f;
            AimCamera();
        }
        bool routedDoorReached(Enemy e,Vector3 p)=>roads.Forks.Count==0?Mathf.Abs(p.x)<8.2f:Vector3.Distance(p,e.doorway)<1;
        void AimCamera(){cameraRig.transform.LookAt(HeroPosition+(finaleActive?FinaleCameraLook:roadCameraRotation*new Vector3(0,1,tuning.lookAhead+8*ForkCameraWeight)));}
        public void Capture()
        {
            string dir=Path.Combine(Application.persistentDataPath,"Captures");Directory.CreateDirectory(dir);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir,"WalkingHard-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"));
        }
    }
}

using System;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public static class Floodworks
    {
        public static readonly string[] Builds={"SAMURAI","HUMAN PINBALL","DEADEYE","SIPHON"};
        public static readonly string[] BuildHints={"Chain blade actions into a circular slash.","Gather a crowd. Turn bodies into projectiles.","Push crowds back. Stagger and pierce with gunfire.","Mark foes and recover health through damage."};
        static FormationBeat B(int entry,float lane,FormationRole role,float gap)=>new FormationBeat(entry,lane,role,gap);
        static AuthoredFormation F(EncounterRoute id,string name,string cue,params FormationBeat[] beats)=>new AuthoredFormation(id,EncounterRoute.Standard,1,name,cue,beats);
        public static readonly AuthoredFormation Drainage=F(EncounterRoute.DrainageRun,"DRAINAGE RUN","Long approach / pierce the lanes or gather at the merge",
            B(2,-4,FormationRole.Raider,.6f),B(2,-4,FormationRole.Heavy,.6f),B(2,-4,FormationRole.Raider,1.8f),
            B(2,4,FormationRole.Raider,.6f),B(2,4,FormationRole.Shield,.6f),B(2,4,FormationRole.Raider,1.8f),
            B(2,0,FormationRole.Raider,.6f),B(2,0,FormationRole.Gunner,1.4f));
        public static readonly AuthoredFormation[] Fights={
            F(EncounterRoute.LockGates,"LOCK GATES","Alternating packs / stagger the front line",
                B(0,0,FormationRole.Heavy,.3f),B(0,0,FormationRole.Raider,.3f),B(0,0,FormationRole.Raider,.4f),B(2,0,FormationRole.Raider,3),
                B(1,0,FormationRole.Heavy,.3f),B(1,0,FormationRole.Raider,.3f),B(1,0,FormationRole.Raider,.4f),B(2,0,FormationRole.Raider,3)),
            F(EncounterRoute.PumpCrew,"PUMP CREW","Shielded repair crews / interrupt the link",
                B(2,-3,FormationRole.Shield,.5f),B(2,3,FormationRole.Heavy,.5f),B(2,0,FormationRole.Repair,1),B(0,0,FormationRole.Raider,2),
                B(2,3,FormationRole.Shield,.5f),B(2,-3,FormationRole.Raider,.5f),B(2,0,FormationRole.Gunner,1),B(1,0,FormationRole.Raider,2)),
            F(EncounterRoute.SpillwayRush,"SPILLWAY RUSH","Dense waves / cut, launch or drain the pack",
                B(2,-4,FormationRole.Raider,.25f),B(2,-2,FormationRole.Raider,.25f),B(2,0,FormationRole.Raider,.25f),B(2,2,FormationRole.Raider,.25f),
                B(2,4,FormationRole.Heavy,.5f),B(0,0,FormationRole.Raider,.5f),B(1,0,FormationRole.Raider,.5f),B(2,0,FormationRole.Raider,3.5f))};
    }
    public sealed partial class VectorEncounter
    {
        public bool FloodworksActive {get;private set;}
        public bool FloodworksMenuOpen {get;private set;}
        public int FloodworksBuild {get;private set;}
        public int FloodworksMode {get;private set;}
        public bool DrainageActive {get;private set;}
        public string FloodworksNext=>SluicekeeperActive?"THE SLUICEKEEPER":DrainageActive?Floodworks.Drainage.name:Floodworks.Fights[Mathf.Clamp(floodStarted?Wave:0,0,2)].name;
        internal AuthoredFormation FloodFormation=>DrainageActive?Floodworks.Drainage:Floodworks.Fights[Mathf.Clamp(Wave-1,0,2)];
        internal AuthoredFormation FloodNextFormation=>DrainageActive?Floodworks.Drainage:Floodworks.Fights[Mathf.Clamp(floodStarted?Wave:0,0,2)];
        // Review-only candidates. No menu, saved preference or default tuning enables these.
        bool reviewLockGap,reviewLegacySurgeDamage; // Legacy boss comparison marker; surge 16 is now the live rule.
        bool floodStarted;
        internal bool floodBaseline;
        FloodworksWorld floodWorld;
        public void OpenFloodworksMenu(){if(State==RunState.Ready&&!OfficeOpen){ContractsOpen=false;FloodworksMenuOpen=true;}}
        public void CloseFloodworksMenu()=>FloodworksMenuOpen=false;
        public void SelectFloodworksMode(int mode){if(FloodworksMenuOpen&&mode>=0&&mode<4){FloodworksMode=mode;SluicekeeperSelected=mode==1;}}
        public void BeginSelectedFloodworks(int build)
        {if(FloodworksMode==1)BeginSluicekeeper(build);else if(FloodworksMode==2)BeginDrainage(build);else if(FloodworksMode==3)BeginFloodEvents(build);else BeginFloodworks(build);}
        public void BeginDrainage(int build=0,int rank=3,int seed=1741)
        {BeginFloodworks(build,rank,seed);DrainageActive=true;FloodworksMode=2;}
        public void BeginFloodworks(int build=0,int rank=3,int seed=1741)
        {
            if(build<0||build>=4||rank<1||rank>5)throw new ArgumentOutOfRangeException();
            // This is practice: no Office receipts, checkpoint writes or permanent unlock changes.
            if(ExpeditionActive&&State==RunState.Drafting&&!SaveCheckpoint())return;
            EndCombatPreview();ExpeditionActive=false;chapterRequested=false;requestedContract=null;
            savedPreviewStyle=VisualFactory.ArmoredStyle;savedPreviewSpeed=CombatSpeed;savedPreviewSeed=Seed;
            CombatPreviewActive=FloodworksActive=true;FloodworksMenuOpen=false;FloodworksBuild=build;FloodworksMode=0;SluicekeeperSelected=false;floodStarted=false;
            VisualFactory.ArmoredStyle=true;VisualFactory.CinderworksStyle=false;regionalWorld.SetVisible(false);
            Seed=seed;startingCombatPreview=true;Begin(true);startingCombatPreview=false;
            EquipDistrictComparison(FloodworksKit(build,rank));
            Deck.OpenWorkbench();fx.SetPresentation(true);fx.Floodworks=true;SetCombatSpeed(1);
            if(floodWorld==null)floodWorld=regionalWorld.gameObject.AddComponent<FloodworksWorld>();
            floodWorld.SetVisible(true);floodVisuals.Clear();floodWindups=0;hud?.PrepareFloodworksWorkbench();
        }
        ControlledCase FloodworksKit(int build,int rank,bool originalDeadeye=false)
        {
            if(originalDeadeye&&!IsolatedProfile)throw new InvalidOperationException("Legacy kit comparison requires an isolated profile");
            string[] weapons=build==0?new[]{"windkatana","windkatana"}:build==1?new[]{"hammer",""}:build==2?new[]{"rifle",""}:new[]{"siphonblade","leechgrips"};
            string[] skills=build==0?new[]{"CrescentDraw","PetalFlurry","ReapingCut"}:build==1?new[]{"GravityWell","MassDriver","Breaker"}:build==2?new[]{originalDeadeye?"VectorTether":"ForcePush","SuppressiveVolley","BreachSalvo"}:new[]{"DrainBrand","ReclaimPulse","Counterguard"};
            return new ControlledCase{rank=rank,baseRank=rank,weapons=weapons,abilities=skills,
                helmet=new[]{"surveyor","impactlens","visor","mercylens"}[build],armor=new[]{"duelist","plate","ballisticvest","reclaimer"}[build],
                boots=new[]{"treads","counterweight","ventgreaves","predator"}[build],rig=new[]{"bladedancer","ricochetcore","rangefinder","amplifier"}[build],
                ultimate=new[]{"thousandcuts","freighttrain","redline","bloodcircuit"}[build],
                sequence=new[]{skills[0],"basic0","basic1",skills[1],skills[2]}};
        }
        public void ContinueFloodworks()
        {
            if(!FloodworksActive||State!=RunState.Drafting||FloodEventOpen)return;
            if(floodStarted)Wave++;else floodStarted=true;
            BeginWave();Announce(WaveFormation);
        }
        void FloodworksCheckpoint(){State=RunState.Drafting;Deck.OpenWorkbench();hud?.PrepareFloodworksWorkbench();}
        void StepFloodworks(float dt)
        {
            if(FloodEventOpen){if(Input.GetKeyDown(KeyCode.Escape))LeaveFloodEvent();return;}
            if(hud?.HandleOverlayInput()!=true)
            {
                if(Input.GetKeyDown(KeyCode.Return)&&State==RunState.Drafting)ContinueFloodworks();
                if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Escape))TogglePause();
                if(Input.GetKeyDown(KeyCode.F))RequestUltimate();if(Input.GetKeyDown(KeyCode.U))ToggleUltimate();
                if(Input.GetKeyDown(KeyCode.M))ToggleSound();if(Input.GetKeyDown(KeyCode.R))RestartFloodworks();
                if(Input.GetKeyDown(KeyCode.I)&&State==RunState.Running)hud?.ToggleLiveStats();
            }
            if(State==RunState.Running)AdvanceCombat(dt);
        }
        void EndFloodworks()
        {
            FloodworksActive=FloodworksMenuOpen=SluicekeeperActive=DrainageActive=false;FloodEvent=null;reviewLockGap=reviewLegacySurgeDamage=false;floodBaseline=false;floodWorld?.SetVisible(false);fx.Floodworks=false;floodVisuals.Clear();
        }
    }
}

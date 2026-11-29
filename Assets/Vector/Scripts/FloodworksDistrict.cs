using System;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public static class FloodworksDistrict
    {
        public static readonly AuthoredFormation Convoy=new AuthoredFormation(EncounterRoute.FloodConvoy,EncounterRoute.FreightYard,1,
            "DROWNED CONVOY","Protected body throwers / pierce the screen or steal the payload",
            new FormationBeat(2,-1.7f,FormationRole.Shield,.5f),new FormationBeat(2,1.7f,FormationRole.Heavy,.5f),
            new FormationBeat(2,0,FormationRole.Freight,1),new FormationBeat(0,0,FormationRole.Raider,2),
            new FormationBeat(2,1.7f,FormationRole.Shield,.5f),new FormationBeat(2,-1.7f,FormationRole.Raider,.5f),
            new FormationBeat(2,0,FormationRole.Raider,1),new FormationBeat(1,0,FormationRole.Raider,2));
        public static readonly AuthoredFormation Carriers=new AuthoredFormation(EncounterRoute.FloodCarriers,EncounterRoute.VolatileBreach,1,
            "PRESSURE RUNNERS","Short carrier rushes / launch a pack into the crowd",
            new FormationBeat(0,0,FormationRole.Raider,.3f),new FormationBeat(0,0,FormationRole.Volatile,.3f),
            new FormationBeat(2,-2,FormationRole.Raider,.4f),new FormationBeat(2,2,FormationRole.Raider,3),
            new FormationBeat(1,0,FormationRole.Raider,.3f),new FormationBeat(1,0,FormationRole.Volatile,.3f),
            new FormationBeat(2,2,FormationRole.Raider,.4f),new FormationBeat(2,-2,FormationRole.Raider,3));
        public static readonly AuthoredFormation[] Formations=Floodworks.Fights.Concat(new[]{Floodworks.Drainage,Convoy,Carriers}).ToArray();
        public static readonly EncounterRoute[] Events={EncounterRoute.RecoveredCargo,EncounterRoute.PressureTap};
        // Only the middle act changes. A separate RNG leaves both other districts intact.
        public static void Apply(ExpeditionPlan plan,int seed)
        {
            var rng=new System.Random(seed^0x145f00d);
            var fights=Formations.OrderBy(_=>rng.Next()).ToArray();
            for(int i=0;i<6;i++)plan.waves[7+i]=fights[i].id;
            for(int i=0;i<3;i++)
            {
                int at=3+i;
                var stop=i==1?Events[rng.Next(2)]:EncounterRoute.SalvageStop;
                // The middle fork offers the Dredger. The boss fork affects escorts,
                // never replaces the guardian or promises a full ordinary formation.
                var fight=i==1?EncounterRoute.EliteShift:i==2?EncounterRoute.ShieldLine:fights[rng.Next(6)].id;
                bool flip=rng.Next(2)==0;plan.left[at]=flip?fight:stop;plan.right[at]=flip?stop:fight;
            }
        }
    }
    public sealed partial class VectorEncounter
    {
        internal int SimulationMiddleDistrict=1;
        public bool MiddleDistrictChoiceOpen=>JourneyActive&&State==RunState.Drafting&&Wave==7&&expeditionPlan.middleDistrict==0;
        public bool FloodworksJourney=>JourneyActive&&District==1&&expeditionPlan?.middleDistrict==2;
        public bool SluicekeeperEncounter=>SluicekeeperActive||FloodworksJourney&&Wave==14;
        bool FloodworksEnvironment=>FloodworksActive||FloodworksJourney;
        int WorldDistrict=>FloodworksJourney?3:JourneyActive?District:0;
        string DistrictName(int district)=>district==1&&expeditionPlan?.middleDistrict==2?"THE FLOODWORKS":LongJourney.Districts[district];
        int ChampionKindForWave(int wave)=>wave>=8&&wave<=14&&expeditionPlan?.middleDistrict==2?3:Mathf.Clamp((wave-1)/7,0,2);
        public bool ChooseMiddleDistrict(int district)
        {
            if(!MiddleDistrictChoiceOpen||district<1||district>2)return false;
            expeditionPlan.middleDistrict=district;
            if(district==2)FloodworksDistrict.Apply(expeditionPlan,Seed);
            SaveCheckpoint();return true;
        }
        void ChooseSimulationDistrict(){if(MiddleDistrictChoiceOpen)ChooseMiddleDistrict(SimulationMiddleDistrict);}
        void RefreshFloodworksAppearance()
        {
            fx.Floodworks=FloodworksEnvironment;
            if(!FloodworksJourney){floodWorld?.SetJourneyVisible(false);return;}
            if(floodWorld==null)floodWorld=regionalWorld.gameObject.AddComponent<FloodworksWorld>();
            floodWorld.RefreshJourney(roads);
        }
    }
    public sealed partial class PrototypeHUD
    {
        internal Rect MiddleDistrictRect(int option,float w,float h)=>new Rect(w/2-530+option*540,h/2-145,520,340);
        internal bool HandleMiddleDistrictPointer(EventType type,Vector2 point,float w,float h)
        {
            if(type!=EventType.MouseDown||!game.MiddleDistrictChoiceOpen)return false;
            for(int i=0;i<2;i++)if(MiddleDistrictRect(i,w,h).Contains(point))return game.ChooseMiddleDistrict(i+1);
            return false;
        }
        void MiddleDistrictScreen(float w,float h)
        {
            Box(new Rect(0,0,w,h),new Color(0,0,0,.72f));
            Label(new Rect(w/2-530,h/2-260,1060,40),"CINDERWORKS CLEARED",28,white,true);
            Label(new Rect(w/2-530,h/2-207,1060,40),"Choose your middle district. Your build and rewards carry on.",18,EventMuted);
            string[] names={"THE BELL FOUNDRY","THE FLOODWORKS"};
            string[] threats={"Shield groups + repair links\nChampion: Shield Captain\nGuardian: Bell Foreman","Grouped rushes + body throws\nChampion: Dredger\nGuardian: Sluicekeeper"};
            string[] rewards={"Auction: bid for a copy or discovery.\nReclamation: trade stored gear.","Recovered Cargo: buy a copy or new gear.\nPressure Tap: risk integrity for an item."};
            for(int i=0;i<2;i++)
            {
                var r=MiddleDistrictRect(i,w,h);Plate(r,r.Contains(Pointer)?new Color(.07f,.18f,.21f,.98f):ink,r.Contains(Pointer)?Accent:line,10,2);
                Label(new Rect(r.x+24,r.y+22,472,32),names[i],24,white,true);
                Label(new Rect(r.x+24,r.y+77,472,90),threats[i],18,white);
                Label(new Rect(r.x+24,r.y+182,472,63),rewards[i],16,EventMuted);
                Label(new Rect(r.x+24,r.y+281,472,34),"TAKE THIS ROAD",17,Accent,true,TextAnchor.MiddleCenter);
            }
            Label(new Rect(w/2-530,h/2+219,1060,40),"6 fights + guardian · same checkpoint picks · both roads lead to the Last Dispatch",15,EventMuted,false,TextAnchor.MiddleCenter);
            if(Button(new Rect(w/2-120,h/2+279,240,38),"SAVE & OFFICE"))game.SuspendExpedition();
            if(Event.current.button==0&&HandleMiddleDistrictPointer(Event.current.type,Pointer,w,h))Event.current.Use();
        }
    }
}

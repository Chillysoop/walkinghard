using System;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public enum FormationRole { Raider, Heavy, Shield, Gunner, Freight, Repair, Volatile }
    public sealed class FormationBeat
    {
        public readonly int entry;
        public readonly float lane,gap;
        public readonly FormationRole role;
        public readonly bool crossing;
        public FormationBeat(int entry,float lane,FormationRole role,float gap,bool crossing=false)
        {this.entry=entry;this.lane=lane;this.role=role;this.gap=gap;this.crossing=crossing;}
    }
    public sealed class AuthoredFormation
    {
        public readonly EncounterRoute id,previous;
        public readonly int district;
        public readonly string name,cue;
        public readonly FormationBeat[] beats;
        public AuthoredFormation(EncounterRoute id,EncounterRoute previous,int district,string name,string cue,params FormationBeat[] beats)
        {this.id=id;this.previous=previous;this.district=district;this.name=name;this.cue=cue;this.beats=beats;}
        public FormationBeat Beat(int ordinal)=>beats[Math.Max(0,ordinal)%beats.Length];
        public int[] Entries=>beats.Select(b=>b.entry).ToArray();
    }
    // Eight-arrival cycles preserve a mean gap of one. Roles, lanes and rests
    // are authored together so the visible screen arrives before its support.
    public static class AuthoredFormations
    {
        public static readonly AuthoredFormation Freight=new AuthoredFormation(
            EncounterRoute.FreightCrossing,EncounterRoute.FreightYard,0,"FREIGHT CROSSING","Crossing escorts · interrupt body throws",
            new FormationBeat(0,0,FormationRole.Heavy,.6f,true),
            new FormationBeat(0,0,FormationRole.Raider,.6f,true),
            new FormationBeat(2,-2,FormationRole.Freight,1),
            new FormationBeat(2,0,FormationRole.Raider,1.8f),
            new FormationBeat(1,0,FormationRole.Heavy,.6f,true),
            new FormationBeat(1,0,FormationRole.Raider,.6f,true),
            new FormationBeat(2,2,FormationRole.Raider,1),
            new FormationBeat(2,0,FormationRole.Raider,1.8f));
        public static readonly AuthoredFormation Procession=new AuthoredFormation(
            EncounterRoute.SplitProcession,EncounterRoute.Reclaimers,1,"SPLIT PROCESSION","Two shield groups · interrupt repair links",
            new FormationBeat(2,-3.6f,FormationRole.Shield,.5f),
            new FormationBeat(2,-3,FormationRole.Raider,.5f),
            new FormationBeat(2,-2.5f,FormationRole.Repair,.6f),
            new FormationBeat(2,-1.5f,FormationRole.Raider,2.4f),
            new FormationBeat(2,3.6f,FormationRole.Shield,.5f),
            new FormationBeat(2,3,FormationRole.Raider,.5f),
            new FormationBeat(2,2.5f,FormationRole.Raider,.6f),
            new FormationBeat(2,1.5f,FormationRole.Raider,2.4f));
        public static readonly AuthoredFormation Convoy=new AuthoredFormation(
            EncounterRoute.BrokenConvoy,EncounterRoute.VolatileBreach,2,"BROKEN CONVOY","Screened gunners · gaps between arrivals",
            new FormationBeat(2,-2,FormationRole.Shield,.55f),
            new FormationBeat(2,2,FormationRole.Heavy,.55f),
            new FormationBeat(2,0,FormationRole.Gunner,1.25f),
            new FormationBeat(0,0,FormationRole.Raider,1.65f),
            new FormationBeat(2,2,FormationRole.Raider,.55f),
            new FormationBeat(2,-2,FormationRole.Heavy,.55f),
            new FormationBeat(2,0,FormationRole.Raider,1.25f),
            new FormationBeat(1,0,FormationRole.Raider,1.65f));
        public static readonly AuthoredFormation[] All={Freight,Procession,Convoy};
        public static AuthoredFormation Find(EncounterRoute id)=>All.FirstOrDefault(f=>f.id==id)??FloodworksDistrict.Formations.FirstOrDefault(f=>f.id==id);
        public static EncounterRoute[] Roster(int district,bool original)
        {
            var roster=(EncounterRoute[])DistrictEncounters.Rosters[district].Clone();
            if(!original)roster[2]=All[district].id;
            return roster;
        }
    }
    public sealed partial class VectorEncounter
    {
        // Only new itineraries use this switch; a resumed journey keeps its saved IDs.
        bool originalFormations;
        internal AuthoredFormation CurrentFormation=>SluicekeeperEncounter?null:FloodworksActive?(floodBaseline?AuthoredFormations.Procession:FloodFormation):JourneyActive&&!ChapterEncounter.boss?AuthoredFormations.Find(RegionalRoute(Wave)):null;
        [Serializable] sealed class FormationCrossing
        {public Vector3 goal;public float remaining=6;}
        CrewRole FormationCrew(FormationBeat beat)
        {
            if(enemies.Count(e=>e.crew!=CrewRole.None)>=3)return CrewRole.None;
            return beat.role==FormationRole.Freight?CrewRole.Freight:beat.role==FormationRole.Repair?CrewRole.Repair:CrewRole.None;
        }
        void ConfigureFormationActor(Enemy e,FormationBeat beat,EntryLayout.Door door)
        {
            if(beat==null)return;
            if(beat.role==FormationRole.Volatile){e.volatileCarrier=true;VolatileCarriersSpawned++;e.rig.EncounterEquipment(false,true);}
            if(beat.role==FormationRole.Shield)
            {e.shieldBearer=true;ShieldBearersSpawned++;e.rig.EncounterEquipment(true,false);}
            if(beat.crossing&&door!=null)
                e.crossing=new FormationCrossing{goal=door.road.Point(door.localZ+1.5f,-door.side*4.8f)};
        }
        Vector3 FormationVelocity(Enemy e,Vector3 desired,float dt,bool crewBusy)
        {
            var crossing=e.crossing;if(crossing==null||e.entering)return desired;
            // A hit, a nearby target or a changed road releases the approach.
            // No immunity, teleport, extra damage or movement after interruption.
            var delta=crossing.goal-e.cachedPosition;delta.y=0;
            if(e.stun>0||e.repositioning||e.engaged||crewBusy||flights.Any(f=>f.body==e)||
                delta.sqrMagnitude<.6f||Vector3.Distance(e.cachedPosition,HeroPosition)<2.7f||
                Vector3.Dot(crossing.goal-HeroPosition,RoadForward)<1||!CrewLine(e.cachedPosition,crossing.goal))
            {e.crossing=null;return desired;}
            crossing.remaining-=dt;if(crossing.remaining<=0){e.crossing=null;return desired;}
            return delta.normalized*tuning.enemySpeed*(e.heavy?.82f:1);
        }
        static bool ValidCrossing(FormationCrossing crossing)=>crossing==null||
            float.IsFinite(crossing.remaining)&&crossing.remaining>=0&&crossing.remaining<=6&&
            float.IsFinite(crossing.goal.x)&&float.IsFinite(crossing.goal.y)&&float.IsFinite(crossing.goal.z);
    }
}

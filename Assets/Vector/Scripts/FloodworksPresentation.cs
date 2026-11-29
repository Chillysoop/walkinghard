using System.Collections.Generic;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        readonly Dictionary<Enemy,Transform> floodVisuals=new Dictionary<Enemy,Transform>();
        internal int floodWindups;
        void ConfigureFloodworksActor(Enemy e,EntryLayout.Door door)
        {
            if(!FloodworksWorld.Rendered)return;
            if(floodWorld.Open(door,Elapsed))fx.Cue("sluice-gate");
            if(e.crew==CrewRole.Repair)
            {
                for(int s=-1;s<=1;s+=2)VisualFactory.Part("Repair pressure tank",e.rig.Body,PrimitiveType.Cylinder,new Vector3(s*.36f,.1f,-.45f),new Vector3(.32f,.48f,.32f),FloodworksWorld.Porcelain);
                VisualFactory.Part("Repair crest",e.rig.Head,PrimitiveType.Cube,new Vector3(0,.38f,0),new Vector3(.13f,.48f,.13f),FloodworksWorld.Porcelain);
            }
            else if(e.heavy)
                for(int s=-1;s<=1;s+=2)VisualFactory.Part("Pressure mantle",e.rig.Body,PrimitiveType.Cube,new Vector3(s*.57f,.38f,0),new Vector3(.45f,.32f,.7f),FloodworksWorld.Bronze);
            // A physical chevron under the attacker: shape and timing, not rarity colors.
            var marker=VisualFactory.Node("Attack windup / cosmetic",e.rig.Root,new Vector3(0,.08f,0));
            for(int s=-1;s<=1;s+=2){var part=VisualFactory.Part("Windup chevron",marker,PrimitiveType.Cube,new Vector3(s*.45f,0,.45f),new Vector3(.11f,.035f,1.25f),FloodworksWorld.Porcelain);part.localRotation=Quaternion.Euler(0,s*50,0);}
            marker.gameObject.SetActive(false);floodVisuals[e]=marker;
        }
        void StepFloodworksPresentation(float dt)
        {
            if(!FloodworksWorld.Rendered)return;
            foreach(var p in floodVisuals)
            {
                if(p.Value==null)continue;var e=p.Key;
                bool warning=e.health>0&&e.stun<=0&&e.attack>=0&&!e.delivered;
                if(warning&&!p.Value.gameObject.activeSelf)floodWindups++;
                p.Value.gameObject.SetActive(warning);
                if(warning)p.Value.localScale=Vector3.one*(1+Mathf.Clamp01(e.attack)*.4f);
                if(e.health>0&&e.entering)floodWorld.KeepOpen(e.rig.Root.position,Elapsed);
            }
            floodWorld.Step(Elapsed,dt,ReducedMotion);
        }
    }
    public sealed partial class CombatEffects
    {
        public bool Floodworks;
        float floodContactAt=-10;
        void FloodContact(ImpactReaction hit)
        {
            // Small ground responses keep the silhouette and enemy warnings visible.
            // Cosmetic clock/RNG never feed combat. Reuse the existing bounded pool.
            if(!Floodworks||Time.unscaledTime<floodContactAt+.09f)return;
            floodContactAt=Time.unscaledTime;var p=hit.point;p.y=.1f;
            if(hit.kind==ImpactKind.Crush||hit.kind==ImpactKind.Force)
                Ring(p,hit.kind==ImpactKind.Crush?1.8f:2.5f,new Color(.6f,.8f,.81f,.7f),.3f);
            else if(hit.kind==ImpactKind.Slash)
                Outline(new[]{p-Vector3.Cross(hit.direction,Vector3.up)*.7f,p+Vector3.Cross(hit.direction,Vector3.up)*.7f},new Color(.8f,.9f,.91f),.18f,false);
            else if(hit.kind==ImpactKind.Bullet)
                DirectedBurst(p,hit.direction,3,1.3f,FloodworksWorld.Porcelain);
        }
    }
}

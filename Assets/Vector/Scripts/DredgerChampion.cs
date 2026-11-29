using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        void StepDredger(Enemy e,float dt)
        {
            var c=e.districtChampion;
            if(c.phase==3){if(Elapsed>=e.durability.exposedUntil){e.durability.pressure=0;e.durability.pressureActions.Clear();SetChampionPhase(e,0,2);}return;}
            if(!EnemyCanAttack(e)||e.stun>0||flights.Any(f=>f.body==e))
            {if(c.phase>0){e.crewClock=0;e.crewTarget=0;ExposeChampion(e,"Dredger pickup interrupted");}return;}
            c.age+=dt;c.vfx-=dt;
            if(c.phase==0)
            {
                if(c.age<c.duration)return;
                var body=CrewTarget(e);
                if(body==null){SetChampionPhase(e,0,.6f);return;}
                c.cycles++;c.links.Clear();c.links.Add(body.id);e.crewTarget=body.id;e.crewClock=.0001f;e.durability.starts++;
                SetChampionPhase(e,1,2);return;
            }
            byId.TryGetValue(e.crewTarget,out var payload);
            if(!CrewBodyAvailable(e,payload))
            {e.crewClock=0;e.crewTarget=0;ExposeChampion(e,"Dredger payload stolen");return;}
            if(c.phase==1)
            {
                var destination=e.physics.Center+e.rig.Root.forward*1.2f;var delta=destination-payload.physics.Center;delta.y=0;
                payload.physics.Impulse(Vector3.ClampMagnitude(delta*2-payload.physics.Velocity,8)*Mathf.Min(1,dt*5));
                if(c.vfx<=0){fx.Arc(e.rig.RightHand.position,payload.physics.Center,VisualFactory.Orange);c.vfx=.18f;}
                if(c.age>=c.duration){SetChampionPhase(e,2,1.3f);c.origin=payload.physics.Center;c.aim=HeroPosition+RoadForward*tuning.walkSpeed*1.3f;}
            }
            else
            {
                if(c.vfx<=0){var delta=c.aim-c.origin;delta.y=0;fx.ThreatCorridor(c.origin,delta.normalized,Mathf.Min(15,delta.magnitude+3),.8f,VisualFactory.Orange,.23f);c.vfx=.18f;}
                if(c.age>=c.duration)
                {
                    ThrowFreightBody(e,payload,c.aim);c.attacks++;e.crewUses++;e.crewClock=0;e.crewTarget=0;
                    c.phase=0;ExposeChampion(e,"Dredger recovering");
                }
            }
        }
        void ThrowFreightBody(Enemy source,Enemy body,Vector3 aim)
        {
            var direction=aim-body.physics.Center;direction.y=0;
            body.lastPushCredit=null;body.freightLeft=1.4f;body.freightSource=source.id;body.freightPrevious=body.physics.Center;
            body.freightHitHero=false;body.freightHits=new System.Collections.Generic.List<int>();
            body.physics.Impulse(direction.normalized*12+Vector3.up*1.1f-body.physics.Velocity);SetBodyWalkCollision(body,true);Note("Body thrown down the lane");
        }
    }
}

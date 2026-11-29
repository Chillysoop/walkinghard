using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        static void ValidateRebounds(List<Flight> saved)
        {
            if(saved.Any(f=>!float.IsFinite(f.reboundDamage)||f.reboundDamage<0||!float.IsFinite(f.reboundAtAge)||f.reboundAtAge<0||
                (f.reboundOwner==null?f.reboundDamage!=0:f.reboundOwner.def.id!=HumanPinballContent.Id||f.reboundDamage<=0||f.reboundAtAge>f.age)))
                throw new InvalidOperationException("Invalid saved rebound");
        }
        bool TryRebound(Flight flight,Enemy struck)
        {
            var core=Deck.Equipped(Signature.RicochetCore);var chain=flight.chain;
            if(core==null||flight.hop>=2||chain.remaining<=0||CurrentTurn.extra<=0||CurrentTurn.procs.Contains("ricochetcore")||flight.body.boss||flight.body.foreman!=null||flight.body.durability?.champion==true)return false;
            Vector3 origin=flight.body.physics.Center;float reach=core.def.effect.Radius(core.rank);
            var next=enemies.Where(e=>e!=flight.body&&e!=struck&&!e.entering&&e.deathAge<0&&!chain.hit.Contains(e.id)&&
                Vector3.Distance(origin,e.physics.Center)<=reach&&BodyInCamera(e)&&
                !Physics.Linecast(origin,e.physics.Center,1<<EntryLayout.WorldLayer,QueryTriggerInteraction.Ignore))
                .OrderBy(e=>(e.physics.Center-origin).sqrMagnitude).ThenBy(e=>e.id).FirstOrDefault();
            if(next==null)return false;
            Vector3 direction=next.physics.Center-origin;direction.y=0;if(direction.sqrMagnitude<.16f)return false;direction.Normalize();
            if(!Once("ricochetcore"))return false;
            // Redirect this flight, not the victim. Preserve the shared hit set,
            // originating action and remaining lifetime; never call OnLaunch again.
            float speed=Mathf.Clamp(flight.body.physics.Velocity.magnitude,8,15)*Mathf.Max(.35f,flight.energy);
            flight.body.physics.Impulse(direction*speed+Vector3.up*.6f-flight.body.physics.Velocity);
            flight.hop++;flight.energy*=.75f;flight.previous=origin;flight.trail=0;
            flight.reboundOwner=core;flight.reboundDamage=core.def.effect.Power(core.rank);flight.reboundAtAge=flight.age;
            MaxCascadeHop=Mathf.Max(MaxCascadeHop,flight.hop);
            var saved=currentCredit;currentCredit=new KillCredit{item=core,action=chain.credit?.action??actionSerial,hop=flight.hop,derived=true};
            try
            {
                RememberDisplacement(flight.body,direction);ObservePassive(core,"REBOUND / next body impact empowered");
                fx.Arc(origin,origin+direction*Mathf.Min(3,Vector3.Distance(origin,next.physics.Center)),Color.white);
                SynergyCue("collision","REBOUND","Body impact -> redirected launch",true);Note("Ricochet Core rebound");
            }
            finally{currentCredit=saved;}
            return true;
        }
        void ResolveReboundBonus(Flight flight,Enemy target)
        {
            var owner=flight.reboundOwner;float damage=flight.reboundDamage;
            if(owner==null||flight.age<=flight.reboundAtAge)return;flight.reboundOwner=null;flight.reboundDamage=0;flight.reboundAtAge=0;
            // Only a real qualifying subsequent collision gets the bonus. It is
            // part of that contact and also spends the original derived-hit budget.
            if(target.deathAge>=0||damage<=0||CurrentTurn.extra<=0)return;
            var saved=currentCredit;currentCredit=new KillCredit{item=owner,action=flight.chain.credit?.action??actionSerial,hop=flight.hop+1,derived=true};
            try{DerivedHit(target,damage,Vector3.zero,0,false,false,ImpactKind.Crush);ObservePassive(owner,"Rebound impact landed.");Note("Ricochet Core bonus hit");}
            finally{currentCredit=saved;}
        }
    }
}

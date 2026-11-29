using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        int bladeChain,bladeLandedSerial=-1,bladeFinishedSerial=-1,bladeBeat;
        LoadoutItem bladeChainHost,bladePulseHost;
        AbilityCard bladePulseCard;
        float bladePulseDamage;
        int bladePulseCount;
        public int BladeChain=>Deck?.Rig==bladeChainHost?bladeChain:0;
        void ResetBladeDancer(){bladeChain=bladeBeat=0;bladeLandedSerial=bladeFinishedSerial=-1;bladeChainHost=bladePulseHost=null;bladePulseCard=null;}
        void ObserveBladeContact(float dealt)
        {
            if(dealt>0&&currentCredit!=null&&!currentCredit.derived&&!currentCredit.augment&&currentCredit.hop==0&&BladeDancerContent.Blade((currentCredit.weapon??currentCredit.item)?.def))bladeLandedSerial=currentCredit.action;
        }
        void FinishBladeTurn()
        {
            if(ActiveSlot==5||bladeFinishedSerial==actionSerial)return;
            bladeFinishedSerial=actionSerial;
            var rig=Deck.Equipped(Signature.BladeDancer);
            if(rig!=bladeChainHost){bladeChain=0;bladeChainHost=rig;}
            if(rig==null||bladeLandedSerial!=actionSerial){bladeChain=0;return;}
            if(++bladeChain<3)return;
            bladeChain=0;
            ConstellationSource(rig,()=>{
                float reach=rig.def.effect.Radius(rig.rank);
                fx.Sweep(HeroPosition,hero.Root.forward,reach,180,Color.white,.4f,true);
                foreach(var e in enemies.Where(e=>Reachable(e,reach)).OrderBy(e=>Vector3.Distance(e.physics.Center,HeroPosition)).Take(5).ToArray())DerivedHit(e,rig.def.effect.Power(rig.rank)*Deck.Damage,Vector3.zero,.08f,true);
                ObservePassive(rig,"Three blade actions released a circular slash.");ConstellationCue(rig,"sever","Three blade actions -> circular slash");fx.Cue("slash");
            });
        }
        void KatanaCrescent(LoadoutItem weapon,Enemy contact)
        {
            if(weapon.def.id!="windkatana"||!Once("katana:"+Deck.Items.IndexOf(weapon)))return;
            float reach=4.2f+.15f*(weapon.rank-1);var aim=contact.rig.Root.position-HeroPosition;aim.y=0;if(aim.sqrMagnitude<.01f)aim=hero.Root.forward;aim.Normalize();
            fx.Sweep(HeroPosition,aim,reach,32,Color.white,.35f,true,.1f);
            foreach(var e in enemies.Where(e=>e!=contact&&Reachable(e,reach)&&InCone(e,HeroPosition,aim,reach,32)).OrderBy(e=>Vector3.Distance(e.physics.Center,HeroPosition)).Take(2).ToArray())DerivedHit(e,8*Effect(weapon)*Deck.Damage,Vector3.zero,.06f,true);
            Note("Windcutter crescent");
        }
        void BeginBladePulses(LoadoutItem host,AbilityCard card,float damage,int count)
        {
            bladePulseHost=host;bladePulseCard=card;bladePulseDamage=damage;bladePulseCount=count;bladeBeat=0;
            BladePulse();
        }
        void BladePulse()
        {
            if(bladePulseHost==null||bladeBeat>=bladePulseCount)return;
            var host=bladePulseHost;var card=bladePulseCard;bool focused=host.HasAugment(AugmentId.Focused);int cap=focused?1:host.def.kind==ItemKind.Ultimate?8:3;
            var targets=enemies.Where(e=>Reachable(e,card.range)).OrderBy(e=>e==actionTarget?-1:Vector3.Distance(e.physics.Center,HeroPosition)).Take(cap).ToArray();
            var saved=currentCredit;currentCredit=new KillCredit{item=host,action=actionSerial};
            try{
                fx.Sweep(HeroPosition,hero.Root.forward,card.range,focused?35:180,Color.white,.22f,bladeBeat%2==1,.12f+.035f*bladeBeat);
                DiagnosticDelivery(host,targets);
                foreach(var e in targets)Hurt(e,bladePulseDamage/bladePulseCount*(focused?1.4f:1),Vector3.zero,.07f,true);
                fx.Cue("slash");bladeBeat++;
            }finally{currentCredit=saved;}
        }
        void AdvanceBladePulses()
        {
            // Original contact at 44%, later contacts at 62/80% or 58/72/86%.
            if(bladePulseHost==null||!actionDelivered)return;
            while(bladeBeat<bladePulseCount&&actionAge>=nativeDuration*(.44f+bladeBeat*(bladePulseCount==4?.14f:.18f)))BladePulse();
        }
        bool ResolveBladeAbility(LoadoutItem host,AbilityCard card,float damage)
        {
            if(card.id==AbilityId.PetalFlurry){BeginBladePulses(host,card,damage,3);return true;}
            if(card.id!=AbilityId.CrescentDraw)return false;
            bool focused=host.HasAugment(AugmentId.Focused);var aim=hero.Root.forward;float arc=focused?30:100;
            var targets=enemies.Where(e=>Reachable(e,card.range)&&InCone(e,HeroPosition,aim,card.range,arc)).OrderBy(e=>e==actionTarget?-1:Vector3.Distance(e.physics.Center,HeroPosition)).Take(focused?1:5).ToArray();
            fx.Sweep(HeroPosition,aim,card.range,arc,Color.white,.4f,false,.26f);DiagnosticDelivery(host,targets);
            foreach(var e in targets)Hurt(e,damage*(focused?1.4f:1),Vector3.zero,.12f,true);
            fx.Cue("slash");return true;
        }
    }
}

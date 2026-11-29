using System;
using System.Collections.Generic;
using System.Linq;

namespace VectorGame
{
    // Simulation heuristic, NOT a combat forecast or a player-facing stat.
    // Assume modest live-target coverage and incomplete defensive utilization.
    // Pool healing under the real per-action cap; duplicate marks never add rates.
    internal sealed class DefensiveDraftValue
    {
        internal float healing,barrier,control,score;
        internal static DefensiveDraftValue Read(AbilityDeck deck)
        {
            var result=new DefensiveDraftValue();var equipped=BuildSynergies.Equipped(deck).ToArray();
            var turns=new List<(LoadoutItem item,LoadoutItem other,float seconds,float damage)>();var seen=new HashSet<int>();
            float Hit(LoadoutItem i)
            {
                var a=LoadoutCatalog.Action(i);float coverage=i.HasAugment(AugmentId.Focused)?1:i.def.profile!=null?1+Math.Min(70,i.def.profile.arc)/100:1.7f;
                return Math.Min(a.damage*deck.Damage,55)*coverage; // discount overkill, no free chain/augment damage
            }
            float Duration(LoadoutItem i)=>LoadoutCatalog.Action(i).duration+(i.def.profile?.magazine>0?1.2f/i.def.profile.magazine:0);
            for(int slot=0;slot<5;slot++)
            {
                var entry=deck.Slots[slot];if(entry==null||!seen.Add(slot))continue;
                var item=entry.def.kind==ItemKind.Basic?deck.WeaponFor(entry):entry;LoadoutItem other=null;
                float seconds=Duration(item),damage=Hit(item);int pair=deck.PairAfter(slot);
                if(pair>=0&&seen.Add(pair)&&!deck.TwoHanded){other=deck.WeaponFor(deck.Slots[pair]);seconds=Math.Max(seconds,Duration(other));damage+=Hit(other);}
                turns.Add((item,other,seconds,damage));
            }
            float cycle=Math.Max(.4f,turns.Sum(t=>t.seconds)/deck.Speed),cap=(280+deck.MaxHealthBonus)*.01f;
            var brand=equipped.Where(i=>i.def.id=="DrainBrand").OrderByDescending(i=>LoadoutCatalog.SiphonRate(i.rank)).FirstOrDefault();
            float marked=brand==null?0:LoadoutCatalog.SiphonRate(brand.rank)*Math.Min(1,4*LoadoutCatalog.EffectScale(brand)/cycle)*.7f;
            // Fewer initial marks/weak opening reduce coverage; never assume an augment is free power.
            if(brand?.HasAugment(AugmentId.Focused)==true)marked*=.8f;
            if(brand?.HasAugment(AugmentId.Afterfield)==true)marked*=.65f;
            if(brand?.HasAugment(AugmentId.FollowThrough)==true)marked*=.75f;
            var armor=equipped.FirstOrDefault(i=>i.def.id=="reclaimer");float global=armor==null?0:LoadoutCatalog.ReclaimerRate(armor.rank);
            float Control(LoadoutItem i)=>i.def.id=="Breaker"?1:i.def.id=="SuppressiveVolley"?.7f:i.def.id=="SteelJab"?.3f:i.def.id=="GravityWell"||i.def.id=="VectorTether"?.5f:0;
            foreach(var turn in turns)
            {
                float own=turn.item.def.id=="siphonblade"?LoadoutCatalog.SiphonRate(turn.item.rank)*Hit(turn.item):0;
                if(turn.other?.def.id=="siphonblade")own+=LoadoutCatalog.SiphonRate(turn.other.rank)*Hit(turn.other);
                float localMark=turn.item.def.id=="leechgrips"?LoadoutCatalog.SiphonRate(turn.item.rank)*.7f:0;
                result.healing+=Math.Min(cap,turn.damage*(global+Math.Max(marked,localMark))+own);
                result.control+=Control(turn.item)*LoadoutCatalog.EffectScale(turn.item);
            }
            result.healing/=cycle;result.control=Math.Min(1,result.control/cycle);
            bool guns=equipped.Any(i=>i.def.profile?.magazine>0),blades=equipped.Any(i=>BladeDancerContent.Blade(i.def));
            bool launch=equipped.Any(i=>new[]{"MassDriver","hammer","breachhammer","VectorSling","pileknuckles","bastionmaul"}.Contains(i.def.id));
            foreach(var item in equipped)
            {
                float scale=LoadoutCatalog.EffectScale(item);
                switch(item.def.id)
                {
                    case "Counterguard":result.barrier+=LoadoutCatalog.CounterguardCapacity(item)*.35f/cycle;break;
                    case "RepulsorGuard":result.barrier+=20*scale*.35f/cycle;break;
                    case "plate":case "staticshroud":result.barrier+=item.def.effect.Power(item.rank)*.45f/cycle;break;
                    case "duelist":if(guns||blades)result.barrier+=3*3*.5f/cycle;break;
                    case "counterweight":if(launch)result.barrier+=item.def.effect.Power(item.rank)*.45f/cycle;break;
                    case "recoil":if(guns)result.barrier+=LoadoutCatalog.RecoilBlock(item)*.35f/4;break;
                    case "treads":result.healing+=item.def.effect.Power(item.rank)*.3f/cycle;break;
                    case "ventgreaves":if(guns)result.healing+=item.def.effect.Power(item.rank)*.35f/4;break;
                    case "harvest":result.healing+=Math.Min((280+deck.MaxHealthBonus)*(.08f+.01f*(item.rank-1)),Hit(item)*.2f*scale)/LoadoutCatalog.Cooldown(item);break;
                    case "lastbastion":result.barrier+=60*scale*.35f/LoadoutCatalog.Cooldown(item);break;
                }
            }
            if(equipped.Any(i=>i.def.id=="reservoir"))result.barrier+=Math.Min(result.healing,2);
            // Smooth diminishing returns discourage three defense actions or redundant marks.
            result.score=30*result.healing/(result.healing+1.5f)+18*result.barrier/(result.barrier+4)+6*result.control;
            return result;
        }
    }
}

using System;
using System.Linq;

namespace VectorGame
{
    internal static class DefensiveDraftChecks
    {
        internal static void Run(Action<bool,string> check)
        {
            bool original=AutomatedLoadoutPolicy.OriginalDefense;
            try
            {
                AutomatedLoadoutPolicy.OriginalDefense=false;
                var d=new AbilityDeck(4319);var arc=d.Acquire(LoadoutCatalog.Find("ArcBolt"),3);d.Move(arc,PlaceKind.Sequence,2);
                var offers=new[]{new RewardOffer(LoadoutCatalog.Find("ReapingCut")),new RewardOffer(LoadoutCatalog.Find("DrainBrand"),1,3),new RewardOffer(LoadoutCatalog.Find("RazorFan"),1,2)};
                d.Open(DraftKind.Ability,false);for(int i=0;i<3;i++)d.Offers[i]=offers[i];
                string before=d.Loadout;var choice=AutomatedLoadoutPolicy.Choose(d,"sever");
                check(choice.projection.after.Slots.Any(i=>i?.def.id=="DrainBrand"),"Sever values the offered Rare Drain Brand crossover beside Rare Arc Bolt");
                check(d.Loadout==before&&d.Slots.All(i=>i?.def.id!="DrainBrand"),"defense evaluation never edits the actual player sequence");
                var brand=d.Acquire(LoadoutCatalog.Find("DrainBrand"));d.Move(brand,PlaceKind.Sequence,3);
                float common=DefensiveDraftValue.Read(d).healing;brand.rank=3;
                check(DefensiveDraftValue.Read(d).healing>common,"stronger marks improve estimated healing when below the shared cap");
                float prior=DefensiveDraftValue.Read(d).healing;var reserve=d.Acquire(brand.def,3);
                check(Math.Abs(DefensiveDraftValue.Read(d).healing-prior)<.001f,"stored defenses do not benefit the equipped kit");
                d.Move(reserve,PlaceKind.Sequence,4);
                check(DefensiveDraftValue.Read(d).score<54,"defensive utility has a bounded total, including duplicate marks");
                var links=BuildSynergies.Describe(d,brand.def,incomingItem:brand);
                check(links.Any(l=>l.partner==arc&&l.text.Contains("damage heals")),"Drain Brand explains healing from an equipped damaging ability");
                check(!BuildSynergies.Describe(d,brand.def,arc,brand).Any(l=>l.partner==arc),"defensive hint excludes a displaced damage partner");
                check(!BuildSynergies.Find(d,brand.def,incomingItem:brand).Any(l=>l.partner==arc),"presentation-only healing link does not enter reward curation");
                var rifle=d.Acquire(LoadoutCatalog.Find("rifle"));d.Move(rifle,PlaceKind.Weapon,0);
                check(BuildSynergies.Describe(d,brand.def).Count(l=>l.partner==rifle)==1,"locked two-handed damage source appears once in healing hints");
                var coat=d.Acquire(LoadoutCatalog.Find("reclaimer"));d.Move(coat,PlaceKind.Armor);
                check(!BuildSynergies.Describe(d,LoadoutCatalog.Find("reservoir")).Any(l=>l.partner==coat),"replacing armor cannot claim its removed healing source");
                check(!BuildSynergies.Describe(d,LoadoutCatalog.Find("Counterguard"),incomingItem:new LoadoutItem(LoadoutCatalog.Find("Counterguard"))).Any(l=>l.key=="siphon"),"zero-damage barrier is not presented as a healing hit");
                AutomatedLoadoutPolicy.OriginalDefense=true;float baseline=AutomatedLoadoutPolicy.Score(d,"sever");
                AutomatedLoadoutPolicy.OriginalDefense=false;
                check(Math.Abs(AutomatedLoadoutPolicy.Score(d,"sever")-baseline-DefensiveDraftValue.Read(d).score)<.001f,"same-binary baseline isolates only defensive valuation");
            }
            finally{AutomatedLoadoutPolicy.OriginalDefense=original;}
        }
    }
}

using System;
using System.Linq;

namespace VectorGame
{
    internal static class BladeSequenceChecks
    {
        internal static AbilityDeck Fixture(string weapon="windkatana",int seed=1741)
        {
            var d=new AbilityDeck(seed);
            d.Move(d.Acquire(LoadoutCatalog.Find(weapon)),PlaceKind.Weapon,0);
            if(!d.TwoHanded)d.Move(d.Acquire(LoadoutCatalog.Find(weapon)),PlaceKind.Weapon,1);
            d.Move(d.Acquire(LoadoutCatalog.Find("bladedancer")),PlaceKind.Rig);
            foreach(string id in new[]{"CrescentDraw","GravityWell","ArcBolt"})d.Move(d.Acquire(LoadoutCatalog.Find(id)),PlaceKind.Sequence,Array.FindIndex(d.Slots,i=>i==null));
            return d;
        }
        internal static void Run(Action<bool,string> check)
        {
            var d=Fixture();var before=d.Loadout;var blocked=BladeSequencePlan.Read(d);
            check(!blocked.Possible,"pair + cut / gather / lightning cannot produce three consecutive blade actions, even across loops");
            var p=d.PreviewChange(null,d.Slots[3],PlaceKind.Sequence,0);
            var ready=BladeSequencePlan.Read(p.after);
            check(ready.Possible&&ready.labels.Count(s=>s=="SLASH")==1,"moving gather before the three blade turns exposes one slash");
            check(d.Loadout==before&&!BladeSequencePlan.Read(d).Possible,"preview does not mutate live sequence or chain");
            bool original=AutomatedLoadoutPolicy.OriginalBlades;AutomatedLoadoutPolicy.OriginalBlades=false;
            try{
                float withRig=AutomatedLoadoutPolicy.Score(p.after,"sever");p.after.Move(p.after.Rig,PlaceKind.Inventory);
                check(withRig-AutomatedLoadoutPolicy.Score(p.after,"sever")>4,"drafter values actual rig payoff beyond its generic gear value");
                d.Move(d.Acquire(LoadoutCatalog.Find("PetalFlurry")),PlaceKind.Sequence,4);AutomatedLoadoutPolicy.Arrange(d,"sever");
                check(BladeSequencePlan.Read(d).firstPayoff==3,"drafter places gather before a paired blade / cut / cut payoff");
                var all=new AbilityDeck(19);foreach(var def in LoadoutCatalog.Weapons.Concat(LoadoutCatalog.Abilities))if(def!=LoadoutCatalog.Fists)all.Acquire(def,2);
                AutomatedLoadoutPolicy.EquipStored(all,"sever");check(BuildSynergies.Equipped(all).Any(i=>i.def.kind==ItemKind.Weapon&&BladeDancerContent.Blade(i.def)),"Sever preference actually retains a sword when equal-rarity catalog is available");
            }finally{AutomatedLoadoutPolicy.OriginalBlades=original;}
            d=Fixture("greatsword");d.Move(d.Acquire(LoadoutCatalog.Find("PetalFlurry")),PlaceKind.Sequence,4);d.Move(d.Slots[3],PlaceKind.Sequence,0);var heavy=BladeSequencePlan.Read(d);
            check(heavy.Possible&&heavy.labels.Contains("LOCKED / 1 TURN"),"locked two-handed pair contributes once");
            d=Fixture();d.Move(d.Slots[3],PlaceKind.Inventory);d.Move(d.Slots[4],PlaceKind.Inventory);
            var sparse=BladeSequencePlan.Read(d);check(sparse.Possible&&sparse.firstPayoff==2&&sparse.firstLapTurns==2&&Math.Abs(sparse.PayoffsPerTurn-1f/3)<.001f,"two blade turns carry charge into later laps through empty slots");
            d.Move(d.Basics[0],PlaceKind.Sequence,4);d.Move(d.Basics[1],PlaceKind.Sequence,0);var seam=BladeSequencePlan.Read(d);
            check(seam.Possible&&Math.Abs(seam.PayoffsPerTurn-1f/3)<.001f,"matching basics pair across repeat boundary without double counting");
            d.Move(d.Acquire(LoadoutCatalog.Find("thousandcuts")),PlaceKind.Ultimate);
            check(BladeSequencePlan.Read(d).PayoffsPerTurn==seam.PayoffsPerTurn,"separate ultimate does not advance or reset forecast");
            d.Move(d.Acquire(LoadoutCatalog.Find("ArcBolt")),PlaceKind.Sequence,3);
            check(!BladeSequencePlan.Read(d).Possible,"a non-blade action interrupts an otherwise looping two-action chain");
        }
    }
}

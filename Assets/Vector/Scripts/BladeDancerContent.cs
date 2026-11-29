using System.Linq;
using UnityEngine;

namespace VectorGame
{
    // A Sever offshoot: these are unlockable identities, not a new class or resource bar.
    public static class BladeDancerContent
    {
        public static readonly string[] Ids={"windkatana","CrescentDraw","bladedancer","PetalFlurry","thousandcuts"};
        public static bool Contains(string id)=>Ids.Contains(id);
        public static bool Blade(ItemDefinition d)=>d!=null&&(d.kind==ItemKind.Weapon&&d.weapon==WeaponKind.Sword||d.kind==ItemKind.Ability&&(d.ability.id==AbilityId.ReapingCut||d.ability.id==AbilityId.RazorFan||d.ability.id==AbilityId.CrescentDraw||d.ability.id==AbilityId.PetalFlurry));
        public static readonly ItemDefinition[] Weapons={new ItemDefinition("windkatana","Windcutter Katana",ItemKind.Weapon,"Quick cleave. First contact each action sends a short crescent through nearby foes.","More damage and crescent reach with rarity. Rare+: one severed target launches per action.",WeaponKind.Sword,1){profile=new WeaponProfile(WeaponStyle.Edge,21,.52f,3.2f,50,1.5f,0,3),tags="sever blade",tradeoff="Short reach. Crescent hits two other foes; once per owned katana per action."}};
        static ItemDefinition Cut(AbilityId id,string name,string desc,string cost,float damage,float time,float range)=>new ItemDefinition(id.ToString(),name,ItemKind.Ability,desc,"More total damage and reach with rarity. Focused trades area for 40% more damage.",ability:new AbilityCard(id,name,desc,desc,time,range,damage,3)){tags="sever blade",tradeoff=cost,effect=new EffectProfile(1,range,.1f)};
        public static readonly ItemDefinition[] Abilities={
            Cut(AbilityId.CrescentDraw,"Crescent Draw","Draw a broad, close cutting arc through up to five foes. Lethal hits sever.","200-degree frontal arc. No rear coverage; one deliberate cut.",28,.8f,3.8f),
            Cut(AbilityId.PetalFlurry,"Petal Flurry","Three quick circular cuts through up to three nearby foes per beat. Lethal hits sever.","Damage shown is total over three beats. Close reach; commits the sequence for the full flurry.",39,1.05f,3.1f)
        };
        public static readonly ItemDefinition[] Gear={new ItemDefinition("bladedancer","Blade Dancer Rig",ItemKind.Rig,"Land three consecutive blade actions to release a circular slash.","Slash damage +15% and reach +0.15m per rarity step; up to five targets."){signature=Signature.BladeDancer,effect=new EffectProfile(18,3.5f,0),tags="sever blade tempo",tradeoff="Sword basics, Reaping Cut, Razor Fan, Crescent Draw and Petal Flurry count. A paired or two-handed attack counts once. Other sequence actions or a missed action reset the chain. Ultimates are neutral. Chain resets each encounter."}};
        public static readonly ItemDefinition[] Ultimates={new ItemDefinition("thousandcuts","Thousand Cuts",ItemKind.Ultimate,"Release four circular cutting waves through up to eight nearby foes per beat.","More total damage and reach with rarity. Lethal hits sever.",ability:new AbilityCard(AbilityId.Ultimate,"Thousand Cuts","Four close cutting waves.","Four close cutting waves.",1.6f,5.2f,96,3)){tags="sever blade",tradeoff="18s recharge. Damage shown is total over four beats; no distant coverage. Finishes before the next sequence action."}};
        public static string Short(string id)=>id=="windkatana"?"Quick cleave sends a short crescent.":id=="CrescentDraw"?"One broad draw-cut through five foes.":id=="PetalFlurry"?"Three circular cuts at close range.":id=="bladedancer"?"Three blade actions release a circle slash.":id=="thousandcuts"?"Four cutting waves shred nearby foes.":"";
    }
}

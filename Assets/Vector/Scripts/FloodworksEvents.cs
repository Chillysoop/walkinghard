using System;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    // Preview-local choices. They never enter the saved expedition graph or Office ledger.
    public sealed class FloodEventState
    {
        public int stage,selected,roll,chance=75,harm;
        public bool resolved,failed,closed;
        public EventLot[] lots;
        public LoadoutItem reward;
        public int rewardRank;
        public string result="";
    }
    public sealed partial class VectorEncounter
    {
        public FloodEventState FloodEvent {get;private set;}
        public bool FloodEventOpen=>FloodworksActive&&State==RunState.Drafting&&FloodEvent!=null&&!FloodEvent.closed;
        public string FloodEventTitle=>FloodEvent?.stage==0?"RECOVERED CARGO":"PRESSURE TAP";
        public EventLot FloodLot=>FloodEventOpen?FloodEvent.lots[FloodEvent.selected]:null;
        public void BeginFloodEvents(int build=0,int rank=3,int seed=1741)
        {
            BeginDrainage(build,rank,seed);FloodworksMode=3;Salvage=30;
            PrepareFloodEvent(0);
        }
        void PrepareFloodEvent(int stage)
        {
            var pool=EventPool();var gear=pool.Where(d=>d.kind==ItemKind.Weapon||d.kind==ItemKind.Rig||LoadoutCatalog.IsArmor(d.kind)).ToArray();
            var s=FloodEvent=new FloodEventState{stage=stage,harm=Mathf.CeilToInt(MaxHealth*.08f)};
            if(stage==0)
            {
                var copy=EventCopy();var novel=gear.Where(d=>!Deck.Items.Any(i=>i.def==d)).ToArray();
                if(novel.Length==0)novel=gear.Where(d=>d!=copy.def).ToArray();
                var discovery=new RewardOffer(EventPick(novel),1,ItemRarity.Roll(eventRandom));
                s.lots=new[]{copy,discovery}.Select(o=>new EventLot{first=o,price=CopyCost(o.rank),chance=100}).ToArray();
                ApplyAffordableCargo(s.lots[0],Seed);
            }
            else s.lots=new[]{new EventLot{first=new RewardOffer(EventPick(pool),1,ItemRarity.Roll(eventRandom)),chance=s.chance}};
        }
        public bool SelectFloodLot(int index)
        {if(!FloodEventOpen||FloodEvent.resolved||index<0||index>=FloodEvent.lots.Length)return false;FloodEvent.selected=index;return true;}
        public bool CanResolveFloodEvent=>FloodEventOpen&&!FloodEvent.resolved&&(FloodEvent.stage==0?Salvage>=FloodLot.price:Health>FloodEvent.harm);
        public bool ResolveFloodEvent()
        {
            if(!CanResolveFloodEvent)return false;var s=FloodEvent;var lot=FloodLot;s.resolved=true;
            if(s.stage==0){Salvage-=lot.price;s.result="Paid "+lot.price+" salvage. ";}
            else
            {
                s.roll=eventRandom.Next(1,101);s.failed=s.roll>s.chance;
                if(s.failed){RecordIncoming(FloodEventTitle,s.harm);Health-=s.harm;s.result="Tap failed: -"+s.harm+" integrity. No reward.\nRolled "+s.roll+" / needed "+s.chance+" or less.";return true;}
                s.result="Tap opened. No integrity lost.\nRolled "+s.roll+" / needed "+s.chance+" or less. ";
            }
            float max=MaxHealth;var hands=Deck.Weapons.ToArray();var item=Deck.Acquire(lot.first.def,lot.first.rank);Health=Mathf.Clamp(Health+MaxHealth-max,0,MaxHealth);
            s.reward=item;s.rewardRank=item.rank;
            s.result+=(item.rank>lot.first.rank?"Fused "+ItemRarity.Names[lot.first.rank]+" → "+ItemRarity.Names[item.rank]+". ":"Received "+ItemRarity.Names[item.rank]+" ")+item.def.name+".\n"+
                (Deck.Inventory.Contains(item)?"In storage. Equip at the workbench.":"Updated the equipped item.");
            foreach(int hand in Enumerable.Range(0,2).Where(i=>hands[i]!=null&&Deck.Weapons[i]==null))s.result+=" Hand "+(hand+1)+" returns to fists.";
            return true;
        }
        public bool LeaveFloodEvent()
        {
            if(!FloodEventOpen)return false;
            if(FloodEvent.stage==0)PrepareFloodEvent(1);
            else {FloodEvent.closed=true;Deck.OpenWorkbench();hud?.PrepareFloodworksWorkbench();}
            return true;
        }
    }
}

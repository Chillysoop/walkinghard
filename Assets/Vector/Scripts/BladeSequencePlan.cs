using System;
using System.Collections.Generic;
using System.Linq;

namespace VectorGame
{
    // A conditional forecast, not combat state: assumes every direct blade action lands.
    // Use production traversal, including pairs across the repeat boundary. Detect the
    // repeating (slot, charge) state so a partial chain can carry into the next lap.
    internal sealed class BladeSequencePlan
    {
        public readonly string[] labels=Enumerable.Repeat("EMPTY",5).ToArray();
        public readonly bool[] blades=new bool[5];
        public int firstPayoff=-1,firstLapTurns,cycleTurns,cyclePayoffs;
        public float PayoffsPerTurn=>cycleTurns>0?(float)cyclePayoffs/cycleTurns:0;
        public bool Possible=>firstPayoff>=0;
        public static BladeSequencePlan Read(AbilityDeck deck)
        {
            var plan=new BladeSequencePlan();var states=new Dictionary<int,(int turn,int payoffs)>();var visited=new HashSet<int>();
            int slot=deck.NextOccupied(0),chain=0,turn=0,payoffs=0;
            while(slot>=0)
            {
                int state=slot*3+chain;
                if(states.TryGetValue(state,out var prior)){plan.cycleTurns=turn-prior.turn;plan.cyclePayoffs=payoffs-prior.payoffs;break;}
                states[state]=(turn,payoffs);var item=deck.Slots[slot];int pair=deck.PairAfter(slot);
                bool blade=BladeDancerContent.Blade((item.def.kind==ItemKind.Basic?deck.WeaponFor(item):item).def);
                string label;
                if(blade){if(++chain==3){chain=0;payoffs++;if(plan.firstPayoff<0)plan.firstPayoff=turn;label="SLASH";}else label=chain+" / 3";}
                else {label=chain>0?"BREAKS CHAIN":"RESET";chain=0;}
                if(visited.Add(slot)){plan.labels[slot]=label;plan.blades[slot]=blade;}
                if(pair>=0&&visited.Add(pair)){plan.labels[pair]=deck.TwoHanded?"LOCKED / 1 TURN":"PAIRED / 1 TURN";plan.blades[pair]=blade;}
                turn++;int next=deck.NextOccupied(((pair>=0?pair:slot)+1)%5);
                if(plan.firstLapTurns==0&&(next<=slot||pair>=0&&pair<slot))plan.firstLapTurns=turn;
                slot=next;
            }
            return plan;
        }
    }
}

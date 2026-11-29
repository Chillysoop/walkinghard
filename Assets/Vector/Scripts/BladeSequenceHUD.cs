using UnityEngine;

namespace VectorGame
{
    public sealed partial class PrototypeHUD
    {
        bool BladePreviewVisible=>game.Deck.Rig?.def.id=="bladedancer"||loadoutHover?.projection?.after.Rig?.def.id=="bladedancer";
        string BladeHeading(int slot,string heading)
        {
            if(game.Deck.Rig?.def.id!="bladedancer")return heading;
            string marker=BladeSequencePlan.Read(game.Deck).labels[slot].Replace(" / 1 TURN","").Replace("BREAKS CHAIN","RESET");
            return heading+" · "+marker;
        }
        void DrawBladeSequence(float y,float width,float slotWidth)
        {
            if(game.Deck.Rig?.def.id!="bladedancer")return;
            var deck=game.Deck;
            var plan=BladeSequencePlan.Read(deck);bool equipped=deck.Rig?.def.id=="bladedancer";
            // Neutral white markers leave all item-border colors exclusively for rarity.
            for(int i=0;i<5;i++)
            {
                Rect r=new Rect(20+i*(slotWidth+8),y+23,slotWidth,1);
                if(plan.blades[i]&&equipped)Box(new Rect(r.x+10,r.y,r.width-20,1),white);
            }
            string status=!equipped?"NO BLADE DANCER":!plan.Possible?"CHAIN BLOCKED":plan.firstPayoff>=plan.firstLapTurns?"SLASH ON LATER LAP":"3 BLADE ACTIONS → SLASH";
            if(game.TargetWaitWarning==null)Label(new Rect(355,y-23,width-390,20),status+" · HITS REQUIRED · PAIRS COUNT ONCE · ULTIMATE NEUTRAL",10,white,true);
        }
        string BladeDropForecast()
        {
            var p=loadoutHover;if(p?.explicitTarget!=true||p.projection?.valid!=true||!BladePreviewVisible)return "";
            var deck=p.projection.after;if(deck.Rig?.def.id!="bladedancer")return "AFTER DROP: BLADE DANCER REMOVED\n\n";
            var plan=BladeSequencePlan.Read(deck);
            string text="AFTER DROP / IF HITS LAND\n"+(plan.Possible?"Chain can trigger.":"Chain blocked. Put three blade actions together.");
            for(int i=0;i<5;i++)text+="\n"+(i+1)+". "+(deck.Slots[i]==null?"Empty":deck.Card(deck.Slots[i]).name)+" · "+plan.labels[i];
            return text+"\nFirst pass shown. Pairs count once; ultimate is neutral.\n\n";
        }
    }
}

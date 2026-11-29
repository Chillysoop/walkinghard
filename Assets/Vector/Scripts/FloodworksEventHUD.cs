using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class PrototypeHUD
    {
        internal Rect FloodLotRect(int index,float w,float h)=>new Rect(w/2-504+index*516,h/2-145,492,238);
        internal Rect FloodBuyRect(float w,float h)=>new Rect(w/2+24,h/2+220,480,48);
        internal Rect FloodLeaveRect(float w,float h)=>new Rect(w/2-504,h/2+220,480,48);
        internal bool HandleFloodEventPointer(EventType type,Vector2 point,float w,float h)
        {
            if(type!=EventType.MouseDown||!game.FloodEventOpen)return false;
            if(FloodLeaveRect(w,h).Contains(point))return game.LeaveFloodEvent();
            if(FloodBuyRect(w,h).Contains(point)&&!game.FloodEvent.resolved)return game.ResolveFloodEvent();
            if(game.FloodEvent.stage==0)for(int i=0;i<2;i++)if(FloodLotRect(i,w,h).Contains(point))return game.SelectFloodLot(i);
            return false;
        }
        string FloodEventTerms=>game.FloodEvent.stage==0?"Choose one item. Pay its listed salvage price. Guaranteed reward. Pass for free.":"75%: receive this item, no injury. 25%: lose "+game.FloodEvent.harm+" integrity, no item. One attempt. Leave for free.";
        string FloodRewardText(RewardOffer offer,bool resolved)
        {
            if(resolved)return ItemSummary(game.FloodEvent.reward);
            if(game.FloodEvent.resolved)return ItemSummary(new LoadoutItem(offer.def,offer.rank));
            EventRewardDestination(offer,out int rank);return (rank>offer.rank?"AFTER FUSION · ":"")+ItemSummary(new LoadoutItem(offer.def,rank));
        }
        string FloodRewardStats(RewardOffer offer,bool resolved)
        {
            int rank=offer.rank;if(resolved)rank=game.FloodEvent.rewardRank;else if(!game.FloodEvent.resolved)EventRewardDestination(offer,out rank);
            return rank>offer.rank?"BEFORE  "+ItemStats(offer.def,offer.rank)+"\nAFTER    "+ItemStats(offer.def,rank):ItemStats(offer.def,rank);
        }
        void FloodRewardCard(Rect r,EventLot lot,int index)
        {
            var s=game.FloodEvent;bool resolved=s.resolved&&s.reward!=null&&index==s.selected;
            var o=lot.first;int rank=o.rank;string destination=resolved?"RECEIVED · "+VectorEncounter.DistrictPrizeDestination(game.Deck,s.reward):EventRewardDestination(o,out rank);
            if(resolved)rank=s.rewardRank;
            else if(s.resolved){rank=o.rank;destination=s.failed?"NOT RECEIVED":"PASSED";}
            Plate(r,ink,RarityColor(rank).gamma,8,2);
            if(s.stage==0&&s.selected==index)Outline(new Rect(r.x-4,r.y-4,r.width+8,r.height+8),white,10,1);
            CategoryArt(new Rect(r.x+16,r.y+48,65,65),o.def);
            Label(new Rect(r.x+16,r.y+13,r.width-32,22),(s.stage==0?(index==0?"MATCHING COPY":"UNFAMILIAR GEAR"):"POSSIBLE REWARD")+(s.stage==0&&s.selected==index?" · SELECTED":""),12,white,true);
            Label(new Rect(r.x+96,r.y+46,r.width-112,45),o.def.name,22,white,true);
            string rarity=rank>o.rank?ItemRarity.Names[o.rank]+" → "+ItemRarity.Names[rank]:ItemRarity.Names[rank];
            Label(new Rect(r.x+96,r.y+92,r.width-112,20),ItemRole(o.def)+" · "+rarity.ToUpperInvariant(),12,RarityColor(rank).gamma,true);
            Label(new Rect(r.x+16,r.y+123,r.width-32,37),FloodRewardText(o,resolved),14,white);
            Label(new Rect(r.x+16,r.y+163,r.width-32,37),FloodRewardStats(o,resolved),11,muted);
            Label(new Rect(r.x+16,r.y+207,r.width-32,24),destination,11,RarityColor(rank).gamma,true);
        }
        void FloodEventScreen(float w,float h)
        {
            var s=game.FloodEvent;float x=w/2-530,y=h/2-300;
            Box(new Rect(0,0,w,h),new Color(0,0,0,.68f));Panel(new Rect(x,y,1060,600));
            Label(new Rect(x+26,y+20,750,34),game.FloodEventTitle,27,white,true);
            Label(new Rect(x+26,y+64,940,24),"EVENT "+(s.stage+1)+" / 2 · PREVIEW SALVAGE "+game.Salvage+" · INTEGRITY "+Mathf.CeilToInt(game.Health)+" / "+Mathf.RoundToInt(game.MaxHealth),15,white,true);
            Label(new Rect(x+26,y+101,1008,43),FloodEventTerms,15,white);
            if(s.stage==0)for(int i=0;i<2;i++)FloodRewardCard(FloodLotRect(i,w,h),s.lots[i],i);
            else FloodRewardCard(new Rect(w/2-330,h/2-145,660,238),s.lots[0],0);
            if(s.resolved)Label(new Rect(x+26,y+410,1008,90),s.result,17,white,true);
            else
            {
                Label(new Rect(x+26,y+405,1008,35),s.stage==0?"LEFT: "+s.lots[0].price+" SALVAGE     ·     RIGHT: "+s.lots[1].price+" SALVAGE":"Risk applies only on failure. Your banked salvage is safe.",17,white,true);
                Label(new Rect(x+26,y+444,1008,42),"Rewards go to storage or fuse with identical copies at the same rarity.\nThis preview does not change your saved journey or Office.",14,muted);
            }
            var leave=FloodLeaveRect(w,h);var buy=FloodBuyRect(w,h);
            Plate(leave,ink,line,6);Label(leave,s.stage==0?(s.resolved?"NEXT EVENT":"PASS · KEEP SALVAGE"):(s.resolved?"EDIT LOADOUT":"LEAVE · EDIT LOADOUT"),14,white,true,TextAnchor.MiddleCenter);
            if(!s.resolved)
            {
                Plate(buy,ink,game.CanResolveFloodEvent?white:line,6);
                Label(buy,game.CanResolveFloodEvent?(s.stage==0?"BUY · "+game.FloodLot.price+" SALVAGE":"OPEN TAP · 75% SUCCESS"):(s.stage==0?"NEED "+game.FloodLot.price+" SALVAGE":"TOO LITTLE INTEGRITY"),14,game.CanResolveFloodEvent?white:muted,true,TextAnchor.MiddleCenter);
            }
            Label(new Rect(x+26,y+578,1008,18),"ESC: leave this event · Combat stays paused until you click Let's Fight at the workbench.",11,muted);
            if(Event.current.button==0&&HandleFloodEventPointer(Event.current.type,Pointer,w,h))Event.current.Use();
        }
        internal bool FloodEventTextFits()
        {
            var s=game.FloodEvent;bool ok=Style(15).CalcHeight(new GUIContent(FloodEventTerms),1008)<=43&&Style(17,true).CalcHeight(new GUIContent(s.result),1008)<=90;
            foreach(var lot in s.lots)
            {bool resolved=s.resolved&&s.reward!=null&&lot==game.FloodLot;ok&=Style(22,true).CalcHeight(new GUIContent(lot.first.def.name),380)<=45;ok&=Style(14).CalcHeight(new GUIContent(FloodRewardText(lot.first,resolved)),460)<=37;ok&=Style(11).CalcHeight(new GUIContent(FloodRewardStats(lot.first,resolved)),460)<=37;}
            return ok;
        }
    }
}

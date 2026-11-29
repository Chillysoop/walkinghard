using UnityEngine;

namespace VectorGame
{
    public sealed partial class PrototypeHUD
    {
        internal bool VerifyContractFit;internal bool ContractTextFits {get;private set;}
        internal Rect ContractCard(int index,float w,float h)=>new Rect(w/2-450+index*302,h/2-176,290,254);
        internal Rect ContractStart(float w,float h)=>new Rect(w/2+116,h/2+210,334,44);
        internal Rect ContractBack(float w,float h)=>new Rect(w/2-450,h/2+210,180,44);
        internal bool HandleContractPointer(EventType type,Vector2 point,float w,float h)
        {
            if(type!=EventType.MouseDown||!game.ContractsOpen||game.State!=VectorEncounter.RunState.Ready)return false;
            for(int i=0;i<3;i++)if(ContractCard(i,w,h).Contains(point)){game.SelectContract(i);return true;}
            if(ContractBack(w,h).Contains(point)){game.CloseContracts();return true;}
            if(ContractStart(w,h).Contains(point)){if(game.ContractStartAvailable)game.StartSelectedContract();return true;}
            return false;
        }
        void ContractMenu(float w,float h)
        {
            ContractTextFits=true;float x=w/2-478,y=h/2-300;Panel(new Rect(x,y,956,600));
            Label(new Rect(x+28,y+24,900,35),"CHALLENGE CONTRACTS",27,white,true);
            Label(new Rect(x+28,y+68,900,24),"One rule for the journey. Choose your challenge.",16,muted);
            for(int i=0;i<3;i++)
            {
                var c=ChallengeContract.All[i];if(VerifyContractFit)ContractTextFits&=Style(16).CalcHeight(new GUIContent(c.rule),254)<=78&&Style(19,true).CalcSize(new GUIContent(c.name.ToUpperInvariant())).x<=254;var r=ContractCard(i,w,h);bool selected=i==game.ContractSelection;
                Plate(r,ink,selected?Accent:line,9,selected?2:1);Label(new Rect(r.x+18,r.y+20,r.width-36,27),c.name.ToUpperInvariant(),19,white,true);
                Label(new Rect(r.x+18,r.y+62,r.width-36,78),c.rule,16,white);
                var best=game.BestContract(c.id);Label(new Rect(r.x+18,r.y+166,r.width-36,24),best==null?"NO SCORE YET":"BEST  "+best.score.ToString("N0"),17,selected?Accent:white,true);
                Label(new Rect(r.x+18,r.y+202,r.width-36,22),best==null?"21 encounters":best.complete?"JOURNEY CLEARED":"DEEPEST  "+best.depth+" / 21",12,muted);
            }
            var chosen=ChallengeContract.All[game.ContractSelection];var record=game.BestContract(chosen.id);
            Label(new Rect(x+28,y+400,900,28),chosen.tip,16,white);
            Label(new Rect(x+28,y+439,900,22),"Boss fights use their usual rules. Earn normal Sparks and rewards.",13,muted);
            Label(new Rect(x+28,y+468,900,23),"Scores for v"+Application.version+(record==null?"":" · best score used "+record.unlocks.Length+" unlocked patterns · seed "+record.seed),12,muted);
            void DrawButton(Rect r,string label,bool primary,bool enabled=true){Plate(r,ink,enabled?(primary?Accent:muted):line,6,1.5f);Label(r,label,13,enabled?white:muted,true,TextAnchor.MiddleCenter);}
            DrawButton(ContractBack(w,h),"BACK [ ESC ]",false);
            DrawButton(ContractStart(w,h),"START NEW CONTRACT [ ENTER ]",true,game.ContractStartAvailable);
            string message=game.ContractMessage.Length>0?game.ContractMessage:game.HasCheckpoint?"Starting a new run replaces your saved checkpoint.":"← / → choose a contract";
            Label(new Rect(x+28,y+568,900,22),message,12,muted);
            if(Event.current.button==0&&HandleContractPointer(Event.current.type,Pointer,w,h))Event.current.Use();
        }
    }
}

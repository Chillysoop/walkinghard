using UnityEngine;

namespace VectorGame
{
    public sealed partial class PrototypeHUD
    {
        internal void PrepareFloodworksWorkbench(){ClearLoadoutGesture();SetManageBuild(true);}
        internal Rect FloodBuildRect(int i,float w,float h)=>new Rect(w/2-420+i%2*430,h/2-138+i/2*116,410,100);
        internal bool HandleFloodMenu(EventType type,Vector2 point,float w,float h)
        {
            if(type!=EventType.MouseDown||!game.FloodworksMenuOpen)return false;
            if(FloodModeRect(false,w,h).Contains(point)){game.SelectFloodworksMode(false);return true;}
            if(FloodModeRect(true,w,h).Contains(point)){game.SelectFloodworksMode(true);return true;}
            for(int i=0;i<4;i++)if(FloodBuildRect(i,w,h).Contains(point)){if(game.SluicekeeperSelected)game.BeginSluicekeeper(i);else game.BeginFloodworks(i);return true;}
            return false;
        }
        internal Rect FloodModeRect(bool boss,float w,float h)=>new Rect(w/2-420+(boss?430:0),h/2-226,410,34);
        void FloodworksMenu(float w,float h)
        {
            float x=w/2-450,y=h/2-300;Panel(new Rect(x,y,900,600));
            Label(new Rect(x+30,y+22,840,38),"THE FLOODWORKS",30,white,true);
            foreach(bool boss in new[]{false,true}){var tab=FloodModeRect(boss,w,h);Plate(tab,ink,game.SluicekeeperSelected==boss?Accent:line,5);Label(tab,boss?"SLUICEKEEPER / BOSS PREVIEW":"THREE-FIGHT COURSE",14,white,true,TextAnchor.MiddleCenter);}
            Label(new Rect(x+30,y+120,840,30),game.SluicekeeperSelected?"Disrupt the surge. Attack exposed valves. Choose a practice build.":"Three fights beneath a suspended reservoir. Choose a practice build.",16,white);
            for(int i=0;i<4;i++)
            {
                var r=FloodBuildRect(i,w,h);Plate(r,ink,r.Contains(Pointer)?Accent:line,8);
                Label(new Rect(r.x+18,r.y+15,r.width-36,28),Floodworks.Builds[i],20,white,true);
                Label(new Rect(r.x+18,r.y+51,r.width-36,42),Floodworks.BuildHints[i],14,white);
            }
            Label(new Rect(x+30,y+420,840,60),"Rare equipment, a ready loadout and a charging ultimate.\nDrag actions into your preferred order before each fight. Practice earns no Sparks.",15,white);
            if(Button(new Rect(x+30,y+540,220,40),"BACK [ ESC ]"))game.CloseFloodworksMenu();
            Label(new Rect(x+280,y+548,590,26),"Your saved journey is kept.",13,muted,false,TextAnchor.MiddleRight);
            if(Event.current.button==0&&HandleFloodMenu(Event.current.type,Pointer,w,h))Event.current.Use();
        }
        void FloodworksControls(float w)
        {
            float x=w/2-260;Panel(new Rect(x,18,520,87));
            Label(new Rect(x+12,24,496,22),game.SluicekeeperActive?"SLUICEKEEPER / BOSS PREVIEW":"FLOODWORKS / "+game.Wave+" OF 3 / "+Floodworks.Fights[game.Wave-1].name,15,white,true,TextAnchor.MiddleCenter);
            Label(new Rect(x+12,49,496,20),game.SluicekeeperActive?"Hold your ground / disrupt pressure / strike open valves":Floodworks.Fights[game.Wave-1].cue,12,white,false,TextAnchor.MiddleCenter);
            if(Button(new Rect(x+140,74,240,24),"EXIT PREVIEW"))game.MainMenu();
        }
        void FloodworksBrief(Rect r)
        {
            Plate(r,ink,line,8);Label(new Rect(r.x+18,r.y+12,r.width-36,26),"NEXT / "+game.FloodworksNext,19,white,true);
            Label(new Rect(r.x+18,r.y+48,r.width-36,24),game.SluicekeeperActive?"Stagger + impacts interrupt. Closed: -35% damage / open valves: +35%.":Floodworks.Fights[Mathf.Clamp(game.Waves.Count,0,2)].cue,16,white);
            Label(new Rect(r.x+18,r.y+84,r.width-36,40),game.SluicekeeperActive?"Prepare your sequence, then hold your ground against the guardian and its escorts.\nSeparate boss practice / no reward pick or permanent progress.":"Drag to reorder. Your health and the surviving crowd carry into the next fight.\nPractice loadout / no reward pick or permanent progress.",13,muted);
        }
    }
}

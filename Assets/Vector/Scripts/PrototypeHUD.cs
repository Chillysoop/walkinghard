using System.Collections.Generic;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class PrototypeHUD : MonoBehaviour
    {
        public VectorEncounter game;
        readonly Dictionary<string,GUIStyle> styles=new Dictionary<string,GUIStyle>();
        Color ink=>new Color(.018f,.045f,.060f,game!=null&&game.State==VectorEncounter.RunState.Running?.66f:.94f);
        readonly Color line=new Color(.29f,.38f,.41f,.8f),white=new Color(.91f,.97f,1),muted=new Color(.60f,.68f,.71f);
        static readonly Color Accent=new Color(.25f,.94f,.92f),Strong=new Color(.90f,.95f,.97f);
        GUIStyle Style(int size,bool bold=false,TextAnchor anchor=TextAnchor.UpperLeft)
        {
            string key=size+"/"+bold+"/"+anchor;if(styles.TryGetValue(key,out var s))return s;
            s=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,alignment=anchor,wordWrap=true,padding=new RectOffset(0,0,0,0)};styles[key]=s;return s;
        }
        void Label(Rect r,string text,int size,Color color,bool bold=false,TextAnchor anchor=TextAnchor.UpperLeft)
        {var s=Style(size,bold,anchor);s.normal.textColor=UnifiedCheckpoint?color.gamma:color;GUI.Label(r,text,s);}
        static void Box(Rect r,Color color){var previous=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=previous;}
        void Panel(Rect r)
        {
            Plate(r,ink,line,11);
            Color corner=new Color(.58f,.78f,.9f,.9f);
            Stroke(new Vector2(r.x,r.y+14),new Vector2(r.x+14,r.y),corner,2);
            Stroke(new Vector2(r.xMax-14,r.yMax),new Vector2(r.xMax,r.yMax-14),corner,2);
        }
        bool Button(Rect r,string text,bool primary=false)
        {
            if(UnifiedCheckpoint)return TabletButton(r,text,primary);
            bool hover=r.Contains(Pointer);
            Color tint=!GUI.enabled?line:primary?Accent:muted;
            Plate(r,hover&&GUI.enabled?new Color(.07f,.18f,.21f,.98f):ink,tint,5,primary?1.5f:1);
            Label(r,text,12,!GUI.enabled?line:primary?Accent:white,true,TextAnchor.MiddleCenter);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void OnGUI()
        {
            if(game==null)return;float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f)*(game.State==VectorEncounter.RunState.Running?.8f:1),w=Screen.width/scale,h=Screen.height/scale;
            GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(scale,scale,1));
            ReviewTextFit();ReviewChampionPreviewText();ReviewEventText();
            detailValid=detailItem!=null&&(detailOffer!=null?game.State==VectorEncounter.RunState.Drafting&&System.Array.IndexOf(game.Deck.Offers,detailOffer)>=0:game.Deck.Items.Contains(detailItem));
            detailHovered=!UnifiedCheckpoint&&!dragging&&detailValid&&detailPanel.Contains(Pointer);
            if(detailHovered)detailLastHover=Time.realtimeSinceStartup;
            hoveredItem=detailHovered?detailItem:null;hoveredOffer=detailHovered?detailOffer:null;
            if(game.OfficeOpen){DeadLetterOffice(w,h);return;}
            if(game.State==VectorEncounter.RunState.Ready){Intro(w,h);return;}
            if(game.TutorialActive&&game.TutorialLesson>=VectorEncounter.Lesson.Practice){TutorialCombat(w,h);return;}
            if(game.State==VectorEncounter.RunState.Revealing){FinaleReveal(w,h);if(game.CombatPreviewActive)CombatPreviewControls(w);return;}
            if(game.State==VectorEncounter.RunState.Drafting)
            {
                if(game.MiddleDistrictChoiceOpen){MiddleDistrictScreen(w,h);return;}
                if(game.FloodEventOpen){FloodEventScreen(w,h);return;}
                if(game.StopOpen){ExpeditionStopScreen(w,h);return;}
                var eventType=Event.current.type;
                bool blocked=(iconGuide||detailHovered||waveDetails)&&(Event.current.isMouse||eventType==EventType.ScrollWheel);
                if(blocked)Event.current.type=EventType.Ignore;
                Draft(w,h);if(blocked)Event.current.type=eventType;DrawFusionFeedback(w,h);if(!waveDetails)DrawItemTooltip(w,h);DrawIconGuide(w,h);DrawWaveDetails(w,h);return;
            }
            if(game.State==VectorEncounter.RunState.Paused){Pause(w,h);return;}
            if(game.State==VectorEncounter.RunState.Complete||game.State==VectorEncounter.RunState.Defeated){Summary(w,h);return;}
            TargetWaitCombat(w,h);CombatHeader(w,h);CombatBar(w,h);
            JourneyProgress(w,h);
            EnemyThreatLabels(w,h);
            WalkingForkControls(w,h);
            LiveCombatSidebar(w,h);
            if(game.CombatPreviewActive)CombatPreviewControls(w);
            if(game.MechanicReview)Label(new Rect(340,25,w-680,60),"MECHANIC REVIEW / "+game.ReviewLabel+"\n← / → previous / next; Space pauses",14,white,true,TextAnchor.UpperCenter);
            if(game.EventText!=game.WaveFormation&&game.EventAge<1.4f&&game.Preparation<=0&&!game.ActionStatus.StartsWith("WAITING"))Label(new Rect(w/2-320,h-193,640,30),game.EventText,18,game.EventText.Contains("COLLISION")?Strong:Accent,true,TextAnchor.MiddleCenter);
            if(game.DamageFlash>0&&!game.ReducedMotion){var c=new Color(1,.23f,.1f,game.DamageFlash*.3f);Box(new Rect(0,0,w,5),c);Box(new Rect(0,h-5,w,5),c);}
            DrawFusionFeedback(w,h);DrawItemTooltip(w,h);
        }
        void Intro(float w,float h)
        {
            if(game.FloodworksMenuOpen){FloodworksMenu(w,h);return;}
            if(game.ContractsOpen){ContractMenu(w,h);return;}
            if(expeditionArchive){ExpeditionRecords(w,h);return;}
            float x=w/2-290,y=Mathf.Max(30,(h-600)/2);Panel(new Rect(x,y,580,600));
            Label(new Rect(x+40,y+30,500,36),"WALKING HARD",32,white,true);
            Label(new Rect(x+40,y+99,500,90),"BUILD THE ORDER.\nBREAK THE CROWD.",31,Accent,true);
            Label(new Rect(x+40,y+201,500,62),"Choose your road. Build your sequence.\nReturn to the Office and unlock your next possibility.",18,white);
            var play=PlayButtonRect(w,h);Plate(play,play.Contains(Pointer)?new Color(.07f,.18f,.21f,.98f):ink,Accent,7,2);Label(play,"PLAY  [ ENTER ]",20,white,true,TextAnchor.MiddleCenter);
            if(Event.current.button==0&&HandlePlayPointer(Event.current.type,Pointer,w,h))Event.current.Use();
            Label(new Rect(x+40,y+350,500,38),game.HasCheckpoint?"Your journey is saved. Continue from the Dead Letter Office.":"Begin in the Dead Letter Office. Sparks and unlocks persist.",14,muted);
            if(Button(new Rect(x+40,y+407,242,42),"HOW TO PLAY  [ T ]"))game.BeginTutorial();
            if(Button(new Rect(x+298,y+407,242,42),"CHALLENGE CONTRACTS"))game.OpenContracts();
            if(Button(new Rect(x+40,y+465,242,42),"RECOVERED RECORDS · "+game.ArchiveCount+" / 8"))expeditionArchive=true;
            if(Button(new Rect(x+298,y+465,242,42),"FLOODWORKS PREVIEW"))game.OpenFloodworksMenu();
            if(Button(new Rect(x+40,y+531,180,38),"QUIT"))game.Quit();
            Label(new Rect(x+242,y+537,298,25),"v"+Application.version,12,muted,false,TextAnchor.UpperRight);
        }
        void CombatHeader(float w,float h)
        {
            Panel(new Rect(20,18,306,105));
            TypeIcon(new Rect(36,42,36,36),ItemKind.Rig,muted);
            Label(new Rect(84,32,223,28),"WALKING HARD",22,white,true);
            Label(new Rect(84,69,220,19),"INTEGRITY     "+Mathf.CeilToInt(game.Health)+" / "+(int)game.MaxHealth,13,muted,true);
            Segments(new Rect(38,101,270,7),game.Health/game.MaxHealth,game.Health<game.MaxHealth*.3f?Strong:Accent,14);
            if(Button(new Rect(20,132,148,28),"PAUSE [ SPACE ]"))game.TogglePause();
            if(Button(new Rect(178,132,148,28),game.CombatPreviewActive?"RESTART [ R ]":"NEW RUN [ R ]"))game.RestartJourney();
            Label(new Rect(21,177,53,22),"SPEED",11,muted,true);
            float[] speeds={.5f,1,2,4};string[] labels={"0.5x","1x","2x","4x"};
            for(int i=0;i<4;i++)if(Button(new Rect(78+i*63,169,58,29),labels[i],game.CombatSpeed==speeds[i]))game.SetCombatSpeed(speeds[i]);
            Panel(new Rect(20,214,238,142));
            Label(new Rect(38,227,202,18),"SCORE",13,muted,true);
            Label(new Rect(38,247,205,36),game.Score.Banked.ToString("N0"),32,white,true);
            Label(new Rect(38,288,205,27),game.Score.Kills>0?"x"+game.Score.Multiplier+"  +"+game.Score.Pending.ToString("N0"):"BEST "+game.Score.Best.ToString("N0"),22,Strong,true);
            Label(new Rect(38,321,204,18),game.Score.Kills>0?game.Score.Kills+" KILL COMBO  /  "+game.Score.Reason:"CHAIN + BULK KILLS",10,muted,true);
            Segments(new Rect(38,343,202,5),game.Score.Remaining/ComboScore.Window,Strong,10);
            float x=w-330;
            Panel(new Rect(x,18,310,108));
            Label(new Rect(x+20,34,190,23),game.SluicekeeperActive?"BOSS PREVIEW":game.FinaleActive?"FINAL STAND":game.ForemanPresent?(game.SluicekeeperEncounter?"GUARDIAN":"FOREMAN"):game.CombatPreviewActive?"PRACTICE":game.CleaningUp?"CLEANUP":(game.ChapterActive?"FIGHT  ":"WAVE  ")+game.Wave.ToString("00")+" / "+game.WaveCount.ToString("00"),17,white,true);
            Label(new Rect(x+212,29,80,40),game.FinaleActive||game.ForemanPresent?Mathf.CeilToInt(game.BossFraction*100)+"%":Mathf.CeilToInt(game.WaveRemaining)+"s",game.FinaleActive||game.ForemanPresent?24:31,white,true,TextAnchor.UpperRight);
            Stroke(new Vector2(x+20,64),new Vector2(x+290,64),line,1);
            string[] values={game.Kills.ToString(),game.EnemyCount.ToString(),game.CollisionHits.ToString()};
            string[] names={"TAKEDOWNS","INCOMING","IMPACTS"};
            for(int i=0;i<3;i++){Label(new Rect(x+20+i*96,75,90,24),values[i],18,white,true);Label(new Rect(x+20+i*96,101,90,16),names[i],10,muted,true);}
            UltimatePanel(new Rect(x,138,310,game.Deck.Ultimate==null?76:180));
            if(game.JourneyBossPanelVisible)JourneyBossPanel(w);
            else if(game.ForemanPresent)ForemanPanel(w);
            else if(game.BossFraction>0){Rect boss=game.CombatPreviewActive?new Rect(w-330,330,310,62):new Rect(w/2-200,20,400,62);Panel(boss);Label(new Rect(boss.x+12,boss.y+9,boss.width-24,22),game.CombatPreviewActive?(game.BossControlOpen?"PURSUER / CONTROL WINDOW":"PURSUER / RESISTS CONTROL"):"THE PURSUER / "+(game.BossControlOpen?"CONTROL WINDOW":"BRACED · REDUCED CONTROL"),12,game.BossControlOpen?Accent:Strong,true);Segments(new Rect(boss.x+12,boss.y+39,boss.width-24,8),game.BossFraction,Strong,20);}
            if(!game.JourneyActive&&!game.CombatPreviewActive&&!game.FinaleActive&&!game.ForemanPresent&&game.WaveElapsed<3.2f)
            {
                var formation=game.WaveFormation.Split('·');float center=w*.5f;
                Panel(new Rect(center-245,20,490,68));
                Label(new Rect(center-230,27,460,21),"WAVE "+game.Wave.ToString("00")+" / "+formation[0].Trim(),14,Accent,true,TextAnchor.MiddleCenter);
                Label(new Rect(center-230,51,460,25),formation[1].Trim(),12,white,false,TextAnchor.MiddleCenter);
            }
            Label(new Rect(20,365,310,45),"BARRIER "+game.BarrierAmount.ToString("0")+" / "+game.ArmedState ,11,Accent,true);CombatPayoff();
        }
        void UltimatePanel(Rect r)
        {
            var item=game.Deck.Ultimate;Panel(r);Outline(r,new Color(Accent.r,Accent.g,Accent.b,.55f),11);
            if(item==null)
            {
                Label(new Rect(r.x+16,r.y+14,r.width-32,20),game.Deck.UltimatesUnlocked?"ULTIMATE / EMPTY":"ULTIMATE / CHECKPOINT 3",12,muted,true);
                Label(new Rect(r.x+16,r.y+42,r.width-32,20),game.Deck.UltimatesUnlocked?"Equip an ultimate at a checkpoint.":"Choose one after wave 3.",12,white);return;
            }
            ActionGlyph(new Rect(r.x+13,r.y+19,40,40),item?.def,Accent);if(game.PayoffAt(item))Stroke(new Vector2(r.x+16,r.y+63),new Vector2(r.xMax-16,r.y+63),white,2);
            Box(new Rect(r.x+43,r.y+46,18,18),ink);TypeIcon(new Rect(r.x+43,r.y+46,18,18),ItemKind.Ultimate,muted);
            Label(new Rect(r.x+65,r.y+14,r.width-80,18),"ULTIMATE / "+ItemRarity.Names[item?.rank??1].ToUpperInvariant(),9,item==null?muted:RarityColor(item.rank),true);
            Label(new Rect(r.x+65,r.y+34,r.width-80,24),item?.def.name??"EMPTY",17,Accent,true);
            bool delayed=game.TryGetActionDelay(5,out var delay);
            string status=delayed?delay.label+" "+delay.remaining.ToString("0.0")+"s":item==null?"UNEQUIPPED":game.ActiveSlot==5?game.UltimatePhase:game.UltimateRemaining>0?game.UltimateRemaining.ToString("0.0")+"s":game.UltimateQueued?"QUEUED":"READY";
            Label(new Rect(r.x+16,r.y+68,145,23),status,delayed||game.ActiveSlot==5?13:21,delayed?Strong:Accent,true);
            Label(new Rect(r.x+161,r.y+73,133,18),"Kills: "+game.KillsFor(item),12,muted,true,TextAnchor.UpperRight);
            EffectLine(new Rect(r.x+16,r.y+98,r.width-32,18),item);
            Label(new Rect(r.x+16,r.y+120,r.width-32,18),CombatStats(item)+" / "+game.UltimateCooldown.ToString("0")+"s CD",10,muted,true);
            Segments(new Rect(r.x+16,r.y+140,r.width-32,4),delayed?delay.Progress:1-game.UltimateRemaining/game.UltimateCooldown,delayed?Strong:Accent,20);
            ItemTooltip(new Rect(r.x,r.y,r.width,146),item);
            if(Button(new Rect(r.x+16,r.y+151,133,23),(game.UltimateAutomatic?"AUTO":"MANUAL")+" [ U ]"))game.ToggleUltimate();
            GUI.enabled=item!=null&&game.UltimateRemaining<=0&&game.ActiveSlot!=5;
            if(Button(new Rect(r.x+158,r.y+151,136,23),"QUEUE [ F ]",true))game.RequestUltimate();GUI.enabled=true;
        }
        void CombatBar(float w,float h)
        {
            float y=h-151,width=(w-100)/5;
            Plate(new Rect(16,y-10,w-32,157),new Color(.018f,.045f,.060f,.18f),line,11);
            for(int i=0;i<5;i++)
            {
                float x=30+i*(width+10);var item=game.Deck.Slots[i];var shown=item?.def.kind==ItemKind.Basic?game.Deck.WeaponFor(item):item;
                bool active=i==game.ActiveSlot||i==game.PairSlot,next=!active&&i==game.NextSlot;
                bool delayed=game.TryGetActionDelay(i,out var delay);
                bool waiting=game.ShowTargetWait&&i==game.WaitingSlot,waitingPair=game.ShowTargetWait&&i==game.WaitingPairSlot;
                Color edge=waiting||waitingPair?WaitColor:delayed?Strong:active?Accent:next?Strong:line;
                Plate(new Rect(x,y,width,137),ink,edge,8,active?2:1);
                if(i<4){Stroke(new Vector2(x+width,y+65),new Vector2(x+width+10,y+65),edge);Box(new Rect(x+width+3,y+63,4,4),edge);}
                ActionGlyph(new Rect(x+10,y+10,35,35),shown?.def,delayed?Strong:active?Accent:muted);
                if(shown!=null){Box(new Rect(x+33,y+34,17,17),ink);TypeIcon(new Rect(x+33,y+34,17,17),shown.def.kind,muted);}
                Label(new Rect(x+54,y+9,width-65,15),(i+1).ToString("00")+"  "+(waiting?game.TargetWaitLabel:waitingPair?"WAITING FOR PAIR":delayed?delay.label+" "+delay.remaining.ToString("0.0")+"s":active?"ACTIVE":next?"NEXT":item?.def.kind==ItemKind.Basic?"WEAPON ATTACK":"ABILITY"),10,edge,true);
                Label(new Rect(x+54,y+28,width-65,23),shown?.def.name??"Empty",15,white,true);
                if(delayed){Box(new Rect(x+12,y+51,width-24,4),new Color(.25f,.18f,.08f));Box(new Rect(x+12,y+51,(width-24)*delay.Progress,4),Strong);}
                EffectLine(new Rect(x+12,y+57,width-24,18),item,12);
                if(game.PayoffAt(item)){EffectIcon(new Rect(x+12,y+77,16,16),SynergySymbol(game.PayoffKey),white);Label(new Rect(x+33,y+77,width-45,18),"COMBO PAYOFF",10,white,true);Stroke(new Vector2(x+12,y+53),new Vector2(x+width-12,y+53),white,2);}else if(game.FollowThroughDestination(i)){EffectIcon(new Rect(x+12,y+77,16,16),SynergySymbol(game.FollowThroughKey),white);Label(new Rect(x+33,y+77,width-45,18),game.FollowThroughReady,10,white,true);}else if(shown!=null)DrawSynergyChips(new Rect(x+12,y+77,width-24,18),shown.def);
                Label(new Rect(x+12,y+97,width-24,17),CombatStats(item),11,muted,true);
                Label(new Rect(x+12,y+115,width-24,17),shown==null?"SKIPPED":"Kills: "+game.ActionKills(item)+"  /  "+ItemRarity.Names[shown.rank],11,shown==null?muted:RarityColor(shown.rank));
                if(active&&!delayed)Box(new Rect(x+12,y+133,(width-24)*game.ActionProgress,2),Accent);
                if(shown?.augment!=null){bool shared=item.def.kind==ItemKind.Basic&&item.mount==1&&game.Deck.WeaponFor(game.Deck.Basics[0])==shown;Label(new Rect(x+12,y-18,width-24,17),(shared?"SHARED SOCKET":shown.augment.Name)+(game.BreachArmed(shown)?" · ARMED":""),10,Accent,true);}
                ItemTooltip(new Rect(x,y,width,137),item);
            }
            GroupOutline(30,y,width,10,137);
            if(game.Preparation>0)Label(new Rect(w/2-300,y-38,600,24),game.ActionStatus,13,Strong,true,TextAnchor.MiddleCenter);
        }
        void Pause(float w,float h)
        {
            Box(new Rect(0,0,w,h),new Color(.01f,.03f,.04f,.78f));float x=w/2-270,y=h/2-200;Panel(new Rect(x,y,540,400));
            Label(new Rect(x+30,y+26,480,46),"TAKE A BREATH.",34,white,true);
            Label(new Rect(x+30,y+86,480,50),game.Deck.Loadout,16,muted);
            if(Button(new Rect(x+30,y+150,480,45),"RESUME [ SPACE ]",true))game.TogglePause();
            if(Button(new Rect(x+30,y+210,235,36),game.Muted?"SOUND: OFF":"SOUND: ON"))game.ToggleSound();
            if(Button(new Rect(x+275,y+210,235,36),game.ReducedMotion?"REDUCED MOTION: ON":"REDUCED MOTION: OFF"))game.ToggleMotion();
            if(Button(new Rect(x+30,y+267,235,38),"NEW RUN [ R ]"))game.RestartJourney();
            if(Button(new Rect(x+275,y+267,235,38),"DEAD LETTER OFFICE"))game.Play();
            if(Button(new Rect(x+30,y+330,235,38),"MAIN MENU"))game.MainMenu();
            if(Button(new Rect(x+275,y+330,235,38),"QUIT"))game.Quit();
            if(game.ExpeditionActive)Label(new Rect(x+30,y+376,480,20),"Leaving combat resumes from your last reward checkpoint.",11,muted);
        }
        Vector2 recapScroll;
        void Summary(float w,float h)
        {
            Box(new Rect(0,0,w,h),new Color(.015f,.035f,.045f,.87f));float x=w/2-480,y=h/2-305;Panel(new Rect(x,y,960,610));
            bool win=game.State==VectorEncounter.RunState.Complete;
            Label(new Rect(x+32,y+24,896,22),game.SluicekeeperActive?(win?"SLUICEKEEPER DEFEATED":"SLUICEKEEPER / PRACTICE ENDED"):game.FloodworksActive?(win?"FLOODWORKS COMPLETE":"OVERRUN IN FLOODWORKS"):game.CombatPreviewActive?(win?"PRACTICE COMPLETE":"PRACTICE ENDED"):win?(game.ChapterActive?"JOURNEY COMPLETE · THE FINAL ORDER DELIVERED":game.WaveCount+" WAVES SURVIVED"):"OVERRUN IN WAVE "+game.Wave,15,Accent,true);
            if(game.ChapterActive)DrawGoalRecap(new Rect(x+32,y+57,896,75));
            else Label(new Rect(x+32,y+66,896,60),"YOUR ORDER. YOUR FIGHT.",40,white,true);
            Label(new Rect(x+32,y+137,896,40),game.Deck.Loadout,17,muted);
            string[] values={game.Score.Banked.ToString("N0"),game.Kills.ToString(),game.Score.Best.ToString("N0"),game.CollisionHits.ToString()};
            string[] labels={game.ActiveContract==null?"SCORE":game.ActiveContract.name.ToUpperInvariant()+" SCORE","KILLS","BEST COMBO","COLLISION HITS"};
            for(int i=0;i<4;i++){Label(new Rect(x+32+i*226,y+194,212,42),values[i],33,white,true);Label(new Rect(x+32+i*226,y+241,212,20),labels[i],13,muted);}
            Rect viewport=new Rect(x+28,y+282,904,235);float contentHeight=(game.JourneyActive?130:0)+240+game.RunHistory.encounters.Count*23+game.Waves.Count*23+game.RecordedItems.Length*41+game.InteractionNotes.Count*19+25;
            recapScroll=GUI.BeginScrollView(viewport,recapScroll,new Rect(0,0,880,contentHeight));
            float rowY=DrawIntegrityRecap(0);Label(new Rect(4,rowY,860,20),"WAVE     KILLS     LAUNCHES     COLLISIONS     INTEGRITY",12,muted,true);
            rowY+=25;foreach(var row in game.Waves){Label(new Rect(4,rowY,860,22),row.wave.ToString("00")+"          "+row.kills+"             "+row.launches+"                  "+row.collisions+"                 "+row.health.ToString("0"),13,white);rowY+=23;}
            Label(new Rect(4,rowY,860,20),"ITEM CONTRIBUTIONS · setup assists never add kills",12,Accent,true);rowY+=25;
            foreach(var item in game.RecordedItems){if(item.def.kind==ItemKind.Basic||item.def.kind==ItemKind.Augment)continue;var c=game.ContributionFor(item);Label(new Rect(4,rowY,870,18),item.Name+(game.Deck.Items.Contains(item)?"":" [EXCHANGED]")+" / Kills: "+game.KillsFor(item)+" / direct "+c.direct.ToString("0")+" / collision "+c.collision.ToString("0")+" / control "+c.control.ToString("0.0")+"s / absorb "+c.absorption.ToString("0")+" / healing "+c.healing.ToString("0.#")+" / assists "+c.assists,11,white);Label(new Rect(4,rowY+18,870,18),"Reload "+c.reload.ToString("0.0")+"s / prepare "+c.preparation.ToString("0.0")+"s / reach "+c.outOfReachWait.ToString("0.0")+"s / arrivals "+c.ArrivalWait.ToString("0.0")+"s / blocked "+c.obstructedWait.ToString("0.0")+"s / augment damage "+c.augment.ToString("0"),10,muted);rowY+=41;}
            foreach(var note in game.InteractionNotes){Label(new Rect(4,rowY,870,18),note.Key+" × "+note.Value,11,Accent);rowY+=19;}
            GUI.EndScrollView();
            if(Button(new Rect(x+32,y+534,430,46),game.FloodworksActive?"CHOOSE ANOTHER BUILD":game.ChapterActive?"RETURN TO OFFICE · "+game.ChapterSparks+" SPARKS EARNED":"DEAD LETTER OFFICE",true)){if(game.FloodworksActive){game.MainMenu();game.OpenFloodworksMenu();}else game.Play();}
            if(Button(new Rect(x+478,y+534,290,46),game.FloodworksActive?"RETRY PREVIEW":game.ActiveContract==null?"NEW JOURNEY":"RETRY CONTRACT")){if(game.FloodworksActive)game.RestartFloodworks();else game.StartChapter(game.ActiveContract?.id);}
            if(Button(new Rect(x+784,y+534,144,46),"MAIN MENU"))game.MainMenu();
            if(game.ActiveContract!=null)Label(new Rect(x+32,y+585,896,18),game.ContractMessage,11,muted);
        }
    }
}

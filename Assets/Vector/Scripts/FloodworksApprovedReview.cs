using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        IEnumerator ReviewFloodApproved()
        {
            enabled=false;qa=simulation=false;FastSimulation=false;fx.muted=true;SetCombatSpeed(1);
            if(!IsolatedProfile)throw new InvalidOperationException("Approval checks require an isolated profile");
            var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-reviewOutput");string output=Path.GetFullPath(at<0?"FloodApprovedReview":args[at+1]);Directory.CreateDirectory(output);
            bool render=!args.Contains("-nographics");var report=new FloodBalanceReport{mode="approved"};
            void Write()=>File.WriteAllText(Path.Combine(output,"report.json"),JsonUtility.ToJson(report,true));
            void Check(bool ok,string rule){if(!ok){report.failure=rule;Write();throw new InvalidOperationException("FLOOD_APPROVED: "+rule);}report.assertions++;report.checks.Add(rule);}
            Application.logMessageReceived+=(m,t,type)=>{if(type==LogType.Exception){report.failure=m;Write();Application.Quit(3);}};
            IEnumerator Shot(string name){if(!render)yield break;yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Path.Combine(output,name+".png"),t.EncodeToPNG());Destroy(t);}
            void Fixture()
            {
                MainMenu();office=new OfficeProfile{seal=true,unlocks=ReviewPool("unlocked").ToList()};forcedSeed=true;tuning.seed=1741;Check(StartChapter(),"isolated journey starts");
                Wave=11;OpeningPicks=2;expeditionPlan.middleDistrict=2;Deck.OpenWorkbench();
                var sword=LoadoutCatalog.Find("sword");Deck.Move(Deck.Acquire(sword),PlaceKind.Weapon,0);Deck.Move(Deck.Acquire(sword),PlaceKind.Weapon,1);
                Deck.Acquire(LoadoutCatalog.Find("ArcBolt"),3);Deck.Acquire(LoadoutCatalog.Find("visor"),2);Deck.Acquire(LoadoutCatalog.Find("ricochetcore"),4);
            }
            void Prepare(int seed,int wallet,bool legacy=false)
            {Seed=seed;Salvage=wallet;eventRandom=new CheckpointRandom(seed);Stop=new ExpeditionStop{kind=EncounterRoute.RecoveredCargo};PrepareDistrictEvent(legacy);}
            void Kit()
            {
                Check(Deck.Slots.Select(i=>i.def.id).SequenceEqual(new[]{"ForcePush",Deck.Basics[0].def.id,Deck.Basics[1].def.id,"SuppressiveVolley","BreachSalvo"}),"approved Deadeye sequence");
                Check(Deck.TwoHanded&&Deck.Slots[1]==Deck.Basics[0]&&Deck.Slots[2]==Deck.Basics[1]&&Deck.Weapons[0].def.id=="rifle","rifle hand group unchanged");
                Check(LoadoutCatalog.Find("rifle").profile.damage==42,"rifle remains 42");
            }
            QualitySettings.vSyncCount=0;Application.targetFrameRate=render?60:-1;for(int i=0;i<4;i++)yield return null;
            Fixture();int itemCount=Deck.Items.Count;
            foreach(int wallet in new[]{0,10,12,18,26,36,100})for(int seed=1;seed<=64;seed++)
            {
                Prepare(seed,wallet,true);string original=JsonUtility.ToJson(Stop.districtEvent.lots[0]),other=JsonUtility.ToJson(Stop.districtEvent.lots[1]);int cost=Stop.districtEvent.lots[0].price,draws=eventRandom.Draws;
                Prepare(seed,wallet);var lot=Stop.districtEvent.lots[0];
                Check(JsonUtility.ToJson(Stop.districtEvent.lots[1])==other&&eventRandom.Draws==draws,"unfamiliar offer and future RNG unchanged / "+wallet+" / "+seed);
                Check(Salvage==wallet&&Deck.Items.Count==itemCount&&lot.price==CopyCost(lot.first.rank),"opening never spends, grants, or discounts / "+wallet+" / "+seed);
                Check(Deck.Copies(lot.first.def,lot.first.rank)>0&&Deck.EventRewardAllowed(lot.first.def),"matching owned rarity / "+wallet+" / "+seed);
                if(cost<=wallet||wallet<12)Check(JsonUtility.ToJson(lot)==original,"keep affordable original or no-option offer / "+wallet+" / "+seed);
                else Check(lot.price<=wallet,"fallback makes owned copy affordable / "+wallet+" / "+seed);
                if(seed%32==0)yield return null;
            }
            Fixture();int expensiveSeed=1;for(;expensiveSeed<100;expensiveSeed++){Prepare(expensiveSeed,12,true);if(Stop.districtEvent.lots[0].price>12)break;}
            Check(expensiveSeed<100,"legacy expensive offer fixture");string terms=JsonUtility.ToJson(Stop);
            Check(SaveCheckpoint()&&ResumeExpedition()&&JsonUtility.ToJson(Stop)==terms,"already-open legacy terms survive resume without substitution");
            foreach(var size in render?new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1080)}:new[]{new Vector2Int(1280,720)})
            {
                if(render){Screen.SetResolution(size.x,size.y,false);for(int n=0;n<10;n++)yield return null;}
                Fixture();Prepare(expensiveSeed,12);Check(CurrentEventLot.first.def.id=="sword"&&CurrentEventLot.first.rank==1&&CurrentEventLot.price==12,"actual production fallback offers the only affordable identity");
                itemKills[Deck.Weapons[0]]=4;itemKills[Deck.Weapons[1]]=3;
                terms=JsonUtility.ToJson(Stop);SelectEventLot(1);SelectEventLot(0);Check(JsonUtility.ToJson(Stop)==terms,"browsing does not reroll terms");
                Check(SaveCheckpoint()&&ResumeExpedition()&&JsonUtility.ToJson(Stop)==terms,"new displayed offer resumes exactly");
                if(render){hud.eventTextAudit=()=>Check(hud.DistrictEventTextFits(),"live Cargo text fits / "+size.x);for(int n=0;n<180&&hud.eventTextAudit!=null;n++)yield return null;Check(hud.eventTextAudit==null,"text audit completed");}
                yield return Shot("cargo-"+size.x);
                Check(ResolveDistrictEvent(0)&&Salvage==0&&!ResolveDistrictEvent(0),"purchase charges once");
                Check(Stop.districtEvent.awardedRank==2&&KillsFor(Stop.districtEvent.reward)==7&&Deck.Weapons.Count(w=>w?.def.id=="sword")==1,"fallback fuses, preserves kills, and consumes a second mounted copy");
                yield return Shot("fusion-"+size.x);CashOutStop();
                BeginFloodworks(2,3,1741);Kit();yield return Shot("deadeye-"+size.x);
            }
            for(int rank=1;rank<=5;rank++){BeginFloodworks(2,rank,1741);Kit();Check(FloodworksKit(2,rank,true).abilities[0]=="VectorTether","historical kit remains explicit / "+rank);}
            BeginDrainage(2);Kit();BeginFloodEvents(2);Kit();Check(FloodLot.price<=Salvage,"event practice uses affordable owned copy");BeginSluicekeeper(2);Kit();
            BeginFloodworks(2,3,1741);Check(hud.ConfirmWorkbench()&&State==RunState.Running,"Let's fight starts the approved kit");
            for(int n=0;n<900&&State==RunState.Running;n++){AdvanceCombat(1f/60);if(n%8==0)yield return null;}
            Check(VisibleSpawns==0&&OrderErrors==0&&SlotCasts[0]>0&&ContributionFor(Deck.Slots[0]).direct>0,"Force Push participates in concealed-entry ordered combat");yield return Shot("deadeye-combat");
            MainMenu();Fixture();Stop=new ExpeditionStop{kind=EncounterRoute.PressureTap};PrepareDistrictEvent();Check(Stop.harm==Mathf.CeilToInt(MaxHealth*.08f),"Tap stays eight percent");
            report.passed=true;Write();Debug.Log("FLOOD_APPROVED_PASS "+report.assertions);Application.Quit(0);
        }
    }
}

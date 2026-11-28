using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    [Serializable] public sealed class ExpeditionStop
    {
        public EncounterRoute kind;
        public DistrictEventState districtEvent;
        public int variant,stash,attempt,chance,gain,harm,roll;
        public int price,repair,rescued;
        public bool reveal,failed,closed,repaired,boughtCopy;
        public string result="";
        public RewardOffer[] stock=Array.Empty<RewardOffer>();
    }
    public sealed partial class VectorEncounter
    {
        public bool ExpeditionActive {get;private set;}
        public int Salvage {get;private set;}
        public ExpeditionStop Stop {get;private set;}
        public bool StopOpen=>ExpeditionActive&&State==RunState.Drafting&&Stop!=null&&!Stop.closed;
        CheckpointRandom eventRandom;
        int salvageWave;
        Transform stopProp;
        public EncounterRoute ForkLeft=>PlanFork(0);
        public EncounterRoute ForkRight=>PlanFork(1);
        public static string ForkLabel(EncounterRoute route)=>RegionalEncounters.Find(route)?.label??(route==EncounterRoute.SalvageStop?"SALVAGE":route==EncounterRoute.Overtime?"OVERTIME":route==EncounterRoute.ShieldLine?"SHIELDS":"VOLATILES");
        public static string ForkBenefit(EncounterRoute route)=>RegionalEncounters.Find(route)?.benefit??(route==EncounterRoute.SalvageStop?"HEAL OR COPY":route==EncounterRoute.Overtime?"RISK & SALVAGE":route==EncounterRoute.ShieldLine?"MORE GEAR":"MORE ABILITIES");
        public void BeginExpedition(){if(!officeStorageReady)return;chapterRequested=true;ExpeditionActive=true;Begin();}
        void BeginLegacyExpedition(){chapterRequested=false;ExpeditionActive=true;Begin();}
        void ResetExpeditionRun()
        {
            ResetChapterRun();eventAudits.Clear();Stop=null;Salvage=ExpeditionActive?8:0;salvageWave=0;eventRandom=new CheckpointRandom(Seed^0x1247a31);expeditionPlan=JourneyActive?LongJourney.Plan(Seed,originalEvents,originalFormations):ExpeditionPlan.Create(Seed,legacyExpeditionReview);
            if(stopProp!=null){stopProp.gameObject.SetActive(false);Destroy(stopProp.gameObject);stopProp=null;}
        }
        void OpenExpeditionStop()
        {
            if(!ExpeditionActive)return;
            AwardEncounterSalvage();
            if(routedWave!=Wave+1||!RegionalEncounters.IsStop(SelectedRoute))return;
            Stop=new ExpeditionStop{kind=SelectedRoute};
            if(JourneyActive&&!originalEvents&&Stop.kind!=EncounterRoute.SalvageStop)PrepareDistrictEvent();
            else if(RegionalEncounters.IsNewEvent(Stop.kind))PrepareRegionalEvent();
            else if(Stop.kind==EncounterRoute.Overtime)
            {
                Stop.variant=eventRandom.Next(3);Stop.stash=eventRandom.Next(6,13);Stop.chance=eventRandom.Next(74,89);
                Stop.gain=eventRandom.Next(10,19);Stop.harm=Mathf.CeilToInt(MaxHealth*(.03f+(float)eventRandom.NextDouble()*.025f));
            }
            else
            {
                Stop.stock=Deck.Items.Where(i=>i!=Deck.Fists&&i.def.kind!=ItemKind.Basic&&i.def.kind!=ItemKind.Augment&&i.rank<5)
                    .OrderBy(i=>Deck.Inventory.Contains(i)?1:0).ThenBy(i=>i.def.id,StringComparer.Ordinal).GroupBy(i=>i.def.id).Select(g=>g.OrderByDescending(i=>i.rank).First()).Take(3).Select(i=>new RewardOffer(i.def,1,i.rank)).ToArray();
            }
            ShowStopProp();
        }
        void ShowStopProp()
        {
            if(stopProp!=null){stopProp.gameObject.SetActive(false);Destroy(stopProp.gameObject);}
            if(Stop==null)return;
            stopProp=VisualFactory.Node(Stop.kind==EncounterRoute.SalvageStop?"Iven's salvage bench":"Overtime lockers",transform,HeroPosition+RoadVector(new Vector3(4,0,5)));stopProp.rotation=RoadRotation;
            VisualFactory.Part("Station plinth",stopProp,PrimitiveType.Cube,new Vector3(0,.3f,0),new Vector3(3,.6f,2),VisualFactory.Stone);
            for(int i=0;i<3;i++)VisualFactory.Part("Recovery locker",stopProp,PrimitiveType.Cube,new Vector3(-1+i,1.15f,0),new Vector3(.8f,1.1f,1.2f),VisualFactory.Trim);
            VisualFactory.Part("Station signal",stopProp,PrimitiveType.Cube,new Vector3(0,2,0),new Vector3(2.5f,.14f,.2f),Stop.kind==EncounterRoute.SalvageStop?VisualFactory.Glow:VisualFactory.GoldGlow);
            CinderworksWorld.InitializeMaterials();
            if(Stop.kind==EncounterRoute.Reclamation||Stop.kind==EncounterRoute.DeadLetter||Stop.kind==EncounterRoute.Overtime&&Stop.districtEvent!=null){DistrictStopProp();return;}
            if(RegionalEncounters.IsNewEvent(Stop.kind)){RegionalStopProp();return;}
            if(Stop.kind==EncounterRoute.SalvageStop)
            {
                VisualFactory.Part("Iven's white canopy",stopProp,PrimitiveType.Cube,new Vector3(0,2.8f,0),new Vector3(3.8f,.18f,2.8f),CinderworksWorld.Ceramic);
                foreach(int side in new[]{-1,1})VisualFactory.Part("Salvage canopy leg",stopProp,PrimitiveType.Cube,new Vector3(side*1.7f,1.4f,.8f),new Vector3(.12f,2.8f,.12f),CinderworksWorld.Iron);
                VisualFactory.Part("Repair sign upright",stopProp,PrimitiveType.Cube,new Vector3(0,3.5f,0),new Vector3(.23f,1,.18f),VisualFactory.Glow);
                VisualFactory.Part("Repair sign arms",stopProp,PrimitiveType.Cube,new Vector3(0,3.5f,0),new Vector3(1,.23f,.18f),VisualFactory.Glow);
            }
            else
            {
                foreach(int side in new[]{-1,1})VisualFactory.Part("Overtime press piston",stopProp,PrimitiveType.Cylinder,new Vector3(side*1.6f,2,0),new Vector3(.5f,2,.5f),CinderworksWorld.Enamel);
                VisualFactory.Part("Overtime press head",stopProp,PrimitiveType.Cube,new Vector3(0,4,0),new Vector3(4,.8f,2.3f),CinderworksWorld.Iron);
                for(int i=0;i<4;i++)VisualFactory.Part("Overtime pressure lamp",stopProp,PrimitiveType.Cube,new Vector3(-1.2f+i*.8f,4,-1.18f),new Vector3(.4f,.26f,.08f),CinderworksWorld.Heat);
            }
        }
        public int RepairAmount=>Mathf.CeilToInt(MaxHealth*.25f);
        public static int CopyCost(int rarity)=>new[]{0,12,18,26,36,99}[Mathf.Clamp(rarity,0,5)];
        public bool BuyRepair()
        {
            if(!StopOpen||Stop.kind!=EncounterRoute.SalvageStop||Stop.repaired||Salvage<12||Health>=MaxHealth)return false;
            float amount=Mathf.Min(RepairAmount,MaxHealth-Health);Salvage-=12;Health+=amount;Stop.repaired=true;Stop.result+=(Stop.result.Length>0?"\n":"")+"Recovered "+Mathf.RoundToInt(amount)+" integrity.";SaveCheckpoint();return true;
        }
        public bool BuyCopy(int index)
        {
            if(!StopOpen||Stop.kind!=EncounterRoute.SalvageStop||Stop.boughtCopy||index<0||index>=Stop.stock.Length)return false;
            var offer=Stop.stock[index];int cost=CopyCost(offer.rank);if(Salvage<cost)return false;
            float before=MaxHealth;Salvage-=cost;var acquired=Deck.Acquire(offer.def,offer.rank);Health=Mathf.Clamp(Health+MaxHealth-before,0,MaxHealth);Stop.boughtCopy=true;
            Stop.result+=(Stop.result.Length>0?"\n":"")+(acquired.rank>offer.rank?"FUSED: "+offer.def.name+" · "+ItemRarity.Names[offer.rank]+" → "+ItemRarity.Names[acquired.rank]+(acquired.augment!=null?". Augment retained.":"."):"Recovered a "+ItemRarity.Names[offer.rank]+" "+offer.def.name+" copy.");
            ClaimNewPattern(offer.def);foreach(var reward in Deck.Offers)reward.owned=Deck.Copies(reward.def,reward.rank);SaveCheckpoint();return true;
        }
        public bool PushOvertime()
        {
            if(DistrictEventOpen||!StopOpen||Stop.kind!=EncounterRoute.Overtime||Stop.reveal||Stop.failed||Stop.attempt>=4||Health<=Stop.harm)return false;
            Stop.roll=eventRandom.Next(1,101);Stop.attempt++;Stop.reveal=true;
            if(Stop.roll<=Stop.chance){Stop.stash+=Stop.gain;Stop.result="SUCCESS · rolled "+Stop.roll+" / needed "+Stop.chance+" or lower\nRecovered +"+Stop.gain+" salvage. Your haul is still at risk.";}
            else {RecordIncoming("Locker collapse",Stop.harm);Health-=Stop.harm;Stop.failed=true;Stop.result="LOCKERS COLLAPSED · rolled "+Stop.roll+" / needed "+Stop.chance+" or lower\nLost the "+Stop.stash+" salvage haul and "+Stop.harm+" integrity. Banked salvage is safe.";Stop.stash=0;}
            SaveCheckpoint();return true;
        }
        public bool ContinueOvertime()
        {
            if(DistrictEventOpen||!StopOpen||Stop.kind!=EncounterRoute.Overtime||!Stop.reveal)return false;
            if(Stop.failed||Stop.attempt>=4)return CashOutStop();
            Stop.reveal=false;Stop.chance=Mathf.Max(25,Stop.chance-eventRandom.Next(9,16));Stop.gain+=eventRandom.Next(4,10);
            Stop.harm+=Mathf.CeilToInt(MaxHealth*(.015f+(float)eventRandom.NextDouble()*.01f));SaveCheckpoint();return true;
        }
        public bool CashOutStop()
        {
            if(!StopOpen)return false;
            if(DistrictEventOpen)return CashOutDistrictEvent();
            if(Stop.kind==EncounterRoute.Overtime){Salvage+=Stop.stash;Stop.stash=0;RecordOvertime(Stop.variant);}
            if(RegionalEncounters.IsNewEvent(Stop.kind)){if(Stop.kind==EncounterRoute.PressureWorks){Salvage+=Stop.stash;Stop.stash=0;}RecordOvertime(Stop.kind==EncounterRoute.Auction?3:Stop.kind==EncounterRoute.PressureWorks?4:5);}
            Stop.closed=true;SaveCheckpoint();return true;
        }
        public string OvertimeTitle=>new[]{"THE UNFINISHED SHIFT","WAGES FOR THE DEAD","THE RESTORATION QUOTA"}[Stop?.variant??0];
        public string OvertimeStory=>new[]{
            "A furnace crew clocked out years ago. The Continuance still assigns their overtime. Their sealed lockers grind open one at a time; each release strains the failing pressure line.",
            "Payroll cylinders keep arriving for workers who no longer have names. A damaged conveyor offers up their wages. Every cleared obstruction makes its next movement less predictable.",
            "A restoration bay has met its quota without receiving a single patient. Recovery tools lie behind jammed shutters. The pressure gauge climbs whenever you force another shutter open."
        }[Stop?.variant??0];
    }
}

using System;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        void CheckBladeDancer(Action<bool,string> Require)
        {
            CheckBladeForecastCombat(Require);
            foreach(int rank in Enumerable.Range(1,5))
            {
                foreach(string id in new[]{"PetalFlurry","thousandcuts"})
                {
                    ProbeReset();var host=ProbeHost(LoadoutCatalog.Find(id),null,rank);
                    if(id=="thousandcuts"){Deck.Move(host,PlaceKind.Ultimate);ActiveSlot=5;actionItem=null;}
                    pairCard=null;BeginAuthoredTurn(id=="thousandcuts");
                    var front=ProbeEnemy(0,2,5000);var rear=ProbeEnemy(0,-2,5000);var far=ProbeEnemy(20,20,5000);actionTarget=front;
                    float expected=activeCard.damage*Deck.Damage;
                    if(id=="thousandcuts")ResolveUltimate();else Resolve(activeCard);
                    Require(5000-front.health<expected*.5f,"first beat is only part of total / "+id+rank);
                    actionDelivered=true;actionAge=nativeDuration;AdvanceBladePulses();
                    Require(Mathf.Abs(5000-front.health-expected)<.02f&&Mathf.Abs(front.health-rear.health)<.02f,"all timed beats land once, front and rear / "+id+rank);
                    float hp=front.health;AdvanceBladePulses();Require(front.health==hp&&far.health==5000,"no repeated completed beats or distant hits / "+id+rank);
                    Require(bladeBeat==(id=="thousandcuts"?4:3),"large step retains every beat / "+id+rank);
                }
                ProbeReset();var cut=ProbeHost(LoadoutCatalog.Find("CrescentDraw"),null,rank);var forward=ProbeEnemy(0,2);var flank=ProbeEnemy(2,0);var behind=ProbeEnemy(0,-2);actionTarget=forward;Resolve(activeCard);
                Require(forward.health<500&&flank.health<500&&behind.health==500,"draw-cut covers broad front, excludes rear / "+rank);
                ProbeReset();var flurry=ProbeHost(LoadoutCatalog.Find("PetalFlurry"),AugmentId.Focused,rank);pairCard=null;BeginAuthoredTurn(false);forward=ProbeEnemy(0,2,5000);flank=ProbeEnemy(1,2,5000);actionTarget=forward;Resolve(activeCard);actionDelivered=true;actionAge=nativeDuration;AdvanceBladePulses();
                Require(flank.health==5000&&Mathf.Abs(5000-forward.health-activeCard.damage*1.4f)<.02f,"Focused retains three beats on one target / "+rank);
                ProbeReset();var katana=ProbeHost(LoadoutCatalog.Find("windkatana"),null,rank);forward=ProbeEnemy(0,2,5000);var beyond=ProbeEnemy(0,4,5000);actionTarget=forward;ResolveBasic(katana,activeCard,forward,false);
                Require(beyond.health<5000&&InteractionNotes["Windcutter crescent"]==1,"katana extends a bounded crescent beyond basic reach / "+rank);
                float before=beyond.health;ResolveBasic(katana,activeCard,forward,false);Require(beyond.health==before,"same katana cannot repeat crescent in one action / "+rank);
            }
            foreach(string blade in new[]{"sword","greatsword","windkatana","ReapingCut","RazorFan","CrescentDraw","PetalFlurry"})
            {
                ProbeReset();var host=ProbeHost(LoadoutCatalog.Find(blade));var rig=Deck.Acquire(LoadoutCatalog.Find("bladedancer"));Deck.Move(rig,PlaceKind.Rig);var target=ProbeEnemy(0,2,5000);var rear=ProbeEnemy(0,-2,5000);
                for(int i=0;i<3;i++){currentCredit=new KillCredit{item=actionItem,weapon=actionWeapon,action=++actionSerial};Hurt(target,1,Vector3.zero,0,true);FinishBladeTurn();if(i<2)Require(BladeChain==i+1&&rear.health==5000,"blade chain builds without early payoff / "+blade);}
                Require(BladeChain==0&&rear.health<5000&&ContributionFor(rig).direct>0,"third blade action releases rig-owned circular cut / "+blade);
                float hp=rear.health;FinishBladeTurn();Require(rear.health==hp&&BladeChain==0,"completion cannot repeat or charge itself / "+blade);
            }
            ProbeReset();var sword=ProbeHost(LoadoutCatalog.Find("sword"));var dancer=Deck.Acquire(LoadoutCatalog.Find("bladedancer"));Deck.Move(dancer,PlaceKind.Rig);var victim=ProbeEnemy(0,2,5000);
            var second=Deck.Acquire(LoadoutCatalog.Find("sword"));Deck.Move(second,PlaceKind.Weapon,1);PairSlot=1;pairWeapon=second;
            ResolveBasic(sword,activeCard,victim,false);currentCredit=new KillCredit{item=Deck.Basics[1],weapon=second,action=actionSerial};ResolveBasic(second,LoadoutCatalog.Action(second),victim,true);FinishBladeTurn();Require(BladeChain==1,"two independently targeted swords count as one sequence action");
            actionSerial++;ActiveSlot=5;FinishBladeTurn();Require(BladeChain==1,"ultimate does not break or increment blade chain");ActiveSlot=0;
            currentCredit=new KillCredit{item=actionItem,weapon=sword,action=++actionSerial,derived=true};Hurt(victim,1,Vector3.zero,0,true);FinishBladeTurn();Require(BladeChain==0,"derived cut cannot preserve or feed blade chain");
            currentCredit=new KillCredit{item=actionItem,weapon=sword,action=++actionSerial};Hurt(victim,1,Vector3.zero,0,true);FinishBladeTurn();Require(BladeChain==1,"direct blade restarts chain");
            var other=Deck.Acquire(LoadoutCatalog.Find("ArcBolt"));currentCredit=new KillCredit{item=other,action=++actionSerial};Hurt(victim,1,Vector3.zero,0);FinishBladeTurn();Require(BladeChain==0,"non-blade sequence action breaks chain");
            currentCredit=new KillCredit{item=actionItem,weapon=sword,action=++actionSerial};Hurt(victim,1,Vector3.zero,0,true);FinishBladeTurn();actionSerial++;FinishBladeTurn();Require(BladeChain==0,"a missed action breaks chain");
            ProbeReset();sword=ProbeHost(LoadoutCatalog.Find("sword"));dancer=Deck.Acquire(LoadoutCatalog.Find("bladedancer"));Deck.Move(dancer,PlaceKind.Rig);victim=ProbeEnemy(0,2,20);
            for(int i=0;i<3;i++){currentCredit=new KillCredit{item=actionItem,weapon=sword,action=++actionSerial};Hurt(victim,1,Vector3.zero,0,true);FinishBladeTurn();}
            Require(victim.deathAge>=0&&KillsFor(dancer)==1&&KillsFor(sword)==0,"rig payoff owns its kill, never the sequence slot or weapon");
            ResetBladeDancer();Require(BladeChain==0&&bladePulseHost==null,"encounter reset clears blade chain and pending pulses");
        }
        void CheckBladeForecastCombat(Action<bool,string> require)
        {
            foreach(string weapon in new[]{"windkatana","greatsword"})foreach(bool allCuts in new[]{false,true})
            {
                ProbeReset();Deck=BladeSequenceChecks.Fixture(weapon);
                if(allCuts)Deck.Move(Deck.Acquire(LoadoutCatalog.Find("PetalFlurry")),PlaceKind.Sequence,4);
                if(weapon=="greatsword")Deck.Move(Deck.Basics[0],PlaceKind.Sequence,3);
                else {Deck.Move(Deck.Basics[0],PlaceKind.Sequence,4);Deck.Move(Deck.Basics[1],PlaceKind.Sequence,0);}
                var forecast=BladeSequencePlan.Read(Deck);var victim=ProbeEnemy(0,2,50000);int first=-1,slot=Deck.NextOccupied(0);
                for(int turn=0;turn<24;turn++)
                {
                    ActiveSlot=slot;actionItem=Deck.Slots[slot];actionWeapon=actionItem.def.kind==ItemKind.Basic?Deck.WeaponFor(actionItem):null;
                    float before=ContributionFor(Deck.Rig).direct;currentCredit=new KillCredit{item=actionItem,weapon=actionWeapon,action=++actionSerial};
                    Hurt(victim,1,Vector3.zero,0,BladeDancerContent.Blade((actionWeapon??actionItem).def));FinishBladeTurn();
                    if(ContributionFor(Deck.Rig).direct>before&&first<0)first=turn;
                    int pair=Deck.PairAfter(slot);slot=Deck.NextOccupied(((pair>=0?pair:slot)+1)%5);
                }
                require(first==forecast.firstPayoff,"forecast first slash matches real landed contact/completion across repeat boundaries / "+weapon+" / "+allCuts);
            }
            ProbeReset();
        }
    }
}

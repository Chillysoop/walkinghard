using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        [Serializable] public sealed class Contribution {public float direct,collision,control,absorption,reload,preparation,rangeWait,outOfReachWait,obstructedWait,augment,healing;public int assists,waitEpisodes;public float ArrivalWait=>Mathf.Max(0,rangeWait-outOfReachWait-obstructedWait);}
        readonly Dictionary<LoadoutItem,Contribution> contributions=new Dictionary<LoadoutItem,Contribution>();
        public Contribution ContributionFor(LoadoutItem item){item=KillOwner(item);if(item==null)return new Contribution();if(!contributions.TryGetValue(item,out var c))contributions[item]=c=new Contribution();return c;}
        sealed class Turn {public readonly HashSet<string> procs=new HashSet<string>();public readonly HashSet<int> hits=new HashSet<int>();public readonly List<Enemy> orderedHits=new List<Enemy>();public readonly HashSet<LoadoutItem> livewire=new HashSet<LoadoutItem>();public int kills;public Enemy last;public int extra=12;public float siphonHealed;}
        readonly Dictionary<int,Turn> turns=new Dictionary<int,Turn>();
        Turn CurrentTurn {get {int id=currentCredit?.action??actionSerial;if(!turns.TryGetValue(id,out var t))turns[id]=t=new Turn();return t;}}
        bool Once(string key)=>CurrentTurn.procs.Add(key);
        LoadoutItem Owner=>currentCredit?.weapon??currentCredit?.item;
        readonly HashSet<LoadoutItem> breachArmed=new HashSet<LoadoutItem>();
        float followBank,counterBank,amplifierBank,tempo,momentumUntil,reactiveDue;
        LoadoutItem followOwner,counterOwner,salvagerOwner;bool guardArmed;int redlineTurns;
        sealed class Barrier {public LoadoutItem host;public float left,absorbed,expires;public bool discharge,reactive;public KillCredit credit;}
        readonly List<Barrier> barriers=new List<Barrier>();
        sealed class Mark {public float until,power;public LoadoutItem owner;public int consumed=-1;}
        readonly Dictionary<int,Mark> marks=new Dictionary<int,Mark>();
        sealed class Setup {public LoadoutItem host;public float until;}
        readonly Dictionary<int,Setup> setups=new Dictionary<int,Setup>();
        public readonly Dictionary<string,int> InteractionNotes=new Dictionary<string,int>();
        public string RecentPayoff {get;private set;}="";float payoffUntil;
        public string VisiblePayoff=>Elapsed<payoffUntil?RecentPayoff:"";
        void Note(string text,bool flash=false){NotePayoff(text);InteractionNotes[text]=InteractionNotes.TryGetValue(text,out int count)?count+1:1;if(flash){RecentPayoff=text;payoffUntil=Elapsed+.7f;}}
        void SetSetup(Enemy e,LoadoutItem host){setups[e.id]=new Setup{host=host,until=Elapsed+3};}
        sealed class Field {public LoadoutItem host;public KillCredit credit;public Vector3 origin,aim,point;public float left=2,tick,range,width,damage;public int pulses;public readonly HashSet<int> hit=new HashSet<int>();}
        readonly List<Field> fields=new List<Field>();
        sealed class AnchorCheck {public Enemy enemy;public Vector3 before;public float left=.3f,stagger;public KillCredit credit;}
        readonly List<AnchorCheck> anchors=new List<AnchorCheck>();
        sealed class Mote {public Vector3 point;public float left=10,age,heal;public LoadoutItem owner,pullOwner;public Vector3 pullTarget;public float pullLeft,pulled;}
        readonly List<Mote> motes=new List<Mote>();
        public float BarrierAmount=>barriers.Sum(b=>b.left);
        public string ArmedState=>string.Join(" Ã‚Â· ",new[]{RecoilState,DuelistHitsRemaining>0?"DUELIST "+DuelistHitsRemaining+" HITS":"",predatorReady?"PREDATOR READY":"",guardArmed?"GUARD READY":"",FollowThroughReady,counterBank>0?"COUNTER BANK":"",amplifierBank>0?"AMPLIFIED":"",tempo>0?"TEMPO +"+(tempo*100).ToString("0")+"%":"",redlineTurns>0?"REDLINE "+redlineTurns:"",momentumUntil>Elapsed?"QUICK ABILITY":"",salvagerOwner!=null?"RETRIEVAL READY":""}.Where(s=>s.Length>0));
        public bool BreachArmed(LoadoutItem host)=>host!=null&&breachArmed.Contains(host);
        void ResetSignatures(){ResetBladeDancer();diagnosticItems.Clear();ResetDeadeye();ResetSynergyCues();ResetSiphon();contributions.Clear();InteractionNotes.Clear();RecentPayoff="";payoffUntil=0;turns.Clear();marks.Clear();setups.Clear();barriers.Clear();fields.Clear();anchors.Clear();motes.Clear();breachArmed.Clear();followBank=counterBank=amplifierBank=tempo=momentumUntil=reactiveDue=duelistUntil=0;followOwner=counterOwner=salvagerOwner=null;followMarks=0;guardArmed=false;redlineTurns=0;duelistHits=0;duelistStaggerReady=false;}
        float Effect(LoadoutItem item)=>LoadoutCatalog.EffectScale(item);
        float ControlResistance(Enemy e)=>e.journeyBoss?.kind>0?(JourneyBossOpen(e)?1:.22f):e.foreman!=null?(ForemanBraced(e)?.35f:.65f):e.boss?(WaveElapsed%8<2.5f?1:.22f):e.heavy?.65f:1;
        void Control(Enemy e,float seconds,Vector3 impulse)
        {
            if(e.deathAge>=0)return;if(seconds>0){AddForemanPressure(e,Mathf.Clamp(.06f+seconds*.12f,.06f,.22f));ChampionPressure(e,Mathf.Clamp(.06f+seconds*.25f,.06f,.4f));}float r=ControlResistance(e);float effective=ChampionBraced(e)?0:seconds*r;
            RememberStagger(e,effective);ExposeShield(e,effective);if(effective>0)CancelCrew(e);
            if(effective>0||impulse.sqrMagnitude>.01f)ObservePassive(Owner,"Control effect delivered.");ContributionFor(Owner).control+=Mathf.Max(0,effective-e.stun);e.stun=Mathf.Max(e.stun,effective);if(effective>0&&!ResistsInterrupt(e)){e.attack=-1;e.engaged=false;}
            RememberDisplacement(e,impulse);e.physics.Impulse(impulse*(e.foreman==null?r:.18f));
            if(!FastSimulation&&impulse.sqrMagnitude>.1f){e.reaction=DescribeImpact(e,impulse,false);e.reactionLeft=.32f;}
        }
        bool MarkEnemy(Enemy e,LoadoutItem source,float potency=1)
        {
            if(e.deathAge>=0)return false;if(!marks.TryGetValue(e.id,out var m))marks[e.id]=m=new Mark();
            if(m.consumed==(currentCredit?.action??actionSerial))return false;
            DiagnosticMark(source,m);ObservePassive(source,"conductive");m.until=Elapsed+4*Effect(source);m.power=10*ItemRarity.Power[source.rank]*potency;m.owner=source;
            fx.Symbol(e.physics.Center+Vector3.up*.9f,VisualFactory.Cyan,.3f,true);return true;
        }
        bool ConsumeMark(Enemy e,bool announce=true)
        {
            if(e.deathAge>=0||CurrentTurn.extra<=0||!marks.TryGetValue(e.id,out var m)||m.until<=Elapsed||m.consumed==(currentCredit?.action??actionSerial))return false;
            DiagnosticDischarge(m.owner);ObservePassiveEvent("discharge");if(announce)Note((currentCredit?.hop??0)>0?"Body impact consumed Conductive":"Lightning consumed Conductive");m.until=0;m.consumed=currentCredit?.action??actionSerial;ContributionFor(m.owner).assists++;
            ExpansionDischarge(e);
            fx.Symbol(e.physics.Center,Color.white,.3f,false);DerivedHit(e,m.power,Vector3.zero,.1f,false,false,ImpactKind.Electric);return true;
        }
        void ElectricHit(Enemy e,float damage,float stagger){ConsumeMark(e);Hurt(e,damage,Vector3.zero,stagger,false,ImpactKind.Electric);if(Deck.Equipped(Signature.Grounding) is LoadoutItem g&&Once("ground"))AddBarrier(g,Mathf.Min(g.def.effect.Power(g.rank),damage*.2f*Effect(g)),4);}
        void DerivedHit(Enemy e,float damage,Vector3 impulse,float stagger,bool cut=false,bool aug=false,ImpactKind? reactionKind=null)
        {
            if(CurrentTurn.extra<=0)return;CurrentTurn.extra--;bool previous=currentCredit.derived,wasAug=currentCredit.augment;currentCredit.derived=true;currentCredit.augment=aug;
            Hurt(e,damage,impulse,stagger,cut,reactionKind);currentCredit.derived=previous;currentCredit.augment=wasAug;
        }
        void AddBarrier(LoadoutItem host,float capacity,float duration,bool discharge=false,bool reactive=false)
        {
            capacity=Mathf.Min(capacity,90-BarrierAmount);if(capacity<=0)return;
            DiagnosticBarrier(host,capacity);ObservePassive(host,"barrier");barriers.Add(new Barrier{host=host,left=capacity,expires=Elapsed+duration,discharge=discharge,reactive=reactive,credit=currentCredit??new KillCredit{item=host,action=actionSerial}});
            if(host.def.signature==Signature.Grounding)Note("Lightning / impact created a Grounding barrier");
            fx.Shape(HeroPosition,Vector3.forward,1.1f,180,Color.cyan,.4f);
            fx.Shield(HeroPosition,hero.Root.forward,false);
        }
        void EndBarrier(Barrier b)
        {
            var saved=currentCredit;currentCredit=b.credit;
            if(b.host.def.ability?.id==AbilityId.Counterguard&&b.absorbed>0)
            {
                if(b.discharge){float damage=Mathf.Min(30*Effect(b.host),b.absorbed*.55f);int n=0;fx.Shape(HeroPosition,hero.Root.forward,4,65,Color.magenta,.35f);foreach(var e in enemies.ToArray())if(n<5&&InCone(e,HeroPosition,hero.Root.forward,4,65)){DerivedHit(e,damage,hero.Root.forward*2,.2f,false,true);n++;}}
                else {counterBank=Mathf.Min(45*Effect(b.host),b.absorbed*.8f);counterOwner=b.host;}
            }
            if(b.host.def.ability?.id==AbilityId.RepulsorGuard&&b.discharge&&b.absorbed>0){float damage=Mathf.Min(30*Effect(b.host),b.absorbed*.55f);fx.Shape(HeroPosition,hero.Root.forward,4,65,Color.magenta,.4f);foreach(var e in enemies.Where(e=>Reachable(e,4)&&InCone(e,HeroPosition,hero.Root.forward,4,65)).Take(5).ToArray())DerivedHit(e,damage,hero.Root.forward*2,.2f,false,true);}
            if(b.reactive){fx.Shape(HeroPosition,Vector3.forward,3,180,Color.cyan,.3f);foreach(var e in enemies.ToArray())if(Reachable(e,3))Control(e,.25f,(e.physics.Center-HeroPosition).normalized*4*Effect(b.host));}
            currentCredit=saved;
        }
        void ReceiveDamage(Enemy attacker,float raw)
        {
            float damage=raw*Deck.DamageTaken;ArmorPreventedDamage+=raw-damage;
            if(guardArmed){guardArmed=false;var g=Deck.Equipped(Signature.Bulwark);if(g!=null){float blocked=Mathf.Min(damage,g.def.effect.Power(g.rank));damage-=blocked;ContributionFor(g).absorption+=blocked;var saved=currentCredit;currentCredit=new KillCredit{item=g,action=actionSerial};Pulse(HeroPosition,g.def.effect.Radius(g.rank),g.def.effect.Seconds(g.rank),5);currentCredit=saved;}}
            foreach(var b in barriers.ToArray())
            {
                float absorbed=Mathf.Min(damage,b.left);b.left-=absorbed;b.absorbed+=absorbed;damage-=absorbed;ContributionFor(b.host).absorption+=absorbed;
                if(absorbed>0&&Deck.Equipped(Signature.Grounding) is LoadoutItem g)MarkEnemy(attacker,g);
                if(b.left<=0){barriers.Remove(b);EndBarrier(b);}if(damage<=0)break;
            }
            damage=BlockRecoil(damage);
            if(duelistHits>0&&duelistUntil>Elapsed&&Deck.Equipped(Signature.Duelist) is LoadoutItem d&&(damage>0||BalanceOverrides.ConsumeBlockedWard(d.def.id)))
            {
                float prevent=damage*Mathf.Min(.65f,d.def.effect.Power(d.rank));damage-=prevent;ContributionFor(d).absorption+=prevent;duelistHits--;if(prevent>0)Note("Duelist ward blocked damage");
                if(duelistStaggerReady){duelistStaggerReady=false;var saved=currentCredit;currentCredit=new KillCredit{item=d,action=actionSerial};Control(attacker,.4f*Effect(d),Vector3.zero);currentCredit=saved;}
                if(duelistHits==0)duelistUntil=0;
            }
            if(damage<raw*Deck.DamageTaken){ObservePassiveEvent("absorb");ExpansionAbsorb(attacker);}
            if(damage<raw*Deck.DamageTaken)fx.Shield(HeroPosition,(attacker.rig.Root.position-HeroPosition).normalized,true);
            if(Controlled!=null&&controlledMetrics!=null){controlledMetrics.rawIncoming+=raw;controlledMetrics.damageTaken+=Mathf.Min(Health,damage);controlledMetrics.prevented+=raw-damage;}
            RecordIncoming(IncomingName(attacker),damage);RecordEnemyPressure(attacker,Mathf.Min(Health,damage));Health-=damage;HitsTaken++;heroReact=.8f;flash=damage>0?.3f:.08f;fx.Cue(damage>0?"armor":"block");
        }
        float duelistUntil;int duelistHits;bool duelistStaggerReady;
        void ArmDuelist(LoadoutItem item)
        {ObservePassive(item,"Ward armed.");duelistUntil=Elapsed+LoadoutCatalog.DuelistWardDuration(item);duelistHits=LoadoutCatalog.DuelistWardHits(item);duelistStaggerReady=true;}
        public int DuelistHitsRemaining=>duelistUntil>Elapsed&&Deck.Equipped(Signature.Duelist)!=null?duelistHits:0;
        void Pulse(Vector3 point,float radius,float stagger,int cap,Enemy exclude=null)
        {
            fx.Shape(point,Vector3.forward,radius,180,VisualFactory.Cyan,.3f);int n=0;
            foreach(var e in enemies.ToArray())if(e!=exclude&&n<cap&&Vector3.Distance(e.physics.Center,point)<radius){Control(e,stagger,Vector3.zero);n++;}
        }
        bool InCone(Enemy e,Vector3 origin,Vector3 direction,float range,float halfArc)
        {var d=e.rig.Root.position-origin;d.y=0;return !e.entering&&d.magnitude<=range&&Vector3.Angle(direction,d)<=halfArc;}
        bool InCorridor(Enemy e,Vector3 origin,Vector3 direction,float length,float width)
        {var d=e.rig.Root.position-origin;d.y=0;float along=Vector3.Dot(d,direction);return !e.entering&&along>=0&&along<=length&&(d-direction*along).magnitude<=width;}
        void DirectSignatures(Enemy e,float damage,bool wasStaggered)
        {
            if(currentCredit==null||currentCredit.derived||currentCredit.hop>0)return;
            ExpansionContact(e,damage,wasStaggered);
            SpendRecoil(e);
            var t=CurrentTurn;if(setups.TryGetValue(e.id,out var setup)&&setup.until>Elapsed&&setup.host!=Owner&&Once("setup:"+e.id)){ContributionFor(setup.host).assists++;Note("Gather / pull enabled a follow-up hit");}
            if(t.hits.Add(e.id))t.orderedHits.Add(e);t.last=e;
            if(wasStaggered&&Deck.Equipped(Signature.Tactician) is LoadoutItem tact&&Once("tactician")){var other=enemies.FirstOrDefault(x=>x!=e&&Vector3.Distance(x.physics.Center,e.physics.Center)<tact.def.effect.Radius(tact.rank));if(other!=null){ObservePassive(tact,"Stagger response triggered.");Control(other,tact.def.effect.Seconds(tact.rank),Vector3.zero);fx.Arc(e.physics.Center,other.physics.Center,VisualFactory.Cyan);}}
            if(wasStaggered&&Deck.Equipped(Signature.Capacitor) is LoadoutItem cap&&Once("capacitor"))MarkEnemy(e,cap);
            if(currentCredit.weapon!=null){SpendFollowThrough(e.physics.Center);}
            if(currentCredit.weapon!=null&&Once("basic-payoff"))
            {
                if(counterBank>0)Note("Counterguard empowered a weapon",true);if(amplifierBank>0)Note("Amplifier charge spent",true);float counter=counterBank,ampBank=amplifierBank,bank=counter+ampBank;float burstRadius=Deck.Equipped(Signature.Amplifier) is LoadoutItem amplifier?amplifier.def.effect.Radius(amplifier.rank):2.1f;var point=e.physics.Center;counterBank=amplifierBank=0;
                if(bank>0){fx.Shape(point,Vector3.forward,burstRadius,180,VisualFactory.Orange,.3f);int n=0;foreach(var victim in enemies.ToArray().Where(x=>Vector3.Distance(x.physics.Center,point)<burstRadius).OrderBy(x=>BalanceOverrides.LegacyCounterBurst?0:x==e?-1:Vector3.Distance(x.physics.Center,point)).Take(5)){DerivedHit(victim,ampBank+counter*(n++==0||BalanceOverrides.LegacyCounterBurst?1:.25f),Vector3.zero,.15f);}if(counterOwner!=null)ContributionFor(counterOwner).assists++;if(Deck.Equipped(Signature.Amplifier) is LoadoutItem a)ContributionFor(a).assists++;}

            }
            if(currentCredit.weapon!=null){TryRetrieveBody(e.physics.Center);SpendLivewire(e);}
        }
        void DeathSignatures(Enemy e,bool sever)
        {
            if(currentCredit==null)return;var t=CurrentTurn;t.kills++;

            if(Deck.Equipped(Signature.Recovery) is LoadoutItem recoveryItem&&Once("recovery")&&motes.Count<24){motes.Add(new Mote{point=e.physics.Center,heal=recoveryItem.def.effect.Power(recoveryItem.rank),owner=recoveryItem});ObservePassive(recoveryItem,"Repair motes created.");}
            if(t.kills>=2&&Deck.Equipped(Signature.Arcstep) is LoadoutItem arc&&Once("arcstep"))foreach(var victim in enemies.Where(x=>Reachable(x,arc.def.effect.Radius(arc.rank))).Take(2+(arc.rank-1)/2))MarkEnemy(victim,arc);
            if(!sever)return;
            ObservePassiveEvent("sever");ExpansionSever(e);
            SpreadDrainOnSever(e);
            if(Deck.Equipped(Signature.Duelist) is LoadoutItem d)ArmDuelist(d);
            salvagerOwner=Deck.Equipped(Signature.Salvager)??salvagerOwner;if(salvagerOwner!=null)ObservePassive(salvagerOwner,"Body retrieval prepared.");
            if(Deck.Equipped(Signature.Salvage) is LoadoutItem magnet&&Once("salvage")){var chain=salvageChain??(salvageChain=new Cascade());if(chain.remaining>0){Launch(e,chain,0,.7f+.1f*(magnet.rank-1));ObservePassive(magnet,"Sever triggered a body launch.");Note("Sever let Salvage Magnet launch a body");}}
        }
        Cascade salvageChain;
        void OnLaunch(Enemy body)
        {
            ObservePassiveEvent("launch");ExpansionLaunch();
            if(Deck.Equipped(Signature.Momentum) is LoadoutItem boots){momentumUntil=Elapsed+boots.def.effect.Seconds(boots.rank);ObservePassive(boots,"Launch haste prepared.");}
            salvagerOwner=Deck.Equipped(Signature.Salvager)??salvagerOwner;if(salvagerOwner!=null)ObservePassive(salvagerOwner,"Body retrieval prepared.");
        }
        void OnCollision(Enemy target,Vector3 point,float damage)
        {
            ObservePassiveEvent("collision");ExpansionCollision(target);
            if(Deck.Equipped(Signature.Grounding) is LoadoutItem g&&Once("ground"))AddBarrier(g,Mathf.Min(g.def.effect.Power(g.rank),damage*.2f*Effect(g)),4);
            if(Deck.Equipped(Signature.FaultLine) is LoadoutItem fault&&Once("faultline")){ObservePassive(fault,"Collision aftershock triggered.");Pulse(point,fault.def.effect.Radius(fault.rank),fault.def.effect.Seconds(fault.rank),4,target);Note("Body impact released a Fault Line aftershock");}
            if(Deck.Equipped(Signature.Relay) is LoadoutItem relay&&ConsumeMark(target))
            {
                ObservePassive(relay,"Collision discharged Conductive.");int cap=1+(relay.rank>=3?1:0)+(relay.rank==5?1:0);
                foreach(var other in enemies.Where(e=>e!=target&&Vector3.Distance(e.physics.Center,point)<relay.def.effect.Radius(relay.rank)).Take(cap).ToArray()){fx.Lightning(point,other.physics.Center,Color.cyan);DerivedHit(other,relay.def.effect.Power(relay.rank),Vector3.zero,.15f,false,false,ImpactKind.Electric);}
            }
        }
        float TurnSpeed(bool ultimate,LoadoutItem host)
        {
            if(ultimate)return 1;float haste=tempo+(redlineTurns>0?.2f*Effect(Deck.Ultimate):0);
            if(host.def.kind==ItemKind.Ability&&momentumUntil>Elapsed&&Deck.Equipped(Signature.Momentum) is LoadoutItem m){ObservePassive(m,"Launch haste used by an ability.");haste+=Mathf.Min(.4f,m.def.effect.Power(m.rank));momentumUntil=0;Note("Launch let Momentum speed an ability");}
            if(host.def.kind==ItemKind.Ability&&predatorReady&&Deck.Equipped(Signature.Predator) is LoadoutItem predator){ObservePassive(predator,"Healing haste used by an ability.");haste+=predator.def.effect.Power(predator.rank);predatorReady=false;Note("Healing let Predator speed an ability");}
            return Deck.Speed*(1+Mathf.Min(.85f,haste));
        }
        void FinishTurn()
        {
            if(ActiveSlot==5)return;
            FinishBladeTurn();
            currentCredit=new KillCredit{item=actionItem,weapon=actionWeapon,action=actionSerial};
            if(actionWeapon==null&&Deck.Equipped(Signature.Amplifier) is LoadoutItem amp){amplifierBank=Mathf.Min(amp.def.effect.Power(amp.rank)*3,amplifierBank+amp.def.effect.Power(amp.rank));ObservePassive(amp,"Weapon burst charge stored.");}
            SurveyorEcho();
            bool wrapped=PairSlot>=0?PairSlot<ActiveSlot||PairSlot==4:ActiveSlot==4;
            // Empty trailing positions also complete a loop.
            int next=Deck.NextOccupied(((PairSlot>=0?PairSlot:ActiveSlot)+1)%5);wrapped|=next<=ActiveSlot;
            if(wrapped){ObservePassiveEvent("loop");ExpansionLoop();tempo=0;guardArmed=Deck.Equipped(Signature.Bulwark)!=null;if(guardArmed)ObservePassive(Deck.Equipped(Signature.Bulwark),"Sequence guard armed.");}
            else if(Deck.Equipped(Signature.Overclock) is LoadoutItem over){tempo=Mathf.Min(Mathf.Min(.4f,.25f+.04f*(over.rank-1)),tempo+over.def.effect.Power(over.rank));ObservePassive(over,"Sequence haste built up.");}
            if(redlineTurns>0)redlineTurns--;
        }
        float ReloadDuration(LoadoutItem host)=>(BalanceOverrides.LegacyWeaponAugments&&host.HasAugment(AugmentId.BreachLoad)?1.5f:1.2f)*LoaderFactor*BalanceOverrides.Reload(host.def.id);
        float LoaderFactor=>Deck.Equipped(Signature.Loader) is LoadoutItem l?1-Mathf.Min(.4f,l.def.effect.Power(l.rank)):1;
        void Replenish(LoadoutItem host)
        {
            int max=LoadoutCatalog.Magazine(host);if(max<=0||Ammo(host)>=max)return;ammunition[host]=max;ObservePassiveEvent("reload");ExpansionReload();ArmRecoil();if(host.HasAugment(AugmentId.BreachLoad)){breachArmed.Add(host);Note("Reload armed Breach Load",true);}
            if(Deck.Equipped(Signature.Loader) is LoadoutItem loader&&Once("loader")){ObservePassive(loader,"Reload pulse triggered.");Pulse(HeroPosition,loader.def.effect.Radius(loader.rank),loader.def.effect.Seconds(loader.rank),5);Note("Reload released a Loader stagger pulse");}
            if(Deck.Equipped(Signature.Duelist) is LoadoutItem d)ArmDuelist(d);
        }
        void StepSignatures(float dt)
        {
            var saved=currentCredit;
            foreach(var b in barriers.ToArray())if(b.expires<=Elapsed){barriers.Remove(b);EndBarrier(b);}
            if(Deck.Equipped(Signature.Reactive) is LoadoutItem shell&&Elapsed>=reactiveDue&&enemies.Count(e=>Reachable(e,3))>=3){reactiveDue=Elapsed+8;currentCredit=new KillCredit{item=shell,action=actionSerial};AddBarrier(shell,shell.def.effect.Power(shell.rank),3,false,true);}
            if((int)(Elapsed*5)!=(int)((Elapsed-dt)*5))
            {
                foreach(var e in enemies)if(marks.TryGetValue(e.id,out var mark)&&mark.until>Elapsed)fx.Symbol(e.physics.Center+Vector3.up*.9f,Color.cyan,.24f,true);
                if(BarrierAmount>0)fx.Shape(HeroPosition,Vector3.forward,1.1f,180,Color.cyan,.24f);
                foreach(var e in enemies)if(drains.TryGetValue(e.id,out var drain)&&drain.until>Elapsed)fx.Symbol(e.physics.Center+Vector3.up*.9f,SiphonColor,.24f,true);
                foreach(var m in motes)fx.Symbol(m.point,Color.green,.24f,false);
            }
            foreach(var a in anchors.ToArray()){a.left-=dt;if(a.left>0)continue;anchors.Remove(a);if(a.enemy.deathAge<0&&Vector3.Distance(a.before,a.enemy.rig.Root.position)>=.25f){currentCredit=a.credit;Control(a.enemy,a.stagger,Vector3.zero);fx.Symbol(a.enemy.physics.Center,Color.white,.3f,false);}}
            StepAfterfields(dt);
            foreach(var m in motes.ToArray()){m.left-=dt;m.age+=dt;if(m.pullLeft>0&&m.pullOwner!=null){m.pullLeft-=dt;var previous=m.point;m.point=Vector3.MoveTowards(m.point,m.pullTarget,8*Effect(m.pullOwner)*dt);m.pulled+=Vector3.Distance(previous,m.point);}if(m.age>.3f&&Vector3.Distance(m.point,HeroPosition)<m.owner.def.effect.Radius(m.owner.rank)){float heal=Mathf.Min(MaxHealth-Health,m.heal);Health+=heal;ArmorHealing+=heal;if(heal>0){ArmPredator();ExpansionHealing(heal);Note("Repair mote restored health");}fx.Arc(m.point,HeroPosition+Vector3.up,Color.green);fx.Symbol(HeroPosition+Vector3.up*1.8f,Color.green,.5f,false);ContributionFor(m.owner).healing+=heal;if(heal>0&&m.pullOwner!=null&&m.pulled>=.25f){ContributionFor(m.pullOwner).assists++;Note("Gathered repair mote restored health");}motes.Remove(m);}else if(m.left<=0)motes.Remove(m);}
            currentCredit=saved;
        }
    }
}

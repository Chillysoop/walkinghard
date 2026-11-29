using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        void CheckHumanPinball(Action<bool,string> require)
        {
            void Setup(int rank,out LoadoutItem core,out Enemy body,out Enemy struck,out Enemy next,out Flight flight)
            {
                ProbeReset();ProbeHost(LoadoutCatalog.Find("MassDriver"));
                cameraRig.transform.position=new Vector3(0,12,-8);cameraRig.transform.LookAt(new Vector3(0,0,5));
                core=Deck.Acquire(HumanPinballContent.Core,rank);Deck.Move(core,PlaceKind.Rig);
                body=ProbeEnemy(0,3);struck=ProbeEnemy(0,5);next=ProbeEnemy(2,4);
                Launch(body);flight=flights.Single();flight.chain.hit.Add(struck.id);flight.chain.remaining=5;flight.age=.3f;
            }
            foreach(int rank in Enumerable.Range(1,5))
            {
                Setup(rank,out var core,out var body,out var struck,out var next,out var flight);
                var origin=body.physics.Center;int launches=Launches;var credit=flight.chain.credit;
                require(TryRebound(flight,struck),"rebound acquires visible unhit neighbor / "+rank);
                require(flight.hop==1&&flight.chain.remaining==5&&flight.chain.credit==credit&&flight.age==.3f&&Launches==launches&&body.physics.Center==origin,"redirect preserves position, lifetime, source, launch triggers and collision budget / "+rank);
                require(!TryRebound(flight,struck),"one rebound per originating action / "+rank);
                ResolveReboundBonus(flight,next);require(next.health==500&&flight.reboundOwner==core,"same physics contact batch cannot claim rebound bonus / "+rank);
                ProbeFrames(2);flight.age+=2f/60;
                require(Vector3.Dot(body.physics.LinearVelocity,(next.physics.Center-origin).normalized)>0,"real PhysX impulse travels toward chosen target / "+rank);
                var graph=GraphCodec().Capture(this);var codec=GraphCodec();codec.Decode(graph);
                var restored=(List<Flight>)codec.Root("flights");ValidateRebounds(restored);
                require(restored[0].reboundOwner==((AbilityDeck)codec.Root("Deck")).Rig&&restored[0].reboundDamage==core.def.effect.Power(rank)&&restored[0].chain.remaining==5,"checkpoint retains pending rig ownership and remaining budget / "+rank);
                int budget=CurrentTurn.extra;ResolveReboundBonus(flight,next);
                require(Mathf.Abs(500-next.health-core.def.effect.Power(rank))<.001f&&CurrentTurn.extra==budget-1&&ContributionFor(core).collision>0,"next real impact grants rarity-scaled rig damage within derived budget / "+rank);
                float hp=next.health;ResolveReboundBonus(flight,next);require(next.health==hp,"bonus cannot repeat / "+rank);
                foreach(var node in graph.objects.Where(n=>n.type==typeof(Flight).FullName))node.fields.RemoveAll(f=>f.name.StartsWith("rebound",StringComparison.Ordinal));
                bool rejected=false;try{GraphCodec().Decode(graph);}catch(InvalidOperationException){rejected=true;}
                require(rejected,"current schema rejects missing rebound state / "+rank);codec=GraphCodec();codec.Decode(graph,legacyRebounds:true);
                require(((List<Flight>)codec.Root("flights"))[0].reboundOwner==null,"schema 15 invents no pending rebound bonus / "+rank);
            }
            foreach(string exclusion in new[]{"spent","hop","derived","dead","hidden","hit","far","wall","absent","boss"})
            {
                Setup(1,out var core,out var body,out var struck,out var next,out var flight);GameObject wall=null;
                if(exclusion=="spent")flight.chain.remaining=0;if(exclusion=="hop")flight.hop=2;if(exclusion=="derived")CurrentTurn.extra=0;
                if(exclusion=="dead")KillEnemy(next,Vector3.zero,false);if(exclusion=="hidden")next.entering=true;
                if(exclusion=="hit")flight.chain.hit.Add(next.id);if(exclusion=="far")next.rig.Root.position=new Vector3(30,0,30);
                if(exclusion=="absent")Deck.Move(core,PlaceKind.Inventory);if(exclusion=="boss")body.boss=true;
                if(exclusion=="wall"){wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.layer=EntryLayout.WorldLayer;wall.transform.position=new Vector3(1,2,3.5f);wall.transform.localScale=new Vector3(.3f,6,4);}
                Physics.SyncTransforms();require(!TryRebound(flight,struck),"rebound respects exclusion / "+exclusion);
                if(wall!=null){wall.SetActive(false);Destroy(wall);}
            }
            Setup(3,out var rig,out var source,out var first,out var victim,out var pending);
            KillEnemy(source,Vector3.zero,false);require(TryRebound(pending,first),"ragdoll remains a valid rebound projectile");
            pending.age+=.02f;victim.health=1;ResolveReboundBonus(pending,victim);
            require(KillsFor(rig)==1,"rig bonus owns its own lethal impact");
            pending.reboundDamage=float.NaN;bool bad=false;try{ValidateRebounds(flights);}catch(InvalidOperationException){bad=true;}
            require(bad,"nonfinite saved bonus rejected before replacing live state");ProbeReset();
        }
    }
}

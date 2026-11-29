using System;
using System.Linq;
using UnityEngine;

namespace VectorGame
{
    public sealed partial class VectorEncounter
    {
        [Serializable] sealed class SluiceState
        {
            public int phase,cycles,surges,breaks,bodiesMoved,escorts;
            public float age,warning;
            public Vector3 aim,origin;
        }
        public bool SluicekeeperActive {get;private set;}
        public bool SluicekeeperSelected {get;private set;}
        Enemy Sluicekeeper=>enemies.FirstOrDefault(e=>e.sluice!=null);
        public void SelectFloodworksMode(bool boss)=>SelectFloodworksMode(boss?1:0);
        public void BeginSluicekeeper(int build=0,int rank=3,int seed=1741)
        {BeginFloodworks(build,rank,seed);SluicekeeperActive=SluicekeeperSelected=true;FloodworksMode=1;hud?.PrepareFloodworksWorkbench();}
        public void RestartFloodworks(){if(SluicekeeperActive)BeginSluicekeeper(FloodworksBuild);else if(FloodworksMode==3)BeginFloodEvents(FloodworksBuild);else if(DrainageActive)BeginDrainage(FloodworksBuild);else BeginFloodworks(FloodworksBuild);}
        void StartSluicekeeper()
        {
            Vector3 p=HeroPosition+RoadForward*32;var planes=GeometryUtility.CalculateFrustumPlanes(cameraRig);
            for(int i=0;i<70&&GeometryUtility.TestPlanesAABB(planes,new Bounds(p+Vector3.up*2.7f,new Vector3(5,6,5)));i++)p+=RoadForward*3;
            if(GeometryUtility.TestPlanesAABB(planes,new Bounds(p+Vector3.up*2.7f,new Vector3(5,6,5))))throw new InvalidOperationException("No concealed Sluicekeeper entrance");
            var e=new Enemy{id=++nextId,boss=true,heavy=true,health=tuning.enemyHealth*40,radius=2.2f,foreman=new ForemanState{anchor=HeroPosition},sluice=new SluiceState()};
            e.maxHealth=e.health;e.rig=new FighterRig("The Sluicekeeper",actors,false,true,e.id^Seed,FastSimulation);e.rig.Root.localScale=Vector3.one*2.2f;e.rig.Root.position=p;e.rig.Root.rotation=RoadRotation*Quaternion.Euler(0,180,0);e.rig.SluicekeeperEquipment();
            e.physics=new FighterPhysics(e.rig,e.id,this,false,true);enemies.Add(e);byId.Add(e.id,e);Spawned++;HorizonEntries++;
            if(!FastSimulation)foreach(var body in corpses)if(body.rig.Root.gameObject.activeSelf)body.physics.IgnoreWalker(e.physics,body.freightLeft<=0&&!flights.Any(f=>f.body==body));
            Physics.SyncTransforms();Announce("THE SLUICEKEEPER / DISRUPT THE SURGE");
        }
        void SluicePhase(Enemy e,int phase)
        {
            var s=e.sluice;s.phase=phase;s.age=s.warning=0;e.attack=-1;e.delivered=false;
            e.foreman.stage=phase==0?0:phase==3?2:1;
            if(phase==1){s.cycles++;e.foreman.pressure=0;e.foreman.actionPressure.Clear();}
            if(phase==2){s.aim=(HeroPosition-e.rig.Root.position).normalized;s.aim.y=0;s.aim.Normalize();s.origin=e.rig.Root.position;fx.Cue("sluice-warning");}
            if(phase==3){e.foreman.ventLeft=4;fx.Cue("exposed");}
        }
        void BreakSluicekeeper(Enemy e)
        {
            if(e.sluice==null||!ForemanBraced(e))return;e.sluice.breaks++;e.foreman.forcedVents++;e.foreman.vents++;e.foreman.pressure=0;
            SluicePhase(e,3);Note("Surge interrupted / valves exposed",true);
        }
        void SluiceReinforcements()
        {
            var boss=Sluicekeeper;if(boss==null||spawnTimer>0||WaveElapsed>48||enemies.Count>=12)return;
            // All escorts walk from the horizon behind their guardian. No staged on-screen creation.
            SpawnEntry(2,null,CrewRole.None);var e=enemies.Last();int ordinal=boss.sluice.escorts++;
            if(ordinal%6==4){e.shieldBearer=true;ShieldBearersSpawned++;e.rig.EncounterEquipment(true,false);}
            else if(ordinal%8==7){e.shooter=true;e.radius=6.5f;e.rig.RangedEquipment();RangedSpawned++;}
            spawnTimer=ordinal%3<2?.45f:6.1f;
        }
        bool InsideSluiceSurge(Vector3 p,SluiceState s)
        {
            var d=p-s.origin;d.y=0;float along=Vector3.Dot(d,s.aim);float side=Vector3.Dot(d,Vector3.Cross(Vector3.up,s.aim));
            return along>=-.5f&&along<=14&&Mathf.Abs(side)<=5;
        }
        void ReleaseSluiceSurge(Enemy boss)
        {
            var s=boss.sluice;if(s.phase!=2)return;SluicePhase(boss,3);s.surges++;
            if(EnemyCanAttack(boss)&&InsideSluiceSurge(HeroPosition,s))ReceiveDamage(boss,tuning.enemyDamage*(reviewLegacySurgeDamage?3:5));
            var side=Vector3.Cross(Vector3.up,s.aim);
            foreach(var body in enemies.Concat(corpses).Where(e=>e!=boss&&e.rig.Root.gameObject.activeSelf&&InsideSluiceSurge(e.rig.Root.position,s)).OrderBy(e=>(e.rig.Root.position-s.origin).sqrMagnitude).ThenBy(e=>e.id).Take(24))
            {
                // Environmental motion never steals an owned launch or creates player
                // collision budgets, lifesteal, on-launch rewards or weapon kill credit.
                if(flights.Any(f=>f.body==body)||body.foreman!=null)continue;
                float sign=Vector3.Dot(body.rig.Root.position-s.origin,side)>=0?1:-1;
                var direction=(s.aim*.35f+side*sign).normalized;
                body.lastPushCredit=null;body.freightLeft=0;
                body.physics.Impulse(direction*(body.deathAge>=0?14:9)+Vector3.up*(body.deathAge>=0?2:.65f)-body.physics.Velocity);
                if(body.deathAge<0){body.stun=Mathf.Max(body.stun,.8f);body.attack=-1;body.engaged=false;RememberStagger(body,.8f);}
                s.bodiesMoved++;
            }
            fx.SluiceSurge(s.origin,s.aim);fx.Cue("sluice-surge");
        }
        void StepSluicekeeper(Enemy e,float dt)
        {
            var s=e.sluice;var f=e.foreman;var delta=HeroPosition-e.rig.Root.position;delta.y=0;float distance=delta.magnitude;bool visible=EnemyCanAttack(e);
            e.stun=Mathf.Max(0,e.stun-dt);e.react=Mathf.Max(0,e.react-dt*3);s.warning-=dt;
            // Windup is cancelled when it cannot be seen; it restarts with a fresh warning.
            if(!visible&&s.phase!=0)SluicePhase(e,0);
            if(s.phase==0&&visible&&distance<2.65f)SluicePhase(e,1);
            if(s.phase>0)
            {
                s.age+=dt;
                if(s.phase==1&&s.age>=7)SluicePhase(e,2);
                else if(s.phase==2)
                {
                    e.attack=s.age;
                    if(s.warning<=0){fx.ThreatCorridor(s.origin,s.aim,14,5,new Color(1,.58f,.22f),.24f);s.warning=.18f;}
                    if(s.age>=1.8f){ReleaseSluiceSurge(e);}
                }
                else if(s.phase==3){f.ventLeft=Mathf.Max(0,4-s.age);if(s.age>=4)SluicePhase(e,1);}
            }
            // Both melee and gun builds retain access to exposed valves after pushes.
            Vector3 desired=delta.normalized*Mathf.Clamp((distance-2.15f)*3,0,s.phase==0?4.5f:2.8f);
            if(s.phase==2||distance<=2.2f)desired=Vector3.zero;
            var velocity=e.physics.LinearVelocity;var flat=Vector3.MoveTowards(new Vector3(velocity.x,0,velocity.z),desired,14*dt);
            e.physics.LinearVelocity=new Vector3(flat.x,velocity.y,flat.z);if(delta.sqrMagnitude>.01f)e.physics.MoveRotation(Quaternion.LookRotation(delta));
            e.rig.Pose(clock*.65f,flat.magnitude/3,s.phase==2?2:-1,s.age/1.8f,e.react,false,0);StepReaction(e,dt,true);
            e.rig.SluicekeeperPose(s.phase==3,s.phase==1?s.age/7:s.phase==2?1:0,s.phase==2?Mathf.Clamp01(s.age/1.8f):0);
            e.rig.Telegraph(s.phase==2,e.stun>0);
        }
        public string SluicePhaseLabel=>Sluicekeeper is Enemy e?e.sluice.phase==0?"APPROACHING":e.sluice.phase==1?"PRESSURE BUILDING":e.sluice.phase==2?"SURGE IN "+Mathf.Max(0,1.8f-e.sluice.age).ToString("0.0")+"s":"VALVES OPEN / +35% DAMAGE":"";
        public string SluiceCue=>Sluicekeeper?.sluice.phase==3?"Attack now · "+ForemanVentRemaining.ToString("0.0")+"s":"Disruption: stagger + body impacts";
    }
}

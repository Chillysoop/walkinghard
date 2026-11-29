using System.Collections.Generic;
using UnityEngine;

namespace VectorGame
{
    // All reservoir architecture is decorative. Covered entrances and physical
    // boundaries stay under EntryLayout's authority, including during a gate lift.
    public sealed class FloodworksWorld : MonoBehaviour
    {
        public static Material Stone,Bronze,Water,Porcelain;
        static List<(Mesh mesh,Material material)> bayMeshes;
        readonly List<(Renderer renderer,Material material)> surfaces=new List<(Renderer,Material)>();
        readonly Dictionary<EntryLayout.Door,(Transform gate,float until)> gates=new Dictionary<EntryLayout.Door,(Transform,float)>();
        readonly List<Transform> wheels=new List<Transform>();
        Transform decoration;
        public bool Visible {get;private set;}
        public Transform Decoration=>decoration;
        public int GateLifts {get;private set;}
        public static bool Rendered=>!(Application.isBatchMode&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-nographics")>=0);
        public static void Materials()
        {
            if(Stone!=null)return;
            Stone=VisualFactory.Lit("Floodworks / wet basalt",new Color(.105f,.18f,.19f),.58f);
            Bronze=VisualFactory.Lit("Floodworks / aged bronze",new Color(.48f,.30f,.13f),.72f);
            Water=VisualFactory.Lit("Floodworks / still water",new Color(.09f,.37f,.41f),.85f,new Color(.04f,.15f,.17f));
            Porcelain=VisualFactory.Lit("Floodworks / porcelain",new Color(.64f,.72f,.68f),.25f);
        }
        public void SetVisible(bool visible)
        {
            if(Visible==visible)return;
            if(decoration==null&&visible)Build();
            Visible=visible;decoration?.gameObject.SetActive(visible);
            foreach(var s in surfaces)if(s.renderer!=null)s.renderer.sharedMaterial=visible?
                s.material==VisualFactory.Ground||s.material==VisualFactory.Stone?Stone:
                s.material==VisualFactory.Trim?Porcelain:s.material==VisualFactory.GoldGlow?Bronze:s.material:s.material;
            if(visible){GateLifts=0;foreach(var d in new List<EntryLayout.Door>(gates.Keys)){var g=gates[d];g.gate.localPosition=new Vector3(d.side*9.12f,1.7f,d.z);gates[d]=(g.gate,0);}}
        }
        void Build()
        {
            Materials();foreach(var r in EntryLayout.InitialRoot.GetComponentsInChildren<MeshRenderer>())surfaces.Add((r,r.sharedMaterial));
            decoration=VisualFactory.Node("Floodworks / reservoir architecture (no colliders)",transform,Vector3.zero);
            if(!Rendered)return;
            for(int z=-27;z<420;z+=18)
            {
                Bay(decoration,z);
                for(int side=-1;side<=1;side+=2)
                {
                    var wheel=VisualFactory.Node("Pump flywheel",decoration,new Vector3(side*8.96f,3.1f,z+9));
                    for(int i=0;i<4;i++){var spoke=VisualFactory.Part("Flywheel spoke",wheel,PrimitiveType.Cube,Vector3.zero,new Vector3(.15f,.14f,2.3f),Bronze);spoke.localRotation=Quaternion.Euler(i*45,0,0);}
                    wheels.Add(wheel);
                }
            }
            foreach(var d in EntryLayout.Doors)if(d.z>=-27&&d.z<420)
            {
                var gate=VisualFactory.Node("Lifting sluice gate",decoration,new Vector3(d.side*9.12f,1.7f,d.z));
                VisualFactory.Part("Gate panel",gate,PrimitiveType.Cube,Vector3.zero,new Vector3(.11f,3.3f,3.5f),Stone);
                for(int i=-1;i<=1;i++)VisualFactory.Part("Gate ribs",gate,PrimitiveType.Cube,new Vector3(-d.side*.08f,i,0),new Vector3(.16f,.15f,3.5f),Bronze);
                gates[d]=(gate,0);
            }
        }
        internal static Transform Bay(Transform parent,int z)
        {
            var bay=VisualFactory.Node("Reservoir module",parent,new Vector3(0,0,z));
            if(bayMeshes!=null){foreach(var m in bayMeshes){var t=VisualFactory.Node("Batched reservoir",bay,Vector3.zero);t.gameObject.AddComponent<MeshFilter>().sharedMesh=m.mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=m.material;}return bay;}
            void Box(string n,Vector3 p,Vector3 size,Material m)=>VisualFactory.Part(n,bay,PrimitiveType.Cube,p,size,m);
            Transform Drum(string n,Vector3 p,Vector3 size,Material m)=>VisualFactory.Part(n,bay,PrimitiveType.Cylinder,p,size,m);
            for(int side=-1;side<=1;side+=2)
            {
                Box("Drain channel",new Vector3(side*7.3f,.012f,9),new Vector3(.8f,.025f,18),VisualFactory.Black);
                for(int i=0;i<18;i++)Box("Drain grille",new Vector3(side*7.3f,.028f,i),new Vector3(.84f,.03f,.075f),Bronze);
                Box("Pump pedestal",new Vector3(side*12,2,9),new Vector3(5,4,7),Stone);
                Drum("Bronze pump vessel",new Vector3(side*12,5.2f,9),new Vector3(4.2f,1.5f,4.2f),Bronze);
                Drum("Water surface",new Vector3(side*12,6.73f,9),new Vector3(3.95f,.025f,3.95f),Water);
                for(int i=0;i<3;i++)Drum("Reservoir band",new Vector3(side*12,4+i*1.3f,9),new Vector3(4.45f,.08f,4.45f),Porcelain);
                for(int edge=-1;edge<=1;edge+=2)Box("Reservoir support",new Vector3(side*14.2f,5,9+edge*2.8f),new Vector3(.6f,10,.6f),Bronze);
                var pipe=Drum("Pressure main",new Vector3(side*10.5f,7.6f,9),new Vector3(.65f,9,.65f),Bronze);pipe.localRotation=Quaternion.Euler(90,0,0);
                Box("Pump face",new Vector3(side*9.06f,2.7f,9),new Vector3(.15f,3.5f,4.5f),Porcelain);
                Box("Pump face inset",new Vector3(side*8.95f,2.7f,9),new Vector3(.08f,2.9f,3.9f),Stone);
                Box("Water gauge",new Vector3(side*8.89f,3,10.55f),new Vector3(.08f,2.6f,.26f),Water);
                Box("Threshold lintel",new Vector3(side*9.02f,4.15f,0),new Vector3(.12f,.35f,3.2f),Bronze);
            }
            PresentationGeometry.CompactBone(bay,"floodworks/bay/v1");bayMeshes=new List<(Mesh,Material)>();
            foreach(var m in bay.GetComponentsInChildren<MeshFilter>())if(m.gameObject.activeSelf)bayMeshes.Add((m.sharedMesh,m.GetComponent<MeshRenderer>().sharedMaterial));
            return bay;
        }
        Transform journeyGates;
        readonly Dictionary<EntryLayout.Door,(Transform gate,float until)> riverGates=new Dictionary<EntryLayout.Door,(Transform,float)>();
        public void SetJourneyVisible(bool visible)
        {
            if(visible){if(journeyGates!=null)journeyGates.gameObject.SetActive(true);return;}
            riverGates.Clear();if(journeyGates!=null){journeyGates.gameObject.SetActive(false);Destroy(journeyGates.gameObject);journeyGates=null;}
        }
        public void RefreshJourney(PhysicalRoads roads)
        {
            if(!Rendered)return;Materials();
            if(journeyGates==null)journeyGates=VisualFactory.Node("Floodworks / journey gates",transform,Vector3.zero);
            foreach(var d in EntryLayout.Doors)
            {
                if(riverGates.ContainsKey(d)||!roads.Pieces.Contains(d.road)||d.localZ>=d.road.End-3)continue;
                var gate=VisualFactory.Node("Lifting reservoir gate",journeyGates,d.road.Point(d.localZ,d.side*9.12f)+Vector3.up*1.7f);gate.rotation=d.road.Rotation;
                VisualFactory.Part("Gate panel",gate,PrimitiveType.Cube,Vector3.zero,new Vector3(.11f,3.3f,3.5f),Stone);
                for(int i=-1;i<=1;i++)VisualFactory.Part("Gate ribs",gate,PrimitiveType.Cube,new Vector3(-d.side*.08f,i,0),new Vector3(.16f,.15f,3.5f),Bronze);
                riverGates[d]=(gate,0);
            }
            foreach(var d in riverGates.Keys)riverGates[d].gate.gameObject.SetActive(d.localZ<d.road.End-3);
        }
        public bool Open(EntryLayout.Door door,float time)
        {
            if(door==null)return false;var map=riverGates.ContainsKey(door)?riverGates:gates;if(!map.TryGetValue(door,out var g))return false;
            bool fresh=g.until<time;map[door]=(g.gate,time+8);if(fresh)GateLifts++;return fresh;
        }
        public void KeepOpen(Vector3 position,float time)
        {foreach(var map in new[]{gates,riverGates})foreach(var d in map.Keys){var p=d.road.Local(position);if(Mathf.Abs(p.z-d.localZ)<2.3f&&p.x*d.side>7.5f&&p.x*d.side<16){Open(d,time);break;}}}
        public void Step(float time,float dt,bool reducedMotion)
        {
            foreach(var map in new[]{gates,riverGates})foreach(var d in map.Keys){var g=map[d];var p=g.gate.localPosition;p.y=Mathf.MoveTowards(p.y,g.until>time?5.3f:1.7f,dt*8);g.gate.localPosition=p;}
            foreach(var w in wheels)w.localRotation=Quaternion.Euler(reducedMotion?0:time*24,0,0);
        }
    }
}

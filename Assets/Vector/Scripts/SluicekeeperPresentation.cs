using UnityEngine;

namespace VectorGame
{
    public sealed partial class FighterRig
    {
        Transform[] sluiceValves,sluiceShutters;
        Renderer[] sluiceGauge;
        public void SluicekeeperEquipment()
        {
            if(lightweight||sluiceValves!=null)return;FloodworksWorld.Materials();
            sluiceValves=new Transform[2];sluiceShutters=new Transform[2];sluiceGauge=new Renderer[7];
            var shell=VisualFactory.Node("Sluicekeeper / pumping harness",Body,Vector3.zero);
            foreach(int side in new[]{-1,1})
            {
                int i=(side+1)/2;
                VisualFactory.Part("Reservoir shoulder",shell,PrimitiveType.Cylinder,new Vector3(side*.62f,.65f,-.13f),new Vector3(.6f,.53f,.6f),FloodworksWorld.Water);
                for(int band=0;band<3;band++)VisualFactory.Part("Tank collar",shell,PrimitiveType.Cylinder,new Vector3(side*.62f,.2f+band*.43f,-.13f),new Vector3(.65f,.06f,.65f),FloodworksWorld.Bronze);
                VisualFactory.Part("Tank cap",shell,PrimitiveType.Cylinder,new Vector3(side*.62f,1.22f,-.13f),new Vector3(.62f,.09f,.62f),FloodworksWorld.Porcelain);
                var valve=VisualFactory.Node("Valve spokes",Body,new Vector3(side*.25f,.38f,.45f));sluiceValves[i]=valve;
                var disk=VisualFactory.Part("Valve disc",valve,PrimitiveType.Cylinder,Vector3.zero,new Vector3(.4f,.04f,.4f),FloodworksWorld.Water);disk.localRotation=Quaternion.Euler(90,0,0);
                for(int spoke=0;spoke<3;spoke++){var bar=VisualFactory.Part("Valve spoke",valve,PrimitiveType.Cube,new Vector3(0,0,.08f),new Vector3(.07f,.39f,.06f),FloodworksWorld.Porcelain);bar.localRotation=Quaternion.Euler(0,0,spoke*60);}
                var shutter=VisualFactory.Node("Pressure shutter",Body,new Vector3(side*.5f,.35f,.52f));sluiceShutters[i]=shutter;
                VisualFactory.Part("Armored shutter",shutter,PrimitiveType.Cube,new Vector3(-side*.25f,0,0),new Vector3(.48f,.75f,.1f),FloodworksWorld.Stone);
                VisualFactory.Part("Shutter seam",shutter,PrimitiveType.Cube,new Vector3(-side*.25f,.29f,.06f),new Vector3(.42f,.06f,.03f),FloodworksWorld.Bronze);
            }
            for(int i=0;i<7;i++)sluiceGauge[i]=VisualFactory.Part("Pressure column",shell,PrimitiveType.Cube,new Vector3(0,.05f+i*.14f,-.4f),new Vector3(.3f,.1f,.1f),FloodworksWorld.Stone).GetComponent<Renderer>();
            VisualFactory.Part("Pump crown",Head,PrimitiveType.Cube,new Vector3(0,.32f,0),new Vector3(.6f,.2f,.5f),FloodworksWorld.Bronze);
            var nozzle=VisualFactory.Part("Discharge nozzle",RightHand,PrimitiveType.Cylinder,new Vector3(0,0,.35f),new Vector3(.45f,.4f,.45f),FloodworksWorld.Bronze);nozzle.localRotation=Quaternion.Euler(90,0,0);
            SluicekeeperPose(false,0,0);
        }
        public void SluicekeeperPose(bool open,float pressure,float windup)
        {
            if(sluiceValves==null)return;
            for(int i=0;i<2;i++){float side=i==0?-1:1;sluiceShutters[i].localRotation=Quaternion.Euler(0,open?side*115:0,0);sluiceValves[i].localRotation=Quaternion.Euler(0,0,side*(open?100:windup*70));}
            for(int i=0;i<7;i++)sluiceGauge[i].sharedMaterial=pressure>i/7f?FloodworksWorld.Water:FloodworksWorld.Stone;
        }
    }
    public sealed partial class CombatEffects
    {
        public void SluiceSurge(Vector3 origin,Vector3 aim)
        {
            if(disabled)return;
            var tint=new Color(.68f,.88f,.92f,.8f);
            GroundWave(origin,aim,14,5,tint,reducedMotion?.22f:.5f);
            if(!reducedMotion)for(int i=0;i<3;i++)Ring(origin+aim*(2+i*3),1.7f,tint,.28f+i*.06f);
        }
    }
    public sealed partial class PrototypeHUD
    {
        void SluicekeeperPanel(float w)
        {
            var r=new Rect(w-330,330,310,132);Panel(r);
            Label(new Rect(r.x+12,r.y+8,r.width-24,20),"THE SLUICEKEEPER",16,white,true,TextAnchor.MiddleCenter);
            Segments(new Rect(r.x+15,r.y+34,r.width-30,8),game.BossFraction,white,24);
            Label(new Rect(r.x+10,r.y+48,r.width-20,20),game.SluicePhaseLabel,11,white,true,TextAnchor.MiddleCenter);
            Segments(new Rect(r.x+15,r.y+73,r.width-30,6),game.ForemanVentRemaining>0?game.ForemanVentRemaining/4:game.ForemanPressureFraction,white,18);
            Label(new Rect(r.x+10,r.y+91,r.width-20,30),game.SluiceCue,11,white,false,TextAnchor.MiddleCenter);
        }
    }
}

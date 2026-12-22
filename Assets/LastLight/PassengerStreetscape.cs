using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace LastLight {
    public sealed partial class StationPrototype {
        private Transform routeArt,drizzlePosition;
        private Material drizzleMaterial;
        private void BuildDrizzle(){
            var shader=Resources.Load<Shader>("LastLightDrizzle");if(shader==null || !shader.isSupported)return;
            drizzleMaterial=new Material(shader){name="Short silver rain"};
            var g=new GameObject("Local light drizzle");g.transform.SetParent(transform,false);
            drizzlePosition=g.transform;drizzlePosition.position=Spawn+Vector3.up*5.3f;
            var ps=g.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.loop=true;main.startLifetime=.60f;main.startSpeed=0;main.startSize=.037f;
            main.startColor=new Color(.74f,.83f,.89f,.40f);main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=48;
            var shape=ps.shape;shape.enabled=true;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(10f,1.2f,10f);
            var vel=ps.velocityOverLifetime;vel.enabled=true;vel.space=ParticleSystemSimulationSpace.World;vel.x=-1.8f;vel.y=-10.2f;vel.z=.3f;
            var em=ps.emission;em.enabled=true;em.rateOverTime=65f;
            var rend=ps.GetComponent<ParticleSystemRenderer>();rend.sharedMaterial=drizzleMaterial;rend.renderMode=ParticleSystemRenderMode.Stretch;
            rend.lengthScale=1.1f;rend.velocityScale=.027f;rend.shadowCastingMode=ShadowCastingMode.Off;rend.receiveShadows=false;
            ps.useAutoRandomSeed=false;ps.randomSeed=3761;ps.Play();
        }
        private UnityEngine.Mesh CityMesh(string name, List<Vector3> v,List<int> tri,Transform parent,string material,bool shadow=true){
            var mesh=new UnityEngine.Mesh { name=name };mesh.SetVertices(v);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
            var g=Group(name,parent,Vector3.zero);g.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=g.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=palette[material];r.shadowCastingMode=shadow?ShadowCastingMode.On:ShadowCastingMode.Off;
            return mesh;
        }
        // Smooth bends in the continuous sidewalk and asphalt share the same original waypoints as the ride.
        private void Ribbon(string name,float offset,float width,float height,string material){
            var v=new List<Vector3>();var tris=new List<int>();var p=PassengerLane.Points;
            for(int i=0;i<p.Length;i++){
                var before=LanePoint(p[Mathf.Max(0,i-1)]);var here=LanePoint(p[i]);var after=LanePoint(p[Mathf.Min(i+1,p.Length-1)]);
                var tangent=((here-before).normalized+(after-here).normalized).normalized;
                var side=new Vector3(-tangent.z,0,tangent.x);here.y=height;
                v.Add(here+side*(offset-width*.5f));v.Add(here+side*(offset+width*.5f));
                if(i>0){int j=i*2;tris.AddRange(new[]{j-2,j-1,j,j,j-1,j+1});}
            }
            CityMesh(name,v,tris,routeArt,material,false);
        }
        private void BuildPassengerRoad(){
            routeArt=Group("Junction to Golghar - continuous passenger road",world,Vector3.zero);
            Box("Solid city floor extension",routeArt,79f,-.23f,-13f,163,.44f,84,"algae",true,false);
            Ribbon("Rain-dark lane",0,5.2f,.016f,"asphalt");
            Ribbon("Pale kerb edge",2.46f,.15f,.026f,"paint");Ribbon("Continuous walking pavement",3.62f,2.25f,.023f,"concrete");
            // Keep two wet zebra crossings unobscured by only painting beyond the Junction threshold.
            var stop=PassengerLane.Points[PassengerLane.Points.Length-1];
            var foot=DestinationFoot;
            Box("Golghar setback curb",routeArt,foot.x,.011f,foot.z,7.5f,.042f,3.75f,"concrete",false,false);
            foreach(int meter in new[]{31,48,67,86,104,127}){
                var point=PassengerLane.Sample(meter/PassengerLane.Length,out float ang);
                var cluster=Group("Frazer Road neighbourhood frontage",routeArt,LanePoint(point));
                cluster.rotation=Quaternion.Euler(0,ang,0);
                bool even=meter%2==0;float side=even?9.2f:-9.7f;
                Box("Shuttered masonry",cluster,0,2.65f,side,5.4f,5.3f,3.1f,even?"brick":"stucco",true);
                Box("Veranda slab",cluster,0,2.16f,side-Mathf.Sign(side)*1.8f,5.6f,.16f,.96f,"concrete");
                for(int k=-1;k<=1;k++) Box("Cool upper windows",cluster,k*1.45f,3.8f,side-Mathf.Sign(side)*1.56f,.87f,1.11f,.09f,"glass");
            }
            var landmark=Group("Golghar - original exterior silhouette",routeArt,new Vector3(stop.X+10.5f,0,stop.Z-12.5f));
            var v=new List<Vector3>();var tri=new List<int>();
            const int radial=36, rings=12; const float radius=6f, tall=8.6f;
            for(int ring=0;ring<=rings;ring++){
                float a=(Mathf.PI*.5f)*(ring/(float)rings); float r=Mathf.Max(.14f,Mathf.Cos(a)*radius), y=.20f+Mathf.Sin(a)*tall;
                for(int k=0;k<radial;k++){float h=Mathf.PI*2*k/radial;v.Add(new Vector3(r*Mathf.Cos(h),y,r*Mathf.Sin(h)));}
            }
            for(int y=0;y<rings;y++) for(int k=0;k<radial;k++){int a=y*radial+k,b=y*radial+(k+1)%radial;tri.AddRange(new[]{a,a+radial,b,b,a+radial,b+radial});}
            CityMesh("Ochre limewashed granary dome",v,tri,landmark,"stucco");
            Mesh("Crown",PrimitiveType.Cylinder,landmark,new Vector3(0,8.84f,0),new Vector3(.54f,.08f,.54f),"cream");
            // Two helical ribbons visually suggest the exterior stairs; not an accessible staircase.
            for(int branch=0;branch<2;branch++){
                v.Clear();tri.Clear();
                for(int k=0;k<=48;k++){
                    float t=k/48f, a=t*1.355f, y=.25f+Mathf.Sin(a)*tall, r=Mathf.Cos(a)*radius+.045f, h=t*3.9f+branch*Mathf.PI+.65f;
                    Vector3 d=new Vector3(Mathf.Cos(h),0,Mathf.Sin(h));
                    v.Add(d*r+Vector3.up*y);v.Add(d*(r+.54f)+Vector3.up*y);v.Add(d*(r+.54f)+Vector3.up*(y+.27f));
                    if(k>0){int j=k*3;tri.AddRange(new[]{j-3,j,j-2,j-2,j,j+1,j-2,j+1,j-1,j-1,j+1,j+2,j-2,j,j-3,j+1,j,j-2,j-1,j+1,j-2,j+2,j+1,j-1});}
                }
                CityMesh("Granary stair parapet "+branch,v,tri,landmark,"cream");
            }
            // Collision volume is separate from the ornamental mesh; exterior/view only.
            var barrier=landmark.gameObject.AddComponent<CapsuleCollider>();barrier.radius=5.7f;barrier.height=11.4f;barrier.center=new Vector3(0,.3f,0);landmark.gameObject.layer=8;
            Box("Auto stop sign",routeArt,foot.x+1.6f,1.67f,foot.z-1.1f,2.9f,.52f,.12f,"board");
            Label("GOLGHAR  /  AUTO STOP",routeArt,new Vector3(foot.x+1.6f,1.67f,foot.z-1.17f),new Color(1,.95f,.77f),.079f);
        }
    }
}

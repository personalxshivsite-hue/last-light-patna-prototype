using System;
using UnityEngine;
using UnityEditor;
namespace LastLight.Editor {
    public static class PassengerSceneCheck {
        // Uses the real native scene and physics, not mocks; does not touch the player's money or checkpoint.
        [MenuItem("Last Light/Verify passenger corridor while playing",false,11)]
        public static void VerifyGeometry() {
            if(!Application.isPlaying || UnityEngine.Object.FindAnyObjectByType<StationPrototype>()==null)
                throw new InvalidOperationException("Open the Patna scene, press Play, then run the corridor check.");
            Physics.SyncTransforms();var mask=1<<8;
            var center=new Vector3();var half=new Vector3(1.44f,.78f,.68f);
            for(int i=0;i<=1600;i++){
                var point=PassengerLane.Sample(i/1600f,out float heading);
                center.Set(point.X,1.02f,point.Z);
                if(Physics.CheckBox(center,half,Quaternion.Euler(0,heading,0),mask,QueryTriggerInteraction.Ignore))
                    throw new InvalidOperationException("Obstructed physical vehicle corridor at "+point.X+", "+point.Z);
                if(!Physics.Raycast(center,Vector3.down,1.15f,mask,QueryTriggerInteraction.Ignore))
                    throw new InvalidOperationException("Missing road at "+center);
            }
            var safe=new Vector3(PassengerLane.Exit.X,.09f,PassengerLane.Exit.Z);
            if(Physics.CheckCapsule(safe+Vector3.up*.34f,safe+Vector3.up*1.47f,.22f,mask,QueryTriggerInteraction.Ignore))throw new InvalidOperationException("Passenger foot exit blocked");
            if(!Physics.Raycast(safe+Vector3.up*.5f,Vector3.down,1f,mask,QueryTriggerInteraction.Ignore))throw new InvalidOperationException("Missing foot exit floor");
            Debug.Log("Actual native route: 1601 oriented vehicle clearance checks + ground and curb checks passed.");
        }
    }
}

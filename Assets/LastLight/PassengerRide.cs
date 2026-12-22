using UnityEngine;
namespace LastLight {
    public sealed partial class StationPrototype {
        private const string RideKey="LastLight.Unity.NativeLab.JunctionGolghar.v1";
        private PassengerTrip trip = new PassengerTrip();
        private bool cancelBooking, boarding, exiting, saveFault;
        private float transfer, saveIn;
        private Vector3 transferFrom;
        private float transferDistance;
        private Vector3 AutoSeat => auto.TransformPoint(new Vector3(-.87f,.48f,-.10f));
        private Quaternion PassengerFacing => auto.rotation * Quaternion.Euler(0,90,0);
        private Vector3 DestinationFoot => new Vector3(PassengerLane.Exit.X,.09f,PassengerLane.Exit.Z);
        private Vector3 LanePoint(PassengerLane.Point p) => new Vector3(p.X,.03f,p.Z);
        private void RememberRide(){
            if(!autoMode||trip.Phase==PassengerTrip.State.Walking) return;
            try {PlayerPrefs.SetString(RideKey,trip.Pack(runTime)); PlayerPrefs.Save(); saveFault=false;}
            catch(PlayerPrefsException){saveFault=true;}
            saveIn=1f;
        }
        private void ForgetRide(){
            try {PlayerPrefs.DeleteKey(RideKey);PlayerPrefs.Save();} catch(PlayerPrefsException){saveFault=true;}
        }
        private void RecoverRide(){
            if(!PassengerTrip.TryRestore(PlayerPrefs.GetString(RideKey,""),out PassengerTrip saved,out float t)) return;
            autoMode=true; started=true;runTime=previousTime=t;trip=saved;crossed=2;
            seated=trip.Phase==PassengerTrip.State.Seated||trip.Phase==PassengerTrip.State.AtCurb;
            UpdateCoach();UpdateAuto();
            SetHero(seated? AutoSeat : trip.Phase==PassengerTrip.State.Paid ? DestinationFoot : new Vector3(0,.06f,5.15f), seated?PassengerFacing:Quaternion.identity);
            completed=t>=RideSchedule.Finish; hint="Restored the same ride and wallet.";resetHint=2.6f;MoveCamera(1f);
        }
        private void AutoAction(float toward){
            resetHint=2.6f;
            if(boarding||exiting)return;
            if(seated){
                if(trip.Phase==PassengerTrip.State.AtCurb){
                    // Validate the whole capsule against solid level obstacles, not the ground below it.
                    Vector3 foot=DestinationFoot;
                    if(Physics.CheckCapsule(foot+Vector3.up*.34f,foot+Vector3.up*1.47f,.22f,1<<8,QueryTriggerInteraction.Ignore)){
                        hint="Exit is blocked. Remain seated; the fare is still held.";return;
                    }
                    transfer=0;exiting=true;transferFrom=hero.position;hint="Stepping onto the Golghar curb.";return;
                }
                window=!window;return;
            }
            if(toward>1.6f){hint="Walk to the marked auto stand, or follow the free path.";return;}
            if(trip.Phase==PassengerTrip.State.Walking && runTime<RideSchedule.AutoDeparture && trip.Book(true,52)){
                hint="Golghar booked free. Board the stopped auto for Rs 52.";RememberRide();return;
            }
            if(trip.Phase==PassengerTrip.State.Booked && RideSchedule.CanBoardAuto(runTime,toward) && runTime< RideSchedule.AutoDeparture-.51f){
                transferFrom=hero.position;transferDistance=toward;transfer=0;boarding=true;capsule.enabled=false;hint="Taking the rear bench.";return;
            }
            hint=runTime<RideSchedule.AutoArrival?"Wait at the curb for your driver.":"This auto has departed. Walking is free.";
        }
        // Return true only when avatar placement has been consumed for this frame.
        private bool AdvanceTransfer(float dt){
            if(!boarding&&!exiting)return false;
            transfer=Mathf.Min(1f,transfer+dt/.48f);
            float a=Mathf.SmoothStep(0,1,transfer);
            Vector3 to=boarding?AutoSeat:DestinationFoot;
            hero.SetPositionAndRotation(Vector3.Lerp(transferFrom,to,a)+Vector3.up*(.075f*Mathf.Sin(a*Mathf.PI)),PassengerFacing);
            AnimateHero(dt,boarding? a>.45f : a<.55f);
            if(transfer<1)return true;
            if(boarding){
                boarding=false;
                if(trip.Board(runTime,transferDistance,Vector3.Distance(hero.position,AutoSeat)<.10f)){
                    seated=true;window=true;elapsedAtBoard=runTime;velocity=Vector3.zero;fall=0;Chime(1.23f);RememberRide();
                } else {SetHero(transferFrom,PassengerFacing);hint="Service left before boarding. No fare taken.";}
            } else {
                exiting=false;
                if(trip.Alight(Vector3.Distance(hero.position,DestinationFoot)<.10f)){
                    seated=window=false;SetHero(DestinationFoot,PassengerFacing);yaw=45;fall=0;pace=0;velocity=Vector3.zero;
                    hint="Golghar approach. Paid Rs 52 once; explore on foot.";resetHint=4f;Chime(1.25f);RememberRide();
                }
            }
            return true;
        }
        private void CheckRideClock(float dt){
            if(!autoMode)return;
            if(cancelBooking && !boarding && trip.CancelBooking()){ForgetRide();hint="Booking cancelled. No charge.";resetHint=2.3f;}
            cancelBooking=false;
            if(runTime>=RideSchedule.AutoDeparture && !boarding && trip.CancelBooking()) ForgetRide();
            if(runTime>=RideSchedule.AutoDropoff && seated && trip.Arrive(runTime,Vector3.Distance(auto.position,LanePoint(PassengerLane.Points[PassengerLane.Points.Length-1]))<.02f)) RememberRide();
            saveIn-=dt;
            if(saveIn<=0 && trip.Phase==PassengerTrip.State.Seated)RememberRide();
        }
    }
}

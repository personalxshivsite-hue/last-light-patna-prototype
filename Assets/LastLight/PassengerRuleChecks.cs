#if UNITY_EDITOR || LASTLIGHT_RULE_TESTS
using System;
namespace LastLight {
public static class PassengerRuleChecks {
 static int count;
 static void Check(bool b,string m){count++;if(!b)throw new Exception(m);}
 public static int Run(){ count=0;
    var p=new PassengerTrip();
    Check(!p.Book(false,52),"not at stop");Check(!p.Book(true,51),"bad fare");Check(p.Book(true,52),"reserve");Check(p.Cash==10000&&p.Held==0,"no booking debit");
    Check(!p.Book(true,52),"duplicate");Check(p.CancelBooking()&&p.Cash==10000,"free cancel");Check(!p.CancelBooking(),"cancel replay");
    Check(p.Book(true,52),"rebook");Check(!p.Board(14.99f,.4f,true),"moving approach");Check(!p.Board(21f,1.61f,true),"too far");
    Check(!p.Board(31f,.4f,true),"departing");Check(!p.Board(21f,1f,false),"physical seat must finish");Check(p.Board(21f,1.6f,true),"stationary and seated");
    Check(p.Cash==9948&&p.Held==52&&p.Receipt==0,"exact escrow");Check(!p.Board(21f,1f,true),"no double charge");Check(!p.CancelBooking(),"no booked refund once seated");
    Check(!p.Arrive(49.99f,true),"in transit");Check(!p.Arrive(51,false),"wrong world position");Check(!p.Alight(true),"no early fare");Check(PassengerTrip.TryRestore(p.Pack(43f),out var copy,out float t)&&t==43f&&copy.Held==52,"reload midroute");
    Check(copy.Arrive(50f,true),"arrive");Check(!copy.Alight(false),"must really step out");Check(copy.Alight(true),"exit");
    Check(copy.Cash==9948 && copy.Held==0 && copy.Receipt==52,"one fare");Check(!copy.Alight(true),"no duplicate settle");
    Check(PassengerTrip.TryRestore(copy.Pack(52f),out var paid,out t)&&paid.Receipt==52,"reload paid");
    foreach(string re in new[]{"","bad","junction-golghar:2|2|9948|40","junction-golghar:1|1|10000|48","junction-golghar:1|2|10000|40","junction-golghar:1|2|9948|10","junction-golghar:1|2|9948|55","junction-golghar:1|3|9948|24","junction-golghar:1|4|9948|NaN","junction-golghar:1|4|9948|Infinity","junction-golghar:1|4|9948|61","junction-golghar:1|5|9948|55"})
      Check(!PassengerTrip.TryRestore(re,out var ignored,out t),"reject corrupt or mismatched checkpoint: "+re);
    var first=PassengerLane.Sample(0,out float yaw);Check(first.X==0&&Math.Abs(first.Z-6.35f)<.001f&&Math.Abs(yaw)<.01f,"origin");
    var last=PassengerLane.Sample(1,out yaw);Check(Math.Abs(last.X-139.14f)<.005f&&Math.Abs(last.Z+26.52f)<.005f,"destination");Check(Math.Abs(last.Z-PassengerLane.Exit.Z-2.07f)<.005f,"step off on sidewalk");Check(PassengerLane.Length>156 && PassengerLane.Length<185,"metres");
    var a=first;double total=0;
    for(int i=1;i<=10000;i++){var b=PassengerLane.Sample(i/10000f,out yaw);float dx=b.X-a.X,dz=b.Z-a.Z;double d=Math.Sqrt(dx*dx+dz*dz);if(d>.020)throw new Exception("discontinuous lane");total+=d;a=b;}
    Check(Math.Abs(total-PassengerLane.Length)<.12,"10000-step continuous geometry");
    Check(RideSchedule.CanBoard(21f,1.5f)&&!RideSchedule.CanBoard(45f,1f),"train regression");
    return count;
 }
}
}
#endif

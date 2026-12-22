using System;
using System.Globalization;

namespace LastLight {
    // All amounts are fictional rupees inside this isolated one-minute sample.
    // One compact checkpoint contains both money and ride state (no second balance key).
    public sealed class PassengerTrip {
        public enum State { Walking, Booked, Seated, AtCurb, Paid }
        public const int Fare = 52, SampleWallet = 10000;
        public State Phase { get; private set; }
        public int Cash { get; private set; } = SampleWallet;
        public int Held => Phase == State.Seated || Phase == State.AtCurb ? Fare : 0;
        public int Receipt => Phase == State.Paid ? Fare : 0;
        public bool Book(bool atStand, int quote) {
            if (!atStand || Phase != State.Walking || quote != Fare || Cash < Fare) return false;
            Phase = State.Booked; return true;
        }
        public bool CancelBooking() {
            if (Phase != State.Booked) return false;
            Phase = State.Walking; return true;
        }
        public bool Board(float clock, float distance, bool poseReached) {
            if (Phase != State.Booked || !poseReached || Cash < Fare || !RideSchedule.CanBoardAuto(clock,distance)) return false;
            Cash -= Fare; Phase = State.Seated; return true;
        }
        public bool Arrive(float clock, bool stoppedAtEnd) {
            if (Phase != State.Seated || !stoppedAtEnd || !(clock >= RideSchedule.AutoDropoff)) return false;
            Phase = State.AtCurb; return true;
        }
        public bool Alight(bool standingAtExit) {
            if (Phase != State.AtCurb || !standingAtExit) return false;
            Phase = State.Paid; return true;
        }
        public string Pack(float clock) {
            return "junction-golghar:1|" + (int)Phase + "|" + Cash + "|" + clock.ToString("R", CultureInfo.InvariantCulture);
        }
        public static bool TryRestore(string blob, out PassengerTrip trip, out float clock) {
            trip = null; clock = 0f;
            if (string.IsNullOrEmpty(blob) || blob.Length > 128) return false;
            var p = blob.Split('|');
            if (p.Length != 4 || p[0] != "junction-golghar:1" ||
                !int.TryParse(p[1], NumberStyles.None, CultureInfo.InvariantCulture, out int state) ||
                state < 1 || state > 4 || !int.TryParse(p[2],NumberStyles.None,CultureInfo.InvariantCulture,out int cash) ||
                !float.TryParse(p[3],NumberStyles.Float,CultureInfo.InvariantCulture,out float t) ||
                float.IsNaN(t) || float.IsInfinity(t) || t < 0f || t > RideSchedule.Finish) return false;
            var phase = (State)state;
            if (cash != (phase == State.Booked ? SampleWallet : SampleWallet - Fare) ||
                (phase == State.Booked && t >= RideSchedule.AutoDeparture) ||
                (phase == State.Seated && (t < RideSchedule.AutoArrival || t >= RideSchedule.AutoDropoff)) ||
                ((phase == State.AtCurb || phase == State.Paid) && t < RideSchedule.AutoDropoff)) return false;
            trip = new PassengerTrip { Cash = cash, Phase = phase }; clock = t; return true;
        }
    }
}

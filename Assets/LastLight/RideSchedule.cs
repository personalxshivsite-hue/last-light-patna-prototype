using System;

namespace LastLight
{
    // Deterministic comparison fixture. No wall clock, input, renderer or Unity API.
    public static class RideSchedule
    {
        public const float Arrival = 18f, DoorOpen = 19f, DoorClose = 42f, Departure = 43f, Finish = 60f;
        public enum Phase { Approaching, Waiting, Boarding, Closing, Departing, Complete }

        public static Phase At(float seconds)
        {
            if (seconds < Arrival) return Phase.Approaching;
            if (seconds < DoorOpen) return Phase.Waiting;
            if (seconds < DoorClose) return Phase.Boarding;
            if (seconds < Departure) return Phase.Closing;
            return seconds < Finish ? Phase.Departing : Phase.Complete;
        }

        public static float CarX(float seconds)
        {
            if (seconds < Arrival) return -32f * (1f - Ease(seconds / Arrival));
            if (seconds < Departure) return 0f;
            return 33f * Ease((seconds - Departure) / (Finish - Departure));
        }

        public static float DoorFraction(float seconds)
        {
            if (seconds < DoorOpen || seconds >= DoorClose) return 0f;
            return Math.Min(Ease((seconds - DoorOpen) / .6f), Ease((DoorClose - seconds) / .65f));
        }

        public static bool CanBoard(float seconds, float distance) =>
            At(seconds) == Phase.Boarding && DoorFraction(seconds) >= .92f && distance >= 0f && distance <= 2f;

        public const float AutoArrival = 15f, AutoDeparture = 31f, AutoDropoff = 50f;
        public static float AutoX(float seconds) =>
            seconds < AutoArrival ? -12f * (1f - Ease((seconds - 3f) / (AutoArrival - 3f))) :
            seconds < AutoDeparture ? 0f : 16f * Ease((seconds - AutoDeparture) / (AutoDropoff - AutoDeparture));
        public static bool CanBoardAuto(float seconds, float distance) =>
            seconds >= AutoArrival && seconds < AutoDeparture && distance >= 0f && distance <= 1.6f;

        private static float Ease(float value)
        {
            float x = Math.Max(0f, Math.Min(1f, value));
            return x * x * (3f - 2f * x);
        }
    }
}

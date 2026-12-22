using System;
using LastLight;
public static class PassengerRules { public static void Main(){ int n=PassengerRuleChecks.Run(); Console.WriteLine(n+" passenger checks passed on actual C# rules. Authored route: "+PassengerLane.Length.ToString("F2")+" m. Not Unity Play Mode or Android."); } }

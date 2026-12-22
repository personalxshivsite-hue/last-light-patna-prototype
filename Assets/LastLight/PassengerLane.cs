using System;
namespace LastLight {
    // Rigid map translation/reflection from the 1.10.3 fictional authored lane; units are unchanged.
    // Heading along +X at origin. No real street data or Google Maps imagery.
    public static class PassengerLane {
        public struct Point { public readonly float X,Z; public Point(float x,float z){X=x;Z=z;} }
        public static readonly Point Exit = new Point(139.14f,-28.59f);
        public static readonly Point[] Points = { new Point(0.00f,6.35f),
            new Point(6.27f,6.35f),
            new Point(7.90f,6.24f),
            new Point(9.04f,5.89f),
            new Point(10.01f,5.14f),
            new Point(10.80f,4.16f),
            new Point(11.31f,2.98f),
            new Point(11.67f,0.74f),
            new Point(11.67f,-6.42f),
            new Point(11.74f,-8.90f),
            new Point(11.95f,-10.62f),
            new Point(12.62f,-11.75f),
            new Point(13.91f,-12.28f),
            new Point(15.31f,-12.50f),
            new Point(35.27f,-12.60f),
            new Point(75.62f,-12.60f),
            new Point(77.57f,-12.25f),
            new Point(79.37f,-11.43f),
            new Point(81.30f,-11.05f),
            new Point(90.15f,-11.05f),
            new Point(98.87f,-11.61f),
            new Point(105.17f,-12.26f),
            new Point(106.76f,-12.59f),
            new Point(107.80f,-13.08f),
            new Point(108.90f,-14.08f),
            new Point(109.35f,-15.39f),
            new Point(109.55f,-17.28f),
            new Point(109.55f,-22.06f),
            new Point(109.96f,-23.64f),
            new Point(110.84f,-25.03f),
            new Point(112.05f,-25.77f),
            new Point(114.47f,-26.12f),
            new Point(139.14f,-26.52f) };
        private static readonly float[] cumulative = Lengths();
        private static float[] Lengths(){var a=new float[Points.Length]; for(int i=1;i<a.Length;i++){float dx=Points[i].X-Points[i-1].X,dz=Points[i].Z-Points[i-1].Z;a[i]=a[i-1]+(float)Math.Sqrt(dx*dx+dz*dz);}return a;}
        public static float Length => cumulative[cumulative.Length-1];
        public static Point Sample(float progress,out float yaw){
            float d = Math.Max(0f,Math.Min(1f,progress))*Length;
            int k=1; while(k<Points.Length-1 && d>cumulative[k]) k++;
            var a=Points[k-1]; var b=Points[k];
            float f=(d-cumulative[k-1])/(cumulative[k]-cumulative[k-1]);
            yaw=-(float)(Math.Atan2(b.Z-a.Z,b.X-a.X)*180/Math.PI);
            return new Point(a.X+(b.X-a.X)*f,a.Z+(b.Z-a.Z)*f);
        }
    }
}

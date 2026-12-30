namespace SheepYeet.Architecture.Model
{
    public readonly struct TrajectoryPoint
    {
        public float X { get; }
        public float Y { get; }
        public float Z { get; }

        public TrajectoryPoint(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }
}

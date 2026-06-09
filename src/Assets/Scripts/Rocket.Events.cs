public partial class Rocket
{
    public readonly struct MoveStartEvt
    {
        public Quadrant From { get; }
        public Quadrant To { get; }

        public MoveStartEvt(Quadrant from, Quadrant to)
        {
            From = from;
            To = to;
        }
    }

    public readonly struct SetThrusterStrengthEvt
    {
        public float Strength { get; }

        public SetThrusterStrengthEvt(float strength)
        {
            Strength = strength;
        }
    }
}

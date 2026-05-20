namespace calculadora.UI
{
    public static class Timing
    {
        public static float SecondsToDelta(float seconds, float deltaTime)
        {
            return MathF.Min(MathF.Max(deltaTime / seconds, 0.0f), 1.0f);
        }
    }
}
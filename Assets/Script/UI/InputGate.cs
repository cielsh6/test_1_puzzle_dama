namespace MPG
{
    public static class InputGate
    {
        public static bool Locked { get; private set; }

        public static void Lock() => Locked = true;
        public static void Unlock() => Locked = false;
    }
}

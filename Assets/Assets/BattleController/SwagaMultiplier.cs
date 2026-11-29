internal static class SwagaMultiplier
{
    public static float Calculate(float swaga)
    {
        if (swaga < 50) return 0.6f;
        if (swaga < 100) return 0.8f;
        if (swaga < 150) return 1f;
        if (swaga < 200) return 0.2f;
        if (swaga < 250) return 1.4f;
        if (swaga < 300) return 1.6f;
        return 1.8f;
    }
}

internal static class RollScoreCalculator
{
    private const float BuffHealthPriority = 400f;
    private const float AttackHealthPriority = 150f;

    public static float CalculateTargetValue(CharacterBase target, bool isBuff)
    {
        if (target == null)
        {
            return 0f;
        }

        float priorityWeight = target.TargetPriorityWeight;
        if (isBuff)
        {
            priorityWeight = -priorityWeight;
        }

        if (target.start_hp <= 0)
        {
            return priorityWeight;
        }

        float missingHealthRatio = UnityEngine.Mathf.Clamp01(
            (float)(target.start_hp - target.cur_hp) / target.start_hp);
        float healthPriority = isBuff ? BuffHealthPriority : AttackHealthPriority;
        float priorityScale = UnityEngine.Mathf.Abs(priorityWeight) / CharacterBase.DefaultTargetPriorityWeight;
        float priorityDirection = UnityEngine.Mathf.Sign(priorityWeight);
        return priorityWeight + priorityDirection * missingHealthRatio * healthPriority * priorityScale;
    }
}
using System;

internal sealed class BattleEffectApplicationResult
{
    public BattleEffect Effect { get; }
    public bool WasStacked { get; }

    public BattleEffectApplicationResult(BattleEffect effect, bool wasStacked)
    {
        Effect = effect;
        WasStacked = wasStacked;
    }
}

internal static class BattleEffectApplicator
{
    public static BattleEffectApplicationResult Apply(
        Type effectType,
        int power,
        int duration,
        CharacterBase target,
        CharacterBase source,
        bool isTurnStart)
    {
        BattleEffect effect = BattleEffect.GetEffectInstance(effectType);
        effect.power = power;
        effect.duration = duration;
        effect.character = target;
        effect.source = source;
        effect.Init();

        bool wasStacked = false;
        for (int i = 0; i < target.effects.Count; i++)
        {
            if (target.effects[i].name == effect.name)
            {
                target.effects[i].duration += duration;
                target.effects[i].power += power;
                wasStacked = true;
            }
        }

        if (!wasStacked)
        {
            if (duration <= 0)
            {
                effect.duration = 1;
            }

            if (isTurnStart)
            {
                effect.duration++;
            }

            target.effects.Add(effect);
        }

        return new BattleEffectApplicationResult(effect, wasStacked);
    }
}

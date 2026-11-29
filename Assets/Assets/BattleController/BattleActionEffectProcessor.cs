internal static class BattleActionEffectProcessor
{
    public static void ProcessOnUseEffects(Roll roll, CharacterBase caster, CharacterBase target)
    {
        RollContext context = new RollContext();
        context.Attacker = caster;
        context.Defender = target;
        context.IsHit = false;
        context.IsMiss = false;
        context.IsCrit = false;
        context.InitialRoll = roll;

        foreach (SkillEffect effect in roll.effects)
        {
            if (effect.triggerType == TriggerType.OnUse)
            {
                effect.Execute(caster, target, context);
            }
        }
    }

    public static void ApplyPassivesToRoll(GridField field, GriddableObject obj, Roll roll)
    {
        CharacterBase character = obj.GetCharacter();
        if (character == null)
        {
            return;
        }
        if (roll == null)
        {
            return;
        }

        foreach (Passive passive in character.passives)
        {
            passive.OnRoll(field, roll);
        }
    }
}

using System.Collections.Generic;

internal static class SkillRollFactory
{
    public static List<Roll> CreateRolls(PlayerSkill template, CharacterBase caster)
    {
        if (template == null)
        {
            return new List<Roll>();
        }

        return CreateRuntimeSkill(template, caster).rolls;
    }

    public static Roll CreateRoll(Roll template, CharacterBase caster)
    {
        if (template == null)
        {
            return null;
        }

        Roll runtimeRoll = new Roll(template);
        runtimeRoll.IsScaling = template.IsScaling;
        runtimeRoll.DamagePositions = new List<(int, int)>(template.DamagePositions);

        if (template.skill != null)
        {
            runtimeRoll.skill = CreateRuntimeSkill(template.skill, caster);
        }

        return runtimeRoll;
    }

    private static PlayerSkill CreateRuntimeSkill(PlayerSkill template, CharacterBase caster)
    {
        PlayerSkill runtimeSkill = new PlayerSkill(template)
        {
            cur_use_count = template.cur_use_count,
            AttackPositions = new List<(int, int)>(template.AttackPositions),
            character = caster
        };

        for (int i = 0; i < runtimeSkill.rolls.Count; i++)
        {
            runtimeSkill.rolls[i].IsScaling = template.rolls[i].IsScaling;
            runtimeSkill.rolls[i].DamagePositions =
                new List<(int, int)>(template.rolls[i].DamagePositions);
        }

        runtimeSkill.Init();
        return runtimeSkill;
    }
}

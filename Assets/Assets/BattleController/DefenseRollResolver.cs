internal struct DefenseRollResolution
{
    public int AttackPower;
    public int DefensePower;
    public Damage Damage;
    public bool IsHit;
    public bool ShouldRemoveDefenseRoll;
}

internal static class DefenseRollResolver
{
    public static DefenseRollResolution Resolve(
        Roll attackRoll,
        Roll defenseRoll,
        CharacterBase attacker,
        CharacterBase target)
    {
        int attackPower = attackRoll.GetDamage();
        int defensePower = defenseRoll.maxRoll;
        Damage damage = new Damage(attackPower, attackRoll.element, attacker);
        damage.damage = target.GetRealDamage(damage);

        defenseRoll.maxRoll -= damage.damage;
        bool shouldRemoveDefenseRoll = defenseRoll.maxRoll <= 0;
        if (shouldRemoveDefenseRoll)
        {
            int remainingDamage = damage.damage - defensePower;
            attackRoll.maxRoll = remainingDamage;
            attackRoll.minRoll = remainingDamage;
        }

        return new DefenseRollResolution
        {
            AttackPower = attackPower,
            DefensePower = defensePower,
            Damage = damage,
            IsHit = shouldRemoveDefenseRoll,
            ShouldRemoveDefenseRoll = shouldRemoveDefenseRoll
        };
    }
}

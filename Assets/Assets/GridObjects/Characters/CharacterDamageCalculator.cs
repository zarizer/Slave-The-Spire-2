internal static class CharacterDamageCalculator
{
    public static int Calculate(Damage damage, CharacterBase target)
    {
        int result = damage.damage;
        CharacterBase source = damage.from;

        if (source != null)
        {
            result = (int)(result * (source.cur_dmg_k + ((float)(source.level - target.level) / 10)));
        }

        if (damage.element == Element.fire)
        {
            result = (int)(result * target.fire_k);
        }

        if (damage.element == Element.water)
        {
            result = (int)(result * target.water_k);
        }

        if (damage.element == Element.dendro)
        {
            result = (int)(result * target.dendro_k);
        }

        if (damage.element == Element.light)
        {
            result = (int)(result * target.light_k);
        }

        if (damage.element == Element.darkness)
        {
            result = (int)(result * target.darkness_k);
        }

        if (damage.element == Element.None)
        {
            result = (int)(result * target.none_k);
        }

        return result;
    }
}

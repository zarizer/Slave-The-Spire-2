class LevelId
{
    public bool correct;
    public int compaign;
    public int chapter;
    public int level;
    public int difficulty;
    public bool is_hard;

    public LevelId(int level_id)
    {
        correct = false;
        if (level_id >= 0 && level_id <= 5) correct = true;
        if (level_id / 10000000 == 52) correct = true;

        compaign = (level_id / 100000) % 100;
        chapter = (level_id / 1000) % 100;
        level = (level_id / 10) % 100;
        difficulty = level_id % 10;

        if (level >= 50) is_hard = true;
        else is_hard = false;
    }

    public LevelId()
    {
        correct = true;
        compaign = 0;
        chapter = 0;
        level = 0;
        difficulty = 0;
        is_hard = false;
    }

    public int GetLevelId()
    {
        return 52 * 10000000 + compaign * 100000 + chapter * 1000 + level * 10 + difficulty;
    }
}

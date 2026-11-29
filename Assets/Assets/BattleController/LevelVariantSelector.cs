using System.Collections.Generic;
using UnityEngine;

internal sealed class LevelVariantSelector
{
    private readonly List<LevelId> normalVariants = new List<LevelId>();
    private readonly List<LevelId> hardVariants = new List<LevelId>();

    public void SetVariants(IEnumerable<int> levelIds)
    {
        normalVariants.Clear();
        hardVariants.Clear();

        foreach (int levelId in levelIds)
        {
            var level = new LevelId(levelId);
            if (level.is_hard)
            {
                hardVariants.Add(level);
            }
            else
            {
                normalVariants.Add(level);
            }
        }
    }

    public bool TrySelect(int levelNumber, int difficulty, out int selectedLevelId)
    {
        selectedLevelId = -1;
        bool preferHard = Random.Range(0, levelNumber) > 3;
        List<LevelId> candidates = preferHard ? hardVariants : normalVariants;

        if (candidates.Count == 0)
        {
            candidates = preferHard ? normalVariants : hardVariants;
        }

        if (candidates.Count == 0)
        {
            return false;
        }

        LevelId selectedLevel = candidates[Random.Range(0, candidates.Count)];
        selectedLevel.difficulty = difficulty;
        selectedLevelId = selectedLevel.GetLevelId();
        return true;
    }
}

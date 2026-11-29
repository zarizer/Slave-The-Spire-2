using System.Collections.Generic;

internal static class RollDirectionSelector
{
    public static Direction SelectBestDirection(Dictionary<Direction, float> directionScores)
    {
        Direction bestDirection = Direction.none;
        float bestDirectionScore = float.MinValue;

        foreach (var directionScore in directionScores)
        {
            if (directionScore.Value > bestDirectionScore)
            {
                bestDirectionScore = directionScore.Value;
                bestDirection = directionScore.Key;
            }
        }

        return bestDirection;
    }
}

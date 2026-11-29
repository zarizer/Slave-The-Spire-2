using System;
using System.Collections.Generic;
using UnityEngine;

internal static class EnemyMovementPlanner
{
    public static GridCell SelectBestCell(
        GridCell startCell,
        List<GridCell> availableCells,
        Func<GridCell, float> attackScoreResolver,
        Func<GridCell, float> movementScoreResolver)
    {
        GridCell bestCell = startCell;
        float bestAttackScore = 0f;
        float bestMovementScore = movementScoreResolver(startCell);

        foreach (GridCell cell in availableCells)
        {
            float attackScore = attackScoreResolver(cell);
            float movementScore = movementScoreResolver(cell);

            if (attackScore > bestAttackScore ||
                (Mathf.Approximately(attackScore, bestAttackScore) && attackScore > 0f &&
                 IsBetterMovementCandidate(cell, movementScore, bestCell, bestMovementScore)))
            {
                bestCell = cell;
                bestAttackScore = attackScore;
                bestMovementScore = movementScore;
            }
            else if (bestAttackScore <= 0f && attackScore <= 0f &&
                     IsBetterMovementCandidate(cell, movementScore, bestCell, bestMovementScore))
            {
                bestCell = cell;
                bestMovementScore = movementScore;
            }
        }

        return bestCell;
    }

    private static bool IsBetterMovementCandidate(
        GridCell candidate,
        float candidateScore,
        GridCell currentBest,
        float currentBestScore)
    {
        if (!Mathf.Approximately(candidateScore, currentBestScore))
        {
            return candidateScore > currentBestScore;
        }

        return candidate.moves < currentBest.moves;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

internal static class EnemyTurnCoordinator
{
    public static IEnumerator MoveEnemies(BattleMain battleMain, GridField field, float rollSpeed)
    {
        field.CellsNullify();
        foreach (GridEnemy enemy in field.GridEnemies)
        {
            GridCell cell = field.EnemyFindBestCell(enemy);
            enemy.MoveToCell(cell);
            yield return new WaitForSeconds(1.5f * rollSpeed);
        }

        battleMain.StartCoroutine(battleMain.NextCycle());
    }

    public static IEnumerator UseEnemyRolls(
        BattleMain battleMain,
        GridField field,
        float rollSpeed,
        System.Action<GridEnemy> updateRolls)
    {
        for (int enemyIndex = 0; enemyIndex < field.GridEnemies.Count; enemyIndex++)
        {
            GridEnemy enemy = field.GridEnemies[enemyIndex];
            while (enemy.GetAtkRollCount() != 0)
            {
                Roll roll = enemy.GetFirstAtkRoll();
                Direction direction;
                GridCell targetCell = field.FindBestCellForRoll(roll, enemy, out direction);
                List<GridCell> targetableCells = field.GetTargetCellsForRollFromEnemy(roll, enemy);
                foreach (GridCell targetableCell in targetableCells)
                {
                    targetableCell.FlashColor(Color.yellow, 1f);
                }
                yield return new WaitForSeconds(2.1f * rollSpeed);

                List<GridCell> damageCells = field.GetDamageCellsFromTargetCell(targetCell, roll, direction);
                foreach (GridCell damageCell in damageCells)
                {
                    damageCell.FlashColor(Color.red, 1f);
                }
                yield return new WaitForSeconds(2.1f * rollSpeed);

                List<GriddableObject> targets = field.GetEnemyTargetsForRoll(roll, enemy, damageCells);
                yield return battleMain.StartCoroutine(battleMain.MakeFightEnemy(enemy, roll, targets));
                enemy.RemoveRoll(roll);
                updateRolls(enemy);
            }
        }

        battleMain.StartCoroutine(battleMain.NextCycle());
    }
}

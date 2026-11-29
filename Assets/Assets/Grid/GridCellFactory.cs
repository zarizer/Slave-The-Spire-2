using System.Collections.Generic;
using UnityEngine;

internal static class GridCellFactory
{
    public static List<List<GridCell>> Rebuild(
        List<List<GridCell>> currentCells,
        GameObject cellPrefab,
        Transform fieldTransform,
        int width,
        int height,
        GridField field,
        CameraController cameraController)
    {
        for (int x = currentCells.Count - 1; x >= 0; x--)
        {
            for (int y = currentCells[x].Count - 1; y >= 0; y--)
            {
                Object.DestroyImmediate(currentCells[x][y].gameObject);
            }
        }

        for (int childIndex = fieldTransform.childCount - 1; childIndex >= 0; childIndex--)
        {
            Object.DestroyImmediate(fieldTransform.GetChild(childIndex).gameObject);
        }

        List<List<GridCell>> cells = new List<List<GridCell>>();
        for (int x = 0; x < width; x++)
        {
            List<GridCell> row = new List<GridCell>();
            for (int y = 0; y < height; y++)
            {
                GameObject cellObject = Object.Instantiate(cellPrefab, fieldTransform);
                cellObject.transform.localPosition = new Vector3(x, 0.5f, y);
                cellObject.transform.localScale = Vector3.one;

                GridCell cell = cellObject.GetComponent<GridCell>();
                cell.x_ = x;
                cell.y_ = y;
                cell.field_ = field;
                row.Add(cell);
            }
            cells.Add(row);
        }

        cameraController.prev_cell = cells[width - 1][height - 1];
        return cells;
    }
}

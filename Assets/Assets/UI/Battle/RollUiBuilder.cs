using System;
using System.Collections.Generic;
using UnityEngine;

internal static class RollUiBuilder
{
    public static List<GameObject> Build(
        Transform container,
        GameObject rollPrefab,
        IEnumerable<Roll> rolls,
        Action<RollScript> configureRoll = null)
    {
        StaticFuncs.DestroyChildren(container);
        List<GameObject> rollObjects = new List<GameObject>();

        foreach (Roll roll in rolls)
        {
            GameObject rollObject = UnityEngine.Object.Instantiate(rollPrefab, container);
            rollObject.GetComponent<CanvasGroup>().alpha = 0f;

            RollScript rollScript = rollObject.GetComponent<RollScript>();
            configureRoll?.Invoke(rollScript);
            rollScript.ShowStats(roll);

            rollObject.transform.localScale = Vector3.one / 250;
            rollObject.transform.Rotate(Vector3.up, 180);
            rollObjects.Add(rollObject);
        }

        ArrangeRolls(rollObjects);
        return rollObjects;
    }

    private static void ArrangeRolls(List<GameObject> rollObjects)
    {
        for (int i = 0; i < rollObjects.Count; i++)
        {
            if (rollObjects.Count > 6)
            {
                rollObjects[i].transform.localPosition = new Vector3(
                    0.225f * ((float)-Math.Pow(-1f, i + 1)),
                    0.2f + 0.45f * (i / 2),
                    0);
            }
            else
            {
                rollObjects[i].transform.localPosition = new Vector3(0, 0.2f + 0.45f * i, 0);
            }
        }
    }
}

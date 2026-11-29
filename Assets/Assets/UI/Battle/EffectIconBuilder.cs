using System.Collections.Generic;
using UnityEngine;

internal static class EffectIconBuilder
{
    public static void Rebuild(
        Transform container,
        GameObject effectPrefab,
        IList<BattleEffect> effects)
    {
        StaticFuncs.DestroyChildren(container);

        for (int i = 0; i < effects.Count; i++)
        {
            EffectObject effectObject = UnityEngine.Object
                .Instantiate(effectPrefab, container)
                .GetComponent<EffectObject>();
            effectObject.effect = effects[i];
            effectObject.transform.localPosition = new Vector3(0, 0.4f + 0.3f * i, 0);
            effectObject.UpdateData();
        }
    }
}

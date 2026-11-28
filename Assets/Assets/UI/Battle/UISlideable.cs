using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UISlidable : MonoBehaviour
{
    [SerializeField] SlideSide side;
    public float distanse;
    public float time = 0.5f;
    public int offset = 0;
    Vector3 InitialPos;
    bool InAction = false;
    bool IsActivationAction = false;

    public void Awake()
    {
        InitialPos = transform.position;
    }

    public void OnEnable()
    {
        IsActivationAction = true;
        transform.position -= sides[side] * distanse;
        Activate();
    }

    public void OnDisable()
    {
        InAction = true;
        IsActivationAction = false;
        Deactivate();
    }

    public void Activate()
    {
        LeanTween.move(gameObject, InitialPos, time + offset * 0.05f).setEase(LeanTweenType.easeOutCubic);
    }

    public void Deactivate()
    {
        transform.position = InitialPos;
    }


    enum SlideSide
    {
        Left, Right, Top, Bottom
    }

    Dictionary<SlideSide, Vector3> sides = new Dictionary<SlideSide, Vector3>
    {
        { SlideSide.Left, Vector3.left },
        { SlideSide.Right, Vector3.right },
        { SlideSide.Top, Vector3.up },
        {SlideSide.Bottom, Vector3.down }
    };
}

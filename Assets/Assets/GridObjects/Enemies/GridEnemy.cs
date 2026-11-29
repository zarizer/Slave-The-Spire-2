using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class GridEnemy : GriddableObject
{

    public GameObject TexturePlane;
    public RawImage Texture;
    public UnityEngine.UI.Image hp_circle;
    public EnemyBase enemy_;
    public Transform EffectObject;
    public GameObject EffectPrefab;
    public int EnemyId_ = -1;
    void Awake()
    {
        enemy_ = GetEnemyByID(EnemyId_);
        player_ = false;
    }

    void Update()
    {
        LookAtCamera(TexturePlane);
        MoveToDestination();
        UpdateHealthBar(hp_circle, enemy_);
    }



    private void OnEnable()
    {
        GType_ = GriddableObjectType.Enemy;
    }



    public override void ReplaceObject(int id)
    {
        enemy_ = GetEnemyByID(id);
    }
    public EnemyBase GetEnemyByID(int id)
    {
        Type type = DataDicts.EnemyTypes[id];
        EnemyBase result = (EnemyBase)Activator.CreateInstance(type);
        result.Init();
        return result;
    }

    public bool CanMove()
    {
        if (enemy_.cur_moves > 0) return true;
        return false;
    }

    [ContextMenu("CreateSkills")]
    public void CreateSkills()
    {
        enemy_.CreateSkills(0);
    }

    [ContextMenu("UseFirstInQueueSkill")]
    public void UseNextSkill()
    {
        enemy_.CreateNextRolls();
    }

    public override List<GameObject> UpdateRollsUI(float start_alpha = 1f)
    {
        return RollUiBuilder.Build(RollsUI, RollUIPrefab, enemy_.CurrentRolls);
    }

    public override Roll GetFirstRoll(bool targetable = true)
    {
        if (enemy_.CurrentRolls.Count == 0) { return null; }
        if (targetable)
        {
            for (int i = 0; i < enemy_.CurrentRolls.Count; i++) 
            { 
                if (enemy_.CurrentRolls[i].targetable) { return enemy_.CurrentRolls[i]; }
            }

        }
        
        return enemy_.CurrentRolls[0];
    }

    public override void RemoveFirstRoll(float offset = 0f, bool targetable = true) {
        if (enemy_.CurrentRolls.Count == 0) { return; }
        if (targetable)
        {
            for (int i = 0; i < enemy_.CurrentRolls.Count; i++)
            {
                if (enemy_.CurrentRolls[i].targetable) { enemy_.CurrentRolls.RemoveAt(i); return; }
            }

        }
        enemy_.CurrentRolls.RemoveAt(0);
    }

    public EnemyBase GetEnemyBase() { return enemy_; }

    public override void GetDamage(Damage damage) 
    {
        enemy_.GetDamage(damage, out bool is_kill);
        if (damage.damage > 0)
        {
            BattleMain.GainSwaga(4); ;
            if (damage.element == Element.None && GetCharacter().none_k > 1f) { BattleMain.GainSwaga(1); }
            if (damage.element == Element.fire && GetCharacter().fire_k > 1f) { BattleMain.GainSwaga(1); ; }
            if (damage.element == Element.water && GetCharacter().water_k > 1f) { BattleMain.GainSwaga(1); }
            if (damage.element == Element.dendro && GetCharacter().dendro_k > 1f) { BattleMain.GainSwaga(1); }
            if (damage.element == Element.light && GetCharacter().light_k > 1f) { BattleMain.GainSwaga(1); }
            if (damage.element == Element.darkness && GetCharacter().darkness_k > 1f) { BattleMain.GainSwaga(1); }
            
        }
    }

    public void RemoveRoll(Roll roll) 
    { 
        enemy_.CurrentRolls.Remove(roll);
    }

    public Roll GetFirstAtkRoll()
    {
        foreach (var roll in enemy_.CurrentRolls) 
        {
            if (roll.rollType == RollType.Atk) { return roll; }
        }
        return null;
    }

    public int GetAtkRollCount()
    {
        int count = 0;
        foreach (var roll in enemy_.CurrentRolls)
        {
            if (roll.rollType == RollType.Atk) { count++; }
        }
        return count;
    }

    public override int GetLevel()
    {
        return enemy_.level;
    }

    public override CharacterBase GetCharacter() { return enemy_; }

    public void UpdateEffectIcons()
    {
        EffectIconBuilder.Rebuild(EffectObject, EffectPrefab, enemy_.effects);
    }

    public override void ChangeCharacterBase(int id)
    {
        base.ChangeCharacterBase(id);
        int level = enemy_.level;
        int hp = enemy_.hp;
        int energy = enemy_.energy;
        enemy_ = GetEnemyByID(id);
        enemy_.level = level;
        enemy_.CreateStatsAccourdingToLevel();
        enemy_.hp = hp;
        enemy_.energy = energy;
    }
}

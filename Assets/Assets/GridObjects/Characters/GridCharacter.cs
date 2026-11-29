using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEngine.EventSystems.EventTrigger;

public class GridCharacter : GriddableObject
{


    public GameObject TexturePlane;
    public RawImage Texture;
    public UnityEngine.UI.Image hp_circle;
    public CharacterBase character_;
    public int CharacterId_ = 0;
    public Transform EffectObject;
    public GameObject EffectPrefab;
   

    public List<Roll> CurrentSkillRolls = new List<Roll>();
    public List<Roll> DefenceRolls = new List<Roll>();
    public List<Roll> AttackRolls = new List<Roll>();

    void Start()
    {
        //character_ = GetCharacterByID(CharacterId_);
        player_ = true;
    }

    void Update()
    {
        LookAtCamera(TexturePlane);
        MoveToDestination();
        UpdateHealthBar(hp_circle, character_);
    }



    private void OnEnable()
    {
        GType_ = GriddableObjectType.Character;
    }



    public Roll GetfirstAttackRoll()
    {
        foreach (Roll roll in character_.CurrentRolls) 
        {
            if (roll.rollType == RollType.Atk)
            {
                return roll;
            }
        }
        return null;
    }


    public override void ReplaceObject(int id)
    {
        character_ = GetCharacterByID(id);
        

    }
    public static CharacterBase GetCharacterByID(int id, CharacterBase parent = null)
    {
        Type type = DataDicts.CharacterTypes[id];
        CharacterBase result = (CharacterBase)Activator.CreateInstance(type);
        
        result.Init();
        if (parent != null) { result.is_custom_secondary_stats = true; parent.WriteSecondaryData(result); }
        result.InitCurStats();
        result.InitSkills();
        return result;
    }

    public bool CanMove()
    {
        if (character_.cur_moves>0) return true;
        return false;
    }

    public void MakeCurrentRolls(int skill_num)
    {
        PlayerSkill cur_skill = null;
        if (skill_num == 1) cur_skill = character_.Skill1;
        if (skill_num == 2) cur_skill = character_.Skill2;
        if (skill_num == 3) cur_skill = character_.Skill3;
        if (skill_num == 4) cur_skill = character_.Skill4;

        if (CheckSkillResourses(cur_skill))
        {
            CurrentSkillRolls = cur_skill.GetRolls();
            CreateCurrentRollsUI(CurrentSkillRolls);
        }
    }

    public List<Roll> GetCurrentRolls(int skill_num)
    {
        List<Roll> res = new List<Roll>();
        PlayerSkill cur_skill = null;
        if (skill_num == 1) cur_skill = character_.Skill1;
        if (skill_num == 2) cur_skill = character_.Skill2;
        if (skill_num == 3) cur_skill = character_.Skill3;
        if (skill_num == 4) cur_skill = character_.Skill4;

        if (CheckSkillResourses(cur_skill))
        {
            res.AddRange((new PlayerSkill(cur_skill).rolls));
        }
        return res;
    }



    public void CreateCurrentRollsUI(List<Roll> rolls)
    {
        character_.CurrentRolls.AddRange(rolls);
        UpdateRollsUI(1f);
    }

    bool CheckSkillResourses(PlayerSkill skill)
    {
        if (skill.CheckSkillResourses() && skill.CheckSkillRestrictions()) return true;
        return false;
    }

    public override Roll GetFirstRoll(bool targetable = true) 
    { 
        if (DefenceRolls.Count == 0) return null;
        return DefenceRolls[0];
    }

    public override void RemoveFirstRoll(float offset = 0f, bool targetable = true) { DefenceRolls.RemoveAt(0); }

    public override void GetDamage(Damage damage)
    {
        character_.GetDamage(damage, out bool is_kill);
        if (damage.damage > 0)
        {
            BattleMain.GainSwaga(8);
        }
    }

    public override int GetLevel()
    {
        return character_.level;
    }

    public override CharacterBase GetCharacter() { return character_; }

    [ContextMenu("test_effect")]
    public void TestEffect()
    {
        ApplyBattleEffect(DataDicts.EffectTypes[0], 10, 10, character_, character_);
    }
    public static void ApplyBattleEffect(Type effect_type, int power, int duration, CharacterBase target, CharacterBase source, bool is_turn_start = false)
    {
        BattleEffectApplicationResult result = BattleEffectApplicator.Apply(
            effect_type, power, duration, target, source, is_turn_start);

        if (target.object_ == null) return;
        TryUpdateEffectIcons(target.object_.GetComponent<GriddableObject>());
        result.Effect.OnApply(
            ResoursesDict.GetClass<CameraController>().field_,
            result.Effect,
            power,
            duration,
            result.WasStacked);
    }

    public static void TryUpdateEffectIcons(GriddableObject obj)
    {
        if (obj.GType_ == GriddableObjectType.Character)
        {
            obj.GetComponent<GridCharacter>().UpdateEffectIcons();
        }
        if (obj.GType_ == GriddableObjectType.Enemy)
        {
            obj.GetComponent<GridEnemy>().UpdateEffectIcons();
        }
    }
    public void UpdateEffectIcons()
    {
        EffectIconBuilder.Rebuild(EffectObject, EffectPrefab, character_.effects);
    }

    public override List<GameObject> UpdateRollsUI(float start_alpha = 1f)
    {
        return RollUiBuilder.Build(
            RollsUI,
            RollUIPrefab,
            character_.CurrentRolls,
            rollScript => rollScript.Fade(1f, 0.75f, 0.1f, true));
    }

    public override void ChangeCharacterBase(int id)
    {
        base.ChangeCharacterBase(id);
        int level = character_.level;
        int hp = character_.hp;
        int energy = character_.energy;
        character_ = GridCharacter.GetCharacterByID(id);
        character_.level = level;
        character_.CreateStatsAccourdingToLevel();
        character_.hp = hp;
        character_.energy = energy;
    }
}




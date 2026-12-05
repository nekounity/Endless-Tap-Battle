using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 装備アイテムのカテゴリ定義
/// </summary>
public enum EquipmentCategory
{
    Weapon,
    Head,
    Body,
    hand,
    Accessories
}

/// <summary>
/// 装備アイテムのサブスキル効果でステータスを上げるカテゴリー
/// </summary>
public enum SubStatusUpCategory
{
    SubAttackUp,
    SubDefenseUp,
    SubMaxHpUp
}

/// <summary>
/// 装備アイテムのマスターデータを管理するScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "equipment000", menuName = "Status/EquipmentData")]
public class EquipmentStatusData : ScriptableObject
{
    [Header("カテゴリ設定")]
    public List<EquipmentCategory> equipmentType = new List<EquipmentCategory>();
    public List<SubStatusUpCategory> subStatusUpType = new List<SubStatusUpCategory>();

    [Header("基本設定")]
    public string equipmentName;
    public int rank = 1;
    public int rankMax = 3;
    public Sprite equipmentImage; 

    [Header("装備固有のステータス初期値")]
    public int weaponAttack;
    public int headDefense;
    public int bodyDefense;
    public int handDefense;
    public int CriticalHitRate;
    public int CriticalDamage;

    [Header("サブスキルのステータス初期値")]
    public int subStatusMaxHp;
    public int subStatusAttack;
    public int subStatusDefense;

    [Header("装備の強化値")]
    public int statusUpPerLevel;     // 1レベルごとに上昇するステータス
    public int baseUpgradeCost;      // 初期強化コスト（ゴールドなど）
    public int costPerLevel;         // レベルごとに増える強化コスト
}
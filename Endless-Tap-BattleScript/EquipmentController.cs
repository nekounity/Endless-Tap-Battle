using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class EquipmentController
{
    [Header("装備データ")]
    public EquipmentStatusData equipmentStatusData;

    // 装備データから読み込んだ値やランク倍率など

    public int currentRank;                // 現在のランク（1〜3）
    public string currentName;             // 現在の名前
    public Sprite currentImage;            // 現在の画像

    public int currentWeaponAttack;        // 現在の武器攻撃力
    public int currentHeadDefense;         // 現在の頭防具の防御力
    public int currentBodyDefense;         // 現在の体防具の防御力
    public int currentHandDefense;         // 現在の脚防具の防御力

    public int currentMaxHp;               // 現在の最大HP
    public int currentAttack;              // 現在の基礎攻撃力
    public int currentDefense;             // 現在の基礎防御力

    public int currentCriticalHitRate;     // 現在のクリティカル発生率
    public int currentCriticalDamage;      // 現在のクリティカルダメージ倍率

    public int currentLevel = 1;           // 現在のレベル
    public int currentMaxLevel = 99;       // 現在の最大レベル

    // 次の強化に必要なコストを計算して返す
    public int nextUpgradeCost => equipmentStatusData.baseUpgradeCost + (equipmentStatusData.costPerLevel * (currentLevel - 1));

    // 最大レベルに達しているか
    public bool isMaxLevel => currentLevel >= currentMaxLevel;

    /// <summary>
    /// 呼ばれたら装備データを貰う&&生まれた時の初期処理
    /// </summary>
    /// <param name="data"></param>
    public EquipmentController(EquipmentStatusData data)
    {
        // 引数からデータを読み込む
        equipmentStatusData = data;

        // 装備データからランクを読み込み、ステータス倍率を適用
        currentRank = equipmentStatusData.rank;

        // 現在のLvに応じでステータスを更新する
        if (!isMaxLevel) EquipmentLvUp();

        // データから画像を読み込む
        currentImage = equipmentStatusData.equipmentImage;

        // データから名前を読み込む
        currentName = equipmentStatusData.equipmentName;
    }

    /// <summary>
    /// Lvに応じて現在の能力を計算して返す&&ランクに応じて、すべてのステータスに倍率を適用する
    /// </summary>
    public void EquipmentLvUp()
    {
        // 倍率の初期値
        float totalRate = 1f;

        // エラー防止用
        if (currentRank < 1) totalRate = 1f;

        // ランクに応じた倍率を決定
        totalRate = 1f + (currentRank - 1) * 0.5f;

        // 装備カテゴリに応じたステータスの割り当て
        foreach (EquipmentCategory equipmentcategory in equipmentStatusData.equipmentType)
        {
            switch (equipmentcategory)
            {
                case EquipmentCategory.Weapon:
                    currentWeaponAttack = Mathf.RoundToInt((equipmentStatusData.weaponAttack + (equipmentStatusData.statusUpPerLevel * (currentLevel - 1))) * totalRate);
                    break;

                case EquipmentCategory.Head:
                    currentHeadDefense = Mathf.RoundToInt((equipmentStatusData.headDefense + (equipmentStatusData.statusUpPerLevel * (currentLevel - 1))) * totalRate);
                    break;

                case EquipmentCategory.Body:
                    currentBodyDefense = Mathf.RoundToInt((equipmentStatusData.bodyDefense + (equipmentStatusData.statusUpPerLevel * (currentLevel - 1))) * totalRate);
                    break;

                case EquipmentCategory.hand:
                    currentHandDefense = Mathf.RoundToInt((equipmentStatusData.handDefense + (equipmentStatusData.statusUpPerLevel * (currentLevel - 1))) * totalRate);
                    break;

                case EquipmentCategory.Accessories:
                    currentCriticalHitRate = Mathf.Min(Mathf.RoundToInt((equipmentStatusData.CriticalHitRate + (equipmentStatusData.statusUpPerLevel * (currentLevel - 1))) * totalRate),100);
                    currentCriticalDamage = Mathf.RoundToInt((equipmentStatusData.CriticalDamage + (equipmentStatusData.statusUpPerLevel * (currentLevel - 1))) * totalRate);
                    break;
            }
        }

        // サブスキルに応じたステータスの割り当て
        foreach (SubStatusUpCategory attributecategory in equipmentStatusData.subStatusUpType)
        {
            switch (attributecategory)
            {
                case SubStatusUpCategory.SubAttackUp:
                    currentAttack = Mathf.RoundToInt((equipmentStatusData.subStatusAttack + (equipmentStatusData.statusUpPerLevel * (currentLevel - 1))) * totalRate);
                    break;

                case SubStatusUpCategory.SubMaxHpUp:
                    currentMaxHp = Mathf.RoundToInt((equipmentStatusData.subStatusMaxHp + (equipmentStatusData.statusUpPerLevel * (currentLevel - 1))) * totalRate);
                    break;

                case SubStatusUpCategory.SubDefenseUp:
                    currentDefense = Mathf.RoundToInt((equipmentStatusData.subStatusDefense + (equipmentStatusData.statusUpPerLevel * (currentLevel - 1))) * totalRate);
                    break;
            }
        }
    }

    /// <summary>
    /// Lvアップ(強化)したいときに呼ぶ
    /// </summary>
    public void LevelUp()
    {
        // lv+1&&更新用
        currentLevel++;
        EquipmentLvUp();
    }
}

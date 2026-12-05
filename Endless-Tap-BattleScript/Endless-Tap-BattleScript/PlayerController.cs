using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;
using DG.Tweening;
public class PlayerController : MonoBehaviour
{
    [Header("プレイヤーの初期ステータス")]
    [SerializeField] PlayerStatusData playerStatusData;

    [Header("プレイヤー装備")]
    public List<EquipmentController> equipments = new List<EquipmentController>();

    [Header("playerのウィンドウテキスト")]
    [SerializeField] TextMeshProUGUI playerText;

    [Tooltip("playerの体力が0になったら負け")]
    public event Action playerDied;

    [Header("アイテム保管庫")]
    public ItemStorage itemStorage;

    [Header("ダメージpanel")]
    [SerializeField] private Image damagePanel;

    // 1,000倍ごとの単位リスト
    private static readonly string[] suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    // 現在のステータス
    public int currentMaxHp;
    public int currentHp;
    public int currentAttack;
    public int currentDefense;
    public int currentCriticalHitRate;
    public int currentCriticalDamage;
    public double currentMoney;

    // 合計のステータス
    public int totalAttack;
    public int totalHp;
    public int totalDefense;
    public int currentlevel { get; private set; }
    public double currentNextLv { get; private set; }
    public double currentMaxNextLv { get; private set; }

    [Header("デバッグ用機能(AttackUP)")]
    public int debugAttack;
    private void Start()
    {
        // ゲーム開始時に、初期値データから値をコピーして初期化する
        currentHp = playerStatusData.playerHp;
        totalHp = currentHp;
        currentMaxHp = FinalMaxHp;
        currentAttack = playerStatusData.playerAttack;
        currentDefense = playerStatusData.playerDefense;
        currentCriticalHitRate = FinalCritical;
        currentCriticalDamage = FinalCriticalDamage;

        currentlevel = playerStatusData.playerLv;
        currentNextLv = 0;
        currentMaxNextLv = playerStatusData.playerNextLv;
        currentMoney = playerStatusData.playerMoney;

        Playerupdate(); // ステータスの更新
    }
    /// <summary>
    /// 装備攻撃合計ステータス処理
    /// </summary>
    public int FinalAtk
    {
        get
        {
            //+装備攻撃力
            float totalBonusAtk = 0;
            foreach (EquipmentController item in equipments)
            {
                totalBonusAtk += item.currentWeaponAttack + item.currentAttack;
            }
            // 基礎値 + 装備の合計値 を返す
            return Mathf.RoundToInt(currentAttack + totalBonusAtk　+ debugAttack);
        }

    }
    /// <summary>
    /// 装備クリティカル率合計ステータス処理
    /// </summary>
    public int FinalCritical
    {
        get
        {
            //+装備クリティカル率
            float totalBonusCriticalHitRate = 0;
            foreach(EquipmentController item in equipments)
            {
                // 100%以上にならないようにするbaseが+10だから90で止める
                totalBonusCriticalHitRate = Mathf.Min(totalBonusCriticalHitRate += item.currentCriticalHitRate,90);
            }
            return Mathf.RoundToInt(playerStatusData.playerCriticalHitRate + totalBonusCriticalHitRate);
        }
    }
    /// <summary>
    /// 装備クリティカルダメージ合計ステータス処理
    /// </summary>
    public int FinalCriticalDamage
    {
        get
        {
            //+装備クリティカルダメージ
            float totalBonusCriticalDamage = 0;
            foreach (EquipmentController item in equipments)
            {
                totalBonusCriticalDamage += item.currentCriticalDamage;
            }
            return Mathf.RoundToInt(playerStatusData.playerCriticalDamage + totalBonusCriticalDamage);
        }
    }
    /// <summary>
    /// 装備防御合計ステータス処理
    /// </summary>
    public int FinalDef
    {
        get
        {
            //+装備防御力
            float totalBonusDef = 0;
            foreach (EquipmentController item in equipments)
            {
                totalBonusDef += item.currentHeadDefense + item.currentBodyDefense + item.currentHandDefense + item.currentDefense;
            }
            return Mathf.RoundToInt(currentDefense + totalBonusDef);
        }
    }
    /// <summary>
    /// 装備体力合計ステータス処理
    /// </summary>
    public int FinalMaxHp
    {
        get
        {
            //+装備最大体力
            float totalBonuseMaxHp = 0;
            foreach (EquipmentController item in equipments)
            {
                totalBonuseMaxHp += item.currentMaxHp;
            }
            return Mathf.RoundToInt(currentHp + totalBonuseMaxHp);
        }
    }
    /// <summary>
    /// ステータスの更新
    /// </summary>
    public void Playerupdate()
    {
        // 最大体力の更新
        currentMaxHp = FinalMaxHp;
        // 最大攻撃力の更新
        totalAttack = FinalAtk;
        // 最大防御力の更新
        totalDefense = FinalDef;
        // 最大クリティカル率の更新
        currentCriticalHitRate = FinalCritical;
        // 最大クリティカルダメージの更新
        currentCriticalDamage = FinalCriticalDamage;
        // テキスト更新
        PlayerWindow(); 
    }
    /// <summary>
    /// 表示する数が増えすぎてる問題解決用
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static string Format (double value)
    {
        // 値が1000を超えていないならそのまま表示
        if(value<1000)
        {
            // FloorToIntだからdoubleをfloatにキャストして、切り捨てできるようにする 
            return Mathf.FloorToInt((float)value).ToString();
        }
        // 最初は0で固定
        int suffixesIndex = 0;
        // 値が1000以上かつ、決まってる配列から現在の数を比べて適した値を付ける
        while(value>=1000&&suffixesIndex<suffixes.Length-1)
        {
            // ここで割って、まだ割れるならwhileで繰り返して絞る
            value /= 1000;
            // 実行されたら配列の数の参照用を増やす
            suffixesIndex++;
        }
        // リターンで戻り値に入れて渡す
        return $"{value:F2}{suffixes[suffixesIndex]}";
    }
    /// <summary>
    /// 画面に表示するテキスト
    /// </summary>
    public void PlayerWindow()
    {
        playerText.text = $"Lv{currentlevel}\nExp:{Format(currentNextLv)}/{Format(currentMaxNextLv)}\nHP:{totalHp}/{Format(currentMaxHp)}\nAt:{Format(totalAttack)}\nDf:{Format(totalDefense)}\nCR:{currentCriticalHitRate}\nCD:{Format(currentCriticalDamage)}\nMy:{Format(currentMoney)}";
    }
    /// <summary>
    /// 攻撃された時の処理
    /// </summary>
    /// <param name="damage"></param>
    public void PlayerDamage(int damage)
    {
        // 最低ダメージを保障
        int totalDamage = Mathf.Max(1, damage - totalDefense);
        totalHp -= totalDamage;
        // 0以下にならないようにする
        totalHp = Mathf.Max(totalHp, 0); 
        // テキスト更新
        PlayerWindow();
        // ダメージを受けたら画面が一瞬赤くなる処理
        // 空のシーケンスを作成
        Sequence sequence = DOTween.Sequence();
        // 現在の画面から1秒かけて赤くする
        sequence.Append(damagePanel.DOFade(0.6f, 0.2f))
            .Append(damagePanel.rectTransform.DOShakeAnchorPos(0.6f, 100f, 100))
            .Append(damagePanel.DOFade(0f, 0.2f));
        // 体力が0になったら敗北
        if (totalHp == 0) 
        {
            // イベントを起動する
            playerDied?.Invoke();
            Debug.Log("負け");
        }
    }
    /// <summary>
    /// 回復した時の処理
    /// </summary>
    /// <param name="recoveryHp"></param>
    public void RecoveryHP(int recoveryHp)
    {
        int totalRecoveryHp = totalHp += recoveryHp;
        // 最大HP以上にならないようにする
        totalHp = Mathf.Min(totalRecoveryHp, currentMaxHp);
        // テキスト更新
        PlayerWindow();
    }

    /// <summary>
    /// 取得経験値&&取得金額処理
    /// </summary>
    /// <param name="exp"></param>
    /// <param name="money"></param>
    public void GetExpAndGetMoney(double exp,double money)
    {
        currentNextLv += exp;
        currentMoney += money;

        // エラー防止用、currentMaxNextLvが0以下の場合は処理を中断する
        if (currentMaxNextLv <= 0)
        {
            Debug.Log("currentMaxNextLvが0以下になっています！");
            return;
        }
        //取得経験値が次のLvに必要分を超えていたらその分を引いて計算する
        while (currentNextLv >= currentMaxNextLv)
        {
            currentNextLv -= currentMaxNextLv;
            LevelUp(); 
        }
        PlayerWindow();
    }

    /// <summary>
    /// レベルアップで最大値や攻撃力が変動する処理
    /// </summary>
    public void LevelUp()
    {
        // 1Lv上がる
        currentlevel++;
        // 回復ポーションを1個増やす
        itemStorage.recoveryCount++;
        // 回復ポーションの個数を更新
        itemStorage.recoveryText.text = $"回復30%\n×{itemStorage.recoveryCount}";
        // 初期値をベースに、レベルに応じた成長数値を加算する(Hpは8%)
        currentHp = Mathf.RoundToInt(playerStatusData.playerHp * (1.0f + (currentlevel * 0.08f)));
        // HP全回復
        totalHp = FinalMaxHp;
        // 初期値をベースに、レベルに応じた成長数値を加算する(Attackは5%)
        currentAttack = Mathf.RoundToInt(playerStatusData.playerAttack * (1.0f + (currentlevel * 0.05f)));
        // 初期値をベースに、レベルに応じた成長数値を加算する(Defenseは3%)
        currentDefense = Mathf.RoundToInt(playerStatusData.playerDefense * (1.0f + (currentlevel * 0.03f)));
        // レベル1の時は10、そこからレベルが1上がるごとに1.2倍していく(20%)
       currentMaxNextLv = Mathf.RoundToInt(10f * Mathf.Pow(1.2f, currentlevel - 1));
        // ステータス更新
        Playerupdate();
    }
}


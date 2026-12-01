using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ItemStorage : MonoBehaviour
{
    [Header("装備アイテム覧")]
    public List<EquipmentStatusData> equipmentStatusDataList = new List<EquipmentStatusData>();
    public List<EquipmentController> equipmentDataList = new List<EquipmentController>();

    [Header("アイテムボタンprefab")]
    public Button itemButtonPrefab;
    [Header("アイテムボタン生成場所")]
    public Transform itemButtonPlace;
    [Header("選択できるボタン")]
    public List<Button> choiceButtonList = new List<Button>();

    [Header("装備ボタンの順番 \n0武器.1頭,2体,3足,4アクセサリーで固定")]
    [Header("装備ボタン")]
    public List<Button> equipmentButtonList = new List<Button>();

    [Header("ゲームマネージャー")]
    [SerializeField] private GameManager gameManager;
    [Header("Player")]
    public PlayerController playerController;

    [Header("現在装備している装備アイテムデータ")]
    public EquipmentController currentEquipmentData;

    [Header("LvUpボタン用のText\n強化ボタンテキスト")]
    public TextMeshProUGUI strengthButtonText;

    [Header("回復ポーションText&&回数")]
    public TextMeshProUGUI recoveryText;
    public int recoveryCount;

    // Lvか上限の更新用イベント
    public event Action isLevelUp;

    private void Start()
    {
        // 初期化(回復)
        recoveryCount = 10;
        recoveryText.text = $"回復30%\n×{recoveryCount}";
    }

    /// <summary>
    /// アイテム生成処理
    /// </summary>
    /// <param name="statusData"></param>
    public void EquipmentItemGenerate(EquipmentStatusData statusData)　
    {
        // アイテムボタンprefabを生成
        Button itemDataprefab = Instantiate(itemButtonPrefab, itemButtonPlace);
        
        // アイテムボタンscriptを取得
        var itemButton = itemDataprefab.GetComponent<ItemButtonController>();

        // 仮想上に装備データを作る
        var equipmentData = new EquipmentController(statusData);

        // 装備アイテム覧に追加(オリジナルデータ)
        equipmentStatusDataList.Add(statusData);

        // 装備アイテム覧に追加(装備データにオリジナルデータを入れる用)
        equipmentDataList.Add(equipmentData);

        // 初期設定
        itemButton.itemStorage = this.GetComponent<ItemStorage>();
        itemButton.gameManager = gameManager;
        itemButton.playerController = playerController;
        itemButton.ItemButtonDisplayScreen(equipmentData);
    }

    /// <summary>
    /// すでに同じアイテムを持っているかチェックする
    /// </summary>
    public bool IsAlreadyOwned(EquipmentStatusData targetEquipment)
    {
        // 所持リストの中に、同じ名前のアイテムがあるか探す
        foreach (EquipmentStatusData owned in equipmentStatusDataList)
        {
            if (owned.equipmentName == targetEquipment.equipmentName)
            {
                return true; // 被っている
            }
        }
        return false; // 見つからなかった（新しい）
    }

    /// <summary>
    /// アイテムを選択する（インベントリからも装備欄からもこれを呼ぶ）
    /// </summary>
    /// <param name="item"></param>
    public void SelectItem(EquipmentController item)
    {
        if (item == null) 
        {
            Debug.Log("アイテムがない"); 
            return;
        }
        // アイテムを読み込む
        currentEquipmentData = item;
        // 対応した画面を表示する
        DisplaySelectionButton();
    }

    /// <summary>
    /// このボタンが押されたら対応した画面を表示する
    /// </summary>
    /// <param name="equipmentData"></param>
    public void DisplaySelectionButton()
    {
        // 押されたら強化panelを表示する(0番目が強化panel)
        gameManager.PushuOpenButton(0);

        // 全てに適応されてるからこっちで初期化
        for (int i = 0; i < gameManager.strengthButton.Count; i++)
        {
            // エラー防止用(登録する前に、このボタンに眠っている過去の登録をすべて消去する(呼ばれるたびに追加してしまうから))
            gameManager.strengthButton[i].onClick.RemoveAllListeners();
            switch (i)
            {
                case 0: // LvUp追加ボタン処理
                    gameManager.strengthButton[i].onClick.AddListener(PushEquipmentLvUpButton);
                    break;
                case 1: // 装備追加ボタン処理
                    gameManager.strengthButton[i].onClick.AddListener(PushEquipmentButton);
                    break;
                case 2: // 装備解除ボタン処理
                    gameManager.strengthButton[i].onClick.AddListener(PushEquipmentRemoveButton);
                    break;
                default: // エラー防止用
                    Debug.Log($"{i}番はクリックイベントに対応していない");
                    break;
            }
        }
        // 強化Textもここで初期化
        strengthButtonText.text = $"強化する：Lv+1\n消費：Mony-{PlayerController.Format(currentEquipmentData.nextUpgradeCost)}";
    }

    /// <summary>
    /// このボタンが押されたら装備アイテムのLvを上げる
    /// </summary>
    /// <param name="equipmentData"></param>
    public void PushEquipmentLvUpButton()
    {
        // 消費する分のゴールドがある&&playerのLvが装備レベルより高いならLvを上げる&&上限レベル以下なら
        if (currentEquipmentData.nextUpgradeCost <= playerController.currentMoney&&playerController.currentlevel>=currentEquipmentData.currentLevel&&currentEquipmentData.currentLevel<currentEquipmentData.currentMaxLevel)
        {
            // 消費処理
            playerController.currentMoney = playerController.currentMoney - currentEquipmentData.nextUpgradeCost;
            // 更新処理
            currentEquipmentData.LevelUp();
            LevelUpUpdate();
            playerController.Playerupdate();
            strengthButtonText.text = $"強化する：Lv+1\n消費：Mony-{PlayerController.Format(currentEquipmentData.nextUpgradeCost)}";
        }
        else if(currentEquipmentData.currentLevel == currentEquipmentData.currentMaxLevel)
        {
            strengthButtonText.text = "現在の装備のLvは上限です";
        }
        else if(playerController.currentlevel <= currentEquipmentData.currentLevel)
        {
            strengthButtonText.text = "PlayerのLvが足らない";
        }
        else
        {
            strengthButtonText.text = $"{PlayerController.Format(currentEquipmentData.nextUpgradeCost - playerController.currentMoney)}My足りない";
        }
           
    }
    /// <summary>
    /// このボタンが押されたらプレイヤーの装備に追加する処理
    /// </summary>
    /// <param name="equipmentData"></param>
    public void PushEquipmentButton()
    {
        // エラー防止用
        if (currentEquipmentData == null || currentEquipmentData.equipmentStatusData == null)
        {
            Debug.LogError("装備データもしくは中身のStatusDataがnull");
            return;
        }

        // Playerが装備しているListをeの箱で当てはめて総当りで比較
        int index = playerController.equipments.FindIndex(e =>
            e.equipmentStatusData.equipmentType[0] == currentEquipmentData.equipmentStatusData.equipmentType[0]);

        // 0で同じなら上書き
        if (index != -1) playerController.equipments[index] = currentEquipmentData;
        // 違うなら追加
        else playerController.equipments.Add(currentEquipmentData);

        // 自身のタイプを探す
        foreach (EquipmentCategory category in currentEquipmentData.equipmentStatusData.equipmentType)
        {
            // 列挙型を整数に変換
            int categoryIndex = (int)category;

            // リストの範囲内であれば、テキストと画像を反映
            if (categoryIndex >= 0 && categoryIndex < equipmentButtonList.Count)
            {
                // 自身のタイプと同じ装備ボタンを取得し、装備データを渡す
                EquipmentButtonController equipmentButton = equipmentButtonList[categoryIndex].GetComponent<EquipmentButtonController>();
                equipmentButton.EquippedDataButton(currentEquipmentData);
            }
        }
        // プレイヤーのステータスを更新
        playerController.Playerupdate();
    }
    /// <summary>
    /// このボタンが押されたらプレイヤーの装備を消す処理
    /// </summary>
    public void PushEquipmentRemoveButton()
    {
        // エラー防止用
        if (currentEquipmentData == null || currentEquipmentData.equipmentStatusData == null)
        {
            Debug.LogError("装備データもしくは中身のStatusDataがnull");
            return;
        }

        // Playerが装備しているListをeの箱で当てはめて総当りで比較。
        int index = playerController.equipments.FindIndex(e =>
            e.equipmentStatusData.equipmentType[0] == currentEquipmentData.equipmentStatusData.equipmentType[0]);

        // 装備していたら取り外す処理
        if (index != -1) playerController.equipments.RemoveAt(index);

        // 違うなら終わり
        else return;

        // 自身のタイプを探す
        foreach (EquipmentCategory category in currentEquipmentData.equipmentStatusData.equipmentType)
        {
            // 列挙型を整数に変換
            int categoryIndex = (int)category;

            // リストの範囲内であれば、テキストと画像を反映
            if (categoryIndex >= 0 && categoryIndex < equipmentButtonList.Count)
            {
                // 自身のタイプと同じ装備ボタンを取得し、装備データを消す
                EquipmentButtonController equipmentButton = equipmentButtonList[categoryIndex].GetComponent<EquipmentButtonController>();
                equipmentButton.ClearEquipmentData();
            }
        }
        playerController.Playerupdate();
    }
    /// <summary>
    /// Lvを更新したいとき||上限Lvが上がった時に呼ばれるイベント
    /// </summary>
    public void LevelUpUpdate() => isLevelUp?.Invoke();
    /// <summary>
    /// このボタンが押されたら回復する
    /// </summary>
    public void PushRecoveryButton()
    {
        // 回復ポーションがあるなら1個消費して30％回復するがHPが最大ならしない
        if(recoveryCount>0&&playerController.totalHp<playerController.currentMaxHp)
        {
            recoveryCount--;
            int recoveryHp = Mathf.RoundToInt(playerController.currentMaxHp / 3);
            playerController.RecoveryHP(recoveryHp);
            recoveryText.text = $"回復30%\n×{recoveryCount}";
        }
       
    }
}
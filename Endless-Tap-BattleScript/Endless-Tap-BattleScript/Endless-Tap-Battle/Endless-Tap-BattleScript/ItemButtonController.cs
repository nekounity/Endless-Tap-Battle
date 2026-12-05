using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Text;
public class ItemButtonController : MonoBehaviour
{
    [Header("アイテムボタンテキスト")]
    public TextMeshProUGUI itemButtonText;

    [Header("Player")]
    public PlayerController playerController;

    [Header("変更する自身の画像")]
    public Image changeImage;

    [Header("現在装備している装備アイテムデータ")]
    public EquipmentController currentEquipmentData;

    [Header("アイテム保管庫")]
    public ItemStorage itemStorage;

    [Header("ゲームマネージャー")]
    public GameManager gameManager;


    /// <summary>
    /// 生成された瞬間呼ばれる処理
    /// </summary>
    /// <param name="equipmentData"></param>
    public void ItemButtonDisplayScreen(EquipmentController _equipmentData)
    {
        // 装備アイテムデータを読み込む
        currentEquipmentData = _equipmentData;

        // もし、ガチャで上限レベルが上がったらテキストを更新できるようにイベント追加
        itemStorage.isLevelUp += DisplayButtonUpDate;

        // 表示するボタンを更新する
        DisplayButtonUpDate();

        // 装備データの画像に更新
        changeImage.sprite = currentEquipmentData.currentImage;

        // 自身のボタンを取得する
        Button myButton = this.gameObject.GetComponent<Button>();

        // 押されたらdataを渡す&&対応した画面を表示する
        myButton.onClick.AddListener(() => itemStorage.SelectItem(currentEquipmentData));
    }
    /// <summary>
    /// 表示するボタンの値を更新する
    /// </summary>
    /// <param name="equipmentData"></param>
    public void DisplayButtonUpDate()
    {
        // エラー防止用
        if (currentEquipmentData == null) return;

        // テキストを組み立て用
        StringBuilder sb = new StringBuilder();

        // 装備カテゴリーとサブによって表示される文字が変わる
        foreach (int equipmentKind in currentEquipmentData.equipmentStatusData.equipmentType)
        {
            switch (equipmentKind)
            {
                case 0:
                    sb.AppendLine($"{currentEquipmentData.currentName}☆{currentEquipmentData.currentRank}[Lv{currentEquipmentData.currentLevel}/{currentEquipmentData.currentMaxLevel}]\n攻撃力+{PlayerController.Format(currentEquipmentData.currentWeaponAttack)}");
                    break;
                case 1:
                    sb.AppendLine($"{currentEquipmentData.currentName}☆{currentEquipmentData.currentRank}[Lv{currentEquipmentData.currentLevel}/{currentEquipmentData.currentMaxLevel}]\n防御力+{PlayerController.Format(currentEquipmentData.currentHeadDefense)}");
                    break;
                case 2:
                    sb.AppendLine($"{currentEquipmentData.currentName}☆{currentEquipmentData.currentRank}[Lv{currentEquipmentData.currentLevel}/{currentEquipmentData.currentMaxLevel}]\n防御力+{PlayerController.Format(currentEquipmentData.currentBodyDefense)}");
                    break;
                case 3:
                    sb.AppendLine($"{currentEquipmentData.currentName}☆{currentEquipmentData.currentRank}[Lv{currentEquipmentData.currentLevel}/{currentEquipmentData.currentMaxLevel}]\n防御力+{PlayerController.Format(currentEquipmentData.currentHandDefense)}");
                    break;
                case 4:
                    sb.AppendLine($"{currentEquipmentData.currentName}☆{currentEquipmentData.currentRank}[Lv{currentEquipmentData.currentLevel}/{currentEquipmentData.currentMaxLevel}]\nCR+{currentEquipmentData.currentCriticalHitRate}%" +
                        $"\nCD+{PlayerController.Format(currentEquipmentData.currentCriticalDamage)}%");
                    break;
                default:
                    Debug.Log($"{equipmentKind}は対応していない");
                    break;
            }
        }
        foreach (int subKind in currentEquipmentData.equipmentStatusData.subStatusUpType)
        {
            switch (subKind)
            {
                case 0:
                    sb.AppendLine($"攻撃力+{PlayerController.Format(currentEquipmentData.currentAttack)}");
                    break;
                case 1:
                    sb.AppendLine($"防御力+{PlayerController.Format(currentEquipmentData.currentDefense)}");
                    break;
                case 2:
                    sb.AppendLine($"最大体力+{PlayerController.Format(currentEquipmentData.currentMaxHp)}");
                    break;
                default:
                    Debug.Log($"{subKind}は対応していない");
                    break;
            }
        }
        // テキストの最終処理
        itemButtonText.text = sb.ToString().TrimEnd();
    }   
}

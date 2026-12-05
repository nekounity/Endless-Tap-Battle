using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Text;

public class EquipmentButtonController : MonoBehaviour
{
    [Header("現在装備している装備アイテムデータ")]
    public EquipmentController currentEquipmentData;
    [Header("装備ボタンテキスト")]
    public TextMeshProUGUI equipmentButtonText;
    [Header("アイテム保管庫")]
    public ItemStorage itemStorage;
    [Header("変更する自身の画像")]
    public Image changeImage;
    [Header("デフォルト(コピー)画像")]
    private Sprite defaultSprite;
    [Header("自身のボタン")]
    [SerializeField] private Button myButton;


    private void Start()
    {
        // テキストの初期化
        equipmentButtonText.text = "装備なし";
        // 元の画像のバックアップ
        defaultSprite = changeImage.sprite;
        //イベント登録
        itemStorage.isLevelUp += DisplayButtonUpDate;
        // 自身のボタンを取得する
        myButton = this.gameObject.GetComponent<Button>();
    }
    /// <summary>
    /// 装備アイテムdetaを読み込む
    /// </summary>
    /// <param name="data"></param>
    public void EquippedDataButton(EquipmentController data)
    {
        // 装備アイテムdetaを読み込む
        currentEquipmentData = data;
        // 登録されたonClickデータを全て消去(繰り返し対策用)
        myButton.onClick.RemoveAllListeners();
        // 押されたらdataを渡す&&対応した画面を表示する
        myButton.onClick.AddListener(() => itemStorage.SelectItem(currentEquipmentData));

        // 装備データの画像に更新
        changeImage.sprite = currentEquipmentData.currentImage;

        // テキストの更新
        DisplayButtonUpDate();
    }
    /// <summary>
    /// 呼ばれたら表示するボタンの値を更新する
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
        equipmentButtonText.text = sb.ToString().TrimEnd();
    }

    /// <summary>
    /// 装備を外したときデータを消す用
    /// </summary>
    public void ClearEquipmentData()
    {
        currentEquipmentData = null;
        // テキストの初期化
        equipmentButtonText.text = "装備なし";
        // 元の画像のバックアップ
        changeImage.sprite = defaultSprite;
        // 登録されたonClickデータを全て消去
        myButton.onClick.RemoveAllListeners();
        // 新しくonClickデータを追加
        myButton.onClick.AddListener(() => itemStorage.SelectItem(itemStorage.currentEquipmentData));
    }
}



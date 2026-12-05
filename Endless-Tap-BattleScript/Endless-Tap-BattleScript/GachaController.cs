using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// ガチャの中身
/// </summary>
[System.Serializable]
public class GachaContents
{
    [Header("抽選確率")]
    public int probability;
    [Header("中身")]
    public List<EquipmentStatusData> equipmentStatusDataList = new List<EquipmentStatusData>();
}

public class GachaController : MonoBehaviour
{
    [Header("ガチャの中身List")]
    public List<GachaContents> gachaContentsList = new List<GachaContents>();

    [Header("アイテム保管庫")]
    [SerializeField] private ItemStorage itemStorage;

    [Header("ガチャテキスト")]
    [SerializeField] private TextMeshProUGUI gachaText;
    [Header("player")]
    [SerializeField] private PlayerController player;
    [Header("ガチャコスト")]
    public int gachaCost = 25;

    /// <summary>
    /// ガチャを引くときの処理
    /// </summary>
    public void GachaButton() 
    {
        //　ガチャコスト以上を持っているならその分消費し処理する
        if(player.currentMoney>=gachaCost)
        {
            player.currentMoney -= gachaCost;
            player.PlayerWindow();

            // 確率乱数
            int gachaprobability = Random.Range(1, 101);
            
            // 小きい値からリストを探す
            foreach (GachaContents gachaContents in gachaContentsList) 
            {
                // ガチャ確率が抽選確率より低いなら処理
                if (gachaprobability <= gachaContents.probability)
                {
                    // 同じ確率の中の複数あるうちのどれかをランダムで取得
                    int equipmentType = Random.Range(0, gachaContents.equipmentStatusDataList.Count);

                    // 抽選された装備データを一旦変数に入れる
                    var selectedEquipment = gachaContents.equipmentStatusDataList[equipmentType];

                    // すでに持っているかチェック
                    if (itemStorage.IsAlreadyOwned(selectedEquipment))
                    {
                        // 被った場合最大レベルの上限を上げる
                        EquipmentController equipment = itemStorage.equipmentDataList.Find(e => e.equipmentStatusData == selectedEquipment);
                        if (equipment != null)
                        {
                            equipment.currentMaxLevel += 10;
                            itemStorage.LevelUpUpdate();
                        }
                        gachaText.text = selectedEquipment.equipmentName + "は重複のため\n上限Lvが+10追加されました";

                    }
                    else
                    {
                        // 新規獲得の場合の処理（今までの処理）
                        itemStorage.EquipmentItemGenerate(selectedEquipment);
                        gachaText.text = selectedEquipment.equipmentName + "を獲得した！";
                    }
                    return;
                }
            }
        }
       
    }
}

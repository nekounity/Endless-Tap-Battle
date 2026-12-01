using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStatus", menuName = "Status/PlayerData")]
public class PlayerStatusData : ScriptableObject
{
    [Header("初期ステータス")]
    public int playerHp;
    public int playerMaxHp;
    public int playerAttack;
    public int playerDefense;
    public int playerLv;
    public int playerNextLv;
    public int playerCriticalHitRate;
    public int playerCriticalDamage;
    public int playerMoney;
}

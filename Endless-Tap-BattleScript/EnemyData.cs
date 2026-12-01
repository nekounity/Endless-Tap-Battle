using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Enemy000",menuName ="Status/EnemyStatusData")]
public class EnemyData : ScriptableObject
{
    [Header("初期ステータス")]
    public int enemyHp;
    public int enemyAttack;
    public int enemyDefense;
    public int enemySpeed;
    public int enemyExp;
    public int enemyMoney;
    public Sprite enemyImage;
}

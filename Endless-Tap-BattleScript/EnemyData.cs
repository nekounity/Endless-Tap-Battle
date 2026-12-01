using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="Enemy000",menuName ="Status/EnemyStatusData")]
public class EnemyData : ScriptableObject
{
    [Header("初期ステータス")]
    public int enemyHp = 120;
    public int enemyAttack = 20;
    public int enemyDefense = 10;
    public int enemySpeed = 3;
    public int enemyExp = 10;
    public int enemyMoney = 25;
    public Sprite enemyImage;
}

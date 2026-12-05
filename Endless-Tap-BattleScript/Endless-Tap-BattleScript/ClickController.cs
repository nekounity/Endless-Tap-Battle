using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq; 
public class ClickController : MonoBehaviour
{
    [Header("プレイヤーデータ")]
    [SerializeField] PlayerController playerStatus;
    [Header("表示されるパネル用")]
    [SerializeField] private GameManager gameManager;
    [Header("SE用")]
    [SerializeField] private VolumeController se;

    void Update()
    {
        // 表示されるパネルが全て非表示で押されたら処理
        if(Input.GetMouseButtonDown(0) && gameManager.displayPanel.All(e=>!e.activeSelf))
        {
            // クリックされた時の音
            se.SESoundButton(0);

            // クリックした画面の座標を、ゲーム内の2D世界座標に変換
            Vector2 clickPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // その座標にコライダーがあるか判定
            RaycastHit2D hit = Physics2D.Raycast(clickPosition, Vector2.zero);

            if (hit.collider != null)
            {
                if (hit.collider.CompareTag("Enemy"))
                {
                    // 敵への攻撃処理
                    EnemyController hitEnemy = hit.collider.gameObject.GetComponent<EnemyController>();
                    if (hitEnemy.currentHp == 0) return;
                    hitEnemy.EnemyrDamage(playerStatus.FinalAtk, playerStatus.currentCriticalHitRate, playerStatus.currentCriticalDamage);
                }
            }
        }
    }
}

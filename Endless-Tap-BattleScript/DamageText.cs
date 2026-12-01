using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class DamageText : MonoBehaviour
{
    [Header("表示するテキスト")]
    [SerializeField] private TextMeshProUGUI textMesh;
    [Header("アニメーション用のシーケンス")]
    private Sequence mySequence;

    /// <summary>
    /// ダメージ表示時の処理
    /// </summary>
    /// <param name="damageAmount"></param>
    public void Setup(int damageAmount)
    {
        textMesh.text = PlayerController.Format(damageAmount).ToString();

        // 左右上下の移動量
        float jumpX = Random.Range(-5f, 5f);
        float jumpY = Random.Range(2f, 4f);

        // シーケンスを作成
        mySequence = DOTween.Sequence();

        // ぴょんと跳ねる動き
        mySequence.Join(
            transform.DOLocalJump(
                transform.localPosition + new Vector3(jumpX, jumpY, 0f),
                jumpPower: 1f, // ジャンプの高さ
                numJumps: 2,   // 何回バウンド（ジャンプ）するか
                duration: 1f // 着地までの時間
            ).SetEase(Ease.OutQuad)
        );

        // フェードアウト（0.5秒待ってから、0.5秒かけて透明に）
        mySequence.Join(
            textMesh.DOFade(0f, 0.5f).SetDelay(0.5f)
        );

        // エラー対策用 このオブジェクトがDestroyされたら、このTweenも自動で即座にKillする設定
        mySequence.SetLink(gameObject);

        // すべてのアニメーションが終わったら自分を消滅させる
        mySequence.OnComplete(() => {
            if (this != null && gameObject != null)
            {
                Destroy(gameObject);
            }
        });
    }

    /// <summary>
    /// エラー防止用
    /// </summary>
    private void OnDestroy()
    {
        if (mySequence != null) // 破棄時に手動でもKillできる用
        {
            mySequence.Kill();
        }
    }
}


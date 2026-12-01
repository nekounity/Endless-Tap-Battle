using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SceneChanger : MonoBehaviour
{
    [Header("画面を閉じるpanel")]
    [SerializeField] private Image closePanel;
    [Header("実行されたか")]
    bool isAction;
    [Header("AudioSource&&SE")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip se;

    private void Start()
    {
        // 空のシーケンスを作成
        Sequence sequence = DOTween.Sequence();
        // 初期は当たり判定をfalse
        closePanel.raycastTarget = false;
        // 初期は押されてないからfalse
        isAction = false;
        // 暗転からの2秒後に画面が見れる
        sequence.Append(closePanel.DOFade(1.0f, 0f))
        .Append(closePanel.DOFade(0f, 2f));
    }
    /// <summary>
    /// シーン切り替えするときに呼ぶ
    /// </summary>
    /// <param name="sceneName"></param>
    public void ChangeScene(string sceneName)
    {
        // ２重押し対策
        if(isAction!=true)
        {
            // SEを一回だけならす
            audioSource.clip = se;
            audioSource.Play();
            isAction = true;
            // もし既に暗転なら0に戻す
            if (closePanel.color.a == 1) closePanel.DOFade(0, 0.1f);
            // 一番前に表示する
            closePanel.transform.SetAsLastSibling();
            // 空のシーケンスを作成
            Sequence sequence = DOTween.Sequence();
            // 暗転からの2秒後にシーン切り替え
            sequence.Append(closePanel.DOFade(1.0f, 2f))
                .AppendCallback(() => SceneManager.LoadScene(sceneName));
        }
    }
}

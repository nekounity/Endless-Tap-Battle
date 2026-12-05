using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using unityroom.Api;
using TMPro;
public class GameManager : MonoBehaviour
{
    [Header("表示されるパネル用"),Tooltip("0は強化panel確定")]
    public List<GameObject> displayPanel = new List<GameObject>();
    [Header("player")]
    [SerializeField] private PlayerController player;
    [Header("強化,装備,解除ボタン")]
    public List<Button> strengthButton = new List<Button>();
    [Header("画面を閉じるpanel")]
    [SerializeField] private Image closePanel;
    [Header("リザルトpanel&&画像&&テキスト&&続けるボタン&&リスタートボタン")]
    [SerializeField] private GameObject resltPanel;
    [SerializeField] private Image resltBackImage;
    [SerializeField] private TextMeshProUGUI resltText;
    [SerializeField] private Button resltContinueButton;
    [SerializeField] private Button resltRestartButton;
    [Header("敵の生成script")]
    [SerializeField] private EnemySpawner enemySpawner;
    [Header("リセットされたか判定")]
    public bool isReset;
    [Header("勝利条件")]
    public bool isWin;
    private void Start()
    {
        // 空のシーケンスを作成
        Sequence sequence = DOTween.Sequence();
        // 初期は当たり判定をfalse
        closePanel.raycastTarget = false;
        // 暗転からの2秒後に画面が見れる
        sequence.Append(closePanel.DOFade(1.0f, 0f))
        .Append(closePanel.DOFade(0f, 2f));
        // 初期は全て非表示
        foreach (var panel in displayPanel) panel.SetActive(false);
        resltPanel.SetActive(false);
        // 初期に0で見えなくする
        resltBackImage.fillAmount = 0;
        // 初期は押されないのでfalse
        isReset = false;
    }
    /// <summary>
    /// 生まれた瞬間eventを取得
    /// </summary>
    private void OnEnable() => player.playerDied += RestartGame;
    /// <summary>
    /// ボタンが押されたら引数の番号のpanelを非表示にする
    /// </summary>
    /// <param name="index"></param>
    public void PushuCloseButton(int index) => displayPanel[index].SetActive(false);
    /// <summary>
    /// ボタンが押されたら引数の番号のpanelを表示にする
    /// </summary>
    /// <param name="index"></param>
    public void PushuOpenButton(int index) => displayPanel[index].SetActive(true);
    /// <summary>
    /// リスタートしたい場合(リセットか負けたときかLv999)
    /// </summary>
    public void RestartGame()
    {
        // もし既に暗転なら0に戻す
        if (closePanel.color.a == 1) closePanel.DOFade(0, 0.1f);
        // 空のシーケンスを作成
        Sequence sequence = DOTween.Sequence();
        // 当たり判定を付けて後ろを触れないようにする
        closePanel.raycastTarget = true;
        if (isReset==true)
        {
            // 現在の画面から二秒かけて暗転する
            sequence.Append(closePanel.DOFade(1.0f, 2f))
            // 今開いているシーンの名前を取得して実行
            .AppendCallback(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));
        }
        else
        {
            // 勝利条件で来た時と違うときのボタンの表示(winだと挑む,elseならリスタート)
            if (isWin == true)
            {
                resltRestartButton.gameObject.SetActive(false); 
                resltContinueButton.gameObject.SetActive(true);
            }
            else
            {
                resltRestartButton.gameObject.SetActive(true);
                resltContinueButton.gameObject.SetActive(false);
            }
            // リザルトのテキストに表示する文字
            string resltMessage = $"記録\n敵のLv{enemySpawner.currentEnemyLv-1}/999";
            if (enemySpawner.currentEnemyLv == 21) resltMessage  += "\nクリア";
            if (enemySpawner.currentEnemyLv == 1000) resltMessage += "\n完全クリア";
            // 完成した文章をテキストにセットして、表示文字数を0にする
            resltText.text = resltMessage;
            resltText.maxVisibleCharacters = 0;
            // 現在の画面から二秒かけて暗転する
            sequence.Append(closePanel.DOFade(1.0f, 2f))
                // リザルト画面を表示する
                .AppendCallback(() => resltPanel.SetActive(true))
                // リザルト画面の線を2秒後に完全表示する
                .Append(resltBackImage.DOFillAmount(1.0f, 2f))
                // リザルト画面で表示するテキストを一文字づつ一定の速度で表示する
                .Append(DOTween.To(() => resltText.maxVisibleCharacters, x => resltText.maxVisibleCharacters = x, resltMessage.Length, 2f).SetEase(Ease.Linear))
                .AppendCallback(() =>
                {
                    // もし敵のLvが999だった場合続けるボタンをリスタートボタンにする
                    if ((enemySpawner.currentEnemyLv - 1) == 999)
                    {
                        resltContinueButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));
                        // 子オブジェクトからテキストを取得する
                        TextMeshProUGUI resltButtonText = resltContinueButton.GetComponentInChildren<TextMeshProUGUI>();
                        resltButtonText.text = "リスタート";
                    }
                });
        }
    }
    /// <summary>
    /// 続けるボタンで押された場合の処理
    /// </summary>
    public void PushuContinueGame()
    {
        // 初期化(これでLv999の時にしかもう達成されない)
        isWin = false;
        // closePanelを0に戻す
        closePanel.DOFade(0, 0.1f);
        // リザルト画面を閉じる
        resltPanel.SetActive(false);
        // 当たり判定を消す
        closePanel.raycastTarget = false;
    }
    /// <summary>
    /// リスタートボタンで押された場合の処理
    /// </summary>
    public void PushuRestartGame()
    {
        isReset = true;
        // 一番前に表示する
        closePanel.transform.SetAsLastSibling();
        RestartGame();
    }
    /// <summary>
    /// unityroomのランキングに何レベの敵まで行けたか更新する
    /// </summary>
    public void UnityroomRanking()
    {
        UnityroomApiClient.Instance.SendScore(1, enemySpawner.currentEnemyLv, ScoreboardWriteMode.HighScoreDesc);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour
{
    [Header("敵の初期ステータス")]
    public EnemyData enemyStatusData;
    [Header("生成する敵")]
    public EnemySpawner spawnEnemy;
    [Header("敵のウィンドウテキスト")]
    public TextMeshProUGUI enemyText;
    [Header("プレイヤー")]
    public PlayerController player;

    // ゲーム中に変動する「現在のステータス」
    public int currentMaxHp;
    public int currentHp;
    public int currentAttack;
    public int currentDefense;
    public int currentSpeed;
    public double currentExp;
    public double currentMoney;
    public int level { get; private set; } = 1;

    [Header("演出の設定")]
    [Header("敵の動かしたい画像")]
    [SerializeField] private GameObject enemyTargetImage;
    [Header("クリック時の縮小・反発する強さの倍率")]
    [SerializeField] private Vector3 punchScale = new Vector3(-0.2f, -0.2f, 0f);

    [Header("演出にかかる時間")]
　　[SerializeField] private float duration = 0.2f;

    [Header("演出中の振動の回数")]
    [SerializeField] private int vibrato = 5;

    [Header("弾む感覚（0〜1、1で完全に元の形に弾む）")]
    [SerializeField] private float elasticity = 0.5f;

    [Header("一瞬黒くするための設定")]   
    [Header("黒く発光させる時間")]
    [SerializeField] private float flashDuration = 0.05f;    
    
    [Header("拡大縮小と色変化を同時に管理する用")]
    private Sequence damageSequence;
    [Header("画像更新用")]
    private SpriteRenderer spriteRenderer; 

    [Header("ダメージテキストの設定")]
    [Header("ダメージテキストのprefab")]
    [SerializeField] private GameObject damageTextPrefab;
    [Header("UIが表示されている場所")]
    [SerializeField] private Transform canvasTransform;

    [Header("攻撃イベントの設定")]
    [Header("制限時間")]
    [SerializeField] private float timeLimit = 3.0f;
    [Header("経過時間を測るタイマー")]
    private float timer = 0f;
    [Header("判定")]
    [SerializeField] private bool isChecking = false;
    [Header("タップ数")]
    public int currentTapCount;
    [Header("目標のタップ回数")]
    public int targetTapCount;
    [Header("gameManager")]
    public GameManager gameManager;
    /// <summary>
    /// スポーン地点登録(Lv用)処理
    /// </summary>
    /// <param name="spawner"></param>
    public void RegisterSpawner(EnemySpawner spawner)
    {
        spawnEnemy = spawner;
    }
    private void Start()
    {
        // 初期化
        isChecking = false;
        // ゲーム開始時に、初期値データから値をコピーして初期化する
        EnemyLevel(spawnEnemy.currentEnemyLv);
        // 画像更新
        spriteRenderer = enemyTargetImage.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = enemyStatusData.enemyImage;
        // 画面テキスト更新
        EnemyWindow();
    }

    /// <summary>
    /// Playerからダメージをもらった時に色変更とサイズ変更の処理
    /// </summary>
    public void PlayDamageEffect(GameObject prefab)
    {
        // 連打対策用で既に再生中の場合は、一度強制終了して元のサイズや色に一瞬で戻す
        if (damageSequence != null && damageSequence.IsActive())
        {
            damageSequence.Kill(true);
        }

        // シーケンス（同時並行・連続のアニメーションをまとめる箱）を作成
        damageSequence = DOTween.Sequence();

        // 復活,拡大縮小（パンチ）演出をシーケンスに追加
        damageSequence.Join(prefab.transform.DOPunchScale(punchScale, duration, vibrato, elasticity).SetEase(Ease.OutQuad));

        Color flashColor = Color.black;      // 黒
        Color originalColor = Color.white;   // 元の色(通常の白)

        damageSequence.Join(
            DOTween.Sequence()
                .Append(spriteRenderer.DOColor(flashColor, flashDuration))  // 一瞬で真っ黒（発光）にする
                .Append(spriteRenderer.DOColor(originalColor, flashDuration))); // すぐに元の色に戻す

    }
    /// <summary>
    /// Lvが上がった時の処理
    /// </summary>
    /// <param name="lv"></param>
    void EnemyLevel(int lv)
    {
        // 初期値をベースに、レベルに応じた成長数値を加算する敵の場合は倍率多め
        level = lv;
        // 体力は1.2倍(20%)
        currentHp = Mathf.RoundToInt(enemyStatusData.enemyHp * (1f + (level * 0.2f)));
        currentMaxHp = currentHp;
        // 攻撃力は1.1倍(10%)
        currentAttack = Mathf.RoundToInt(enemyStatusData.enemyAttack * (1f + (level * 0.1f)));
        // 防御力は1.05倍(5%)
        currentDefense = Mathf.RoundToInt(enemyStatusData.enemyDefense * (1f + (level * 0.05f)));
        // ExpとMoneyは乗算(5%)で最小値が0,最大値が999999
        currentExp = System.Math.Clamp(System.Math.Round(enemyStatusData.enemyExp * System.Math.Pow(1.05f, level - 1)), 0, 999999);
        currentMoney = System.Math.Clamp(System.Math.Round(enemyStatusData.enemyMoney * System.Math.Pow(1.05f, level - 1)), 0, 999999);
        currentSpeed = enemyStatusData.enemySpeed;//速度は変わらない
    }
    /// <summary>
    /// 画面に表示するテキスト
    /// </summary>
    public void EnemyWindow()
    {
        enemyText.text = $"敵:Lv{level}\nHP:{PlayerController.Format(currentHp)}/{PlayerController.Format(currentMaxHp)}\nAt:{PlayerController.Format(currentAttack)}\nDf{PlayerController.Format(currentDefense)}\n攻撃まで：{currentSpeed}";
    }
    /// <summary>
    /// 敵が攻撃を受けた後のダメージ処理
    /// </summary>
    /// <param name="damage"></param>
    /// <param name="criticalHitRate"></param>
    /// <param name="criticalDamage"></param>
    public void EnemyrDamage(int damage,int criticalHitRate, int criticalDamage)
    {
        // ダメージ元を作る
        int baseDamage = Mathf.Max(1,damage- currentDefense);

        // クリティカル確率
        int critical = Random.Range(1, 101);
        // クリティカル確率がクリティカル率より低いならクリティカル
        if(critical<=criticalHitRate)
        {
            baseDamage = Mathf.Max(1,Mathf.RoundToInt(damage * (1.0f+(criticalDamage*0.01f)))- currentDefense);
        }

        // 0以下にならないようにする
        currentHp -= baseDamage;
        currentHp = Mathf.Max(currentHp, 0); 

        // 見た目の変更
        PlayDamageEffect(enemyTargetImage);

        // ダメージテキストの生成
        if (damageTextPrefab != null && canvasTransform != null)
        {
            // 敵の画像と同じ位置（Canvas内のローカル座標）に生成
            GameObject textObj = Instantiate(damageTextPrefab, canvasTransform);
            textObj.transform.position = enemyTargetImage.transform.position;

            // ダメージ数をセットして演出開始
            DamageText dmgTextScript = textObj.GetComponent<DamageText>();
            dmgTextScript.Setup(baseDamage);
        }

        // HPが0になったらアニメーション後Playerに自身の経験値とお金を渡し、次に生成される敵のLvを+1上げて自身を消す
        if (currentHp == 0)
        {         
            // シーケンス生成
            Sequence enemyDead = DOTween.Sequence();
            // 敵画像を赤にして180度回転させて、最後の処理に移行
            enemyDead.Append(spriteRenderer.DOColor(Color.red, 0.5f))
            .Append(transform.DORotate(new Vector3(0, 180f, 0), 1.0f))
            .AppendCallback(() => LastProcess());     
        }
        // HPが0ではないならspeedを-1下げる
        if(currentHp!=0)
        {
            currentSpeed--;
            if(currentSpeed==0)
            {
                // 攻撃処理
                EnemyAttackEvent();
            }
        }
        // テキスト更新
        EnemyWindow();
    }
    /// <summary>
    /// Hpが0になった後の最後の処理
    /// </summary>
    void LastProcess()
    {
        // Lvをランキングに更新
        gameManager.UnityroomRanking();
        // playerに経験値と金を渡す
        player.GetExpAndGetMoney(currentExp, currentMoney);
        // 次の敵の生成関数を呼ぶ&&Lvを1増やす
        spawnEnemy.SpawnEnemy(level + 1);
        // 自信を消す
        Destroy(gameObject);
    }
    /// <summary>
    /// エラー防止用
    /// </summary>
    private void OnDestroy()
    {
        // 2重再生防止用
        if (damageSequence != null && damageSequence.IsActive())
        {
            damageSequence.Kill();
        }
    }
    /// <summary>
    /// 敵が攻撃するときに発生するイベント
    /// </summary>
    void EnemyAttackEvent()
    {
        // 制限時間を計算
        timeLimit = currentMaxHp / player.totalAttack;
        // 制限時間の最小値と最大値の設定
        timeLimit = Mathf.Clamp(timeLimit, 3f, 30f);
        // 開始処理
        timer = 0f;
        // 画面をタップする回数を決める
        targetTapCount = Mathf.Clamp(currentHp/(player.totalAttack/5),10,999);
        // テキストを初期化
        spawnEnemy.enemyAttackEventText.text = "";
        // 画像の表示する割合を初期化
        spawnEnemy.enemyAttackEventImage.fillAmount = 0;
        // 表示するパネルをアクティブにする
        spawnEnemy.enemyAttackEventPanel.SetActive(true);
        // イベントが開始した事をtrueで伝えてupdateに移行する
        isChecking = true;
    }
    private void Update()
    {
        if (!isChecking) return;
        // 制限時間の設定
        timer += Time.deltaTime;
        // カウントダウン用
        float remainingTime = Mathf.Max(0f, timeLimit - timer);
        // 画面に表示するテキスト
        spawnEnemy.enemyAttackEventText.text = $"画面を{targetTapCount}/{currentTapCount}回押せ\n残り{remainingTime:N0}秒";
        // 画面に表示する時計回りの制限画像の値の更新
        spawnEnemy.enemyAttackEventImage.fillAmount = timer/ timeLimit;
        // 画面が押されるごとに+1でカウントを記録する
        if (Input.GetMouseButtonDown(0)) 
        {
            currentTapCount++;
            // 見た目の変更
            PlayDamageEffect(spawnEnemy.enemyAttackEventImage.gameObject);
            // 押された時の音
            spawnEnemy.enemySong.SESoundButton(0);
        }
        // 指定条件を達成できたら成功
        if(currentTapCount>= targetTapCount)
        {
            // 初期化
            isChecking = false;
            spawnEnemy.enemyAttackEventPanel.SetActive(false);
            // 成功した場合
            OnSuccess();
        }
        // 計算した制限時間を超えたら失敗
        if (remainingTime==0)
        {
            // 初期化
            isChecking = false;
            spawnEnemy.enemyAttackEventPanel.SetActive(false);
            // 失敗した場合
            OnFailure();
        }
    }
    /// <summary>
    /// 失敗した時の処理
    /// </summary>
    void OnFailure()
    {
        // playerに攻撃
        player.PlayerDamage(currentAttack);
        // 攻撃ターンを初期化
        currentSpeed = enemyStatusData.enemySpeed;
    }
    /// <summary>
    /// 成功処理
    /// </summary>
    void OnSuccess()
    {
        // 攻撃ターンを初期化
        currentSpeed = enemyStatusData.enemySpeed;
        // タップした数分の攻撃を敵に与える
        int finalDamage = Mathf.Max(1, player.totalAttack - currentDefense);
        EnemyrDamage(player.totalAttack +(finalDamage * (currentTapCount/2-1)), player.currentCriticalHitRate, player.currentCriticalDamage);
        // 成功した時だけ初期化、失敗時は持ち越しできるように初期化しない
        currentTapCount = 0;
    }

}

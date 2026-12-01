using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class EnemySpawner : MonoBehaviour
{
    // レベルと敵データのペアをインスペクターで設定できるようにする
    [System.Serializable]
    public class EnemySpawnCondition
    {
        [Header("このレベル以上の場合")]
        public int requiredLevel;
        [Header("適用する敵データ")]
        public List<EnemyData> enemyData = new List<EnemyData>();
        [Header("コピー敵データ")]
        public List<EnemyData> copyEnemyData = new List<EnemyData>();
    }

    [Header("敵の生成条件リスト")]
    [SerializeField] private List<EnemySpawnCondition> spawnConditions = new List<EnemySpawnCondition>();

    [Header("生成する敵のプレファブ")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("現在の敵LV")]
    public int currentEnemyLv = 1;

    [Header("playerController")]
    [SerializeField] private PlayerController playerController;

    [Header("敵のステータスText")]
    public TextMeshProUGUI enemyStatusText;

    [Header("特定の敵の曲をならすため用")]
    public VolumeController enemySong;

    [Header("敵の攻撃イベント用Panel&Text&Image")]
    public GameObject enemyAttackEventPanel;
    public TextMeshProUGUI enemyAttackEventText;
    public Image enemyAttackEventImage;

    [Header("gameManager")]
    [SerializeField] private GameManager gameManager;
    private void Start()
    {
        // コピーの中にオリジナルを追加させる
        foreach(var condition in spawnConditions) condition.copyEnemyData = new List<EnemyData>(condition.enemyData);
        // 初期化
        currentEnemyLv = 1;
        enemyAttackEventPanel.SetActive(false);
        SpawnEnemy(currentEnemyLv);
    }

    /// <summary>
    /// 生成設定処理
    /// </summary>
    /// <param name="lv"></param>
    public void SpawnEnemy(int lv) 
    {
        // エラー防止用,データが1つも設定されていなければ行けない
        if (spawnConditions == null || spawnConditions.Count == 0) return;

        // 曲を再生する
        enemySong.BGMSong();

        // Lvの更新
        currentEnemyLv = lv;

        // 20までが初回目標で21から変わるから、続ける場合のため動かしとく
        if (currentEnemyLv == 21)
        {
            gameManager.isWin = true; 
            gameManager.RestartGame();
        }
        // 敵のLvが999になったら終わり
        if (currentEnemyLv >= 1000)
        {
            gameManager.isWin = true;
            gameManager.RestartGame();
            return;
        }

        // 敵を自身の場所に生成
        GameObject spawnedEnemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        // 生成からEnemyControllerを取得
        EnemyController enemyController = spawnedEnemy.GetComponent<EnemyController>();

        // エラー防止用
        if (enemyController == null)　
        {
            Debug.Log("EnemyControllerがアタッチしていないなら中断");
            return;
        }

        // playerデータの割り当て
        enemyController.player = playerController;
        // gameManagerの割り当て
        enemyController.gameManager = gameManager;

        //テキストの初期化と更新
        enemyStatusText.text = "";
        enemyController.enemyText = enemyStatusText;

        // 自身の割り当て
        enemyController.RegisterSpawner(this);
        
        // 最後の敵の生成条件Lvを取得
        int maxEnemyDataLv = spawnConditions[spawnConditions.Count - 1].requiredLevel;

        // エラー防止用,設定してない時用の対策
        if (maxEnemyDataLv <= 0) maxEnemyDataLv = 1;

        // ループした回数で倍率を決めるのと、割り算で小数点切り捨てだから最後の数にならないと全部0になる
        int loopCount = (currentEnemyLv - 1) / maxEnemyDataLv;

        // 最後のLvにループした回数を掛けて追加する数を求める
        int totalCount = maxEnemyDataLv * loopCount;

        // 最後の敵の生成条件数より現在のLvが低いなら
        if (currentEnemyLv > maxEnemyDataLv)
        {
            // 一番最初の条件を取得する
            EnemySpawnCondition condition = spawnConditions[0];
        }
        // 現在のレベルに合うデータをリストの後ろ（高い順）から前へループする
        for (int i = spawnConditions.Count - 1; i >= 0; i--)
        {
            // 敵出現条件のstructデータからListのデータを読み込む
            EnemySpawnCondition condition = spawnConditions[i];

            // コピー数が0になったらオリジナルから補充
            if (condition.copyEnemyData.Count == 0) condition.copyEnemyData = new List<EnemyData>(condition.enemyData);

            // 条件に一致したらデータを入れて終了
            if (currentEnemyLv >= condition.requiredLevel+totalCount)
            {
                // 複数あるデータをランダムで決める
                int randomIndex = Random.Range(0, condition.copyEnemyData.Count);
                // 敵のステータスデータに選ばれたデータに読み込ませる
                enemyController.enemyStatusData = condition.copyEnemyData[randomIndex];
                // 次呼ばれないように選ばれたデータを消す
                condition.copyEnemyData.RemoveAt(randomIndex);
                // 条件に合ったデータを上書きされないようにここで止める
                return;
            }
        }
    }
}

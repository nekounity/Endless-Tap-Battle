using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [Header("BGM用スライダー")]
    [SerializeField] private Slider bgmSlider; 
    [Header("SE用スライダー")]
    [SerializeField] private Slider seSlider;  
    [Header("BGMのAudioClip&AudioSource")]
    [SerializeField] private List<AudioClip> bgmAudioClip = new List<AudioClip>();
    [SerializeField] private AudioSource bgmAudioSource;
    [Header("SEのAudioClip&AudioSource")]
    [SerializeField] private List<AudioClip> seAudioAudioClip = new List<AudioClip>();
    [SerializeField] private AudioSource seAudioSource;
    [Header("表示するパネル")]
    [SerializeField] private GameObject displayPanel;
    [Header("Bossの曲の番号")]
    [SerializeField] private int bossSongIndex;
    [SerializeField] private int songCount;

    // 保存用キーの定数
    private const string BGM_VOLUME_KEY = "BGM_Volume";
    private const string SE_VOLUME_KEY = "SE_Volume";

    private void Awake()
    {
        // 初期化
        displayPanel.SetActive(false);
        bossSongIndex = 0;
        songCount = 0;
    }
    private void Start()
    {
        // 保存された音量を読み込む
        float savedBGMVolume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 0.4f);
        float savedSEVolume = PlayerPrefs.GetFloat(SE_VOLUME_KEY, 0.8f);

        // スライダーとAudioSourceに初期値を適用
        bgmSlider.value = savedBGMVolume;
        bgmAudioSource.volume = savedBGMVolume;
        seSlider.value = savedSEVolume;
        seAudioSource.volume = savedSEVolume;

        // スライダーの値が変更された時のイベントを登録
        bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        seSlider.onValueChanged.AddListener(SetSEVolume);
    }
    /// <summary>
    ///  BGMの音量を変更,保存する処理
    /// </summary>
    /// <param name="volume"></param>
    public void SetBGMVolume(float volume)
    {
        bgmAudioSource.volume = volume;
        // データを保存
        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, volume); 
        PlayerPrefs.Save();
    }

    /// <summary>
    /// SEの音量を変更,保存する処理
    /// </summary>
    /// <param name="volume"></param>
    public void SetSEVolume(float volume)
    {
        seAudioSource.volume = volume;
        // データを保存
        PlayerPrefs.SetFloat(SE_VOLUME_KEY, volume);
        PlayerPrefs.Save();
    }
    /// <summary>
    /// このボタンが押されたら表示するパネルを表示する
    /// </summary>
    public void PushVolumeButton() => displayPanel.SetActive(true);
    /// <summary>
    /// このボタンが押されたら表示するパネルを非表示する
    /// </summary>
    public void PushCloseButton() => displayPanel.SetActive(false);
    /// <summary>
    /// 敵の曲かBossの曲を流す
    /// </summary>
    /// <param name="songCount"></param>
    public void BGMSong()
    {
        // 呼ばれるごとに+1する
        songCount++;

        // songCountが5になるたびにBoss曲が流れる処理
        if (songCount == 5)
        {
            // 今なっているBGMを止める
            bgmAudioSource.Stop();
            // 初期化
            songCount = 0;
            // 呼ばれるごとに+1する
            bossSongIndex++;
            // 全てのBoss曲が最後まで呼ばれてたら初期化
            if (bossSongIndex>=bgmAudioClip.Count) bossSongIndex = 1;
            // 呼ばれた番号の音を流す&&ループさせる
            bgmAudioSource.clip = bgmAudioClip[bossSongIndex];
            bgmAudioSource.loop = true;
            bgmAudioSource.Play();
        }
        else
        {
            // 既に流れているならとぎれさせない
            if (bgmAudioSource.clip == bgmAudioClip[0] && bgmAudioSource.isPlaying)
            {
                return;
            }
            // 今なっているBGMを止める
            bgmAudioSource.Stop();
            // 初期の音を流す&&ループさせる
            bgmAudioSource.clip = bgmAudioClip[0];
            bgmAudioSource.loop = true;
            bgmAudioSource.Play();
        }
    }
    /// <summary>
    /// このボタンが押されたら引数の値のList番号を呼び出す
    /// </summary>
    /// <param name="index"></param>
    public void SESoundButton(int index)
    {
        seAudioSource.clip = seAudioAudioClip[index];
        seAudioSource.Play();
    }
}


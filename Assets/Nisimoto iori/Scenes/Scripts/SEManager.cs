using UnityEngine;

public class SEManager : MonoBehaviour
{
    public static SEManager Instance;

    [Header("SE再生用")]
    public AudioSource audioSource;

    [Header("SE素材")]
    public AudioClip cursorSE;
    public AudioClip confirmSE;

    private void Awake()
    {
        // すでに存在する場合は重複させない
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // シーン移動後も残す
        DontDestroyOnLoad(gameObject);

        // 保存された音量を読み込む
        audioSource.volume = PlayerPrefs.GetFloat("SEVolume", 1f);
    }

    // カーソル移動音
    public void PlayCursor()
    {
        audioSource.PlayOneShot(cursorSE);
    }

    // 決定音
    public void PlayConfirm()
    {
        audioSource.PlayOneShot(confirmSE);
    }

    // SE音量変更
    public void SetVolume(float volume)
    {
        audioSource.volume = volume;
        PlayerPrefs.SetFloat("SEVolume", volume);
        PlayerPrefs.Save();
    }
}

using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    [Header("BGM再生用")]
    public AudioSource audioSource;

    private void Awake()
    {
        // 重複防止
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // シーン移動後も維持
        DontDestroyOnLoad(gameObject);

        // 保存されたBGM音量を読み込む
        audioSource.volume = PlayerPrefs.GetFloat("BGMVolume", 1f);
    }

    // BGM音量変更
    public void SetVolume(float volume)
    {
        audioSource.volume = volume;

        PlayerPrefs.SetFloat("BGMVolume", volume);
        PlayerPrefs.Save();
    }

    // BGM再生
    public void PlayBGM(AudioClip clip)
    {
        if (audioSource.clip == clip && audioSource.isPlaying)
            return;

        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }

    // BGM停止
    public void StopBGM()
    {
        audioSource.Stop();
    }
}

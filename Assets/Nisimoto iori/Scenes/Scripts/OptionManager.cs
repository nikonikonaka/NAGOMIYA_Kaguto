using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class OptionManager : MonoBehaviour
{
    [Header("画面切り替え")]
    public GameObject titleUI;
    public GameObject optionPanel;

    [Header("コントローラー選択")]
    public GameObject titleFirstSelected;
    public GameObject optionFirstSelected;

    [Header("BGM音量")]
    public AudioSource bgmSource;
    public Slider bgmSlider;

    [Header("SE音量")]
    public Slider seSlider;

    private void Start()
    {
        float savedBGM = PlayerPrefs.GetFloat("BGMVolume", 1f);
        float savedSE = PlayerPrefs.GetFloat("SEVolume", 1f);

        bgmSource.volume = savedBGM;
        bgmSlider.value = savedBGM;
        seSlider.value = savedSE;

        bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        seSlider.onValueChanged.AddListener(SetSEVolume);

        SEManager.Instance.SetVolume(savedSE);
    }

    public void SetBGMVolume(float volume)
    {
        bgmSource.volume = volume;
        PlayerPrefs.SetFloat("BGMVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetSEVolume(float volume)
    {
        SEManager.Instance.SetVolume(volume);
    }

    public void OpenOption()
    {
        titleUI.SetActive(false);
        optionPanel.SetActive(true);

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(optionFirstSelected);
    }

    public void CloseOption()
    {
        optionPanel.SetActive(false);
        titleUI.SetActive(true);

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(titleFirstSelected);
    }
}

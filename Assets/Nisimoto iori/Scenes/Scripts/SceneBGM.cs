using UnityEngine;

public class SceneBGM : MonoBehaviour
{
    [Header("‚±‚ÌƒV[ƒ“‚ÌBGM")]
    public AudioClip bgmClip;

    private void Start()
    {
        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.PlayBGM(bgmClip);
        }
        else
        {
            Debug.LogWarning("BGMManager‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñI");
        }
    }
}

using UnityEngine;
using TMPro;


public class CharacterDescriptionUI : MonoBehaviour
{
    [System.Serializable]
    public class CharacterInfo
    {
        public string characterName;

        [TextArea(3, 6)]
        public string description;

        public string battleType;
    }

    [Header("キャラクター情報")]
    public CharacterInfo[] characterInfos;

    [Header("説明欄1")]
    public GameObject descriptionPanel1;
    public TMP_Text nameText1;
    public TMP_Text descriptionText1;
    public TMP_Text battleTypeText1;

    [Header("説明欄2")]
    public GameObject descriptionPanel2;
    public TMP_Text nameText2;
    public TMP_Text descriptionText2;
    public TMP_Text battleTypeText2;

    // キャラクター説明を更新
    public void UpdateDescription(int p1Index, int p2Index)
    {
        // 1人目を表示
        SetDescription(0, p1Index);

        // 同じキャラクターなら2人目を非表示
        if (p1Index == p2Index)
        {
            descriptionPanel2.SetActive(false);
        }
        else
        {
            descriptionPanel2.SetActive(true);
            SetDescription(1, p2Index);
        }
    }

    void SetDescription(int slot, int characterIndex)
    {
        if (characterIndex < 0 ||
            characterIndex >= characterInfos.Length)
            return;

        CharacterInfo info = characterInfos[characterIndex];

        if (slot == 0)
        {
            descriptionPanel1.SetActive(true);
            nameText1.text = info.characterName;
            descriptionText1.text = info.description;
            battleTypeText1.text = "戦闘タイプ：" + info.battleType;
        }
        else
        {
            nameText2.text = info.characterName;
            descriptionText2.text = info.description;
            battleTypeText2.text = "戦闘タイプ：" + info.battleType;
        }
    }
}

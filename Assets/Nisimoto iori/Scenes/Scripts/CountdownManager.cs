using System.Collections;
using TMPro;
using UnityEngine;

public class CountdownManager : MonoBehaviour
{
    [Header("カウントダウン表示")]
    public TMP_Text countdownText;

    [Header("表示時間")]
    public float countDuration = 1f;
    public float goDuration = 0.7f;


    private void LockPlayers()
    {
        GameObject p1 = GameObject.Find("BattlePlayer1");
        GameObject p2 = GameObject.Find("BattlePlayer2");

        if (p1 != null)
        {
            Player1_con script1 = p1.GetComponent<Player1_con>();
            Player2_con script2 = p1.GetComponent<Player2_con>();

            if (script1 != null) script1.CountdownLock();
            if (script2 != null) script2.CountdownLock();
        }

        if (p2 != null)
        {
            Player1_con script1 = p2.GetComponent<Player1_con>();
            Player2_con script2 = p2.GetComponent<Player2_con>();

            if (script1 != null) script1.CountdownLock();
            if (script2 != null) script2.CountdownLock();
        }
    }

    private void UnlockPlayers()
    {
        GameObject p1 = GameObject.Find("BattlePlayer1");
        GameObject p2 = GameObject.Find("BattlePlayer2");

        if (p1 != null)
        {
            Player1_con script1 = p1.GetComponent<Player1_con>();
            Player2_con script2 = p1.GetComponent<Player2_con>();

            if (script1 != null) script1.CountdownUnlock();
            if (script2 != null) script2.CountdownUnlock();
        }

        if (p2 != null)
        {
            Player1_con script1 = p2.GetComponent<Player1_con>();
            Player2_con script2 = p2.GetComponent<Player2_con>();

            if (script1 != null) script1.CountdownUnlock();
            if (script2 != null) script2.CountdownUnlock();
        }
    }
    public void StartCountdown()
    {
        LockPlayers();
        StartCoroutine(PlayCountdown());
    }

    private IEnumerator PlayCountdown()
    {
        for (int i = 3; i >= 1; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(countDuration);
        }

        countdownText.text = "GO!!";

        // GO!!が表示された瞬間に操作解禁
        UnlockPlayers();

        yield return new WaitForSeconds(goDuration);

        countdownText.text = "";
    }
}

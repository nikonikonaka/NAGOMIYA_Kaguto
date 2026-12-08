using System.Linq;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class Player_Health : MonoBehaviour
{
    [Header("HP設定")]
    public int maxHealth = 100;

    // 全Player_Healthで共有
    private /*static*/ int currentHealth;

    [Header("HPバー")]
    public Slider healthBar;

    [Header("軽減設定")]
    public bool damageReduce = false;

    [Range(0f, 1f)]
    public float reduceRate = 0.5f;

    [Header("SE")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip damageSE;

    [Header("ダメージエフェクト")]
    [SerializeField] private GameObject damageEffectPrefab;
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void SetHealthBar(Slider slider)
    {
        healthBar = slider;
        UpdateHealthBar();
    }

    public void EnableGuard()
    {
        damageReduce = true;
    }

    public void DisableGuard()
    {
        damageReduce = false;
    }

    public void TakeDamage(int damage)
    {
        if (damageReduce)
        {
            damage = Mathf.RoundToInt(
                damage * reduceRate
            );
        }

        // ダメージSE
        if (audioSource != null && damageSE != null)
        {
            audioSource.PlayOneShot(damageSE);
        }

        // ダメージエフェクト
        if (damageEffectPrefab != null)
        {
            Instantiate(
                damageEffectPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        currentHealth -= damage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHealthBar();

        Debug.Log(
            gameObject.name +
            " Damage : " +
            damage +
            " HP : " +
            currentHealth
        );

        if (currentHealth <= 0)
        {
            StartCoroutine(KO());
        }
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    IEnumerator KO()
    {
        Debug.Log(gameObject.name + " KO!");

        // 操作停止
        Player1_con p1p = GetComponent<Player1_con>();
        if (p1p != null) p1p.enabled = false;

        Player2_con p2p = GetComponent<Player2_con>();
        if (p2p != null) p2p.enabled = false;

        // 当たり判定をすり抜け
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;

        // 吹っ飛ばし
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            float dir =
                transform.position.x <
                Camera.main.transform.position.x
                ? -1f : 1f;

            rb.gravityScale = 0f;
            rb.linearVelocity =
                new Vector2(dir * 30f, 10f);
        }

        // 勝者設定
        CharacterData data =
            FindObjectsOfType<CharacterData>()
            .First(x => x.gameObject != gameObject);

        GameResultData.winnerSprite =
            data.resultSprite;

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("Result");
    }
    /*  void KO()
      {
          Debug.Log(gameObject.name + " KO!");

          Player1_con p1p =
              GetComponent<Player1_con>();

          if (p1p != null)
              p1p.enabled = false;

          Player2_con p2p =
              GetComponent<Player2_con>();

          if (p2p != null)
              p2p.enabled = false;

          if (GetComponent<Player1_con>() != null)
          {
              CharacterData data =
                  FindObjectsOfType<CharacterData>()
                  .First(x => x.gameObject != gameObject);

              GameResultData.winnerSprite =
                  data.resultSprite;
          }
          else if (GetComponent<Player2_con>() != null)
          {
              CharacterData data =
                  FindObjectsOfType<CharacterData>()
                  .First(x => x.gameObject != gameObject);

              GameResultData.winnerSprite =
                  data.resultSprite;
          }

          maxHealth = 10000;

          SceneManager.LoadScene("Result");
      }
    */
    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateHealthBar();
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
/*using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player_Health : MonoBehaviour
{
    [Header("HP設定")]
    public int maxHealth = 100;
    private int currentHealth;

    [Header("HPバー")]
    public Slider healthBar;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    // 外部からHPバーを設定する
    public void SetHealthBar(Slider slider)
    {
        healthBar = slider;
        UpdateHealthBar();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        UpdateHealthBar();

        if (currentHealth <= 0)
            KO();
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    void KO()
    {
        Debug.Log(gameObject.name + " KO!");

        Player1_con p1 = GetComponent<Player1_con>();
        if (p1 != null)
            p1.enabled = false;

        Player2_con p2 = GetComponent<Player2_con>();
        if (p2 != null)
            p2.enabled = false;

        SceneManager.LoadScene("Result");
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHealthBar();
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}*/
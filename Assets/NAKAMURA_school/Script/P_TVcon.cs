using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class P_WeaponServer : MonoBehaviour
{
    [Header("プレイヤー")]
    public Player1_con player;

    [Header("武器選択アイコン")]
    public GameObject gunObject;
    public GameObject hammerObject;

    [Header("攻撃アニメーション用オブジェクト")]
    public GameObject gunAttackObject;
    public GameObject hammerAttackObject;

    [Header("攻撃アニメーション")]
    public Animator gunAnimator;
    public Animator hammerAnimator;

    [Header("Animatorステート名")]
    public string gunAnimationName = "Gun";
    public string hammerAnimationName = "Hammer";

    [Header("銃の発射位置")]
    public Transform firePoint;

    [Header("弾の画像")]
    public Sprite bulletSprite;

    [Header("銃の設定")]
    public float bulletSpeed = 18f;
    public float bulletDistance = 8f;
    public float bulletSlowdown = 5f;
    public float bulletGravity = 12f;
    public float bulletLifeTime = 5f;

    [Header("銃の照準")]
    [Range(-90f, 90f)]
    public float gunAngle = 0f;

    [Range(0.05f, 0.9f)]
    public float stickDeadZone = 0.2f;

    [Header("銃の見た目調整")]
    public bool flipGunRight = false;
    public bool flipGunLeft = true;

    public float gunRightRotationOffset = 0f;
    public float gunLeftRotationOffset = 0f;

    [Header("ハンマー攻撃範囲")]
    public Vector2 hammerOffset = new Vector2(1.5f, 0f);
    public Vector2 hammerSize = new Vector2(2f, 1.5f);

    [Header("ダメージ")]
    public int gunDamage = 10;
    public int hammerDamage = 15;

    [Header("吹っ飛ばし")]
    public float gunForce = 20f;
    public float hammerForce = 35f;
    public float attackUpForce = 3f;

    [Header("攻撃時間")]
    public float gunAttackTime = 0.5f;
    public float hammerAttackTime = 0.4f;

    [Header("弾発射タイミング")]
    public float gunFireDelay = 0.15f;

    [Header("ハンマー判定タイミング")]
    public float hammerHitDelay = 0.15f;

    [Header("攻撃クールタイム")]
    public float attackCooldown = 1f;

    [Header("効果音")]
    public AudioSource gunSE;
    public AudioSource hammerSE;

    private enum WeaponType
    {
        Gun,
        Hammer
    }

    private WeaponType currentWeapon = WeaponType.Gun;

    private bool attacking;
    private bool attackExecuted;

    private float attackTimer;
    private float cooldownTimer;

    private float attackDirection;
    private float attackGunAngle;

    private Vector2 attackAimDirection = Vector2.right;

    // アニメーション管理
    private float animationTimer;
    private float animationEndTime;

    private GameObject activeAttackObject;
    private Animator activeAnimator;

    private Vector3 gunDefaultLocalPos;
    private Vector3 gunDefaultLocalScale;

    private Vector3 hammerDefaultLocalPos;
    private Vector3 hammerDefaultLocalScale;

    private HashSet<Player_Health> hitPlayers =
        new HashSet<Player_Health>();

    private class BulletData
    {
        public GameObject obj;
        public Vector2 velocity;
        public Vector2 startPosition;

        public float timer;
        public bool slowing;
        public bool facingLeft;
    }

    private List<BulletData> bullets =
        new List<BulletData>();

    void Start()
    {
        if (gunAttackObject != null)
        {
            gunDefaultLocalPos =
                gunAttackObject.transform.localPosition;

            gunDefaultLocalScale =
                gunAttackObject.transform.localScale;

            gunAttackObject.SetActive(false);
        }

        if (hammerAttackObject != null)
        {
            hammerDefaultLocalPos =
                hammerAttackObject.transform.localPosition;

            hammerDefaultLocalScale =
                hammerAttackObject.transform.localScale;

            hammerAttackObject.SetActive(false);
        }

        UpdateWeaponIcons();
    }

    void Update()
    {
        UpdateBullets();

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (player == null || player.myPad == null)
        {
            UpdateAnimation();
            return;
        }

        if (!attacking)
        {
            // Bボタンで武器切り替え
            if (player.myPad.buttonEast.wasPressedThisFrame)
            {
                SwitchWeapon();
            }

            // Yボタンで攻撃
            if (player.myPad.buttonNorth.wasPressedThisFrame &&
                cooldownTimer <= 0f)
            {
                StartAttack();
            }
        }

        UpdateWeaponDirection();

        if (attacking)
        {
            UpdateAttack();
        }

        UpdateAnimation();
    }

    // 武器切り替え
    void SwitchWeapon()
    {
        if (currentWeapon == WeaponType.Gun)
        {
            currentWeapon = WeaponType.Hammer;
        }
        else
        {
            currentWeapon = WeaponType.Gun;
        }

        gunAngle = 0f;

        UpdateWeaponIcons();
    }

    // 武器アイコン
    void UpdateWeaponIcons()
    {
        if (gunObject != null)
        {
            gunObject.SetActive(
                currentWeapon == WeaponType.Gun
            );
        }

        if (hammerObject != null)
        {
            hammerObject.SetActive(
                currentWeapon == WeaponType.Hammer
            );
        }
    }

    // 左スティックから射撃方向を取得
    void UpdateGunAngle()
    {
        // 左スティックの細かいアナログ入力を取得
        Vector2 stick = player.myPad.leftStick.ReadValue();

     
    // プレイヤーの向いている方向へ水平発射
    if (stick.magnitude < stickDeadZone)
        {
            gunAngle = 0f;
            return;
        }

        // デッドゾーン
        if (stick.magnitude < stickDeadZone)
            return;

        // プレイヤーの向き
        float forward = player.IsFacingLeft() ? -1f : 1f;

        // 向きに合わせて入力を調整
        float x = stick.x * forward;
        float y = stick.y;

        // スティックの角度を精密に計算
        float angle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

        // 前方180度に制限
        gunAngle = Mathf.Clamp(angle, -90f, 90f);
    }

    // 銃とハンマーの向きを更新
    void UpdateWeaponDirection()
    {
        bool left = attacking
            ? attackDirection < 0f
            : player.IsFacingLeft();

        if (gunAttackObject != null)
        {
            Transform gun = gunAttackObject.transform;

            // 銃の位置は変更しない
            gun.localPosition = gunDefaultLocalPos;

            // 親の反転状態を確認
            bool parentFlipped =
                gun.parent != null &&
                gun.parent.lossyScale.x < 0f;

            Vector3 scale = gunDefaultLocalScale;

            bool flip = left != parentFlipped;

            scale.x =
                Mathf.Abs(gunDefaultLocalScale.x) *
                (flip ? -1f : 1f);

            gun.localScale = scale;

            // 照準角度
            float angle = attacking
                ? attackGunAngle
                : 0f;

            float rotationAngle = left
                ? -angle
                : angle;

            if (parentFlipped)
            {
                rotationAngle = -rotationAngle;
            }

            gun.localRotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    rotationAngle
                );
        }

        if (hammerAttackObject != null)
        {
            Transform hammer =
                hammerAttackObject.transform;

            Vector3 pos = hammerDefaultLocalPos;

            pos.x = left
                ? -Mathf.Abs(hammerDefaultLocalPos.x)
                : Mathf.Abs(hammerDefaultLocalPos.x);

            hammer.localPosition = pos;

            bool parentFlipped =
                hammer.parent != null &&
                hammer.parent.lossyScale.x < 0f;

            Vector3 scale = hammerDefaultLocalScale;

            bool flip = left != parentFlipped;

            scale.x =
                Mathf.Abs(hammerDefaultLocalScale.x) *
                (flip ? -1f : 1f);

            hammer.localScale = scale;
        }
    }

    // 攻撃開始
    void StartAttack()
    {
        // 前回のアニメーションを終了
        StopAttackAnimation();

        attacking = true;
        attackExecuted = false;

        attackTimer = 0f;
        cooldownTimer = attackCooldown;

        hitPlayers.Clear();

        bool left = player.IsFacingLeft();

        attackDirection = left ? -1f : 1f;

        if (currentWeapon == WeaponType.Gun)
        {
            UpdateGunAngle();

            attackGunAngle = gunAngle;

            float rad =
                attackGunAngle * Mathf.Deg2Rad;

            attackAimDirection = new Vector2(
                Mathf.Cos(rad) * attackDirection,
                Mathf.Sin(rad)
            ).normalized;

            activeAttackObject = gunAttackObject;

            if (gunSE != null)
            {
                gunSE.Play();
            }
        }
        else
        {
            activeAttackObject = hammerAttackObject;

            if (hammerSE != null)
            {
                hammerSE.Play();
            }
        }

        UpdateWeaponDirection();

        if (activeAttackObject != null)
        {
            activeAttackObject.SetActive(true);
        }

        activeAnimator =
            currentWeapon == WeaponType.Gun
                ? gunAnimator
                : hammerAnimator;

        animationTimer = 0f;

        // アニメーションの終了時間
        animationEndTime =
            currentWeapon == WeaponType.Gun
                ? gunAttackTime
                : hammerAttackTime;

        if (activeAnimator != null)
        {
            activeAnimator.enabled = true;

            // 正常に動いているP_MicroConsentと同じ方式
            activeAnimator.Rebind();
            activeAnimator.Update(0f);

            string animationName =
                currentWeapon == WeaponType.Gun
                    ? gunAnimationName
                    : hammerAnimationName;

            // ステート名を指定して最初から再生
            int stateHash =
                Animator.StringToHash(animationName);

            if (activeAnimator.HasState(0, stateHash))
            {
                activeAnimator.Play(
                    stateHash,
                    0,
                    0f
                );

                activeAnimator.Update(0f);

                AnimatorStateInfo state =
                    activeAnimator.GetCurrentAnimatorStateInfo(0);

                if (state.length > 0f)
                {
                    animationEndTime = state.length;
                }
            }
            else
            {
                Debug.LogWarning(
                    "Animatorステートが見つかりません: " +
                    animationName
                );
            }
        }

        // 攻撃処理が終わる前にアニメーションを消さない
        float minimumTime =
            currentWeapon == WeaponType.Gun
                ? gunFireDelay
                : hammerAttackTime;

        animationEndTime = Mathf.Max(
            animationEndTime,
            minimumTime
        );
    }

    // 攻撃処理
    void UpdateAttack()
    {
        attackTimer += Time.deltaTime;

        if (currentWeapon == WeaponType.Gun)
        {
            if (!attackExecuted &&
                attackTimer >= gunFireDelay)
            {
                FireBullet();
                attackExecuted = true;
            }

            if (attackTimer >= gunAttackTime)
            {
                EndAttack();
            }
        }
        else
        {
            // ハンマー攻撃中は継続して判定
            if (attackTimer >= hammerHitDelay &&
                attackTimer <= hammerAttackTime)
            {
                CheckHammerHit();
            }

            if (attackTimer >= hammerAttackTime)
            {
                EndAttack();
            }
        }
    }

    // 攻撃終了
    void EndAttack()
    {
        attacking = false;
        attackExecuted = false;
        attackTimer = 0f;
    }

    // アニメーション終了判定
    void UpdateAnimation()
    {
        if (activeAttackObject == null)
            return;

        animationTimer += Time.deltaTime;

        if (animationTimer >= animationEndTime)
        {
            StopAttackAnimation();
        }
    }

    // 銃・ハンマーのアニメーションを停止
    void StopAttackAnimation()
    {
        if (activeAnimator != null)
        {
            activeAnimator.enabled = false;
        }

        if (activeAttackObject != null)
        {
            activeAttackObject.SetActive(false);
        }

        activeAttackObject = null;
        activeAnimator = null;

        animationTimer = 0f;
        animationEndTime = 0f;
    }

    // 弾発射
    void FireBullet()
    {
        if (firePoint == null)
            return;

        GameObject bullet =
            new GameObject("GunBullet");

        bullet.transform.position =
            firePoint.position;

        SpriteRenderer sr =
            bullet.AddComponent<SpriteRenderer>();

        sr.sprite = bulletSprite;
        sr.sortingOrder = 10;

        CircleCollider2D col =
            bullet.AddComponent<CircleCollider2D>();

        col.isTrigger = true;
        col.radius = 0.3f;

        // 照準方向を取得
        Vector2 direction = attackAimDirection.normalized;

        // 弾の画像も照準方向に回転
        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        bullet.transform.rotation =
            Quaternion.Euler(0f, 0f, angle);

        BulletData data = new BulletData();

        data.obj = bullet;

        // 弾の移動方向
        data.velocity =
            direction * bulletSpeed;

        data.startPosition =
            bullet.transform.position;

        data.timer = 0f;
        data.slowing = false;
        data.facingLeft = attackDirection < 0f;

        bullets.Add(data);
    }
    // 弾の更新
    void UpdateBullets()
    {
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            BulletData bullet = bullets[i];

            if (bullet.obj == null)
            {
                bullets.RemoveAt(i);
                continue;
            }

            bullet.timer += Time.deltaTime;

            Vector2 position =
                bullet.obj.transform.position;

            float distance =
                Vector2.Distance(
                    bullet.startPosition,
                    position
                );

            if (distance >= bulletDistance)
            {
                bullet.slowing = true;
            }

            if (bullet.slowing)
            {
                bullet.velocity.x =
                    Mathf.MoveTowards(
                        bullet.velocity.x,
                        0f,
                        bulletSlowdown * Time.deltaTime
                    );

                bullet.velocity.y -=
                    bulletGravity * Time.deltaTime;
            }

            Vector2 nextPosition =
                position +
                bullet.velocity * Time.deltaTime;

            CheckBulletHit(
                bullet,
                position,
                nextPosition
            );

            if (bullet.obj == null)
            {
                bullets.RemoveAt(i);
                continue;
            }

            bullet.obj.transform.position =
                nextPosition;

            if (bullet.timer >= bulletLifeTime)
            {
                Destroy(bullet.obj);
                bullets.RemoveAt(i);
            }
        }
    }

    // 弾の当たり判定
    void CheckBulletHit(
        BulletData bullet,
        Vector2 start,
        Vector2 end)
    {
        Vector2 movement = end - start;

        float distance = movement.magnitude;

        if (distance <= 0f)
            return;

        RaycastHit2D[] hits =
            Physics2D.CircleCastAll(
                start,
                0.3f,
                movement.normalized,
                distance
            );

        foreach (RaycastHit2D hit in hits)
        {
            Player_Health hp =
                hit.collider.GetComponentInParent<Player_Health>();

            if (hp == null)
                continue;

            if (IsSelf(hit.collider))
                continue;

            hp.TakeDamage(gunDamage);

            Rigidbody2D rb =
                hp.GetComponent<Rigidbody2D>();

            if (rb == null)
            {
                rb = hp.GetComponentInParent<Rigidbody2D>();
            }

            if (rb != null)
            {
                rb.linearVelocity =
                    new Vector2(
                        bullet.facingLeft
                            ? -gunForce
                            : gunForce,
                        attackUpForce
                    );
            }

            Destroy(bullet.obj);
            bullet.obj = null;

            return;
        }
    }

    // ハンマーの当たり判定
    void CheckHammerHit()
    {
        bool left = attackDirection < 0f;

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                left
                    ? -Mathf.Abs(hammerOffset.x)
                    : Mathf.Abs(hammerOffset.x),
                hammerOffset.y
            );

        Collider2D[] hits =
            Physics2D.OverlapBoxAll(
                center,
                hammerSize,
                0f
            );

        foreach (Collider2D hit in hits)
        {
            Player_Health hp =
                hit.GetComponentInParent<Player_Health>();

            if (hp == null)
                continue;

            if (IsSelf(hit))
                continue;

            if (hitPlayers.Contains(hp))
                continue;

            hitPlayers.Add(hp);

            hp.TakeDamage(hammerDamage);

            Rigidbody2D rb =
                hp.GetComponent<Rigidbody2D>();

            if (rb == null)
            {
                rb = hp.GetComponentInParent<Rigidbody2D>();
            }

            if (rb != null)
            {
                rb.linearVelocity =
                    new Vector2(
                        attackDirection * hammerForce,
                        attackUpForce
                    );
            }
        }
    }

    // 自分自身を攻撃しない
    bool IsSelf(Collider2D hit)
    {
        Player1_con myP1 =
            GetComponentInParent<Player1_con>();

        Player2_con myP2 =
            GetComponentInParent<Player2_con>();

        Player1_con targetP1 =
            hit.GetComponentInParent<Player1_con>();

        Player2_con targetP2 =
            hit.GetComponentInParent<Player2_con>();

        if (myP1 != null && targetP1 == myP1)
            return true;

        if (myP2 != null && targetP2 == myP2)
            return true;

        return false;
    }

    // ハンマー攻撃範囲表示
    void OnDrawGizmosSelected()
    {
        bool left = false;

        if (player != null)
        {
            left = player.IsFacingLeft();
        }

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                left
                    ? -Mathf.Abs(hammerOffset.x)
                    : Mathf.Abs(hammerOffset.x),
                hammerOffset.y
            );

        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(center, hammerSize);
    }
}
/*using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class P_WeaponServer : MonoBehaviour
{
    [Header("プレイヤー")]
    public Player1_con player;

    [Header("武器選択アイコン")]
    public GameObject gunObject;
    public GameObject hammerObject;

    [Header("攻撃アニメーション用オブジェクト")]
    public GameObject gunAttackObject;
    public GameObject hammerAttackObject;

    [Header("攻撃アニメーション")]
    public Animator gunAnimator;
    public Animator hammerAnimator;

    [Header("銃の発射位置")]
    public Transform firePoint;

    [Header("弾の画像")]
    public Sprite bulletSprite;

    [Header("銃の設定")]
    public float bulletSpeed = 18f;
    public float bulletDistance = 8f;
    public float bulletSlowdown = 5f;
    public float bulletGravity = 12f;
    public float bulletLifeTime = 5f;

    [Header("銃の照準")]
    [Range(-90f, 90f)]
    public float gunAngle = 0f;

    [Range(0.05f, 0.9f)]
    public float stickDeadZone = 0.2f;

    [Header("銃の見た目調整")]
    public bool flipGunRight = false;
    public bool flipGunLeft = true;

    public float gunRightRotationOffset = 0f;
    public float gunLeftRotationOffset = 0f;

    [Header("ハンマー攻撃範囲")]
    public Vector2 hammerOffset = new Vector2(1.5f, 0f);
    public Vector2 hammerSize = new Vector2(2f, 1.5f);

    [Header("ダメージ")]
    public int gunDamage = 10;
    public int hammerDamage = 15;

    [Header("吹っ飛ばし")]
    public float gunForce = 20f;
    public float hammerForce = 35f;
    public float attackUpForce = 3f;

    [Header("攻撃時間")]
    public float gunAttackTime = 0.5f;
    public float hammerAttackTime = 0.4f;

    [Header("弾発射タイミング")]
    public float gunFireDelay = 0.15f;

    [Header("ハンマー判定タイミング")]
    public float hammerHitDelay = 0.15f;

    [Header("攻撃クールタイム")]
    public float attackCooldown = 1f;

    [Header("効果音")]
    public AudioSource gunSE;
    public AudioSource hammerSE;

    private enum WeaponType
    {
        Gun,
        Hammer
    }

    private WeaponType currentWeapon = WeaponType.Gun;

    private bool attacking;
    private bool attackExecuted;

    private float attackTimer;
    private float cooldownTimer;

    private float attackDirection;
    private float attackGunAngle;

    private Vector2 attackAimDirection = Vector2.right;

    private float animationTimer;
    private float animationLength;

    private GameObject activeAttackObject;

    private Vector3 gunDefaultLocalPos;
    private Vector3 gunDefaultLocalScale;

    private Vector3 hammerDefaultLocalPos;
    private Vector3 hammerDefaultLocalScale;

    private HashSet<Player_Health> hitPlayers =
        new HashSet<Player_Health>();

    private class BulletData
    {
        public GameObject obj;
        public Vector2 velocity;
        public Vector2 startPosition;

        public float timer;
        public bool slowing;
        public bool facingLeft;
    }

    private List<BulletData> bullets =
        new List<BulletData>();

    void Start()
    {
        if (gunAttackObject != null)
        {
            gunDefaultLocalPos =
                gunAttackObject.transform.localPosition;

            gunDefaultLocalScale =
                gunAttackObject.transform.localScale;

            gunAttackObject.SetActive(false);
        }

        if (hammerAttackObject != null)
        {
            hammerDefaultLocalPos =
                hammerAttackObject.transform.localPosition;

            hammerDefaultLocalScale =
                hammerAttackObject.transform.localScale;

            hammerAttackObject.SetActive(false);
        }

        UpdateWeaponIcons();
    }

    void Update()
    {
        UpdateBullets();
        UpdateAnimation();

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (player == null || player.myPad == null)
            return;

        if (!attacking)
        {
            // Bボタンで武器切り替え
            if (player.myPad.buttonEast.wasPressedThisFrame)
            {
                SwitchWeapon();
            }

            // Yボタンで攻撃
            if (player.myPad.buttonNorth.wasPressedThisFrame &&
                cooldownTimer <= 0f)
            {
                StartAttack();
            }
        }

        UpdateWeaponDirection();

        if (attacking)
        {
            UpdateAttack();
        }
    }

    // 武器切り替え
    void SwitchWeapon()
    {
        if (currentWeapon == WeaponType.Gun)
        {
            currentWeapon = WeaponType.Hammer;
        }
        else
        {
            currentWeapon = WeaponType.Gun;
        }

        gunAngle = 0f;

        UpdateWeaponIcons();
    }

    // 武器アイコン
    void UpdateWeaponIcons()
    {
        if (gunObject != null)
        {
            gunObject.SetActive(
                currentWeapon == WeaponType.Gun
            );
        }

        if (hammerObject != null)
        {
            hammerObject.SetActive(
                currentWeapon == WeaponType.Hammer
            );
        }
    }

    // 左スティックから射撃方向を取得
    void UpdateGunAngle()
    {
        Vector2 stick =
            player.myPad.leftStick.ReadValue();

        // スティックを倒していなければ水平
        if (stick.magnitude < stickDeadZone)
        {
            gunAngle = 0f;
            return;
        }

        // 前方180度に制限
        // スティックの左右成分は絶対値にする
        // 実際の左右方向はプレイヤーの向きで決定
        float x = Mathf.Abs(stick.x);
        float y = stick.y;

        gunAngle =
            Mathf.Atan2(y, x) * Mathf.Rad2Deg;

        gunAngle = Mathf.Clamp(
            gunAngle,
            -90f,
            90f
        );
    }

    // 銃とハンマーの向きを更新
    void UpdateWeaponDirection()
    {
        bool left = attacking
            ? attackDirection < 0f
            : player.IsFacingLeft();

        if (gunAttackObject != null)
        {
            Transform gun = gunAttackObject.transform;


            // 銃の位置はInspectorで設定したまま
            gun.localPosition = gunDefaultLocalPos;

            // 親の反転状態を確認
            bool parentFlipped =
                gun.parent != null &&
                gun.parent.lossyScale.x < 0f;

            // 最終的に左向きならXだけ反転
            Vector3 scale = gunDefaultLocalScale;

            bool flip = left != parentFlipped;

            scale.x = Mathf.Abs(gunDefaultLocalScale.x) *
                (flip ? -1f : 1f);

            gun.localScale = scale;

            // 照準角度
            float angle = attacking
                ? attackGunAngle
                : 0f;

            // 左向きでも上は上、下は下
            float rotationAngle = left
                ? -angle
                : angle;

            // 親が反転している場合は補正
            if (parentFlipped)
            {
                rotationAngle = -rotationAngle;
            }

            gun.localRotation =
                Quaternion.Euler(0f, 0f, rotationAngle);
        }

        if (hammerAttackObject != null)
        {
            Transform hammer = hammerAttackObject.transform;

            Vector3 pos = hammerDefaultLocalPos;

            pos.x = left
                ? -Mathf.Abs(hammerDefaultLocalPos.x)
                : Mathf.Abs(hammerDefaultLocalPos.x);

            hammer.localPosition = pos;

            bool parentFlipped =
                hammer.parent != null &&
                hammer.parent.lossyScale.x < 0f;

            Vector3 scale = hammerDefaultLocalScale;

            bool flip = left != parentFlipped;

            scale.x = Mathf.Abs(hammerDefaultLocalScale.x) *
                (flip ? -1f : 1f);

            hammer.localScale = scale;
        }
    }

    // 攻撃開始
    void StartAttack()
    {
        attacking = true;
        attackExecuted = false;

        attackTimer = 0f;
        cooldownTimer = attackCooldown;

        hitPlayers.Clear();

        bool left = player.IsFacingLeft();

        attackDirection = left ? -1f : 1f;

        if (currentWeapon == WeaponType.Gun)
        {
            UpdateGunAngle();

            attackGunAngle = gunAngle;

            float rad =
                attackGunAngle * Mathf.Deg2Rad;

            attackAimDirection = new Vector2(
                Mathf.Cos(rad) * attackDirection,
                Mathf.Sin(rad)
            ).normalized;

            activeAttackObject = gunAttackObject;

            if (gunSE != null)
                gunSE.Play();
        }
        else
        {
            activeAttackObject = hammerAttackObject;

            if (hammerSE != null)
                hammerSE.Play();
        }

        UpdateWeaponDirection();

        if (activeAttackObject != null)
        {
            activeAttackObject.SetActive(true);
        }

        Animator anim =
            currentWeapon == WeaponType.Gun
                ? gunAnimator
                : hammerAnimator;

        animationTimer = 0f;
        animationLength = 0f;

        if (anim != null)
        {
            anim.Play(0, 0, 0f);
            anim.Update(0f);

            animationLength =
                anim.GetCurrentAnimatorStateInfo(0).length;
        }
    }

    // 攻撃処理
    void UpdateAttack()
    {
        attackTimer += Time.deltaTime;

        if (currentWeapon == WeaponType.Gun)
        {
            if (!attackExecuted &&
                attackTimer >= gunFireDelay)
            {
                FireBullet();
                attackExecuted = true;
            }

            if (attackTimer >= gunAttackTime)
            {
                EndAttack();
            }
        }
        else
        {
            if (!attackExecuted &&
                attackTimer >= hammerHitDelay)
            {
                CheckHammerHit();
                attackExecuted = true;
            }

            if (attackTimer >= hammerAttackTime)
            {
                EndAttack();
            }
        }
    }

    // 攻撃終了
    void EndAttack()
    {
        attacking = false;
        attackExecuted = false;
        attackTimer = 0f;
    }

    // アニメーション終了
    void UpdateAnimation()
    {
        if (activeAttackObject == null)
            return;

        animationTimer += Time.deltaTime;

        if (animationLength > 0f &&
            animationTimer >= animationLength)
        {
            activeAttackObject.SetActive(false);
            activeAttackObject = null;
        }
    }

    // 弾発射
    void FireBullet()
    {
        if (firePoint == null)
            return;

        GameObject bullet =
            new GameObject("GunBullet");

        bullet.transform.position =
            firePoint.position;

        SpriteRenderer sr =
            bullet.AddComponent<SpriteRenderer>();

        sr.sprite = bulletSprite;
        sr.sortingOrder = 10;

        CircleCollider2D col =
            bullet.AddComponent<CircleCollider2D>();

        col.isTrigger = true;
        col.radius = 0.3f;

        BulletData data = new BulletData();

        data.obj = bullet;

        // 銃の照準方向と一致
        data.velocity =
            attackAimDirection * bulletSpeed;

        data.startPosition =
            bullet.transform.position;

        data.timer = 0f;
        data.slowing = false;
        data.facingLeft = attackDirection < 0f;

        bullets.Add(data);
    }

    // 弾の更新
    void UpdateBullets()
    {
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            BulletData bullet = bullets[i];

            if (bullet.obj == null)
            {
                bullets.RemoveAt(i);
                continue;
            }

            bullet.timer += Time.deltaTime;

            Vector2 position =
                bullet.obj.transform.position;

            float distance =
                Vector2.Distance(
                    bullet.startPosition,
                    position
                );

            if (distance >= bulletDistance)
            {
                bullet.slowing = true;
            }

            if (bullet.slowing)
            {
                bullet.velocity.x =
                    Mathf.MoveTowards(
                        bullet.velocity.x,
                        0f,
                        bulletSlowdown * Time.deltaTime
                    );

                bullet.velocity.y -=
                    bulletGravity * Time.deltaTime;
            }

            Vector2 nextPosition =
                position +
                bullet.velocity * Time.deltaTime;

            CheckBulletHit(
                bullet,
                position,
                nextPosition
            );

            if (bullet.obj == null)
            {
                bullets.RemoveAt(i);
                continue;
            }

            bullet.obj.transform.position =
                nextPosition;

            if (bullet.timer >= bulletLifeTime)
            {
                Destroy(bullet.obj);
                bullets.RemoveAt(i);
            }
        }
    }

    // 弾の当たり判定
    void CheckBulletHit(
        BulletData bullet,
        Vector2 start,
        Vector2 end)
    {
        Vector2 movement = end - start;

        float distance = movement.magnitude;

        if (distance <= 0f)
            return;

        RaycastHit2D[] hits =
            Physics2D.CircleCastAll(
                start,
                0.3f,
                movement.normalized,
                distance
            );

        foreach (RaycastHit2D hit in hits)
        {
            Player_Health hp =
                hit.collider.GetComponentInParent<Player_Health>();

            if (hp == null)
                continue;

            if (IsSelf(hit.collider))
                continue;

            hp.TakeDamage(gunDamage);

            Rigidbody2D rb =
                hp.GetComponent<Rigidbody2D>();

            if (rb == null)
            {
                rb = hp.GetComponentInParent<Rigidbody2D>();
            }

            if (rb != null)
            {
                rb.linearVelocity =
                    new Vector2(
                        bullet.facingLeft
                            ? -gunForce
                            : gunForce,
                        attackUpForce
                    );
            }

            Destroy(bullet.obj);
            bullet.obj = null;

            return;
        }
    }

    // ハンマーの当たり判定
    void CheckHammerHit()
    {
        bool left = attackDirection < 0f;

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                left
                    ? -Mathf.Abs(hammerOffset.x)
                    : Mathf.Abs(hammerOffset.x),
                hammerOffset.y
            );

        Collider2D[] hits =
            Physics2D.OverlapBoxAll(
                center,
                hammerSize,
                0f
            );

        foreach (Collider2D hit in hits)
        {
            Player_Health hp =
                hit.GetComponentInParent<Player_Health>();

            if (hp == null)
                continue;

            if (IsSelf(hit))
                continue;

            if (hitPlayers.Contains(hp))
                continue;

            hitPlayers.Add(hp);

            hp.TakeDamage(hammerDamage);

            Rigidbody2D rb =
                hp.GetComponent<Rigidbody2D>();

            if (rb == null)
            {
                rb = hp.GetComponentInParent<Rigidbody2D>();
            }

            if (rb != null)
            {
                rb.linearVelocity =
                    new Vector2(
                        attackDirection * hammerForce,
                        attackUpForce
                    );
            }
        }
    }

    // 自分自身を攻撃しない
    bool IsSelf(Collider2D hit)
    {
        Player1_con myP1 =
            GetComponentInParent<Player1_con>();

        Player2_con myP2 =
            GetComponentInParent<Player2_con>();

        Player1_con targetP1 =
            hit.GetComponentInParent<Player1_con>();

        Player2_con targetP2 =
            hit.GetComponentInParent<Player2_con>();

        if (myP1 != null && targetP1 == myP1)
            return true;

        if (myP2 != null && targetP2 == myP2)
            return true;

        return false;
    }

    // ハンマー攻撃範囲
    void OnDrawGizmosSelected()
    {
        bool left = false;

        if (player != null)
        {
            left = player.IsFacingLeft();
        }

        Vector2 center =
            (Vector2)transform.position +
            new Vector2(
                left
                    ? -Mathf.Abs(hammerOffset.x)
                    : Mathf.Abs(hammerOffset.x),
                hammerOffset.y
            );

        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(center, hammerSize);
    }
}*/
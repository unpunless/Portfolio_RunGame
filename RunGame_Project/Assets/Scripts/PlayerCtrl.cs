using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class PlayerCtrl : MonoBehaviour
{
    Rigidbody2D rb;
    Animator animator;

    public Button JumpBtn;

    float h = 0.0f;
    bool m_TouchLeftHeld = false;
    bool m_TouchRightHeld = false;
    float moveSpeed = 7.0f;

    public float jumpForce = 9;
    public float jumpGravityScale = 1.5f;
    private bool isJumping = false;
    private bool isGrounded = false;
    private Vector2 startPosition;
    int jumpCnt;

    //--- 주인공이 지??밖으�??�갈 ???�도�?막기 ?�한 변??
    Vector3 HalfSize = Vector3.zero;
    //--- 주인공이 지??밖으�??�갈 ???�도�?막기 ?�한 변??

    //--- 주인�?체력 변??
    float m_hp = 3.0f;
    [HideInInspector] public float m_CurHp = 3.0f;
    public Image[] m_hpImage;
    //--- 주인�?체력 변??

    //--- ?�드
    float m_SdOnTime = 0.0f;
    float m_SdDuration = 5.0f;
    public GameObject ShieldObj = null;
    //--- ?�드

    //--- ?�석
    [HideInInspector] public bool IsMagnet = false;
    [HideInInspector] public Coin_Ctrl m_RefCoin = null;
    float m_Magnet_OnTime = 0.0f;
    float m_MagnetDur = 10.0f;
    //--- ?�석

    //-- 거�???
    float m_Giant_OnTime = 0.0f;
    float m_GiantDur = 10.0f;
    public GameObject PlayerObj = null;
    public GameObject GiantObj = null;
    //-- 거�???

    //--- 부??
    [HideInInspector] public bool IsRevive = false;
    public GameObject Player = null;
    //--- 부??

    //--- ?�괴
    public GameObject m_BombPrefab = null;
    //--- ?�괴

    //--- 비행
    [HideInInspector] public bool IsFlying = false;
    float m_Fly_OnTime = 0.0f;
    float m_FlyDur = 10.0f;
    //--- 비행

    //--- ?�피?�업
    [HideInInspector] public bool IsSpeedup = false;
    float m_Speedup_OnTime = 0.0f;
    float m_SpeedupDur = 10.0f;
    //--- ?�피?�업

    //--- 코인 ?�득 2�?
    [HideInInspector] public bool IsDouble = false;
    float m_DoubleCoin_OnTime = 0.0f;
    float m_DoubleCoin_Dur = 10.0f;
    float m_Destroy_OnTime = 0.0f;
    float m_DestroyDur = 3.0f;
    float m_DestroyScanTimer = 0.0f;
    float m_ReviveWindowTimer = 0.0f;
    bool m_IsRevivePending = false;
    float m_OriginalGravityScale = 1.5f;
    Vector3 m_OriginalScale = Vector3.one;
    //--- 코인 ?�득 2�?

    GameObject m_OverlapBlock = null;

    void Awake()
    {
        startPosition = transform.position;
    }

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1.0f; //?�래?�도�?..

        this.rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = startPosition;
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0.0f;
            rb.gravityScale = jumpGravityScale;
            m_OriginalGravityScale = jumpGravityScale;
            isGrounded = true;
            jumpCnt = 0;
        }
        m_OriginalScale = transform.localScale;

        //--- 캐릭?�의 가�?반사?�즈, ?�로 반사?�즈 구하�?
        //?�드??그려�??�프?�이???�이�??�어?�기
        SpriteRenderer sprRend = gameObject.GetComponentInChildren<SpriteRenderer>();
        HalfSize.x = sprRend.bounds.extents.x;
        HalfSize.y = sprRend.bounds.extents.y;
        HalfSize.z = 1.0f;
        //?�드??그려�??�프?�이???�이�??�어?�기

        this.animator = GetComponent<Animator>();

        if (m_hpImage != null)
        {
            foreach (Image hpImage in m_hpImage)
            {
                if (hpImage != null)
                    hpImage.preserveAspect = true;
            }
        }

        Debug.Log("jumpForce" + jumpForce);

        if (JumpBtn != null && JumpBtn.onClick != null)
        {
            JumpBtn.onClick.AddListener(Jump);
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            Jump();
        }

        h = Input.GetAxisRaw("Horizontal");
        if (Mathf.Approximately(h, 0.0f))
            h = (m_TouchRightHeld ? 1.0f : 0.0f) - (m_TouchLeftHeld ? 1.0f : 0.0f); // -1.0f ~ 1.0f

        Update_Skill();

        if (m_IsRevivePending)
        {
            m_ReviveWindowTimer -= Time.deltaTime;
            if (m_ReviveWindowTimer <= 0.0f)
            {
                m_IsRevivePending = false;
                Die();
            }
        }
    }

    public void SetTouchMove(float direction, bool isHeld)
    {
        if (direction < 0.0f)
            m_TouchLeftHeld = isHeld;
        else
            m_TouchRightHeld = isHeld;
    }
    void FixedUpdate()
    {
        if (rb == null)
            return;

        Vector2 velocity = rb.velocity;
        velocity.x = h * moveSpeed;
        if (IsFlying)
            velocity.y = 0.0f;
        rb.velocity = velocity;

        // Clamp the player's full sprite bounds to the visible camera area.
        Vector2 position = rb.position;
        float scaleFactor = m_OriginalScale.x == 0.0f ? 1.0f :
            Mathf.Abs(transform.localScale.x / m_OriginalScale.x);
        float halfWidth = HalfSize.x * scaleFactor;
        float halfHeight = HalfSize.y * scaleFactor;
        float minX = CameraResolution.m_ScreenWMin.x + halfWidth;
        float maxX = CameraResolution.m_ScreenWMax.x - halfWidth;
        float minY = CameraResolution.m_ScreenWMin.y + halfHeight;
        float maxY = CameraResolution.m_ScreenWMax.y - halfHeight;

        const float edgeTolerance = 0.01f;

        if (position.x <= minX + edgeTolerance && rb.velocity.x < 0.0f)
        {
            position.x = minX;
            rb.velocity = new Vector2(0.0f, rb.velocity.y);
        }
        else if (position.x < minX)
        {
            position.x = minX;
        }

        if (position.x >= maxX - edgeTolerance && rb.velocity.x > 0.0f)
        {
            position.x = maxX;
            rb.velocity = new Vector2(0.0f, rb.velocity.y);
        }
        else if (position.x > maxX)
        {
            position.x = maxX;
        }

        if (position.y <= minY + edgeTolerance && rb.velocity.y < 0.0f)
        {
            position.y = minY;
            rb.velocity = new Vector2(rb.velocity.x, 0.0f);
        }
        else if (position.y < minY)
        {
            position.y = minY;
        }

        if (position.y >= maxY - edgeTolerance && rb.velocity.y > 0.0f)
        {
            position.y = maxY;
            rb.velocity = new Vector2(rb.velocity.x, 0.0f);
        }
        else if (position.y > maxY)
        {
            position.y = maxY;
        }

        if (position != rb.position)
            rb.position = position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        UpdateGroundedState(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        UpdateGroundedState(collision);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Tile")
            isGrounded = false;
    }

    private void UpdateGroundedState(Collision2D collision)
    {
        if (collision.gameObject.name != "Tile" || rb == null || rb.velocity.y > 0.05f)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                isGrounded = true;
                isJumping = false;
                jumpCnt = 0;
                return;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.tag == "Obstruction")
        {
            if (m_OverlapBlock != coll.gameObject)
            {
                TakeDamage(1.0f);

                m_OverlapBlock = coll.gameObject;
            }

            Destroy(coll.gameObject);
        }

        else if (coll.tag == "Item")
        {
            if (m_OverlapBlock != coll.gameObject)
            {
                m_hp += 1.0f;
                if (3.0f <= m_hp)
                    m_hp = 3.0f;
                m_CurHp = m_hp;
                HpImageUpdate();

                m_OverlapBlock = coll.gameObject;
            }
            Destroy(coll.gameObject);
        }

        else if (coll.tag == "Coin")
        {
            GameSc_Mgr.Inst.AddCoin(IsDouble ? 10 : 5);
            GameSc_Mgr.Inst.AddScore(10);
            Destroy(coll.gameObject);
        }
    }

    void HpImageUpdate()    // 체력 ?�태 변??
    {
        float a_CacHp = 0.0f;

        for (int ii = 0; ii < m_hpImage.Length; ii++)
        {
            a_CacHp = m_hp - (float)ii;
            if (a_CacHp < 0.0f) a_CacHp = 0.0f; // 마이?�스가 ?�생기게 ?�외처리 구문

            if (1.0f < a_CacHp) a_CacHp = 1.0f;

            if (0.45f < a_CacHp && a_CacHp < 0.55f) a_CacHp = 0.445f;

            m_hpImage[ii].fillAmount = a_CacHp;
        }
    }

    void Jump()
    {
        if (jumpCnt < 1 && isGrounded)
        {
            isJumping = true;
            isGrounded = false;
            jumpCnt++;
            Debug.Log("jumpCtn" + jumpCnt);
            this.animator.SetTrigger("dino_jump");
            rb.velocity = new Vector2(rb.velocity.x, 0.0f);
            rb.AddForce(Vector2.up * this.jumpForce, ForceMode2D.Impulse);
        }
    }

    void MagnetUpdate()
    {
        float magnetForce = 2.0f;

        if (IsMagnet && Time.time - m_Magnet_OnTime < m_MagnetDur)
        {
            GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");

            foreach (GameObject coin in coins)
            {
                Vector3 directionToPlayer = (transform.position - coin.transform.position).normalized;
                coin.transform.Translate(directionToPlayer * Time.deltaTime * magnetForce, Space.World);
            }
        }
        else
        {
            IsMagnet = false;
        }
    }

    public void TakeDamage(float a_Value)
    {
        if (m_hp <= 0.0f || a_Value <= 0.0f)
            return;

        if (0.0f < m_SdOnTime)  //?�드 ?�킬 발동 �?????
            return;

        m_hp = Mathf.Max(0.0f, m_hp - a_Value);
        m_CurHp = m_hp;
        HpImageUpdate();
        if (m_hp <= 0.0f)
            BeginDeathWindow();
    }

    void Revive()
    {
        m_hp = 3.0f;
        m_CurHp = m_hp;
        m_IsRevivePending = false;
        m_ReviveWindowTimer = 0.0f;
        HpImageUpdate();
        if (rb != null)
            rb.velocity = Vector2.zero;
    }

    void BeginDeathWindow()
    {
        bool hasRevive = GlobalValue.m_SkDataList[(int)SkillType.Skill_4].m_CurSkillCount > 0 &&
                         GlobalValue.m_Bag.Exists(skill => skill.m_SkType == SkillType.Skill_4);
        if (!hasRevive)
        {
            Die();
            return;
        }

        m_IsRevivePending = true;
        m_ReviveWindowTimer = 3.0f;
    }

    void Update_Skill()
    {
        {//---- ?�드 ?�태 ?�데?�트
            if (0.0f < m_SdOnTime)
            {
                m_SdOnTime -= Time.deltaTime;
                if (ShieldObj != null && ShieldObj.activeSelf == false)
                    ShieldObj.SetActive(true);
                TakeDamage(0.0f);
            }
            else
            {
                if (ShieldObj != null && ShieldObj.activeSelf == true)
                    ShieldObj.SetActive(false);
            }
        }//---- ?�드 ?�태 ?�데?�트

        {//--- Magnet ?�태 ?�데?�트
            if (0.0f < m_Magnet_OnTime)
            {
                m_Magnet_OnTime -= Time.deltaTime;

                if (m_Magnet_OnTime < 0.0f)
                    m_Magnet_OnTime = 0.0f;

                IsMagnet = true;
            }
            else
            {
                IsMagnet = false;
            }
        }//--- Magnet ?�태 ?�데?�트

        {//---- Giant ?�태 ?�데?�트
            if (0.0f < m_Giant_OnTime)
            {
                m_Giant_OnTime -= Time.deltaTime;
                transform.localScale = m_OriginalScale * 2.0f;
            }
            else
            {
                transform.localScale = m_OriginalScale;
            }
        }//---- Giant ?�태 ?�데?�트

        {//--- Fly ?�태 ?�데?�트
            if (0.0f < m_Fly_OnTime)
            {
                m_Fly_OnTime -= Time.deltaTime;

                if (m_Fly_OnTime < 0.0f)
                    m_Fly_OnTime = 0.0f;

                IsFlying = true;
                if (rb != null)
                    rb.gravityScale = 0.0f;
            }
            else
            {
                IsFlying = false;
                if (rb != null)
                    rb.gravityScale = m_OriginalGravityScale;
            }
        }//--- Fly ?�태 ?�데?�트

        {//--- ?�도 증�? ?�태 ?�데?�트
            if (0.0f < m_Speedup_OnTime)
            {
                m_Speedup_OnTime -= Time.deltaTime;

                if (m_Speedup_OnTime < 0.0f)
                    m_Speedup_OnTime = 0.0f;

                IsSpeedup = true;
            }
            else
            {
                IsSpeedup = false;
            }
        }//--- ?�도 증�? ?�태 ?�데?�트

        {//--- ?�블코인 ?�태 ?�데?�트
            if (0.0f < m_DoubleCoin_OnTime)
            {
                m_DoubleCoin_OnTime -= Time.deltaTime;

                if (m_DoubleCoin_OnTime < 0.0f)
                    m_DoubleCoin_OnTime = 0.0f;

                IsDouble = true;
            }
            else
            {
                IsDouble = false;
            }
        }//--- ?�블코인 ?�태 ?�데?�트

        if (m_Destroy_OnTime > 0.0f)
        {
            m_Destroy_OnTime -= Time.deltaTime;
            m_DestroyScanTimer -= Time.deltaTime;
            if (m_DestroyScanTimer <= 0.0f)
            {
                m_DestroyScanTimer = 0.15f;
                Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position + Vector3.right * 2.0f, 2.5f);
                foreach (Collider2D hit in nearby)
                    if (hit != null && hit.CompareTag("Obstruction"))
                        Destroy(hit.gameObject);
            }
        }
    }
    public bool UseSkill(SkillType a_SkType)
    {
        if (a_SkType < 0 || SkillType.Skill_Count <= a_SkType)
            return false;
        if (m_hp <= 0.0f && a_SkType != SkillType.Skill_4)
            return false;

        if (a_SkType == SkillType.Skill_0)   //체력?�복 1�??�복
        {
            if (m_hp >= 3.0f) return false;
            m_hp = Mathf.Min(3.0f, m_hp + 1.0f);
            m_CurHp = m_hp;
            HpImageUpdate();
        }

        else if (a_SkType == SkillType.Skill_1)  //5초간 ?�간 무적
        {
            if (0.0f < m_SdOnTime)
                return false;

            m_SdOnTime = m_SdDuration;

            GameSc_Mgr.Inst.SkillCoolMethod(a_SkType, m_SdOnTime, m_SdDuration);

        }

        else if (a_SkType == SkillType.Skill_2)  //10초간 ?�석
        {
            if (0.0f < m_Magnet_OnTime)
                return false;

            m_Magnet_OnTime = m_MagnetDur;

            // ?�석 ?�과가 ?�작?�었?�을 ?�림
            IsMagnet = true;
            m_RefCoin = FindObjectOfType<Coin_Ctrl>();

            GameSc_Mgr.Inst.SkillCoolMethod(a_SkType, m_Magnet_OnTime, m_MagnetDur);

        }

        else if (a_SkType == SkillType.Skill_3)  //거�???8초간 거�??��?�?무적)
        {
            if (0.0f < m_Giant_OnTime)
                return false;

            m_Giant_OnTime = m_GiantDur;

            GameSc_Mgr.Inst.SkillCoolMethod(a_SkType, m_Giant_OnTime, m_GiantDur);
        }

        else if (a_SkType == SkillType.Skill_4)  //부??체력3칸으�?부??
        {
            if (m_hp > 0.0f || !m_IsRevivePending)
                return false;
            Revive();
            /*
             * ?�당 ?�킬??가지�??�어갔다?�는 ?�정???�어?�한??
             * ?�당 ?�킬???�번 게임?�서 ?�쓰?�?�는 ?�정???�어?�한??
             * 체력??0???�었?�는 ?�정??받아?�?�한??
             * ?�용??것인지???�???��?�?물어�?것인가.
             * 게임 ?�시?��??�고 3초후??체력??0???�기???�황?�서 ?�어지?�록 ?�정.
             * ?�용?��? ?�는?�고 ???�에??Die()�?Load?�온??
             */
        }

        else if (a_SkType == SkillType.Skill_5)  //?�괴(3초간 ?�의 ?�애�??�괴)
        {
            if (m_Destroy_OnTime > 0.0f) return false;
            m_Destroy_OnTime = m_DestroyDur;
            m_DestroyScanTimer = 0.0f;
            GameSc_Mgr.Inst.SkillCoolMethod(a_SkType, m_Destroy_OnTime, m_DestroyDur);
        }

        else if (a_SkType == SkillType.Skill_6)  //비행(8초간 비행,무적?�님)
        {

            if (0.0f < m_Fly_OnTime)
                return false;

            m_Fly_OnTime = m_FlyDur;
            if (rb != null)
            {
                rb.gravityScale = 0.0f;
                rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(4.0f, jumpForce * 0.5f));
            }

            GameSc_Mgr.Inst.SkillCoolMethod(a_SkType, m_Fly_OnTime, m_FlyDur);
        }

        else if (a_SkType == SkillType.Skill_7)  //?�도 증�? (10초간 2배속)
        {
            if (0.0f < m_Speedup_OnTime)
                return false;

            m_Speedup_OnTime = m_SpeedupDur;

            GameSc_Mgr.Inst.SkillCoolMethod(a_SkType, m_Speedup_OnTime, m_SpeedupDur);
        }

        else if (a_SkType == SkillType.Skill_8)  //코인 ?�득???�어?�는 ??2�?
        {
            if (0.0f < m_DoubleCoin_OnTime)
                return false;

            m_DoubleCoin_OnTime = m_DoubleCoin_Dur;
            GameSc_Mgr.Inst.SkillCoolMethod(a_SkType, m_DoubleCoin_OnTime, m_DoubleCoin_Dur);
        }

        GlobalValue.m_SkDataList[(int)a_SkType].m_CurSkillCount =
            Mathf.Max(0, GlobalValue.m_SkDataList[(int)a_SkType].m_CurSkillCount - 1);
        return true;
    }

    void Die()
    {
        Time.timeScale = 0.0f; //?�시?��?
        GameSc_Mgr.Inst.GameOverFunc();
    }
}

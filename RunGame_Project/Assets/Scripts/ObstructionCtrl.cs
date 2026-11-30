using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ObstrucType
{
    OT_Cactus = 0,
    OT_CactusTwin,
    OT_Cloud,
    OT_UpsetCactus
}

public class ObstructionCtrl : MonoBehaviour
{
    public ObstrucType obstrucType = ObstrucType.OT_Cactus;
    float base_speed;

    Vector3 m_CurPos;           //위치 계산용 변수
    Vector3 m_SpawnPos;         //스폰 위치
    Vector3 m_DirVec;           //이동 방향 계산용 변수

    PlayerCtrl m_RefPlayer = null;
    Bomb_Ctrl m_RefBomb = null;

    // Start is called before the first frame update
    void Start()
    {
        m_RefPlayer = GameObject.FindObjectOfType<PlayerCtrl>();
        m_RefBomb = GameObject.FindObjectOfType<Bomb_Ctrl>();

        m_SpawnPos = this.transform.position;

        // Drop each collectible once; spawning in Update created overlapping trails.
        if (obstrucType == ObstrucType.OT_UpsetCactus)
            GameSc_Mgr.Inst.SpawnHeart(transform.position);
        else
            GameSc_Mgr.Inst.SpawnCoin(transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        Cactus();
        CactusTwin();
        Cloud();
        UpsetCactus();
        CheckOutOfBounds();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Bomb")
        {
            Destroy(this.gameObject);
        }
    }

    void Cactus()
    {
        if (obstrucType == ObstrucType.OT_Cactus)
        {
            MoveLeft(3.0f);
        }
    }

    void CactusTwin()
    {
        if (obstrucType == ObstrucType.OT_CactusTwin)
        {
            MoveLeft(5.0f);
        }
    }

    void Cloud()
    {
        if (obstrucType == ObstrucType.OT_Cloud)
        {
            MoveLeft(3.5f);
        }
    }

    void UpsetCactus()
    {
        if (obstrucType == ObstrucType.OT_UpsetCactus)
        {
            MoveLeft(3.0f);
        }
    }
    void MoveLeft(float speed)
    {
        base_speed = speed;

        m_CurPos = transform.position;
        m_DirVec = Vector3.left; // 왼쪽으로 이동하는 방향 설정

        float speedMultiplier = m_RefPlayer != null && m_RefPlayer.IsSpeedup ? 2.0f : 1.0f;
        m_CurPos += m_DirVec * speed * speedMultiplier * Time.deltaTime; // 입력된 속도로 이동
        transform.position = m_CurPos; // 위치 업데이트
    }

    public void CheckOutOfBounds()
    {
        if (transform.position.x < CameraResolution.m_ScreenWMin.x - 2.0f)
            Destroy(gameObject); // 화면을 벗어나면 삭제
    }
}

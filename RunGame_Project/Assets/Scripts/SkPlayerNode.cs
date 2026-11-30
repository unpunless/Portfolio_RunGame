using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkPlayerNode : MonoBehaviour
{
    [HideInInspector] public SkillType m_SkType = SkillType.Skill_Count;
    [HideInInspector] public int m_CurSkCount = 0;

    public Image m_RootBtnImg;  //Root瑜?踰꾪듉?쇰줈 留뚮뱾?덉쑝誘濡?踰꾪듉 諛깆씠誘몄? ?묎렐??蹂??
    public Text m_ShortcutText; //?⑥텞???띿뒪??
    public Text m_LvText;       //?꾩옱 ?ㅽ궗???덈꺼???쒖떆??以??띿뒪??
    public Text m_SkCountText;  //?ㅽ궗 移댁슫???띿뒪??
    public Image m_SkIconImg;   //罹먮┃???꾩씠肄??대?吏

    // Start is called before the first frame update
    void Start()
    {
        //??踰꾪듉???뚮윭???ㅽ궗???ъ슜?섍쾶 援ы쁽
        Button a_BtnCom = this.GetComponent<Button>();
        if (a_BtnCom != null)
            a_BtnCom.onClick.AddListener(() =>
            {
                if (GlobalValue.m_SkDataList[(int)m_SkType].m_CurSkillCount <= 0)
                    return; //蹂댁쑀?섍퀬 ?덈뒗 ?ㅽ궗 ?뚯쭊?쇰줈 ?ъ슜?????놁쓬

                PlayerCtrl a_Hero = GameObject.FindObjectOfType<PlayerCtrl>();
                if (a_Hero != null && a_Hero.UseSkill(m_SkType))
                    Refresh_UI(m_SkType);
            });

    }//void Start()

    public void InitState(Skill_Info a_SkInfo)
    {
        m_SkType = a_SkInfo.m_SkType;

        // ?붾쾭源?硫붿떆吏 異붽?
        Debug.Log("Loading image for SkType: " + m_SkType);

        m_SkIconImg.sprite = GlobalValue.m_Bag.Find(sk => sk.m_SkType == m_SkType)?.m_IconImg;

        if (m_SkIconImg.sprite != null)
        {
            Debug.Log("Sprite loaded successfully.");
        }
        else
        {
            Debug.LogError("Failed to load sprite for SkType: " + m_SkType);
        }

        m_SkIconImg.preserveAspect = true;
        m_SkIconImg.GetComponent<RectTransform>().sizeDelta = new Vector2(112.0f, 112.0f);

        //?ㅽ봽?쇱씠???ъ씠利??대?吏??鍮꾩쑉??留욊쾶 議곗젙
        m_CurSkCount = a_SkInfo.m_Level;
        m_LvText.text = "Lv " + a_SkInfo.m_Level.ToString();
        m_SkCountText.text = m_CurSkCount.ToString() +
                                    " / " + a_SkInfo.m_Level.ToString();
    }

    public void Refresh_UI(SkillType a_SkType)
    {
        if (m_SkType != a_SkType)
            return;

        m_CurSkCount = GlobalValue.m_SkDataList[(int)m_SkType].m_CurSkillCount;
        if (m_SkCountText != null)
            m_SkCountText.text = m_CurSkCount.ToString() +
                " / " + GlobalValue.m_SkDataList[(int)m_SkType].m_Level.ToString();

        if (m_CurSkCount <= 0)
        {
            if (m_SkIconImg != null)
                m_SkIconImg.color = new Color32(255, 255, 255, 80);

            Destroy(this.gameObject);
        }
    } //public void Refresh_UI(SkillType a_SkType)
}

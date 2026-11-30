using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SkSmallNode : MonoBehaviour
{
    [HideInInspector] public SkillType m_SkType = SkillType.Skill_Count;
    [HideInInspector] public int m_CurSkCount = 0;

    GameObject Ref_ProductNode = null;

    public Text m_LevelText;
    public Image m_SkIconImg;
    public Text m_SkillText;
    public Button m_ExceptBtn;

    // Start is called before the first frame update
    void Start()
    {
        Ref_ProductNode = GameObject.Find("SkProductNode");

        if (m_ExceptBtn != null)
        {
            m_ExceptBtn.onClick.AddListener(() =>
            {
                Store_Mgr storeManager = FindObjectOfType<Store_Mgr>();
                if (storeManager != null)
                    storeManager.RemoveSkill(m_SkType);
            });
        }
    }

    public void InitState(SkillType a_SkType)
    {
        if (a_SkType < SkillType.Skill_0 || SkillType.Skill_Count <= a_SkType)
            return;

        m_SkType = a_SkType;
        m_SkIconImg.sprite = GlobalValue.m_SkDataList[(int)a_SkType].m_IconImg;

        m_SkIconImg.preserveAspect = true;
        RectTransform iconRect = m_SkIconImg.GetComponent<RectTransform>();
        float iconSize = a_SkType == SkillType.Skill_3 ? 150.0f :
            (a_SkType == SkillType.Skill_2 ? 130.0f :
            (a_SkType == SkillType.Skill_8 ? 140.0f : 125.0f));
        iconRect.sizeDelta = new Vector2(iconSize, iconSize);
        iconRect.anchoredPosition = Vector2.zero;

        m_SkillText.text = GlobalValue.m_SkDataList[(int)a_SkType].m_SkillExp;
    }

    public void SkState(int a_Lv = 0)
    {
        m_LevelText.text = a_Lv.ToString() + "/3";
    }
}

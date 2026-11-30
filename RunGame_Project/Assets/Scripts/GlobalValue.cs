using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SkillType
{
    Skill_0 = 0, //healing = 0,
    Skill_1,    //invincibility,
    Skill_2,    //magnet,
    Skill_3,    //gigantic,
    Skill_4,    //Revive,
    Skill_5,    //Destroyer,
    Skill_6,    //flying,
    Skill_7,    //peed_up,
    Skill_8,    //double_coin,
    Skill_Count
}

public class Skill_Info
{
    public string m_Name = "";                  //캐릭터 이름
    public SkillType m_SkType = SkillType.Skill_0;  //캐릭터 타입
    public Vector2 m_IconSize = Vector2.one;        //아이콘의 가로 사이즈, 세로 사이즈
    public int m_Price = 30;   //아이템 기본 가격
    public int m_UpPrice = 30; //업그레이드 가격, 타입에 따라서
    public int m_Level = 0;    //그전엔 Lock, 레벨0 이면 아직 구매 안됨 (구매가 완료되면 레벨 1부터)
    public int m_CurSkillCount = 0;   //사용할 수 있는 스킬 카운트
    //public int m_MaxUsable = 1;     //사용할 수 있는 최대 스킬 카운트는 Level과 같다.
    public string m_SkillExp = "";    //스킬 효과 설명
    public Sprite m_IconImg = null;   //캐릭터 아이템에 사용될 이미지

    public void SetType(SkillType a_SkType)
    {
        m_SkType = a_SkType;

        //TODO 각 스킬별 가격과 효과 세팅

        if (a_SkType == SkillType.Skill_0)
        {
            m_Name = "회복";
            m_IconSize.x = 1.0f;
            m_IconSize.y = 1.0f;

            m_Price = 30;
            m_UpPrice = 30;

            m_SkillExp = "체력 1칸 회복";
            m_IconImg = Resources.Load("Image/SkillImg/Heal", typeof(Sprite)) as Sprite;
        }
        else if (a_SkType == SkillType.Skill_1)   //무적
        {
            m_Name = "무적";
            m_IconSize.x = 1.0f;
            m_IconSize.y = 1.0f;

            m_Price = 100;
            m_UpPrice = 100;

            m_SkillExp = "5초간 무적";
            m_IconImg = Resources.Load("Image/SkillImg/Invincibility", typeof(Sprite)) as Sprite;
        }
        else if (a_SkType == SkillType.Skill_2)   //자석
        {
            m_Name = "자석";
            m_IconSize.x = 1.0f;
            m_IconSize.y = 1.0f;

            m_Price = 20;
            m_UpPrice = 20;

            m_SkillExp = "10초간 코인을 끌어들인다";
            m_IconImg = Resources.Load("Image/SkillImg/Magnet", typeof(Sprite)) as Sprite;
        }
        else if (a_SkType == SkillType.Skill_3)   //거대화
        {
            m_Name = "거대화";
            m_IconSize.x = 1.0f;
            m_IconSize.y = 1.0f;

            m_Price = 200;
            m_UpPrice = 200;

            m_SkillExp = "10초간 거대해진다.";
            m_IconImg = Resources.Load("Image/SkillImg/Gigantic", typeof(Sprite)) as Sprite;
        }
        else if (a_SkType == SkillType.Skill_4)   //부활
        {
            m_Name = "부활";
            m_IconSize.x = 1.0f;
            m_IconSize.y = 1.0f;

            m_Price = 500;
            m_UpPrice = 500;

            m_SkillExp = "체력3칸으로 부활한다.";
            m_IconImg = Resources.Load("Image/SkillImg/Revive", typeof(Sprite)) as Sprite;
        }
        else if (a_SkType == SkillType.Skill_5)   //파괴
        {
            m_Name = "파괴";
            m_IconSize.x = 1.0f;
            m_IconSize.y = 1.0f;

            m_Price = 100;
            m_UpPrice = 100;

            m_SkillExp = "3초간 앞의 장애물을 파괴한다.";
            m_IconImg = Resources.Load("Image/SkillImg/Destroyer", typeof(Sprite)) as Sprite;
        }
        else if (a_SkType == SkillType.Skill_6)   //비행
        {
            m_Name = "비행";
            m_IconSize.x = 1.0f;
            m_IconSize.y = 1.0f;

            m_Price = 150;
            m_UpPrice = 150;

            m_SkillExp = "10초간 비행한다.";
            m_IconImg = Resources.Load("Image/SkillImg/Flying", typeof(Sprite)) as Sprite;
        }
        else if (a_SkType == SkillType.Skill_7)   //속도 증가
        {
            m_Name = "속도 증가";
            m_IconSize.x = 1.0f;
            m_IconSize.y = 1.0f;

            m_Price = 120;
            m_UpPrice = 120;

            m_SkillExp = "10초간 빨라진다.";
            m_IconImg = Resources.Load("Image/SkillImg/Speed_Up", typeof(Sprite)) as Sprite;
        }
        else if (a_SkType == SkillType.Skill_8)   //코인 2배
        {
            m_Name = "더블 코인";
            m_IconSize.x = 1.0f;
            m_IconSize.y = 1.0f;

            m_Price = 80;
            m_UpPrice = 80;

            m_SkillExp = "10초간 코인 획득시 2배로 들어온다.";
            m_IconImg = Resources.Load("Image/SkillImg/Double_Coin", typeof(Sprite)) as Sprite;
        }
    }
}


public class GlobalValue
{
    public static List<Skill_Info> m_SkDataList = new List<Skill_Info>();

    public static List<Skill_Info> m_Bag = new List<Skill_Info>();

    public static List<SkillType> m_SelectedSkills = new List<SkillType>();

    public static int g_PlayTime = 0;
    public static int g_BestScore = 0;
    public static int g_UserCoin = 0;

    public static void LoadGameData()
    {
        if (m_SkDataList.Count <= 0)
        {
            for (int i = 0; i < (int)SkillType.Skill_Count; i++)
            {
                Skill_Info skill = new Skill_Info();
                skill.SetType((SkillType)i);
                m_SkDataList.Add(skill);
            }
        }

        g_PlayTime = PlayerPrefs.GetInt("PlayTime", 0);
        g_BestScore = PlayerPrefs.GetInt("BestScore", 0);
        g_UserCoin = PlayerPrefs.GetInt("UserCoin", 100000000);

        for (int i = 0; i < m_SkDataList.Count; i++)
        {
            string key = string.Format("Skill_Item_{0}", i);
            m_SkDataList[i].m_Level = PlayerPrefs.GetInt(key, 0);
            m_SkDataList[i].m_CurSkillCount = 0;
        }

        m_Bag.Clear();
        m_SelectedSkills.Clear();
        for (int slot = 0; slot < 3; slot++)
        {
            int skillIndex = PlayerPrefs.GetInt(string.Format("SelectedSkill_{0}", slot), -1);
            if (skillIndex < 0 || skillIndex >= m_SkDataList.Count)
                continue;

            Skill_Info skill = m_SkDataList[skillIndex];
            if (skill.m_Level <= 0 || m_Bag.Contains(skill))
                continue;

            m_Bag.Add(skill);
            m_SelectedSkills.Add(skill.m_SkType);
        }
    }

    public static bool SelectedSkill(SkillType selectedType)
    {
        if (selectedType < SkillType.Skill_0 || selectedType >= SkillType.Skill_Count)
            return false;

        Skill_Info skill = m_SkDataList[(int)selectedType];
        if (skill.m_Level <= 0 || m_Bag.Contains(skill) || m_Bag.Count >= 3)
            return false;

        m_Bag.Add(skill);
        m_SelectedSkills.Add(selectedType);
        SaveSelectedSkills();
        return true;
    }

    public static bool RemoveSelectedSkill(SkillType selectedType)
    {
        Skill_Info skill = m_SkDataList.Find(item => item.m_SkType == selectedType);
        if (skill == null || !m_Bag.Remove(skill))
            return false;

        m_SelectedSkills.Remove(selectedType);
        SaveSelectedSkills();
        return true;
    }

    private static void SaveSelectedSkills()
    {
        for (int slot = 0; slot < 3; slot++)
        {
            int skillIndex = slot < m_Bag.Count ? (int)m_Bag[slot].m_SkType : -1;
            PlayerPrefs.SetInt(string.Format("SelectedSkill_{0}", slot), skillIndex);
        }

        PlayerPrefs.Save();
    }
}

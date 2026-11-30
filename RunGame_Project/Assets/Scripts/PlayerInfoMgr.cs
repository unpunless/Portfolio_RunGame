using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerInfoMgr : MonoBehaviour
{
    public Button LobbyBtn;
    public Text m_UserCoinTxt = null;
    public Transform[] m_SelectedSkillSlots;

    void Start()
    {
        GlobalValue.LoadGameData();

        if (LobbyBtn != null)
        {
            LobbyBtn.onClick.AddListener(() =>
            {
                SceneManager.LoadScene("LobbySc");
            });
        }

        if (m_UserCoinTxt != null)
            m_UserCoinTxt.text = "보유 코인 : (" + GlobalValue.g_UserCoin + ")";

        RefreshSelectedSkillSlots();
    }

    void RefreshSelectedSkillSlots()
    {
        if (m_SelectedSkillSlots == null)
            return;

        for (int i = 0; i < m_SelectedSkillSlots.Length; i++)
        {
            Transform slot = m_SelectedSkillSlots[i];
            if (slot == null)
                continue;

            Transform iconTransform = slot.Find("SelectedSkillIcon");
            Image icon;
            if (iconTransform == null)
            {
                GameObject iconObject = new GameObject(
                    "SelectedSkillIcon",
                    typeof(RectTransform),
                    typeof(CanvasRenderer),
                    typeof(Image));
                iconObject.transform.SetParent(slot, false);
                iconObject.transform.SetAsFirstSibling();
                iconTransform = iconObject.transform;

                RectTransform iconRect = iconObject.GetComponent<RectTransform>();
                iconRect.anchorMin = new Vector2(0.5f, 0.5f);
                iconRect.anchorMax = new Vector2(0.5f, 0.5f);
                iconRect.anchoredPosition = new Vector2(0.0f, 30.0f);
                iconRect.sizeDelta = new Vector2(120.0f, 120.0f);
            }

            icon = iconTransform.GetComponent<Image>();
            if (icon == null)
                continue;

            bool hasSkill = i < GlobalValue.m_Bag.Count;
            icon.gameObject.SetActive(hasSkill);
            if (!hasSkill)
                continue;

            Skill_Info skill = GlobalValue.m_Bag[i];
            icon.sprite = skill.m_IconImg;
            icon.preserveAspect = true;
            icon.raycastTarget = false;

            Text levelText = slot.GetComponentInChildren<Text>(true);
            if (levelText != null)
                levelText.text = "Lv" + skill.m_Level;
        }
    }
}

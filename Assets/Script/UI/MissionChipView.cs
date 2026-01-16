using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MPG
{
    public sealed class MissionChipView : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Image bg;
        [SerializeField] private TextMeshProUGUI typeText;
        [SerializeField] private TextMeshProUGUI progressText;

        // 달성/미달성 색 (원하면 Inspector에서 바꿔도 됨)
        [Header("Colors")]
        [SerializeField] private Color normalBg = new Color(0.2f, 0.2f, 0.2f, 0.9f);
        [SerializeField] private Color clearedBg = new Color(0.1f, 0.5f, 0.2f, 0.95f);

        public void Bind(Mission mission)
        {
            if (bg == null) bg = GetComponent<Image>();
            if (typeText == null || progressText == null)
            {
                // 안전장치: 자식 TMP 자동 탐색 (이름 의존 X)
                var tmps = GetComponentsInChildren<TextMeshProUGUI>(true);
                if (tmps.Length >= 2)
                {
                    typeText = tmps[0];
                    progressText = tmps[1];
                }
            }

            if (typeText != null) typeText.text = mission.type;
            if (progressText != null) progressText.text = $"{mission.current}/{mission.target}";

            bool cleared = mission.current >= mission.target;
            if (bg != null) bg.color = cleared ? clearedBg : normalBg;
        }
    }
}

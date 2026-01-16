using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MPG
{
    public sealed class CollectionCellView : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Image bg;
        [SerializeField] private Image monsterImage;
        [SerializeField] private TextMeshProUGUI nameText;

        [Header("Visual")]
        [SerializeField] private float lockedAlpha = 0.35f;
        [SerializeField] private float unlockedAlpha = 1.0f;

        private void Awake()
        {
            if (bg == null) bg = GetComponent<Image>();

            // 인스펙터 누락 대비(자동 연결)
            // Monster/Img 구조에서 Img 찾기
            if (monsterImage == null)
            {
                var monsterTr = transform.Find("Monster");
                if (monsterTr != null)
                {
                    var imgTr = monsterTr.Find("Img");
                    if (imgTr != null)
                        monsterImage = imgTr.GetComponent<Image>();
                }
            }
            // Name/Text 구조에서 Text 찾기
            if (nameText == null)
            {
                var nameTr = transform.Find("Name");
                if (nameTr != null)
                {
                    var textTr = nameTr.Find("Text");
                    if (textTr != null)
                        nameText = textTr.GetComponent<TextMeshProUGUI>();
                }
            }
        }

        /// <summary>
        /// 도감 셀 표시 갱신 (프리팹 인스펙터 설정 유지)
        /// </summary>
        public void Bind(MonsterTemplate t, bool unlocked)
        {
            // 몬스터 이미지 - 스프라이트만 설정 (RectTransform 건드리지 않음)
            if (monsterImage != null)
            {
                if (unlocked)
                {
                    var sprite = t.LoadSprite();
                    if (sprite != null)
                        monsterImage.sprite = sprite;
                }
                // unlocked 여부와 관계없이 이미지는 항상 표시 (프리팹 설정 유지)
            }

            if (nameText != null) nameText.text = unlocked ? t.name : "???";

            float a = unlocked ? unlockedAlpha : lockedAlpha;

            if (bg != null)
            {
                var c = bg.color;
                bg.color = new Color(c.r, c.g, c.b, a);
            }
            if (monsterImage != null)
            {
                var c = monsterImage.color;
                monsterImage.color = new Color(c.r, c.g, c.b, a);
            }
            if (nameText != null)
            {
                var c = nameText.color;
                nameText.color = new Color(c.r, c.g, c.b, a);
            }
        }
    }
}

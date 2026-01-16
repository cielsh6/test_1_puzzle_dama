using UnityEngine;
using UnityEngine.UI;

namespace MPG
{
    public sealed class TabController : MonoBehaviour
    {
        public enum Tab
        {
            Puzzle = 0,
            Garden = 1,
            Collection = 2
        }

        [Header("Panels")]
        [SerializeField] private GameObject puzzlePanel;
        [SerializeField] private GameObject gardenPanel;
        [SerializeField] private GameObject collectionPanel;

        [Header("Buttons")]
        [SerializeField] private Button btnPuzzle;
        [SerializeField] private Button btnGarden;
        [SerializeField] private Button btnCollection;

        [Header("Optional: Button Highlight")]
        [SerializeField] private Image puzzleButtonBg;
        [SerializeField] private Image gardenButtonBg;
        [SerializeField] private Image collectionButtonBg;

        [SerializeField] private Color selectedColor = new Color(0.2f, 0.6f, 1f, 0.35f);
        [SerializeField] private Color normalColor = new Color(0f, 0f, 0f, 0f);

        public Tab CurrentTab { get; private set; } = Tab.Puzzle;

        private void Awake()
        {
            if (btnPuzzle != null) btnPuzzle.onClick.AddListener(() => SwitchTo(Tab.Puzzle));
            if (btnGarden != null) btnGarden.onClick.AddListener(() => SwitchTo(Tab.Garden));
            if (btnCollection != null) btnCollection.onClick.AddListener(() => SwitchTo(Tab.Collection));
        }

        private void Start()
        {
            // 기본 진입: 퍼즐
            SwitchTo(Tab.Puzzle);
        }

        public void SwitchTo(Tab tab)
        {
            CurrentTab = tab;

            if (puzzlePanel != null) puzzlePanel.SetActive(tab == Tab.Puzzle);
            if (gardenPanel != null) gardenPanel.SetActive(tab == Tab.Garden);
            if (collectionPanel != null) collectionPanel.SetActive(tab == Tab.Collection);

            // (선택) 버튼 하이라이트
            if (puzzleButtonBg != null) puzzleButtonBg.color = (tab == Tab.Puzzle) ? selectedColor : normalColor;
            if (gardenButtonBg != null) gardenButtonBg.color = (tab == Tab.Garden) ? selectedColor : normalColor;
            if (collectionButtonBg != null) collectionButtonBg.color = (tab == Tab.Collection) ? selectedColor : normalColor;

            // 탭 전환 때 UI 갱신이 필요하면 이벤트 한번 쏴준다(안전)
            GameEvents.RaiseStateChanged();
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace MPG
{
    public sealed class ItemBarController : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Button rerollButton;
        [SerializeField] private Button clearButton;
        [SerializeField] private ToastUI toast;

        [SerializeField] private ChoiceUIController choiceUI;
        [SerializeField] private PuzzleBoardView boardView;

        private void Start()
        {
            if (choiceUI == null) choiceUI = FindFirstObjectByType<ChoiceUIController>();
            if (boardView == null) boardView = FindFirstObjectByType<PuzzleBoardView>();

            if (rerollButton != null) rerollButton.onClick.AddListener(OnClickReroll);
            if (clearButton != null) clearButton.onClick.AddListener(OnClickClear);
        }

        private void OnClickReroll()
        {
            if (InputGate.Locked) return;

            bool ok = PuzzleItems.UseReroll();
            if (!ok)
            {
                toast?.Show("Not Enough Gold!");
                return;
            }

            // 선택지 즉시 갱신
            choiceUI?.RenderAll();
        }

        private void OnClickClear()
        {
            if (InputGate.Locked) return;

            bool ok = PuzzleItems.UseClear();
            if (!ok)
            {
                toast?.Show("Not Enough Gold!");
                return;
            }

            // 보드 즉시 갱신
            boardView?.Refresh();
        }
    }
}

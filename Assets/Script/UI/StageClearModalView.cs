using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MPG
{
    public sealed class StageClearModalView : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private GameObject root; // 모달 루트(= 이 오브젝트). 비워도 됨
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI rewardGoldText;
        [SerializeField] private TextMeshProUGUI rewardEggText;
        [SerializeField] private Button nextButton;

        private void Awake()
        {
            if (root == null) root = gameObject;

            // 버튼 리스너는 외부(HUDController)에서 설정할 수 있으므로 여기서는 조건부로만
            if (nextButton != null && nextButton.onClick.GetPersistentEventCount() == 0)
                nextButton.onClick.AddListener(OnClickNext);

            // Awake 시점에서는 비활성화하지 않음 (외부에서 생성 후 비활성화함)
        }

        public void Show(int stage, int rewardGold, int rewardEgg)
        {
            if (titleText != null) titleText.text = $"Stage {stage} Clear!";
            if (rewardGoldText != null) rewardGoldText.text = $"+{rewardGold}G";
            if (rewardEggText != null) rewardEggText.text = $"+{rewardEgg}🥚";

            root.SetActive(true);
            InputGate.Lock();
        }

        public void HideImmediate()
        {
            if (root != null) root.SetActive(false);
            InputGate.Unlock();
        }

        private void OnClickNext()
        {
            // 실제 지급 + 다음 스테이지 시작
            PuzzleFlow.NextStage();

            // 모달 닫기
            HideImmediate();

            // UI 갱신 이벤트는 StartStage 내부에서 발행됨(우리가 이전 단계에서 넣었음)

            // 보드/선택지 즉시 갱신(프로토용)
            var board = Object.FindFirstObjectByType<PuzzleBoardView>();
            if (board != null) board.Refresh();

            var choiceUI = Object.FindFirstObjectByType<ChoiceUIController>();
            if (choiceUI != null) choiceUI.RenderAll();

        }
    }
}

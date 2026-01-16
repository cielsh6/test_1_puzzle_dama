using UnityEngine;

namespace MPG
{
    public sealed class PuzzleDebugController : MonoBehaviour
    {
        [SerializeField] private PuzzleBoardView boardView;

        private void Start()
        {
            if (boardView == null) boardView = FindFirstObjectByType<PuzzleBoardView>();
        }

        // Inspector에서 버튼으로 호출하거나, UI Button OnClick에 연결해도 됨
        public void TestPlaceChoice0Center33()
        {
            PuzzleRules.PlaceCentered(3, 3, 0);
            boardView.Refresh();
        }

        public void TestPlaceChoice1Center33()
        {
            PuzzleRules.PlaceCentered(3, 3, 1);
            boardView.Refresh();
        }

        public void TestRefillChoices()
        {
            GameState.Instance.GenerateChoices();
            Debug.Log(GameState.Instance.GetDebugSummary());
        }
    }
}

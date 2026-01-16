using UnityEngine;

namespace MPG
{
    public sealed class BoardHitTester : MonoBehaviour
    {
        [SerializeField] private RectTransform boardRoot;
        [SerializeField] private float cellSize = 48f;
        [SerializeField] private float gap = 4f;
        [SerializeField] private Canvas canvas;

        private void Awake()
        {
            if (canvas == null) canvas = GetComponentInParent<Canvas>();
        }

        public bool TryGetHoverCell(out int r, out int c)
        {
            r = -1; c = -1;
            if (boardRoot == null || canvas == null) return false;

            // 마우스 위치를 boardRoot 로컬로 변환
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    boardRoot, Input.mousePosition, canvas.worldCamera, out var local))
                return false;

            // boardRoot pivot=(0.5, 0.5) 중앙 기준
            // 보드 크기 계산
            float step = cellSize + gap;
            float boardWidth = GameState.COLS * cellSize + (GameState.COLS - 1) * gap;
            float boardHeight = GameState.ROWS * cellSize + (GameState.ROWS - 1) * gap;

            // 중앙 기준 좌표를 좌상단 기준으로 변환
            float x = local.x + boardWidth / 2;
            float y = -local.y + boardHeight / 2;

            if (x < 0 || y < 0) return false;

            int col = Mathf.FloorToInt(x / step);
            int row = Mathf.FloorToInt(y / step);

            if (row < 0 || row >= GameState.ROWS || col < 0 || col >= GameState.COLS) return false;

            // gap 영역 클릭 무시(정확도)
            float inCellX = x % step;
            float inCellY = y % step;
            if (inCellX > cellSize || inCellY > cellSize) return false;

            r = row;
            c = col;
            return true;
        }
    }
}

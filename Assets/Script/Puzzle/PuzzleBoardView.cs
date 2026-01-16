using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

namespace MPG
{
    public sealed class PuzzleBoardView : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private RectTransform boardRoot;     // 그리드가 배치될 부모
        [SerializeField] private GameObject cellPrefab;       // Image(+TMP) 프리팹

        [Header("Layout")]
        [SerializeField] private float cellSize = 24f;
        [SerializeField] private float gap = 4f;

        public void FlashCells(List<(int r, int c)> cells, float duration = 0.4f)
        {
            if (_cells == null) return;

            for (int i = 0; i < cells.Count; i++)
            {
                var (r, c) = cells[i];
                if (r < 0 || r >= GameState.ROWS || c < 0 || c >= GameState.COLS) continue;
                _cells[r, c]?.Flash(duration);
            }
        }

        public RectTransform GetCellRect(int r, int c)
        {
            if (_cells == null) return null;
            var cell = _cells[r, c];
            return cell != null ? (RectTransform)cell.transform : null;
        }

        private CellView[,] _cells;

        private void Start()
        {
            if (boardRoot == null) boardRoot = (RectTransform)transform;
            Build();
            Refresh();
        }

        public void Build()
        {
            // 기존 제거
            if (_cells != null)
            {
                for (int r = 0; r < GameState.ROWS; r++)
                for (int c = 0; c < GameState.COLS; c++)
                    if (_cells[r, c] != null) Destroy(_cells[r, c].gameObject);
            }

            _cells = new CellView[GameState.ROWS, GameState.COLS];

            // 보드 크기 설정
            float width = GameState.COLS * cellSize + (GameState.COLS - 1) * gap;
            float height = GameState.ROWS * cellSize + (GameState.ROWS - 1) * gap;
            boardRoot.sizeDelta = new Vector2(width, height);

            // 보드를 화면 중앙에 배치
            boardRoot.pivot = new Vector2(0.5f, 0.5f);
            boardRoot.anchorMin = new Vector2(0.5f, 0.5f);
            boardRoot.anchorMax = new Vector2(0.5f, 0.5f);
            boardRoot.anchoredPosition = Vector2.zero;

            for (int r = 0; r < GameState.ROWS; r++)
            for (int c = 0; c < GameState.COLS; c++)
            {
                var go = Instantiate(cellPrefab, boardRoot);
                var rt = go.GetComponent<RectTransform>();

                // 보드 중앙 기준으로 셀 배치
                float x = c * (cellSize + gap) - width / 2 + cellSize / 2;
                float y = -r * (cellSize + gap) + height / 2 - cellSize / 2;
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(x, y);
                rt.sizeDelta = new Vector2(cellSize, cellSize);

                var cell = go.GetComponent<CellView>();
                if (cell == null) cell = go.AddComponent<CellView>();
                cell.Init(r, c);

                _cells[r, c] = cell;
            }
        }

        public void Refresh()
        {
            var state = GameState.Instance;
            if (state.grid == null) return;

            for (int r = 0; r < GameState.ROWS; r++)
            for (int c = 0; c < GameState.COLS; c++)
            {
                int v = state.grid[r, c];
                string sym = state.gridSymbols[r, c];
                _cells[r, c].Set(v, sym);
            }
        }

        public void SetPlacementPreview(int centerR, int centerC, BlockChoice choice, bool canPlace)
        {
            ClearPlacementPreview();

            int h = choice.shape.GetLength(0);
            int w = choice.shape.GetLength(1);

            for (int dr = 0; dr < h; dr++)
            for (int dc = 0; dc < w; dc++)
            {
                if (choice.shape[dr, dc] != 1) continue;

                int r = centerR + dr - h / 2;
                int c = centerC + dc - w / 2;

                if (r < 0 || r >= GameState.ROWS || c < 0 || c >= GameState.COLS) continue;

                Color previewColor = canPlace ? new Color(0.5f, 1f, 0.5f, 0.5f) : new Color(1f, 0.5f, 0.5f, 0.5f);
                _cells[r, c].SetPreview(previewColor);
            }
        }

        public void ClearPlacementPreview()
        {
            if (_cells == null) return;

            for (int r = 0; r < GameState.ROWS; r++)
            for (int c = 0; c < GameState.COLS; c++)
            {
                _cells[r, c].ClearPreview();
            }
        }
    }

    public sealed class CellView : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Image image;
        [SerializeField] private TextMeshProUGUI symbolText;

        // ✅ 프리뷰 오버레이 (없으면 런타임에 자동 생성)
        [SerializeField] private Image previewOverlay;

        private int _row;
        private int _col;
        private Coroutine _flashCoroutine;

        private void Awake()
        {
            if (image == null) image = GetComponent<Image>();
            if (symbolText == null) symbolText = GetComponentInChildren<TextMeshProUGUI>();

            // previewOverlay가 인스펙터에 없으면 자동 생성(안전)
            if (previewOverlay == null)
            {
                var go = new GameObject("PreviewOverlay", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(transform, false);

                var rt = (RectTransform)go.transform;
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                previewOverlay = go.GetComponent<Image>();
                previewOverlay.raycastTarget = false;

                // 기본은 숨김
                previewOverlay.gameObject.SetActive(false);
            }
        }

        public void Init(int row, int col)
        {
            _row = row;
            _col = col;
            gameObject.name = $"Cell_{row}_{col}";
        }

        public void Set(int value, string symbol)
        {
            if (image == null) return;

            // 0=빈칸, 1=블록, 2=장애물
            if (value == 0)
            {
                // 빈칸
                image.color = new Color(0.2f, 0.2f, 0.2f, 1f);
                if (symbolText != null) symbolText.text = "";
            }
            else if (value == 1)
            {
                // 블록
                image.color = new Color(0.4f, 0.6f, 0.8f, 1f);
                if (symbolText != null) symbolText.text = symbol;
            }
            else if (value == 2)
            {
                // 장애물
                image.color = new Color(0.3f, 0.3f, 0.3f, 1f);
                if (symbolText != null) symbolText.text = "X";
            }
        }

        public void Flash(float duration)
        {
            if (_flashCoroutine != null)
            {
                StopCoroutine(_flashCoroutine);
            }
            _flashCoroutine = StartCoroutine(FlashCoroutine(duration));
        }

        private IEnumerator FlashCoroutine(float duration)
        {
            Color originalColor = image.color;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                // 노란색으로 플래시
                image.color = Color.Lerp(Color.yellow, originalColor, t);

                yield return null;
            }

            // 클리어된 셀은 빈칸으로 설정
            image.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            if (symbolText != null) symbolText.text = "";

            _flashCoroutine = null;
        }

        /// <summary>
        /// 배치 프리뷰 표시: Color를 직접 받음
        /// </summary>
        public void SetPreview(Color previewColor)
        {
            if (previewOverlay == null) return;

            previewOverlay.gameObject.SetActive(true);
            previewOverlay.color = previewColor;
        }

        public void ClearPreview()
        {
            if (previewOverlay == null) return;
            previewOverlay.gameObject.SetActive(false);
        }
    }
}

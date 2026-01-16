using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MPG
{
    public sealed class MiniBlockRenderer : MonoBehaviour
    {
        [SerializeField] private RectTransform root;
        [SerializeField] private GameObject cellPrefab;
        [SerializeField] private float cellSize = 20f;
        [SerializeField] private float gap = 2f;

        private GameObject[] _cells;

        public void Render(BlockChoice? choiceNullable)
        {
            Clear();

            if (root == null) root = (RectTransform)transform;
            if (choiceNullable == null) return;

            var choice = choiceNullable.Value;
            int h = choice.shape.GetLength(0);
            int w = choice.shape.GetLength(1);

            _cells = new GameObject[h * w];
            int k = 0;

            // root 크기
            float width = w * cellSize + (w - 1) * gap;
            float height = h * cellSize + (h - 1) * gap;
            root.sizeDelta = new Vector2(width, height);

            for (int r = 0; r < h; r++)
            for (int c = 0; c < w; c++)
            {
                if (choice.shape[r, c] != 1) { k++; continue; }

                var go = Instantiate(cellPrefab, root);
                var rt = go.GetComponent<RectTransform>();
                rt.pivot = new Vector2(0, 1);
                rt.anchorMin = new Vector2(0, 1);
                rt.anchorMax = new Vector2(0, 1);
                rt.sizeDelta = new Vector2(cellSize, cellSize);

                float x = c * (cellSize + gap);
                float y = -r * (cellSize + gap);
                rt.anchoredPosition = new Vector2(x, y);

                var img = go.GetComponent<Image>();
                if (img != null) img.raycastTarget = false;

                var tmp = go.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null)
                {
                    string sym = choice.symbols[r, c];
                    tmp.text = string.IsNullOrEmpty(sym) ? "" : sym;
                    tmp.raycastTarget = false;
                }

                _cells[k++] = go;
            }
        }

        private void Clear()
        {
            if (_cells == null) return;
            foreach (var c in _cells) if (c != null) Destroy(c);
            _cells = null;
        }
    }
}

using UnityEngine;

namespace MPG
{
    public sealed class DragProxyView : MonoBehaviour
    {
        [SerializeField] private RectTransform root;
        [SerializeField] private MiniBlockRenderer renderer;

        private Canvas _canvas;

        private void Awake()
        {
            if (root == null) root = (RectTransform)transform;
            _canvas = GetComponentInParent<Canvas>();
            Hide();
        }

        public void Show(BlockChoice choice)
        {
            gameObject.SetActive(true);
            renderer.Render(choice);
            FollowPointer();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void FollowPointer()
        {
            if (_canvas == null) return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)_canvas.transform,
                Input.mousePosition,
                _canvas.worldCamera,
                out var localPos
            );

            // 중심 정렬: pivot 0.5/0.5 가정
            root.anchoredPosition = localPos;
        }
    }
}

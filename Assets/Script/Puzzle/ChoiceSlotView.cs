using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace MPG
{
    public sealed class ChoiceSlotView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private MiniBlockRenderer miniRenderer;
        [SerializeField] private Image backgroundImage;

        public Action<int> onBeginDrag;
        public Action onEndDrag;
        private int _idx;
        private bool _isDragging;
        private bool _isPointerDown;

        private void Awake()
        {
            // Image가 raycast를 받을 수 있도록 설정
            if (backgroundImage == null)
                backgroundImage = GetComponent<Image>();

            if (backgroundImage != null)
            {
                backgroundImage.raycastTarget = true;
                // 투명도를 약간 주어 클릭 가능하게
                if (backgroundImage.color.a < 0.01f)
                    backgroundImage.color = new Color(1, 1, 1, 0.01f);
            }
        }

        public void BindIndex(int idx) => _idx = idx;

        public void Render(BlockChoice? choice)
        {
            if (miniRenderer == null) miniRenderer = GetComponentInChildren<MiniBlockRenderer>();
            if (miniRenderer != null)
                miniRenderer.Render(choice);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPointerDown = true;
            Debug.Log($"ChoiceSlot {_idx} clicked!");

            // 즉시 드래그 시작 (EventSystem의 drag threshold를 우회)
            if (!_isDragging)
            {
                _isDragging = true;
                Debug.Log($"ChoiceSlot {_idx} drag started from click!");
                onBeginDrag?.Invoke(_idx);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPointerDown = false;

            if (_isDragging)
            {
                _isDragging = false;
                Debug.Log($"ChoiceSlot {_idx} drag ended from pointer up!");
                onEndDrag?.Invoke();
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!_isDragging)
            {
                _isDragging = true;
                Debug.Log($"ChoiceSlot {_idx} drag started from OnBeginDrag!");
                onBeginDrag?.Invoke(_idx);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            // 드래그 중에는 아무것도 하지 않음 (ChoiceUIController.Update에서 처리)
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_isDragging)
            {
                _isDragging = false;
                Debug.Log($"ChoiceSlot {_idx} drag ended from OnEndDrag!");
                onEndDrag?.Invoke();
            }
        }
    }
}

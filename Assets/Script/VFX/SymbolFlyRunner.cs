using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace MPG
{
    public sealed class SymbolFlyRunner : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI flyIconPrefab;
        [SerializeField] private RectTransform container; // 보통 VFXRoot(캔버스 하위)
        [SerializeField] private float duration = 1.0f;

        private Canvas _canvas;

        private void Awake()
        {
            _canvas = GetComponentInParent<Canvas>();
        }

        public void PlayFly(
            RectTransform fromCellRect,
            RectTransform toMissionChipRect,
            string symbol,
            Action onArrive)
        {
            Debug.Log($"[SymbolFly] PlayFly called: symbol={symbol}");

            if (flyIconPrefab == null)
            {
                Debug.LogError("[SymbolFly] flyIconPrefab is null!");
                onArrive?.Invoke();
                return;
            }
            if (container == null)
            {
                Debug.LogError("[SymbolFly] container is null!");
                onArrive?.Invoke();
                return;
            }
            if (_canvas == null)
            {
                Debug.LogError("[SymbolFly] _canvas is null!");
                onArrive?.Invoke();
                return;
            }
            if (fromCellRect == null)
            {
                Debug.LogError("[SymbolFly] fromCellRect is null!");
                onArrive?.Invoke();
                return;
            }
            if (toMissionChipRect == null)
            {
                Debug.LogError("[SymbolFly] toMissionChipRect is null!");
                onArrive?.Invoke();
                return;
            }

            Debug.Log($"[SymbolFly] Starting coroutine for {symbol}");
            StartCoroutine(CoFly(fromCellRect, toMissionChipRect, symbol, onArrive));
        }

        private IEnumerator CoFly(
            RectTransform from,
            RectTransform to,
            string symbol,
            Action onArrive)
        {
            // 시작점/도착점: 월드 → 스크린 → container 로컬
            Vector2 start = WorldCenterToContainerLocal(from);
            Vector2 end = WorldCenterToContainerLocal(to);

            Debug.Log($"[SymbolFly] CoFly start={start}, end={end}, symbol={symbol}");

            var icon = Instantiate(flyIconPrefab, container);
            if (icon == null)
            {
                Debug.LogError("[SymbolFly] Failed to instantiate flyIconPrefab!");
                onArrive?.Invoke();
                yield break;
            }

            icon.raycastTarget = false;
            icon.text = symbol;

            // 스케일 및 활성화 보장
            icon.gameObject.SetActive(true);
            var rt = (RectTransform)icon.transform;
            rt.localScale = Vector3.one;
            rt.anchoredPosition = start;

            Debug.Log($"[SymbolFly] Icon created: name={icon.gameObject.name}, active={icon.gameObject.activeInHierarchy}, pos={rt.anchoredPosition}");

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / duration);

                // 가벼운 이징
                float eased = 1f - Mathf.Pow(1f - u, 3f);

                rt.anchoredPosition = Vector2.Lerp(start, end, eased);
                yield return null;
            }

            Debug.Log($"[SymbolFly] Fly complete for {symbol}");
            Destroy(icon.gameObject);
            onArrive?.Invoke();
        }

        private Vector2 WorldCenterToContainerLocal(RectTransform rt)
        {
            Vector3 world = rt.TransformPoint(rt.rect.center);
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(_canvas.worldCamera, world);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                container, screen, _canvas.worldCamera, out var local);
            return local;
        }
    }
}

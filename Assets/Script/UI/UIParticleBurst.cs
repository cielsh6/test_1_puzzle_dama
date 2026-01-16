using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MPG
{
    public sealed class UIParticleBurst : MonoBehaviour
    {
        [SerializeField] private Image dotPrefab;
        [SerializeField] private RectTransform container; // 캔버스 하위 레이어(예: UIRoot)
        [SerializeField] private float life = 0.5f;
        [SerializeField] private int count = 6;
        [SerializeField] private float speed = 140f;

        private Canvas _canvas;

        private void Awake()
        {
            _canvas = GetComponentInParent<Canvas>();
        }

        public void BurstAtCell(RectTransform cellRect)
        {
            if (dotPrefab == null || container == null || cellRect == null || _canvas == null) return;

            // 셀 중심의 "스크린 좌표" → 컨테이너 로컬 좌표로 변환
            Vector3 worldCenter = cellRect.TransformPoint(cellRect.rect.center);
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(_canvas.worldCamera, worldCenter);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                container, screen, _canvas.worldCamera, out var localPos);

            for (int i = 0; i < count; i++)
            {
                var dot = Instantiate(dotPrefab, container);
                var rt = (RectTransform)dot.transform;
                rt.anchoredPosition = localPos;

                // 랜덤 방향/속도
                Vector2 dir = Random.insideUnitCircle.normalized;
                float spd = speed * Random.Range(0.7f, 1.1f);

                StartCoroutine(CoMoveFade(dot, dir * spd, life));
            }
        }

        private IEnumerator CoMoveFade(Image dot, Vector2 vel, float duration)
        {
            var rt = (RectTransform)dot.transform;
            float t = 0f;
            Color c = dot.color;

            while (t < duration)
            {
                t += Time.deltaTime;
                float dt = Time.deltaTime;

                rt.anchoredPosition += vel * dt;
                vel *= 0.92f; // 감쇠

                float a = Mathf.Lerp(1f, 0f, t / duration);
                dot.color = new Color(c.r, c.g, c.b, a);

                yield return null;
            }

            Destroy(dot.gameObject);
        }
    }

}
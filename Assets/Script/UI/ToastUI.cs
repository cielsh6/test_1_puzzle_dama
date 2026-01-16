using TMPro;
using UnityEngine;

namespace MPG
{
    public sealed class ToastUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI toastText;
        [SerializeField] private float duration = 1.3f;

        private void Awake()
        {
            // 시작할 때 텍스트만 숨김 (ToastRoot는 활성 상태 유지)
            if (toastText != null)
                toastText.gameObject.SetActive(false);
        }

        public void Show(string msg)
        {
            if (toastText == null)
            {
                Debug.LogWarning("[ToastUI] toastText reference is missing.");
                return;
            }

            // ToastRoot(이 게임오브젝트)가 비활성화 상태면 활성화
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);

            toastText.text = msg;
            toastText.gameObject.SetActive(true);

            // 기존 예약된 Hide 취소 후 새로 예약
            CancelInvoke(nameof(Hide));
            Invoke(nameof(Hide), duration);
        }

        private void Hide()
        {
            if (toastText != null)
                toastText.gameObject.SetActive(false);
        }
    }
}

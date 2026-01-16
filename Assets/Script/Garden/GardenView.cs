using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MPG
{
    public sealed class GardenView : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button btnHatch;
        [SerializeField] private Button btnFeed;
        [SerializeField] private Button btnTap;
        [SerializeField] private Button btnWatch;

        [Header("Texts")]
        [SerializeField] private TextMeshProUGUI activeMonsterText;
        [SerializeField] private TextMeshProUGUI speechBubbleText;

        [Header("Monster Image")]
        [SerializeField] private Image activeMonsterImage;

        [Header("List")]
        [SerializeField] private RectTransform monsterListRoot;
        [SerializeField] private Button monsterThumbButtonPrefab;

        [Header("Optional")]
        [SerializeField] private ToastUI toast;

        private Coroutine _speechCo;

        private void OnEnable()
        {
            GameEvents.StateChanged += Refresh;
        }

        private void OnDisable()
        {
            GameEvents.StateChanged -= Refresh;
        }

        private void Start()
        {
            if (toast == null) toast = FindFirstObjectByType<ToastUI>();

            if (btnHatch != null) btnHatch.onClick.AddListener(OnClickHatch);
            if (btnFeed != null) btnFeed.onClick.AddListener(OnClickFeed);
            if (btnTap != null) btnTap.onClick.AddListener(() => SayRandomLine());
            if (btnWatch != null) btnWatch.onClick.AddListener(() => SayRandomLine());

            if (speechBubbleText != null) speechBubbleText.gameObject.SetActive(false);

            Refresh();
        }

        private void OnClickHatch()
        {
            if (InputGate.Locked) return;

            if (!GardenController.TryHatch(out _))
            {
                toast?.Show("Not enough material (10 Egg)");
                return;
            }

            // 새 몬스터가 active가 됐으니 UI 갱신
            Refresh();
        }

        private void OnClickFeed()
        {
            if (InputGate.Locked) return;

            var r = GardenController.TryFeed();
            switch (r)
            {
                case GardenController.FeedResult.NoMonster:
                    toast?.Show("No monster!");
                    break;
                case GardenController.FeedResult.NoGold:
                    toast?.Show("Not enough gold!");
                    break;
                case GardenController.FeedResult.MaxLevel:
                    toast?.Show("Max Level!");
                    break;
                case GardenController.FeedResult.LevelUp:
                    toast?.Show("Level Up!");
                    break;
                case GardenController.FeedResult.Success:
                    // 조용히 갱신만 해도 OK
                    break;
            }

            Refresh();
        }

        private void SayRandomLine()
        {
            var state = GameState.Instance;
            if (!state.HasActiveMonster)
            {
                toast?.Show("No monster!");
                return;
            }

            var m = state.GetActiveMonster();
            string line = GardenController.GetRandomLineFor(m.emoji);
            ShowSpeech($"{m.emoji} {line}");
        }

        private void ShowSpeech(string msg)
        {
            if (speechBubbleText == null) return;

            speechBubbleText.text = msg;
            speechBubbleText.gameObject.SetActive(true);

            if (_speechCo != null) StopCoroutine(_speechCo);
            _speechCo = StartCoroutine(CoHideSpeech());
        }

        private IEnumerator CoHideSpeech()
        {
            yield return new WaitForSeconds(2f);
            if (speechBubbleText != null) speechBubbleText.gameObject.SetActive(false);
            _speechCo = null;
        }

        public void Refresh()
        {
            var state = GameState.Instance;

            // Active 표시
            if (!state.HasActiveMonster)
            {
                if (activeMonsterText != null)
                    activeMonsterText.text = "No monster\n(Need 10 Egg)";

                SetActiveMonsterImage(null);
            }
            else
            {
                var m = state.GetActiveMonster();

                if (activeMonsterText != null)
                    activeMonsterText.text = $"{m.emoji} {m.name}\nLv.{m.level}  EXP {m.exp}/{m.maxExp}";

                SetActiveMonsterImage(m.GetSprite());
            }

            // 리스트 재생성(프로토: 간단하게 통째로 rebuild)
            RebuildMonsterList();
        }

        /// <summary>
        /// 활성 몬스터 이미지를 설정합니다.
        /// </summary>
        /// <param name="sprite">표시할 Sprite (null이면 이미지 숨김)</param>
        private void SetActiveMonsterImage(Sprite sprite)
        {
            if (activeMonsterImage == null) return;

            if (sprite == null)
            {
                activeMonsterImage.gameObject.SetActive(false);
            }
            else
            {
                activeMonsterImage.sprite = sprite;
                activeMonsterImage.gameObject.SetActive(true);
            }
        }

        private void RebuildMonsterList()
        {
            if (monsterListRoot == null || monsterThumbButtonPrefab == null) return;

            // 기존 제거
            for (int i = monsterListRoot.childCount - 1; i >= 0; i--)
                Destroy(monsterListRoot.GetChild(i).gameObject);

            var state = GameState.Instance;

            for (int i = 0; i < state.monsters.Count; i++)
            {
                int idx = i;
                var m = state.monsters[i];

                var btn = Instantiate(monsterThumbButtonPrefab, monsterListRoot);

                // 썸네일 이미지 설정
                var img = btn.GetComponentInChildren<Image>(true);
                if (img != null)
                {
                    var sprite = m.GetSprite();
                    if (sprite != null)
                        img.sprite = sprite;
                }

                btn.onClick.AddListener(() =>
                {
                    state.SetActiveMonsterIndex(idx);
                    GameEvents.RaiseStateChanged();
                });
            }
        }
    }
}

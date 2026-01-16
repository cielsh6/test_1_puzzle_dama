using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MPG
{
    public sealed class HUDView : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private TextMeshProUGUI goldText;
        [SerializeField] private TextMeshProUGUI eggText;
        [SerializeField] private TextMeshProUGUI stageText;

        [SerializeField] private RectTransform missionArea;
        [SerializeField] private MissionChipView missionChipPrefab;

        private readonly List<MissionChipView> _chips = new List<MissionChipView>(4);
        private bool _initialized;

        private void OnEnable()
        {
            GameEvents.StageStarted += OnStageStarted;
            GameEvents.StateChanged += Refresh;
        }

        private void OnDisable()
        {
            GameEvents.StageStarted -= OnStageStarted;
            GameEvents.StateChanged -= Refresh;
        }

        private void Start()
        {
            // 이미 초기화되었으면 스킵 (이벤트로 이미 호출된 경우)
            if (_initialized) return;

            BuildMissionChips();
            Refresh();
            _initialized = true;
        }

        private void OnStageStarted()
        {
            BuildMissionChips();
            Refresh();
            _initialized = true;
        }

        private void BuildMissionChips()
        {
            // 기존 칩 리스트 클리어
            _chips.Clear();

            var state = GameState.Instance;

            if (missionArea == null || missionChipPrefab == null)
                return;

            // missionArea의 모든 자식 오브젝트 즉시 제거 (중복 방지)
            for (int i = missionArea.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(missionArea.GetChild(i).gameObject);
            }

            for (int i = 0; i < state.missions.Count; i++)
            {
                var chip = Instantiate(missionChipPrefab, missionArea);
                _chips.Add(chip);
            }
        }

        public void Refresh()
        {
            var state = GameState.Instance;

            if (goldText != null) goldText.text = $"Gold: {state.Gold}";
            if (eggText != null) eggText.text = $"Egg: {state.Material}";
            if (stageText != null) stageText.text = $"Stage {state.CurrentStage}";

            // 미션칩 내용 갱신
            for (int i = 0; i < _chips.Count; i++)
            {
                if (_chips[i] == null) continue;
                if (i >= state.missions.Count) continue;
                _chips[i].Bind(state.missions[i]);
            }
        }

        public RectTransform GetMissionChipRect(string symbolType)
        {
            var state = GameState.Instance;

            // 칩이 없으면 즉시 생성 시도
            if (_chips.Count == 0 && state.missions.Count > 0)
            {
                Debug.LogWarning("[HUDView] _chips is empty but missions exist. Rebuilding chips now.");
                BuildMissionChips();
            }

            for (int i = 0; i < state.missions.Count && i < _chips.Count; i++)
            {
                if (state.missions[i].type == symbolType && _chips[i] != null)
                    return (RectTransform)_chips[i].transform;
            }

            Debug.LogWarning($"[HUDView] No mission chip found for symbol '{symbolType}'. missions.Count={state.missions.Count}, _chips.Count={_chips.Count}");
            return null;
        }

    }
}

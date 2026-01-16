using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MPG
{
    /// <summary>
    /// HUD를 자동으로 생성하고 관리하는 컨트롤러
    /// </summary>
    public sealed class HUDController : MonoBehaviour
    {
        [Header("Mission Settings")]
        [SerializeField] private GameObject missionChipPrefab; // MissionChipPrefab 참조
        [SerializeField] private GameObject stageClearModalPrefab; // StageClearModal 프리팹 참조
        [SerializeField] private Color normalBg = new Color(0.2f, 0.2f, 0.2f, 0.9f);
        [SerializeField] private Color clearedBg = new Color(0.1f, 0.5f, 0.2f, 0.95f);

        private readonly List<MissionChip> _chips = new List<MissionChip>(4);
        private Transform _missionArea; // HUDRoot 아래의 기존 MissionArea 참조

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
            // 프리팹이 설정되지 않았다면 에디터에서만 자동으로 로드 시도
            #if UNITY_EDITOR
            if (missionChipPrefab == null)
            {
                missionChipPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/MissionChipPrefab.prefab");
                if (missionChipPrefab == null)
                {
                    Debug.LogError("HUDController: MissionChipPrefab not found at Assets/Prefabs/MissionChipPrefab.prefab. Please assign it in the inspector.");
                }
            }

            if (stageClearModalPrefab == null)
            {
                stageClearModalPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/StageClearModal.prefab");
                if (stageClearModalPrefab == null)
                {
                    Debug.LogError("HUDController: StageClearModal not found at Assets/Prefabs/StageClearModal.prefab. Please assign it in the inspector.");
                }
            }
            #endif

            // 미션칩 생성은 HUDView에서 담당
            // FindOrCreateMissionArea();
            CreateStageClearModalFromPrefab();
            // OnStageStarted();
            // Refresh();
        }

        private void CreateStageClearModalFromPrefab()
        {
            // StageClearModalView가 이미 있는지 확인 (비활성화된 것도 포함)
            var existingModal = FindFirstObjectByType<StageClearModalView>(FindObjectsInactive.Include);
            if (existingModal != null)
            {
                Debug.Log("HUDController: StageClearModalView already exists");
                return;
            }

            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("HUDController: Canvas not found for modal");
                return;
            }

            if (stageClearModalPrefab != null)
            {
                // 프리팹에서 인스턴스 생성
                var modalObj = Instantiate(stageClearModalPrefab, canvas.transform);
                modalObj.name = "StageClearModal"; // (Clone) 제거

                // RectTransform 설정 (캔버스 전체를 덮도록)
                var modalRt = modalObj.GetComponent<RectTransform>();
                if (modalRt != null)
                {
                    modalRt.anchorMin = Vector2.zero;
                    modalRt.anchorMax = Vector2.one;
                    modalRt.sizeDelta = Vector2.zero;
                    modalRt.anchoredPosition = Vector2.zero;
                }

                // 루트의 Image 컴포넌트를 투명하게 설정 (또는 어두운 배경으로)
                var rootImage = modalObj.GetComponent<Image>();
                if (rootImage != null)
                {
                    rootImage.color = new Color(0, 0, 0, 0.8f); // 어두운 반투명 배경
                    rootImage.raycastTarget = true; // 클릭 차단
                }

                // ModalBG의 raycastTarget 비활성화 (중복 방지)
                var modalBG = modalObj.transform.Find("ModalBG");
                if (modalBG != null)
                {
                    var bgImage = modalBG.GetComponent<Image>();
                    if (bgImage != null)
                    {
                        bgImage.raycastTarget = false;
                    }
                }

                // StageClearModalView 컴포넌트 확인 및 설정
                var modal = modalObj.GetComponent<StageClearModalView>();
                if (modal == null)
                {
                    modal = modalObj.AddComponent<StageClearModalView>();

                    // 프리팹의 자식 오브젝트들 찾아서 리플렉션으로 설정
                    var modalType = typeof(StageClearModalView);
                    var rootField = modalType.GetField("root", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var titleField = modalType.GetField("titleText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var goldField = modalType.GetField("rewardGoldText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var eggField = modalType.GetField("rewardEggText", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var buttonField = modalType.GetField("nextButton", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                    if (rootField != null) rootField.SetValue(modal, modalObj);

                    // 프리팹 구조에서 찾기
                    var titleText = modalObj.transform.Find("ModalCard/TitleText")?.GetComponent<TextMeshProUGUI>();
                    var goldText = modalObj.transform.Find("ModalCard/RewardGoldText")?.GetComponent<TextMeshProUGUI>();
                    var eggText = modalObj.transform.Find("ModalCard/RewardEggText")?.GetComponent<TextMeshProUGUI>();
                    var button = modalObj.transform.Find("ModalCard/NextButton")?.GetComponent<Button>();

                    if (titleField != null && titleText != null) titleField.SetValue(modal, titleText);
                    if (goldField != null && goldText != null) goldField.SetValue(modal, goldText);
                    if (eggField != null && eggText != null) eggField.SetValue(modal, eggText);
                    if (buttonField != null && button != null) buttonField.SetValue(modal, button);

                    // 버튼 리스너 설정
                    if (button != null)
                    {
                        var onClickNextMethod = modalType.GetMethod("OnClickNext", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (onClickNextMethod != null)
                        {
                            button.onClick.AddListener(() => onClickNextMethod.Invoke(modal, null));
                        }
                    }
                }

                // 초기에는 비활성화
                modalObj.SetActive(false);

                Debug.Log("HUDController: StageClearModal created from prefab successfully");
            }
            else
            {
                Debug.LogError("HUDController: stageClearModalPrefab is not assigned!");
            }
        }

        private void FindOrCreateMissionArea()
        {
            // HUDRoot 찾기
            var hudRoot = GameObject.Find("HUDRoot");
            if (hudRoot == null)
            {
                Debug.LogWarning("HUDController: HUDRoot not found in scene. Trying to find MissionArea directly...");

                // MissionArea 직접 찾기
                var missionAreaObj = GameObject.Find("MissionArea");
                if (missionAreaObj != null)
                {
                    _missionArea = missionAreaObj.transform;
                    Debug.Log("HUDController: Found MissionArea directly");
                    return;
                }

                Debug.LogError("HUDController: Neither HUDRoot nor MissionArea found. Cannot create mission chips.");
                return;
            }

            // HUDRoot 아래의 MissionArea 찾기
            _missionArea = hudRoot.transform.Find("MissionArea");
            if (_missionArea == null)
            {
                Debug.LogError("HUDController: MissionArea not found under HUDRoot");
                return;
            }

            Debug.Log($"HUDController: Using existing MissionArea at {_missionArea.name}");
        }

        private void OnStageStarted()
        {
            // 미션칩 생성은 HUDView에서 담당 (GetMissionChipRect 연동 때문)
            // BuildMissionChips();
            // Refresh();
        }

        private void BuildMissionChips()
        {
            // 기존 칩 제거
            foreach (var chip in _chips)
                if (chip != null && chip.root != null) Destroy(chip.root.gameObject);
            _chips.Clear();

            if (_missionArea == null) return;

            var state = GameState.Instance;

            for (int i = 0; i < state.missions.Count; i++)
            {
                var chip = CreateMissionChip();
                _chips.Add(chip);
            }

            Debug.Log($"HUDController: Created {_chips.Count} mission chips");
        }

        private MissionChip CreateMissionChip()
        {
            if (missionChipPrefab == null)
            {
                Debug.LogError("HUDController: missionChipPrefab is not assigned!");
                return null;
            }

            // 프리팹에서 인스턴스 생성
            var chipObj = Instantiate(missionChipPrefab, _missionArea);
            chipObj.name = "MissionChip"; // (Clone) 제거

            // RectTransform 추가 (프리팹이 Transform만 있을 수 있음)
            var rt = chipObj.GetComponent<RectTransform>();
            if (rt == null)
            {
                rt = chipObj.AddComponent<RectTransform>();
            }

            // 자식에서 BG, TypeText, ProgressText 찾기
            var bgObj = chipObj.transform.Find("BG");
            var typeTextObj = chipObj.transform.Find("TypeText");
            var progressTextObj = chipObj.transform.Find("ProgressText");

            Image bg = null;
            if (bgObj != null)
            {
                bg = bgObj.GetComponent<Image>();
                if (bg == null) bg = bgObj.gameObject.AddComponent<Image>();
                bg.color = normalBg;
            }

            TextMeshProUGUI typeText = null;
            if (typeTextObj != null)
            {
                typeText = typeTextObj.GetComponent<TextMeshProUGUI>();
            }

            TextMeshProUGUI progressText = null;
            if (progressTextObj != null)
            {
                progressText = progressTextObj.GetComponent<TextMeshProUGUI>();
            }

            if (bg == null || typeText == null || progressText == null)
            {
                Debug.LogWarning($"HUDController: MissionChipPrefab missing components. BG={bg != null}, TypeText={typeText != null}, ProgressText={progressText != null}");
            }

            return new MissionChip
            {
                root = rt,
                bg = bg,
                typeText = typeText,
                progressText = progressText
            };
        }

        public void Refresh()
        {
            var state = GameState.Instance;

            for (int i = 0; i < _chips.Count; i++)
            {
                if (_chips[i] == null || _chips[i].root == null) continue;
                if (i >= state.missions.Count) continue;

                var chip = _chips[i];
                var mission = state.missions[i];

                if (chip.typeText != null) chip.typeText.text = mission.type;
                if (chip.progressText != null) chip.progressText.text = $"{mission.current}/{mission.target}";

                bool cleared = mission.current >= mission.target;
                if (chip.bg != null) chip.bg.color = cleared ? clearedBg : normalBg;
            }
        }

        private class MissionChip
        {
            public RectTransform root;
            public Image bg;
            public TextMeshProUGUI typeText;
            public TextMeshProUGUI progressText;
        }
    }
}

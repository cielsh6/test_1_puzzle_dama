using UnityEngine;
using UnityEngine.EventSystems;

namespace MPG
{
    public sealed class ChoiceUIController : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private ChoiceSlotView[] slots; // 3개
        [SerializeField] private DragProxyView dragProxy;
        [SerializeField] private PuzzleBoardView boardView;
        [SerializeField] private BoardHitTester boardHit; // 보드 셀 히트 테스트

        private bool _dragging;
        private int _dragIdx = -1;

        private void Start()
        {
            if (boardView == null) boardView = FindFirstObjectByType<PuzzleBoardView>();

            // BoardHitTester 찾기 또는 생성
            if (boardHit == null)
            {
                boardHit = FindFirstObjectByType<BoardHitTester>();

                if (boardHit == null && boardView != null)
                {
                    Debug.Log("BoardHitTester not found, creating automatically...");
                    CreateBoardHitTester();
                }
                else if (boardHit != null)
                {
                    Debug.Log($"BoardHitTester found: {boardHit.gameObject.name}");
                }
            }

            // DragProxy 찾기 (비활성화된 것도 포함)
            if (dragProxy == null)
            {
                dragProxy = FindFirstObjectByType<DragProxyView>(FindObjectsInactive.Include);

                // 여전히 없으면 자동 생성
                if (dragProxy == null)
                {
                    Debug.Log("DragProxyView not found, creating automatically...");
                    CreateDragProxy();
                }
                else
                {
                    Debug.Log($"DragProxyView found: {dragProxy.gameObject.name}");
                }
            }

            // HUDController 찾기 또는 생성
            var hudController = FindFirstObjectByType<HUDController>();
            if (hudController == null)
            {
                Debug.Log("HUDController not found, creating automatically...");
                var hudObj = new GameObject("HUDController");
                hudObj.transform.SetParent(transform.parent, false);
                hudObj.AddComponent<HUDController>();
            }

            // GameState 초기화 (스테이지 1 시작)
            var state = GameState.Instance;
            if (state.grid == null)
            {
                state.StartStage(1);
            }

            RenderAll();
        }

        private void CreateBoardHitTester()
        {
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("Cannot create BoardHitTester: Canvas not found");
                return;
            }

            // BoardHitTester GameObject 생성
            var hitTesterObj = new GameObject("BoardHitTester_Auto");
            hitTesterObj.transform.SetParent(canvas.transform, false);

            boardHit = hitTesterObj.AddComponent<BoardHitTester>();

            // boardView의 boardRoot 가져오기
            if (boardView != null)
            {
                var boardViewType = typeof(PuzzleBoardView);
                var boardRootField = boardViewType.GetField("boardRoot", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var cellSizeField = boardViewType.GetField("cellSize", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var gapField = boardViewType.GetField("gap", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                var boardHitType = typeof(BoardHitTester);
                var hitBoardRootField = boardHitType.GetField("boardRoot", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var hitCellSizeField = boardHitType.GetField("cellSize", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var hitGapField = boardHitType.GetField("gap", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var hitCanvasField = boardHitType.GetField("canvas", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                if (boardRootField != null && hitBoardRootField != null)
                {
                    var boardRoot = boardRootField.GetValue(boardView);
                    hitBoardRootField.SetValue(boardHit, boardRoot);
                }

                if (cellSizeField != null && hitCellSizeField != null)
                {
                    var cellSize = cellSizeField.GetValue(boardView);
                    hitCellSizeField.SetValue(boardHit, cellSize);
                }

                if (gapField != null && hitGapField != null)
                {
                    var gap = gapField.GetValue(boardView);
                    hitGapField.SetValue(boardHit, gap);
                }

                if (hitCanvasField != null)
                {
                    hitCanvasField.SetValue(boardHit, canvas);
                }

                Debug.Log("BoardHitTester created successfully");
            }
        }

        private void CreateDragProxy()
        {
            // Canvas 찾기
            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("Cannot create DragProxy: Canvas not found");
                return;
            }

            // 첫 번째 슬롯의 MiniBlockRenderer를 찾아서 cellPrefab 가져오기
            GameObject cellPrefab = null;
            if (slots != null && slots.Length > 0 && slots[0] != null)
            {
                var slotRenderer = slots[0].GetComponentInChildren<MiniBlockRenderer>();
                if (slotRenderer != null)
                {
                    var type = typeof(MiniBlockRenderer);
                    var prefabField = type.GetField("cellPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (prefabField != null)
                        cellPrefab = (GameObject)prefabField.GetValue(slotRenderer);
                }
            }

            // DragProxy GameObject 생성
            var dragProxyObj = new GameObject("DragProxy_Auto");
            dragProxyObj.transform.SetParent(canvas.transform, false);

            var rt = dragProxyObj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(100, 100);

            // DragProxyView 컴포넌트 추가
            dragProxy = dragProxyObj.AddComponent<DragProxyView>();

            // Renderer GameObject 생성
            var rendererObj = new GameObject("Renderer");
            rendererObj.transform.SetParent(dragProxyObj.transform, false);

            var rendererRt = rendererObj.AddComponent<RectTransform>();
            rendererRt.anchorMin = new Vector2(0, 1);
            rendererRt.anchorMax = new Vector2(0, 1);
            rendererRt.pivot = new Vector2(0, 1);
            rendererRt.anchoredPosition = Vector2.zero;

            var miniRenderer = rendererObj.AddComponent<MiniBlockRenderer>();

            // cellPrefab 설정
            if (cellPrefab != null)
            {
                var type = typeof(MiniBlockRenderer);
                var prefabField = type.GetField("cellPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (prefabField != null)
                    prefabField.SetValue(miniRenderer, cellPrefab);
            }

            // DragProxyView에 참조 연결 (리플렉션 사용)
            var dragProxyType = typeof(DragProxyView);
            var rootField = dragProxyType.GetField("root", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var rendererField = dragProxyType.GetField("renderer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (rootField != null) rootField.SetValue(dragProxy, rt);
            if (rendererField != null) rendererField.SetValue(dragProxy, miniRenderer);

            // 초기에는 비활성화
            dragProxyObj.SetActive(false);

            Debug.Log($"DragProxy created successfully with cellPrefab={cellPrefab != null}");
        }

        public void RenderAll()
        {
            if (slots == null || slots.Length < 3)
            {
                Debug.LogError("ChoiceUIController: slots 배열이 null이거나 크기가 3보다 작습니다.");
                return;
            }

            var state = GameState.Instance;
            for (int i = 0; i < 3; i++)
            {
                if (slots[i] == null)
                {
                    Debug.LogError($"ChoiceUIController: slots[{i}]가 null입니다.");
                    continue;
                }

                slots[i].BindIndex(i);
                slots[i].Render(state.choices[i]);
                slots[i].onBeginDrag = BeginDragFromSlot;
                slots[i].onEndDrag = EndDrag;
            }
        }

        private void Update()
        {

            if (InputGate.Locked) return;
            if (!_dragging) return;
            if (dragProxy == null || boardView == null || boardHit == null) return;

            dragProxy.FollowPointer();

            // 보드 위 셀 감지
            if (boardHit.TryGetHoverCell(out int r, out int c))
            {
                var state = GameState.Instance;
                if (state.choices[_dragIdx] != null)
                {
                    var choice = state.choices[_dragIdx].Value;

                    bool can = PuzzleRules.CanPlaceCentered(r, c, choice);
                    boardView.SetPlacementPreview(r, c, choice, can);
                }
            }
            else
            {
                boardView.ClearPlacementPreview();
            }
        }

        private void BeginDragFromSlot(int idx)
        {

            if (InputGate.Locked) return;

            Debug.Log($"BeginDragFromSlot called with idx={idx}");

            var state = GameState.Instance;
            if (idx < 0 || idx >= 3)
            {
                Debug.LogWarning($"Invalid idx: {idx}");
                return;
            }

            if (state.choices[idx] == null)
            {
                Debug.LogWarning($"Choice {idx} is null");
                return;
            }

            if (dragProxy == null || boardView == null)
            {
                Debug.LogWarning($"dragProxy={dragProxy}, boardView={boardView}");
                return;
            }

            _dragging = true;
            _dragIdx = idx;

            Debug.Log($"Showing drag proxy for choice {idx}");
            dragProxy.Show(state.choices[idx].Value);
            boardView.ClearPlacementPreview();
        }

        private void EndDrag()
        {
            Debug.Log($"EndDrag called, _dragging={_dragging}, _dragIdx={_dragIdx}");

            if (!_dragging)
            {
                Debug.LogWarning("EndDrag: not dragging");
                return;
            }

            if (dragProxy == null || boardView == null || boardHit == null)
            {
                Debug.LogWarning($"EndDrag: missing refs - dragProxy={dragProxy}, boardView={boardView}, boardHit={boardHit}");
                return;
            }

            var state = GameState.Instance;

            if (boardHit.TryGetHoverCell(out int r, out int c))
            {
                Debug.Log($"Hover cell detected: ({r}, {c})");

                if (state.choices[_dragIdx] != null)
                {
                    var choice = state.choices[_dragIdx].Value;
                    bool canPlace = PuzzleRules.CanPlaceCentered(r, c, choice);
                    Debug.Log($"Can place at ({r}, {c}): {canPlace}");

                    if (canPlace)
                    {
                        Debug.Log($"Placing choice {_dragIdx} at ({r}, {c})");
                        PuzzleRules.PlaceCentered(r, c, _dragIdx);

                        // 라인 클리어 후 즉시 보드 갱신 (PlaceCentered 내부에서 라인 클리어 발생)
                        boardView.Refresh();

                        // 3개 다 사용하면 리필
                        bool allNull = true;
                        for (int i = 0; i < 3; i++) if (state.choices[i] != null) { allNull = false; break; }
                        if (allNull) state.GenerateChoices();

                        // Choice 슬롯 다시 렌더링
                        RenderAll();
                    }
                    else
                    {
                        Debug.LogWarning("Cannot place at this position");
                    }
                }
                else
                {
                    Debug.LogWarning($"Choice {_dragIdx} is null");
                }
            }
            else
            {
                Debug.Log("No hover cell detected (not over board)");
            }

            dragProxy.Hide();
            boardView.ClearPlacementPreview();

            _dragging = false;
            _dragIdx = -1;
        }
    }
}

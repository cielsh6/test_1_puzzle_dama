using System.Collections.Generic;
using UnityEngine;

namespace MPG
{
    public static class PuzzleFlow
    {
        // 배치 이후에 반드시 호출
        public static void ResolveAfterPlacement()
        {
            var state = GameState.Instance;

            Debug.Log("[PuzzleFlow] ResolveAfterPlacement called");

            // 1) 라인 판정
            var toClear = CollectCompletedCells(state);

            Debug.Log($"[PuzzleFlow] Found {toClear.Count} cells to clear");

            if (toClear.Count == 0)
                return;

            // 2) 미션 수집 + 골드 보상 + 연출 + 스테이지 클리어 체크
            // ApplyClearAndRewards 내부에서 VFX 연출 후 스테이지 클리어 모달을 표시함
            ApplyClearAndRewards(state, toClear);
        }

        // 스펙 5.1: 0이 아닌 칸이면(장애물 포함) 라인 완성
        private static List<(int r, int c)> CollectCompletedCells(GameState state)
        {
            var toClear = new HashSet<(int r, int c)>();

            // rows
            for (int r = 0; r < GameState.ROWS; r++)
            {
                bool full = true;
                for (int c = 0; c < GameState.COLS; c++)
                {
                    if (state.grid[r, c] == 0) { full = false; break; }
                }
                if (!full) continue;

                for (int c = 0; c < GameState.COLS; c++)
                    toClear.Add((r, c));
            }

            // cols
            for (int c = 0; c < GameState.COLS; c++)
            {
                bool full = true;
                for (int r = 0; r < GameState.ROWS; r++)
                {
                    if (state.grid[r, c] == 0) { full = false; break; }
                }
                if (!full) continue;

                for (int r = 0; r < GameState.ROWS; r++)
                    toClear.Add((r, c));
            }

            return new List<(int r, int c)>(toClear);
        }

        private static void ApplyClearAndRewards(GameState state, List<(int r, int c)> toClear)
        {
            // 1) 연출에 사용할 "지금 시점의 파괴 대상"을 캡처
            bool IsBreakable(int r, int c) => state.grid[r, c] == 1;

            // 2) VFXRunner가 있으면: 연출 끝난 뒤 실제 처리 + 모달
            var vfx = VFXRunner.Instance;
            if (vfx != null)
            {
                vfx.PlayLineClearVFX(
                    toClear,
                    IsBreakable,
                    onComplete: () =>
                    {
                        // VFX(플래시/파편) 끝난 뒤 호출되는 onComplete 안쪽에서:
                        // 1) fly 대상 심볼 수집
                        var flyTargets = new System.Collections.Generic.List<(int r, int c, string sym)>();
                        CollectSymbolsForFly(state, toClear, flyTargets);

                        var boardView = Object.FindFirstObjectByType<PuzzleBoardView>();
                        var hud = Object.FindFirstObjectByType<HUDView>();
                        var fly = Object.FindFirstObjectByType<SymbolFlyRunner>();

                        // fly 연출 완료 후 최종 처리를 수행하는 로컬 함수
                        void FinalizeClear()
                        {
                            Debug.Log("[PuzzleFlow] FinalizeClear called");
                            InputGate.Unlock();

                            // 실제 클리어/보상 처리
                            ApplyClearLogicNow(state, toClear);

                            // 보드 갱신
                            if (boardView != null) boardView.Refresh();

                            var choiceUI = Object.FindFirstObjectByType<ChoiceUIController>();
                            if (choiceUI != null) choiceUI.RenderAll();

                            // HUD 갱신
                            GameEvents.RaiseStateChanged();

                            // 스테이지 클리어 체크 - 디버그 로그 추가
                            bool cleared = IsStageCleared(state);
                            Debug.Log($"[PuzzleFlow] FinalizeClear: IsStageCleared={cleared}");
                            for (int i = 0; i < state.missions.Count; i++)
                            {
                                var m = state.missions[i];
                                Debug.Log($"[PuzzleFlow] Mission[{i}]: {m.type} {m.current}/{m.target}");
                            }

                            // 모달 띄우기
                            if (cleared)
                            {
                                int rewardGold = 50 + state.CurrentStage * 10;
                                const int rewardEgg = 2;
                                var modal = Object.FindFirstObjectByType<StageClearModalView>(FindObjectsInactive.Include);
                                Debug.Log($"[StageClear] Modal found: {modal != null}");
                                if (modal != null)
                                {
                                    Debug.Log($"[StageClear] Showing modal after fly for stage {state.CurrentStage}");
                                    modal.Show(state.CurrentStage, rewardGold, rewardEgg);
                                }
                                else
                                {
                                    Debug.LogError("[StageClear] StageClearModalView not found!");
                                }
                            }
                        }

                        // 디버그: fly 조건 체크
                        Debug.Log($"[PuzzleFlow] Fly check: fly={fly != null}, boardView={boardView != null}, hud={hud != null}, flyTargets.Count={flyTargets.Count}");

                        if (fly == null)
                            Debug.LogWarning("[PuzzleFlow] SymbolFlyRunner not found in scene!");
                        if (hud == null)
                            Debug.LogWarning("[PuzzleFlow] HUDView not found in scene!");

                        if (fly != null && boardView != null && hud != null && flyTargets.Count > 0)
                        {
                            int pending = flyTargets.Count;
                            Debug.Log($"[PuzzleFlow] Starting fly animation for {pending} symbols");

                            // 연출 동안 입력 잠금 유지 (VFXRunner가 이미 Unlock했으므로 다시 Lock)
                            InputGate.Lock();

                            foreach (var (r, c, sym) in flyTargets)
                            {
                                var fromRect = boardView.GetCellRect(r, c);
                                var toRect = hud.GetMissionChipRect(sym);

                                Debug.Log($"[PuzzleFlow] Fly target: ({r},{c}) sym={sym}, fromRect={fromRect != null}, toRect={toRect != null}");

                                // 목표 미션칩이 없으면(드물지만) 즉시 카운트 처리
                                if (fromRect == null || toRect == null)
                                {
                                    Debug.LogWarning($"[PuzzleFlow] Rect is null for {sym}, skipping fly");
                                    AddMissionProgress(state, sym);
                                    GameEvents.RaiseStateChanged();  // HUD 갱신
                                    pending--;

                                    // 모든 fly가 완료되었으면 최종 처리
                                    if (pending == 0)
                                    {
                                        FinalizeClear();
                                    }
                                    continue;
                                }

                                Debug.Log($"[PuzzleFlow] Calling fly.PlayFly for {sym}");
                                fly.PlayFly(fromRect, toRect, sym, onArrive: () =>
                                {
                                    AddMissionProgress(state, sym);  // ✅ 도착 시점 증가
                                    GameEvents.RaiseStateChanged();  // HUD 갱신

                                    pending--;
                                    if (pending == 0)
                                    {
                                        FinalizeClear();
                                    }
                                });
                            }

                            return; // ✅ 여기서 끝(이후 처리는 콜백에서)
                        }
                        else
                        {
                            Debug.Log("[PuzzleFlow] Fly condition not met, proceeding without fly animation");
                        }
                        // flyTargets가 없는 경우 (심볼 없는 라인 클리어): 바로 최종 처리
                        // VFXRunner가 이미 Unlock했으므로 Lock 상태가 아님 - FinalizeClear 호출하면 안됨
                        ApplyClearLogicNow(state, toClear);

                        // 보드/선택지 갱신
                        if (boardView != null) boardView.Refresh();

                        var choiceUI = Object.FindFirstObjectByType<ChoiceUIController>();
                        if (choiceUI != null) choiceUI.RenderAll();

                        // HUD 갱신
                        GameEvents.RaiseStateChanged();

                        // 스테이지 클리어면 모달 띄우기
                        if (IsStageCleared(state))
                        {
                            int rewardGold = 50 + state.CurrentStage * 10;
                            const int rewardEgg = 2;

                            var modal = Object.FindFirstObjectByType<StageClearModalView>(FindObjectsInactive.Include);
                            if (modal != null)
                            {
                                Debug.Log($"[StageClear] Showing modal after VFX (no fly) for stage {state.CurrentStage}");
                                modal.Show(state.CurrentStage, rewardGold, rewardEgg);
                            }
                            else
                            {
                                Debug.LogWarning("[StageClear] ModalView not found after VFX.");
                            }
                        }
                    }
                );

                return; // 중요: 즉시 처리하지 않고 콜백에서 처리
            }

            // 3) VFXRunner가 없으면: 기존처럼 즉시 처리
            ApplyClearLogicNow(state, toClear);
            GameEvents.RaiseStateChanged();

            if (IsStageCleared(state))
            {
                int rewardGold = 50 + state.CurrentStage * 10;
                const int rewardEgg = 2;
                var modal = Object.FindFirstObjectByType<StageClearModalView>(FindObjectsInactive.Include);
                if (modal != null)
                {
                    Debug.Log($"[StageClear] Showing modal (no VFX) for stage {state.CurrentStage}");
                    modal.Show(state.CurrentStage, rewardGold, rewardEgg);
                }
                else
                {
                    Debug.LogWarning("[StageClear] ModalView not found (no VFX).");
                }
            }
        }
        private static void AddMissionProgress(GameState state, string symbol)
        {
            Debug.Log($"[AddMissionProgress] Adding progress for symbol: '{symbol}'");
            for (int i = 0; i < state.missions.Count; i++)
            {
                var m = state.missions[i];
                Debug.Log($"[AddMissionProgress] Checking mission[{i}]: type='{m.type}' vs symbol='{symbol}', match={m.type == symbol}");
                if (m.type != symbol) continue;

                if (m.current < m.target)
                {
                    m.current++;
                    state.missions[i] = m;
                    Debug.Log($"[Mission] {m.type} {m.current}/{m.target}");
                }
                else
                {
                    Debug.Log($"[Mission] {m.type} already at max {m.current}/{m.target}");
                }
                return;
            }
            Debug.LogWarning($"[AddMissionProgress] No matching mission found for symbol: '{symbol}'");
        }

        public static bool IsStageCleared(GameState state)
        {
            for (int i = 0; i < state.missions.Count; i++)
            {
                var m = state.missions[i];
                if (m.current < m.target) return false;
            }
            return true;
        }

        // 다음 스테이지(실지급 + startStage)
        public static void NextStage()
        {
            var state = GameState.Instance;

            int rewardGold = 50 + state.CurrentStage * 10;
            const int rewardEgg = 2;

            state.AddGold(rewardGold);
            state.AddMaterial(rewardEgg);

            int next = state.CurrentStage + 1;
            state.StartStage(next);

            Debug.Log($"[NextStage] now={state.CurrentStage}, gold={state.Gold}, egg={state.Material}");
        }

        private static void ApplyClearLogicNow(GameState state, List<(int r, int c)> toClear)
        {
            // 골드 보상은 스테이지 클리어 시 NextStage()에서 지급됨
            // (라인 클리어 시 별도 골드 지급 없음)

            // grid 클리어: 블록(1)만
            foreach (var (r, c) in toClear)
            {
                if (state.grid[r, c] != 1) continue;
                state.grid[r, c] = 0;
                state.gridSymbols[r, c] = "";
            }

            GameEvents.RaiseStateChanged();
        }

        private static void CollectSymbolsForFly(GameState state, List<(int r, int c)> toClear, System.Collections.Generic.List<(int r, int c, string sym)> outList)
        {
            outList.Clear();

            foreach (var (r, c) in toClear)
            {
                if (state.grid[r, c] != 1) continue;

                string sym = state.gridSymbols[r, c];
                if (!string.IsNullOrEmpty(sym))
                    outList.Add((r, c, sym));
            }
        }


    }
}

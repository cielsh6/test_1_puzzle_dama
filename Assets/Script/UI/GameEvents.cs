using System;

namespace MPG
{
    /// <summary>
    /// 게임 상태 변화 → UI가 갱신될 수 있도록 이벤트를 발행한다.
    /// </summary>
    public static class GameEvents
    {
        // 스테이지가 새로 시작되었을 때(그리드/미션/초이스가 새로 생성됨)
        public static event Action StageStarted;

        // 골드/재료/스테이지 텍스트, 미션 진행 등 "표시 값"이 변했을 때
        public static event Action StateChanged;

        public static void RaiseStageStarted() => StageStarted?.Invoke();
        public static void RaiseStateChanged() => StateChanged?.Invoke();
    }
}

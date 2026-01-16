using UnityEngine;

namespace MPG
{
    /// <summary>
    /// Main 씬 시작 시 GameState를 만들고 1스테이지를 시작한다.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Start Values")]
        [SerializeField] private int startStage = 1;
        [SerializeField] private int startGold = 10;
        [SerializeField] private int startMaterial = 10;

        private void Awake()
        {
            Application.targetFrameRate = 60;

            // GameState 싱글톤 생성 (씬에 없으면 자동 생성)
            var state = GameState.Instance;
            state.SetCurrency(startGold, startMaterial);

            // 고정 스펙대로 스테이지 시작
            state.StartStage(startStage);

            // 결과 로그 출력
            Debug.Log(state.GetDebugSummary());
        }
    }
}

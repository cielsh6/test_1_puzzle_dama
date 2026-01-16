using UnityEngine;

namespace MPG
{
    public static class PuzzleItems
    {
        public const int COST_REROLL = 30;
        public const int COST_CLEAR = 80;

        public static bool UseReroll()
        {
            var state = GameState.Instance;
            if (!state.TrySpendGold(COST_REROLL)) return false;

            state.GenerateChoices();
            GameEvents.RaiseStateChanged(); // 골드 갱신

            return true;
        }

        public static bool UseClear()
        {
            var state = GameState.Instance;
            if (!state.TrySpendGold(COST_CLEAR)) return false;

            // 보드의 일반 블록(1)만 제거, 장애물(2)은 유지
            for (int r = 0; r < GameState.ROWS; r++)
            for (int c = 0; c < GameState.COLS; c++)
            {
                if (state.grid[r, c] == 1)
                {
                    state.grid[r, c] = 0;
                    state.gridSymbols[r, c] = "";
                }
            }

            GameEvents.RaiseStateChanged(); // 골드 갱신
            return true;
        }
    }
}

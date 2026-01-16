using UnityEngine;

namespace MPG
{
    public static class PuzzleRules
    {
        // 스펙 고정: 중심 정렬 배치 보정
        public static bool CanPlaceCentered(int hoverR, int hoverC, BlockChoice choice)
        {
            int h = choice.shape.GetLength(0);
            int w = choice.shape.GetLength(1);

            int dr = hoverR - (h / 2);
            int dc = hoverC - (w / 2);

            return CanPlaceTopLeft(dr, dc, choice);
        }

        public static bool CanPlaceTopLeft(int topR, int topC, BlockChoice choice)
        {
            var state = GameState.Instance;

            int h = choice.shape.GetLength(0);
            int w = choice.shape.GetLength(1);

            for (int r = 0; r < h; r++)
            for (int c = 0; c < w; c++)
            {
                if (choice.shape[r, c] != 1) continue;

                int nr = topR + r;
                int nc = topC + c;

                if (nr < 0 || nr >= GameState.ROWS || nc < 0 || nc >= GameState.COLS)
                    return false;

                if (state.grid[nr, nc] != 0) // filled or obstacle
                    return false;
            }

            return true;
        }

        public static void PlaceCentered(int hoverR, int hoverC, int choiceIndex)
        {
            var state = GameState.Instance;
            if (choiceIndex < 0 || choiceIndex >= state.choices.Count) return;
            if (state.choices[choiceIndex] == null) return;

            var choice = state.choices[choiceIndex].Value;

            int h = choice.shape.GetLength(0);
            int w = choice.shape.GetLength(1);
            int topR = hoverR - (h / 2);
            int topC = hoverC - (w / 2);

            if (!CanPlaceTopLeft(topR, topC, choice))
            {
                Debug.Log($"[Place] cannot place choice {choiceIndex} at hover({hoverR},{hoverC}) => topLeft({topR},{topC})");
                return;
            }

            for (int r = 0; r < h; r++)
            for (int c = 0; c < w; c++)
            {
                if (choice.shape[r, c] != 1) continue;

                int nr = topR + r;
                int nc = topC + c;

                state.grid[nr, nc] = 1;
                string sym = choice.symbols[r, c];
                state.gridSymbols[nr, nc] = string.IsNullOrEmpty(sym) ? "" : sym;
            }

            // choice 사용 처리
            state.choices[choiceIndex] = null;

            // 배치 후 룰 처리
            PuzzleFlow.ResolveAfterPlacement();

        }
    }
}

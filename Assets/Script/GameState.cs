using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MPG
{
    /// <summary>
    /// 제안서의 gameState를 Unity/C#로 옮긴 핵심 상태.
    /// - 퍼즐(그리드/심볼/초이스/미션)
    /// - 정원/도감(몬스터/컬렉션)
    /// </summary>
    public sealed class GameState
    {
        // ===== Singleton =====
        private static GameState _instance;
        public static GameState Instance => _instance ??= new GameState();

        private GameState()
        {
            missions = new List<Mission>(2);
            choices = new List<BlockChoice?>(3) { null, null, null };
            Gold = 10;
        }

        // ===== Constants (스펙 고정) =====
        public const int ROWS = 7;
        public const int COLS = 8;

        // 심볼: 이모지 사용 (Segoe UI Emoji SDF 폰트 필요)
        public static readonly string[] SYMBOLS = { "🍎", "💎", "🌟", "🍀", "💀" };

        // 5종 고정 shape (0/1 매트릭스)
        public static readonly int[][,] SHAPES =
        {
            new int[,] { {1} },                 // 1칸
            new int[,] { {1,1} },               // 가로 2
            new int[,] { {1},{1} },             // 세로 2
            new int[,] { {1,1,1} },             // 가로 3
            new int[,] { {1,1},{1,1} },         // 2x2
        };

        // ===== Public State =====
        public int CurrentStage { get; private set; }
        public int Gold { get; private set; }
        public int Material { get; private set; }

        // grid: 0 empty, 1 filled, 2 obstacle
        public int[,] grid;
        public string[,] gridSymbols; // null 대신 "" 사용 (C# 2D array null 관리 단순화)

        public List<BlockChoice?> choices;  // size=3
        public List<Mission> missions;

        // 정원/도감
        public List<MonsterInstance> monsters = new List<MonsterInstance>();
        public int activeMonsterIdx = -1;
        public List<int> collection = new List<int>(); // templateId 리스트

        // ===== Currency =====
        public void SetCurrency(int gold, int material)
        {
            Gold = Mathf.Max(0, gold);
            Material = Mathf.Max(0, material);
        }

        // ===== Stage Start =====
        public void StartStage(int stage)
        {
            CurrentStage = Mathf.Max(1, stage);

            // grid init
            grid = new int[ROWS, COLS];
            gridSymbols = new string[ROWS, COLS];
            for (int r = 0; r < ROWS; r++)
            for (int c = 0; c < COLS; c++)
                gridSymbols[r, c] = ""; // "" = null 의미

            // obstacle count: floor(stage/4)
            int obstacleCount = CurrentStage / 4; // int division = floor
            PlaceRandomObstacles(obstacleCount);

            // missions 생성
            GenerateMissions();

            // choices 3개 생성
            GenerateChoices();

            GameEvents.RaiseStageStarted(); //미션칩을 새로 만들기 위함
            GameEvents.RaiseStateChanged(); //텍스트/미션 진행 표시 갱신 위함

        }

        private void PlaceRandomObstacles(int count)
        {
            if (count <= 0) return;

            // 중복 방지 위해 후보 리스트 생성
            var candidates = new List<(int r, int c)>(ROWS * COLS);
            for (int r = 0; r < ROWS; r++)
            for (int c = 0; c < COLS; c++)
                candidates.Add((r, c));

            // Fisher-Yates 셔플 후 앞에서 count개 사용
            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
            }

            int placed = 0;
            for (int i = 0; i < candidates.Count && placed < count; i++)
            {
                var (r, c) = candidates[i];
                if (grid[r, c] != 0) continue;
                grid[r, c] = 2;
                placed++;
            }
        }

        private void GenerateMissions()
        {
            missions.Clear();

            // mission 1
            string type1 = SYMBOLS[CurrentStage % 5];
            int target1 = 3 + Mathf.FloorToInt(CurrentStage * 0.4f);
            missions.Add(new Mission(type1, target1));

            // mission 2 (stage > 3)
            if (CurrentStage > 3)
            {
                string type2 = SYMBOLS[(CurrentStage + 1) % 5];
                int target2 = 2 + Mathf.FloorToInt(CurrentStage * 0.2f);
                missions.Add(new Mission(type2, target2));
            }
        }

        public void GenerateChoices()
        {
            // 미션에 등장하는 심볼만 후보로 사용
            var missionSymbols = new List<string>(2);
            foreach (var m in missions) missionSymbols.Add(m.type);

            for (int i = 0; i < 3; i++)
            {
                var shape = SHAPES[UnityEngine.Random.Range(0, SHAPES.Length)];
                var symbols = GenerateSymbolsForShape(shape, missionSymbols);
                choices[i] = new BlockChoice(shape, symbols);
            }
        }

        private string[,] GenerateSymbolsForShape(int[,] shape, List<string> missionSymbols)
        {
            int h = shape.GetLength(0);
            int w = shape.GetLength(1);

            var result = new string[h, w];
            for (int r = 0; r < h; r++)
            for (int c = 0; c < w; c++)
            {
                result[r, c] = "";

                if (shape[r, c] != 1) continue;

                // 60% 확률로 미션 심볼 부여
                bool give = UnityEngine.Random.value < 0.60f;
                if (!give) continue;

                string sym = missionSymbols[UnityEngine.Random.Range(0, missionSymbols.Count)];
                result[r, c] = sym;
            }
            return result;
        }

        // ===== Debug Helpers =====
        public string GetDebugSummary()
        {
            var sb = new StringBuilder(512);
            sb.AppendLine($"[GameState] Stage={CurrentStage}, Gold={Gold}, Egg={Material}");

            // obstacles
            int obs = 0;
            for (int r = 0; r < ROWS; r++)
            for (int c = 0; c < COLS; c++)
                if (grid[r, c] == 2) obs++;
            sb.AppendLine($"[Grid] {ROWS}x{COLS}, Obstacles={obs}");

            // missions
            sb.AppendLine("[Missions]");
            for (int i = 0; i < missions.Count; i++)
                sb.AppendLine($" - {i}: type={missions[i].type}, {missions[i].current}/{missions[i].target}");

            // choices
            sb.AppendLine("[Choices]");
            for (int i = 0; i < 3; i++)
            {
                if (choices[i] == null) { sb.AppendLine($" - {i}: null"); continue; }
                var ch = choices[i].Value;
                sb.AppendLine($" - {i}: shape={ch.ShapeToString()} symbols={ch.SymbolsToString()}");
            }

            return sb.ToString();
        }

        // ===== Currency Management =====
        public void AddGold(int amount)
        {
            Gold = Mathf.Max(0, Gold + amount);
        }

        public void AddMaterial(int amount)
        {
            Material = Mathf.Max(0, Material + amount);
        }

        public bool TrySpendGold(int cost) //지불/감소" 메서드
        {
            if (cost <= 0) return true;
            if (Gold < cost) return false;
            Gold -= cost;
            return true;
        }

        // ===== Monster Management =====
        public bool HasActiveMonster => activeMonsterIdx >= 0 && activeMonsterIdx < monsters.Count;

        public MonsterInstance GetActiveMonster()
        {
            if (!HasActiveMonster) return default;
            return monsters[activeMonsterIdx];
        }

        public void SetActiveMonsterIndex(int idx)
        {
            if (idx < 0 || idx >= monsters.Count) return;
            activeMonsterIdx = idx;
        }
    }

    [Serializable]
    public struct Mission
    {
        public string type;
        public int target;
        public int current;

        public Mission(string type, int target)
        {
            this.type = type;
            this.target = Mathf.Max(1, target);
            this.current = 0;
        }
    }

    [Serializable]
    public struct BlockChoice
    {
        // 내부는 2D array를 참조로 들고 있으므로 struct라도 "값 복사"가 완전하진 않지만,
        // 프로토타입 단계에서 안전/간단성이 더 중요하므로 그대로 사용.
        public int[,] shape;
        public string[,] symbols;

        public BlockChoice(int[,] shape, string[,] symbols)
        {
            this.shape = shape;
            this.symbols = symbols;
        }

        public string ShapeToString()
        {
            return MatrixToString(shape);
        }

        public string SymbolsToString()
        {
            return MatrixToString(symbols);
        }

        private static string MatrixToString(int[,] m)
        {
            int h = m.GetLength(0);
            int w = m.GetLength(1);
            var sb = new StringBuilder();
            sb.Append("[");
            for (int r = 0; r < h; r++)
            {
                sb.Append("[");
                for (int c = 0; c < w; c++)
                {
                    sb.Append(m[r, c]);
                    if (c < w - 1) sb.Append(",");
                }
                sb.Append("]");
                if (r < h - 1) sb.Append(",");
            }
            sb.Append("]");
            return sb.ToString();
        }

        private static string MatrixToString(string[,] m)
        {
            int h = m.GetLength(0);
            int w = m.GetLength(1);
            var sb = new StringBuilder();
            sb.Append("[");
            for (int r = 0; r < h; r++)
            {
                sb.Append("[");
                for (int c = 0; c < w; c++)
                {
                    var v = m[r, c];
                    sb.Append(string.IsNullOrEmpty(v) ? "null" : v);
                    if (c < w - 1) sb.Append(",");
                }
                sb.Append("]");
                if (r < h - 1) sb.Append(",");
            }
            sb.Append("]");
            return sb.ToString();
        }
    }

    [Serializable]
    public struct MonsterInstance
    {
        public int templateId;
        public string name;
        public string emoji;

        public int level;   // 1~10
        public int exp;     // 0~maxExp
        public int maxExp;  // 100 고정

        public static MonsterInstance FromTemplate(MonsterTemplate t)
        {
            return new MonsterInstance
            {
                templateId = t.id,
                name = t.name,
                emoji = t.emoji,
                level = 1,
                exp = 0,
                maxExp = 100
            };
        }

        public Sprite GetSprite()
        {
            return MonsterTemplates.GetSpriteById(templateId);
        }
    }
}

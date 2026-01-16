using UnityEngine;

namespace MPG
{
    public static class GardenController
    {
        public const int HATCH_COST_EGG = 10;
        public const int FEED_COST_GOLD = 10;
        public const int FEED_EXP_GAIN = 40;
        public const int MAX_LEVEL = 10;

        public static bool TryHatch(out MonsterInstance created)
        {
            created = default;
            var state = GameState.Instance;

            if (state.Material < HATCH_COST_EGG)
                return false;

            state.AddMaterial(-HATCH_COST_EGG);

            var t = MonsterTemplates.RandomOne();
            created = MonsterInstance.FromTemplate(t);

            state.monsters.Add(created);
            state.activeMonsterIdx = state.monsters.Count - 1;

            // 도감 등록
            if (!state.collection.Contains(t.id))
                state.collection.Add(t.id);

            GameEvents.RaiseStateChanged();
            return true;
        }

        /// <summary>먹이주기: 10G, exp+40, exp>=100이면 level+1, exp=0</summary>
        public static FeedResult TryFeed()
        {
            var state = GameState.Instance;
            if (!state.HasActiveMonster) return FeedResult.NoMonster;

            var m = state.GetActiveMonster();
            if (m.level >= MAX_LEVEL) return FeedResult.MaxLevel;

            if (!state.TrySpendGold(FEED_COST_GOLD))
                return FeedResult.NoGold;

            m.exp += FEED_EXP_GAIN;
            bool leveledUp = false;

            if (m.exp >= m.maxExp)
            {
                m.level += 1;
                m.exp = 0;
                leveledUp = true;
            }

            // MAX_LEVEL 도달 시 exp는 0으로 유지(스펙은 exp bar 100% 연출은 나중)
            if (m.level >= MAX_LEVEL)
            {
                m.level = MAX_LEVEL;
                m.exp = 0;
            }

            state.monsters[state.activeMonsterIdx] = m;

            GameEvents.RaiseStateChanged();
            return leveledUp ? FeedResult.LevelUp : FeedResult.Success;
        }

        public enum FeedResult
        {
            Success,
            LevelUp,
            MaxLevel,
            NoGold,
            NoMonster
        }

        public static string GetRandomLineFor(string emoji)
        {
            // 간단 대사 테이블(프로토용). 나중에 emoji별로 확장하면 됨.
            string[] lines =
            {
                "Today is a good day!",
                "Hungry…",
                "Let's play together!",
                "I love the garden!",
                "I want to get stronger!"
            };
            return lines[Random.Range(0, lines.Length)];
        }
    }
}

using UnityEngine;

namespace MPG
{
    [System.Serializable]
    public struct MonsterTemplate
    {
        public int id;
        public string name;
        public string emoji;
        public string colorHex;
        public string spritePath; // Resources 폴더 기준 경로 (확장자 제외)

        public Sprite LoadSprite()
        {
            return Resources.Load<Sprite>(spritePath);
        }
    }

    public static class MonsterTemplates
    {
        private const string MONSTER_PATH = "Monsters/";

        // 스펙: 6종 고정 (실제 리소스 파일명과 매칭)
        public static readonly MonsterTemplate[] ALL =
        {
            new MonsterTemplate{ id=0, name="wolf-blue",      spritePath=MONSTER_PATH+"wolf-blue" },
            new MonsterTemplate{ id=1, name="slime-green",    spritePath=MONSTER_PATH+"slime-green" },
            new MonsterTemplate{ id=2, name="skull-blue",     spritePath=MONSTER_PATH+"skull-blue" },
            new MonsterTemplate{ id=3, name="rat-green",      spritePath=MONSTER_PATH+"rat-green" },
            new MonsterTemplate{ id=4, name="cerberus-white", spritePath=MONSTER_PATH+"cerberus-white" },
            new MonsterTemplate{ id=5, name="worm-brown",     spritePath=MONSTER_PATH+"worm-brown" },
        };

        public static MonsterTemplate GetById(int id)
        {
            for (int i = 0; i < ALL.Length; i++)
                if (ALL[i].id == id) return ALL[i];
            return ALL[0];
        }

        public static MonsterTemplate RandomOne()
        {
            return ALL[Random.Range(0, ALL.Length)];
        }

        public static Sprite GetSpriteById(int id)
        {
            return GetById(id).LoadSprite();
        }
    }
}

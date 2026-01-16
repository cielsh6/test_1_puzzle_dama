using UnityEngine;

namespace MPG
{
    public sealed class CollectionView : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private RectTransform gridRoot;
        [SerializeField] private CollectionCellView cellPrefab;

        private void OnEnable()
        {
            GameEvents.StateChanged += Refresh;
        }

        private void OnDisable()
        {
            GameEvents.StateChanged -= Refresh;
        }

        private void Start()
        {
            Refresh();
        }

        public void Refresh()
        {
            if (gridRoot == null || cellPrefab == null) return;

            // 통째로 재생성(프로토용)
            for (int i = gridRoot.childCount - 1; i >= 0; i--)
                Destroy(gridRoot.GetChild(i).gameObject);

            var state = GameState.Instance;

            for (int i = 0; i < MonsterTemplates.ALL.Length; i++)
            {
                var t = MonsterTemplates.ALL[i];
                bool unlocked = state.collection.Contains(t.id);

                var cell = Instantiate(cellPrefab, gridRoot);
                cell.Bind(t, unlocked);
            }
        }
    }
}

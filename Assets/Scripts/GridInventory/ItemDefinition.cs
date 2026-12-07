using UnityEngine;

namespace GridInventorySystem
{
    /// <summary>아이템의 "정적 데이터"만 담는 ScriptableObject. 로직 없음.</summary>
    [CreateAssetMenu(menuName = "Inventory/Item Definition")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;
        [SerializeField] private Vector2Int size = Vector2Int.one;

        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public Vector2Int Size => size;

        private void OnValidate()
        {
            size.x = Mathf.Max(1, size.x);
            size.y = Mathf.Max(1, size.y);
        }
    }
}

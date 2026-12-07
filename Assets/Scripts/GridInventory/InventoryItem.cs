using UnityEngine;

namespace GridInventorySystem
{
    /// <summary>인벤토리 안에 존재하는 아이템 "인스턴스". 위치/회전 상태는 GridInventory만 바꿀 수 있다.</summary>
    public sealed class InventoryItem
    {
        public ItemDefinition Definition { get; }
        public Vector2Int Origin { get; internal set; }   // 좌상단 셀 (0,0 = 왼쪽 위, y는 아래로 증가)
        public bool IsRotated { get; internal set; }

        public Vector2Int Size => SizeWhen(IsRotated);

        public InventoryItem(ItemDefinition definition)
        {
            Definition = definition;
        }

        public Vector2Int SizeWhen(bool rotated)
        {
            Vector2Int s = Definition.Size;
            return rotated ? new Vector2Int(s.y, s.x) : s;
        }
    }
}

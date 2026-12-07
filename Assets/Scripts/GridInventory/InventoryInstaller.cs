using UnityEngine;

namespace GridInventorySystem
{
    /// <summary>조립(Composition Root). 구체 클래스를 아는 곳은 여기뿐이다.</summary>
    public sealed class InventoryInstaller : MonoBehaviour
    {
        [SerializeField] private Vector2Int gridSize = new(10, 6);
        [SerializeField] private GridInventoryView view;
        [SerializeField] private InventoryDragController dragController;
        [SerializeField] private ItemDefinition[] startingItems;

        public IInventoryWriter Writer { get; private set; } // 줍기 시스템 등이 주입받아 사용

        private void Awake()
        {
            var inventory = new GridInventory(gridSize);

            view.Bind(inventory, inventory);
            dragController.Bind(inventory, inventory, view);
            Writer = inventory;

            foreach (ItemDefinition def in startingItems)
                inventory.TryAdd(new InventoryItem(def));
        }
    }
}

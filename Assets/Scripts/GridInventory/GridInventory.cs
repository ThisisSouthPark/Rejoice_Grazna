using System;
using System.Collections.Generic;
using UnityEngine;

namespace GridInventorySystem
{
    /// <summary>
    /// 격자 점유 규칙만 책임지는 순수 C# 클래스(MonoBehaviour 아님) -> EditMode 테스트가 쉽다.
    /// </summary>
    public sealed class GridInventory : IInventoryReader, IInventoryWriter, IInventoryEvents
    {
        private readonly InventoryItem[,] cells;
        private readonly List<InventoryItem> items = new();
        private readonly IPlacementRule[] rules;

        public Vector2Int GridSize { get; }
        public IReadOnlyList<InventoryItem> Items => items;

        public event Action<InventoryItem> ItemAdded;
        public event Action<InventoryItem> ItemMoved;
        public event Action<InventoryItem> ItemRemoved;

        public GridInventory(Vector2Int gridSize, IEnumerable<IPlacementRule> rules = null)
        {
            if (gridSize.x < 1 || gridSize.y < 1)
                throw new ArgumentOutOfRangeException(nameof(gridSize));

            GridSize = gridSize;
            cells = new InventoryItem[gridSize.x, gridSize.y];
            this.rules = rules != null ? new List<IPlacementRule>(rules).ToArray() : Array.Empty<IPlacementRule>();
        }

        public InventoryItem GetItemAt(Vector2Int cell) => IsInside(cell) ? cells[cell.x, cell.y] : null;

        public bool CanPlace(InventoryItem item, Vector2Int origin, bool rotated)
        {
            if (item == null) return false;

            Vector2Int size = item.SizeWhen(rotated);
            Vector2Int last = origin + size - Vector2Int.one;
            if (!IsInside(origin) || !IsInside(last)) return false;

            for (int x = origin.x; x <= last.x; x++)
                for (int y = origin.y; y <= last.y; y++)
                {
                    InventoryItem occupant = cells[x, y];
                    if (occupant != null && occupant != item) return false; // 자기 자신은 무시 -> 이동 시 제자리 겹침 허용
                }

            foreach (IPlacementRule rule in rules)
                if (!rule.IsSatisfied(item, origin, rotated)) return false;

            return true;
        }

        public bool TryAdd(InventoryItem item)
        {
            if (item == null || items.Contains(item)) return false;

            bool canRotate = item.Definition.Size.x != item.Definition.Size.y;
            for (int pass = 0; pass < (canRotate ? 2 : 1); pass++)
            {
                bool rotated = pass == 1;
                Vector2Int size = item.SizeWhen(rotated);

                for (int y = 0; y <= GridSize.y - size.y; y++)
                    for (int x = 0; x <= GridSize.x - size.x; x++)
                        if (TryPlace(item, new Vector2Int(x, y), rotated)) return true;
            }
            return false;
        }

        public bool TryPlace(InventoryItem item, Vector2Int origin, bool rotated)
        {
            if (!CanPlace(item, origin, rotated)) return false;

            bool existed = items.Contains(item);
            if (existed) SetCells(item, null);
            else items.Add(item);

            item.Origin = origin;
            item.IsRotated = rotated;
            SetCells(item, item);

            if (existed) ItemMoved?.Invoke(item);
            else ItemAdded?.Invoke(item);
            return true;
        }

        public bool Remove(InventoryItem item)
        {
            if (item == null || !items.Remove(item)) return false;
            SetCells(item, null);
            ItemRemoved?.Invoke(item);
            return true;
        }

        private bool IsInside(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < GridSize.x && c.y < GridSize.y;

        private void SetCells(InventoryItem item, InventoryItem value)
        {
            Vector2Int size = item.Size;
            for (int x = item.Origin.x; x < item.Origin.x + size.x; x++)
                for (int y = item.Origin.y; y < item.Origin.y + size.y; y++)
                    cells[x, y] = value;
        }
    }
}
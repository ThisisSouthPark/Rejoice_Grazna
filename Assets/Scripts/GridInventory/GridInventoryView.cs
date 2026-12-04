using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GridInventorySystem
{
    /// <summary>
    /// 그리기만 담당. 인벤토리 상태는 IInventoryReader/IInventoryEvents 로만 접근한다.
    /// 계층: gridRect(이 오브젝트) > 셀들 + itemLayer(스트레치 풀, 마지막 자식)
    /// </summary>
    public sealed class GridInventoryView : MonoBehaviour, IGridCellLocator
    {
        [SerializeField] private RectTransform gridRect;
        [SerializeField] private RectTransform itemLayer;
        [SerializeField] private Image cellPrefab;
        [SerializeField, Min(1f)] private float cellSize = 64f;

        private readonly Dictionary<InventoryItem, RectTransform> itemViews = new();
        private IInventoryReader reader;
        private IInventoryEvents events;

        public float CellSize => cellSize;

        public void Bind(IInventoryReader inventoryReader, IInventoryEvents inventoryEvents)
        {
            Unbind();
            reader = inventoryReader;
            events = inventoryEvents;

            gridRect.pivot = new Vector2(0f, 1f); // 좌상단 기준
            gridRect.sizeDelta = (Vector2)reader.GridSize * cellSize;
            BuildCells();

            events.ItemAdded += HandleAdded;
            events.ItemMoved += HandleMoved;
            events.ItemRemoved += HandleRemoved;

            foreach (InventoryItem item in reader.Items) CreateItemView(item);
        }

        public bool TryGetCell(Vector2 screenPosition, Camera eventCamera, out Vector2Int cell)
        {
            cell = default;
            if (reader == null) return false;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(gridRect, screenPosition, eventCamera, out Vector2 local))
                return false;

            cell = new Vector2Int(Mathf.FloorToInt(local.x / cellSize), Mathf.FloorToInt(-local.y / cellSize));
            return cell.x >= 0 && cell.y >= 0 && cell.x < reader.GridSize.x && cell.y < reader.GridSize.y;
        }

        private void OnDestroy() => Unbind();

        private void Unbind()
        {
            if (events == null) return;
            events.ItemAdded -= HandleAdded;
            events.ItemMoved -= HandleMoved;
            events.ItemRemoved -= HandleRemoved;
            events = null;
        }

        private void BuildCells()
        {
            for (int y = 0; y < reader.GridSize.y; y++)
                for (int x = 0; x < reader.GridSize.x; x++)
                {
                    Image cell = Instantiate(cellPrefab, gridRect);
                    var rt = (RectTransform)cell.transform;
                    rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
                    rt.sizeDelta = new Vector2(cellSize, cellSize);
                    rt.anchoredPosition = new Vector2(x * cellSize, -y * cellSize);
                }
            itemLayer.SetAsLastSibling(); // 아이템이 셀 위에 그려지도록
        }

        private void HandleAdded(InventoryItem item) => CreateItemView(item);
        private void HandleMoved(InventoryItem item) => UpdateItemView(item);

        private void HandleRemoved(InventoryItem item)
        {
            if (!itemViews.Remove(item, out RectTransform rt)) return;
            Destroy(rt.gameObject);
        }

        private void CreateItemView(InventoryItem item)
        {
            var go = new GameObject(item.Definition.DisplayName, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(itemLayer, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = (Vector2)item.Definition.Size * cellSize; // 회전은 localRotation으로 처리

            var img = go.GetComponent<Image>();
            img.sprite = item.Definition.Icon;
            img.raycastTarget = false; // 포인터 이벤트는 아래 셀이 받는다

            itemViews[item] = rt;
            UpdateItemView(item);
        }

        private void UpdateItemView(InventoryItem item)
        {
            if (!itemViews.TryGetValue(item, out RectTransform rt)) return;

            Vector2Int size = item.Size; // 회전 반영된 점유 크기
            rt.anchoredPosition = new Vector2(
                (item.Origin.x + size.x * 0.5f) * cellSize,
                -(item.Origin.y + size.y * 0.5f) * cellSize);
            rt.localRotation = Quaternion.Euler(0f, 0f, item.IsRotated ? -90f : 0f);
        }
    }
}
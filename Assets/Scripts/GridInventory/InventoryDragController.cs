using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GridInventorySystem
{
    /// <summary>
    /// 드래그 이동 흐름만 담당. 구체 View/Inventory 대신 인터페이스에만 의존.
    /// 그리드 오브젝트(셀들의 부모)에 붙여야 셀에서 올라오는 드래그 이벤트를 받는다.
    /// </summary>
    public sealed class InventoryDragController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Color validColor = new(0.4f, 1f, 0.4f, 0.8f);
        [SerializeField] private Color invalidColor = new(1f, 0.4f, 0.4f, 0.8f);

        private IInventoryReader reader;
        private IInventoryWriter writer;
        private IGridCellLocator locator;

        private InventoryItem dragged;
        private bool rotated;
        private Camera eventCamera;
        private RectTransform canvasRect;
        private RectTransform ghost;
        private Image ghostImage;
        private Vector2 lastPointer;

        public void Bind(IInventoryReader inventoryReader, IInventoryWriter inventoryWriter, IGridCellLocator cellLocator)
        {
            reader = inventoryReader;
            writer = inventoryWriter;
            locator = cellLocator;
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (reader == null) return;

            eventCamera = e.pressEventCamera;
            if (!locator.TryGetCell(e.pressPosition, eventCamera, out Vector2Int cell)) return;

            dragged = reader.GetItemAt(cell);
            if (dragged == null) return;

            rotated = dragged.IsRotated;
            CreateGhost();
            Refresh(e.position);
        }

        public void OnDrag(PointerEventData e)
        {
            if (dragged != null) Refresh(e.position);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (dragged == null) return;

            if (TryGetTargetOrigin(e.position, out Vector2Int origin))
                writer.TryPlace(dragged, origin, rotated); // 실패하면 원래 자리 유지 (아이템을 빼지 않았으므로)

            Cleanup();
        }

        /// <summary>드래그 중 회전. 입력 장치는 모르고, 호출만 받는다.</summary>
        public void ToggleRotation()
        {
            if (dragged == null) return;
            rotated = !rotated;
            ghost.localRotation = Quaternion.Euler(0f, 0f, rotated ? -90f : 0f);
            Refresh(lastPointer);
        }

        private void OnDisable() => Cleanup();

        private bool TryGetTargetOrigin(Vector2 screenPos, out Vector2Int origin)
        {
            origin = default;
            if (!locator.TryGetCell(screenPos, eventCamera, out Vector2Int cell)) return false;

            origin = cell - dragged.SizeWhen(rotated) / 2; // 포인터가 아이템 중앙에 오도록
            return true;
        }

        private void Refresh(Vector2 screenPos)
        {
            lastPointer = screenPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, eventCamera, out Vector2 local);
            ghost.localPosition = local;

            bool ok = TryGetTargetOrigin(screenPos, out Vector2Int origin) && reader.CanPlace(dragged, origin, rotated);
            ghostImage.color = ok ? validColor : invalidColor;
        }

        private void CreateGhost()
        {
            canvasRect = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;

            var go = new GameObject("DragGhost", typeof(RectTransform), typeof(Image));
            ghost = (RectTransform)go.transform;
            ghost.SetParent(canvasRect, false);
            ghost.anchorMin = ghost.anchorMax = ghost.pivot = new Vector2(0.5f, 0.5f);
            ghost.sizeDelta = (Vector2)dragged.Definition.Size * locator.CellSize;
            ghost.localRotation = Quaternion.Euler(0f, 0f, rotated ? -90f : 0f);
            ghost.SetAsLastSibling();

            ghostImage = go.GetComponent<Image>();
            ghostImage.sprite = dragged.Definition.Icon;
            ghostImage.raycastTarget = false;
        }

        private void Cleanup()
        {
            if (ghost != null) Destroy(ghost.gameObject);
            ghost = null;
            ghostImage = null;
            dragged = null;
        }
    }
}

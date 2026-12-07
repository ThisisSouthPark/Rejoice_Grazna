using System;
using System.Collections.Generic;
using UnityEngine;

namespace GridInventorySystem
{
    /// <summary>읽기 전용 질의. UI/툴팁/AI 등 "보기만 하는" 쪽은 이것만 안다.</summary>
    public interface IInventoryReader
    {
        Vector2Int GridSize { get; }
        IReadOnlyList<InventoryItem> Items { get; }
        InventoryItem GetItemAt(Vector2Int cell);
        bool CanPlace(InventoryItem item, Vector2Int origin, bool rotated);
    }

    /// <summary>상태 변경. 줍기/드래그 이동처럼 "바꾸는" 쪽만 이것을 안다.</summary>
    public interface IInventoryWriter
    {
        bool TryAdd(InventoryItem item);                                   // 빈 자리 자동 탐색
        bool TryPlace(InventoryItem item, Vector2Int origin, bool rotated); // 지정 위치 배치/이동
        bool Remove(InventoryItem item);
    }

    /// <summary>변경 알림. View는 이것만 구독하면 된다.</summary>
    public interface IInventoryEvents
    {
        event Action<InventoryItem> ItemAdded;
        event Action<InventoryItem> ItemMoved;
        event Action<InventoryItem> ItemRemoved;
    }

    /// <summary>확장 지점(OCP): 무게 제한, 슬롯 타입 제한 등을 GridInventory 수정 없이 추가.</summary>
    public interface IPlacementRule
    {
        bool IsSatisfied(InventoryItem item, Vector2Int origin, bool rotated);
    }

    /// <summary>화면 좌표 -> 셀 좌표 변환. 드래그 컨트롤러가 View 구현체 대신 이 추상에 의존한다.</summary>
    public interface IGridCellLocator
    {
        float CellSize { get; }
        bool TryGetCell(Vector2 screenPosition, Camera eventCamera, out Vector2Int cell);
    }
}

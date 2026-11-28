using UnityEngine;
using System.Collections.Generic;

public class CatItem : MonoBehaviour
{
    [Header("Настройки установки")]
    public int floorRadius = 1;
    public float floorCheckHeight = 20f;

    [Header("Ссылки")]
    public PlayerMovement playerMovement;

    private bool isPlaced = false;
    private List<FloorTile> affectedTiles = new List<FloorTile>();

    private PickUp pickUpScript;
    private looking lookScript;
    private Collider col;

    void Start()
    {
        if (floorRadius % 2 == 0) floorRadius++;
        if (playerMovement == null) playerMovement = FindObjectOfType<PlayerMovement>();

        pickUpScript = GetComponent<PickUp>();
        lookScript = GetComponent<looking>();
        col = GetComponent<Collider>();

        // Если кот изначально лежит на сцене (не в руках), считаем его установленным
        if (pickUpScript != null && !pickUpScript.picked)
        {
            isPlaced = true;
        }
    }

    public void TryPlaceCatAtMouse()
    {
        if (playerMovement == null) return;

        Vector2Int playerCell = GetCellFromPosition(playerMovement.transform.position);

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector2Int targetCell = GetCellFromPosition(hit.point);

            int diffX = Mathf.Abs(targetCell.x - playerCell.x);
            int diffY = Mathf.Abs(targetCell.y - playerCell.y);

            if (diffX <= 1 && diffY <= 1)
            {
                if (HasItemPlaceAt(targetCell))
                {
                    Debug.Log("Тут место для предмета! Кота сюда нельзя.");
                    return;
                }

                if (HasFloorAt(targetCell))
                {
                    PlaceCat(targetCell);
                }
                else
                {
                    Debug.Log("Тут нет пола!");
                }
            }
            else
            {
                Debug.Log("Слишком далеко! Кот ставится только в зоне 3x3.");
            }
        }
    }

    void PlaceCat(Vector2Int targetCell)
    {
        Vector3 targetPos = CellToWorld(targetCell);
        transform.position = targetPos;
        transform.SetParent(null);

        // 1. Освобождаем руки
        pickUpScript.DropItem();
        pickUpScript.picked = false;

        // 2. Отключаем поворот к камере
        if (lookScript != null) lookScript.enabled = false;

        // 3. Включаем коллайдер обратно
        if (col != null) col.enabled = true;

        isPlaced = true;

        // 4. Включаем пол
        affectedTiles.Clear();
        EnableFloorArea(targetCell, floorRadius);
        Debug.Log($"Кот установлен. Включено клеток: {affectedTiles.Count}");
    }

    public void PickUpCat()
    {
        // Убрали проверку isPlaced, чтобы поднять кота, даже если он лежал на сцене изначально
        if (playerMovement == null || playerMovement.holdPoint == null) return;

        int count = affectedTiles.Count;
        foreach (var tile in affectedTiles)
        {
            if (tile != null) tile.RestoreOriginal();
        }
        affectedTiles.Clear();
        Debug.Log($"Кот поднят. Возвращено клеток: {count}");

        isPlaced = false;

        if (pickUpScript != null)
        {
            pickUpScript.PickUpItem(playerMovement.holdPoint);
            playerMovement.currentHeldItem = this.gameObject;
        }

        if (lookScript != null) lookScript.enabled = true;

        Debug.Log("Кот поднят в руки.");
    }

    void EnableFloorArea(Vector2Int centerCell, int radius)
    {
        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector2Int targetCell = new Vector2Int(centerCell.x + x, centerCell.y + y);
                Vector3 worldPos = CellToWorld(targetCell);

                RaycastHit[] hits = Physics.RaycastAll(new Vector3(worldPos.x, floorCheckHeight, worldPos.z), Vector3.down, floorCheckHeight * 2f);

                foreach (var hit in hits)
                {
                    FloorTile tile = hit.collider.GetComponent<FloorTile>();
                    if (tile != null)
                    {
                        tile.ForceEnable();
                        affectedTiles.Add(tile);
                        Debug.Log($"Включен пол: {tile.gameObject.name}");
                        break;
                    }
                }
            }
        }
    }

    bool HasFloorAt(Vector2Int cell)
    {
        Vector3 worldPos = CellToWorld(cell);
        RaycastHit[] hits = Physics.RaycastAll(new Vector3(worldPos.x, floorCheckHeight, worldPos.z), Vector3.down, floorCheckHeight * 2f);
        foreach (var hit in hits)
        {
            if (hit.collider.GetComponent<FloorTile>() != null) return true;
        }
        return false;
    }

    bool HasItemPlaceAt(Vector2Int cell)
    {
        Vector3 worldPos = CellToWorld(cell);
        RaycastHit[] hits = Physics.RaycastAll(new Vector3(worldPos.x, floorCheckHeight, worldPos.z), Vector3.down, floorCheckHeight * 2f);
        foreach (var hit in hits)
        {
            if (hit.collider.GetComponent("ItemPlace") != null) return true;
        }
        return false;
    }

    private Vector2Int GetCellFromPosition(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x - 0.5f);
        int z = Mathf.RoundToInt(worldPos.z - 0.5f);
        return new Vector2Int(x, z);
    }

    private Vector3 CellToWorld(Vector2Int cell)
    {
        return new Vector3(cell.x + 0.5f, transform.position.y, cell.y + 0.5f);
    }
}
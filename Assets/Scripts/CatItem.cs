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

        if (pickUpScript != null && !pickUpScript.picked)
        {
            isPlaced = true;
        }
    }

    public void TryPlaceCatAtMouse()
    {
        if (playerMovement == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Vector2Int targetCell = GetCellFromPosition(hit.point);
            Vector3 cellCenter = CellToWorld(targetCell);

            Vector2Int playerCell = GetCellFromPosition(playerMovement.transform.position);
            int diffX = Mathf.Abs(targetCell.x - playerCell.x);
            int diffY = Mathf.Abs(targetCell.y - playerCell.y);

            if (diffX <= 1 && diffY <= 1)
            {
                float offsetX = Mathf.Abs(hit.point.x - cellCenter.x);
                float offsetZ = Mathf.Abs(hit.point.z - cellCenter.z);

                if (offsetX > 0.4f || offsetZ > 0.4f)
                {
                    Debug.Log("Клик на краю клетки. Поставьте кота ближе к центру.");
                    return;
                }

                if (HasItemPlaceAt(targetCell))
                {
                    Debug.Log("Тут место для предмета! Кота сюда нельзя.");
                    return;
                }

                if (IsCellBlocked(cellCenter))
                {
                    Debug.Log("Нельзя поставить кота: в центре клетки находится стена.");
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

    bool IsCellBlocked(Vector3 worldPos)
    {
        if (playerMovement == null) return false;

        LayerMask wallLayer = playerMovement.wallLayer;
        float checkRadius = 0.2f;
        Vector3 checkCenter = new Vector3(worldPos.x, worldPos.y + 0.5f, worldPos.z);

        return Physics.CheckSphere(checkCenter, checkRadius, wallLayer);
    }

    void PlaceCat(Vector2Int targetCell)
    {
        // Берем высоту пола в клетке, чтобы кот встал ровно
        float floorY = GetFloorHeight(targetCell);

        Vector3 targetPos = new Vector3(targetCell.x + 0.5f, floorY, targetCell.y + 0.5f);
        transform.position = targetPos;
        transform.SetParent(null);

        pickUpScript.DropItem();
        pickUpScript.picked = false;

        if (lookScript != null) lookScript.enabled = false;
        if (col != null) col.enabled = true;

        isPlaced = true;

        affectedTiles.Clear();
        EnableFloorArea(targetCell, floorRadius);
        Debug.Log($"Кот установлен. Включено клеток: {affectedTiles.Count}");
    }

    public void PickUpCat()
    {
        if (playerMovement == null || playerMovement.holdPoint == null) return;

        Vector2Int catCell = GetCellFromPosition(transform.position);
        Vector2Int playerCell = GetCellFromPosition(playerMovement.transform.position);
        int diffX = Mathf.Abs(catCell.x - playerCell.x);
        int diffY = Mathf.Abs(catCell.y - playerCell.y);

        if (diffX > 1 || diffY > 1)
        {
            Debug.Log("Кот слишком далеко! Поднимать можно только в зоне 3x3.");
            return;
        }

        int count = affectedTiles.Count;
        foreach (var tile in affectedTiles)
        {
            if (tile != null) tile.RestoreOriginal();
        }
        affectedTiles.Clear();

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

    float GetFloorHeight(Vector2Int cell)
    {
        // Здесь мы получаем координаты БЕЗ вызова GetFloorHeight (используем прямую формулу)
        Vector3 worldPos = new Vector3(cell.x + 0.5f, 0, cell.y + 0.5f);

        RaycastHit[] hits = Physics.RaycastAll(new Vector3(worldPos.x, floorCheckHeight, worldPos.z), Vector3.down, floorCheckHeight * 2f);
        foreach (var hit in hits)
        {
            FloorTile tile = hit.collider.GetComponent<FloorTile>();
            if (tile != null) return tile.floorHeight;
        }
        return 0f;
    }

    private Vector2Int GetCellFromPosition(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x - 0.5f);
        int z = Mathf.RoundToInt(worldPos.z - 0.5f);
        return new Vector2Int(x, z);
    }

    private Vector3 CellToWorld(Vector2Int cell)
    {
        // ИСПРАВЛЕНИЕ: здесь больше нет вызова GetFloorHeight, чтобы не было рекурсии
        return new Vector3(cell.x + 0.5f, transform.position.y, cell.y + 0.5f);
    }
}
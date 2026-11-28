using UnityEngine;
using UnityEngine.SceneManagement; // Добавлено для перезапуска сцены
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveDuration = 0.2f;
    public float climbDuration = 0.3f;
    public string floorTag = "Floor";
    public float raycastHeight = 5f;

    [Header("Препятствия (Стены)")]
    public LayerMask wallLayer;

    [Header("Инвентарь")]
    public Transform holdPoint;
    public GameObject currentHeldItem;

    private Camera cam;
    private Vector2Int currentCell;
    private bool isMoving = false;
    private bool isDead = false; // Флаг, чтобы не запускать перезапуск много раз за кадр

    void Awake()
    {
        cam = Camera.main;
        currentCell = WorldToCell(transform.position);
    }

    void Update()
    {
        if (isMoving || isDead) return;

        // ПРОВЕРКА: стоит ли игрок на выключенной клетке?
        CheckIfStandingOnDisabledFloor();

        // ЛКМ — движение
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.GetComponent<CatItem>() != null) return;
                Vector2Int targetCell = WorldToCell(hit.point);
                TryMoveToCell(targetCell);
            }
        }

        // ПКМ — взаимодействие
        if (Input.GetMouseButtonDown(1))
        {
            HandleRightClick();
        }
    }

    // Проверка на выключенный пол под ногами
    void CheckIfStandingOnDisabledFloor()
    {
        Vector3 rayOrigin = new Vector3(transform.position.x, transform.position.y + raycastHeight, transform.position.z);
        RaycastHit[] hits = Physics.RaycastAll(rayOrigin, Vector3.down, raycastHeight * 2f);

        foreach (var hit in hits)
        {
            FloorTile floor = hit.collider.GetComponent<FloorTile>();
            if (floor != null)
            {
                // Если нашли пол, и он выключен
                if (!floor.IsWalkable())
                {
                    TriggerRestart();
                }
                return; // Нашли пол, дальше не смотрим
            }
        }
    }

    // Перезапуск сцены
    void TriggerRestart()
    {
        isDead = true;
        Debug.Log("Игрок оказался на выключенной клетке! Перезапуск сцены...");

        // Загружаем текущую сцену заново
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void TryMoveToCell(Vector2Int targetCell)
    {
        int diffX = Mathf.Abs(targetCell.x - currentCell.x);
        int diffY = Mathf.Abs(targetCell.y - currentCell.y);

        if (diffX <= 1 && diffY <= 1 && (diffX != 0 || diffY != 0))
        {
            Vector3 targetWorldPos = CellToWorld(targetCell, transform.position.y);

            if (CheckFloorAt(targetWorldPos))
            {
                if (IsCellBlocked(targetWorldPos))
                {
                    Debug.Log("На пути стена! Двигаться нельзя.");
                    return;
                }

                float targetY = GetFloorHeight(targetCell);
                StartCoroutine(MoveCoroutine(targetCell, targetWorldPos, targetY));
            }
            else
            {
                Debug.Log("Там нет пола!");
            }
        }
    }

    bool IsCellBlocked(Vector3 worldPos)
    {
        Vector3 halfExtents = new Vector3(0.4f, 0.5f, 0.4f);
        Vector3 checkCenter = new Vector3(worldPos.x, worldPos.y + 0.5f, worldPos.z);
        return Physics.CheckBox(checkCenter, halfExtents, Quaternion.identity, wallLayer);
    }

    void HandleRightClick()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit[] hits = Physics.RaycastAll(ray, 100f);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        CatItem catClicked = null;
        PickUp itemClicked = null;
        Vector3 clickPoint = Vector3.zero;
        bool hasClickPoint = false;

        foreach (var hit in hits)
        {
            if (!hasClickPoint) { clickPoint = hit.point; hasClickPoint = true; }
            if (catClicked == null) { CatItem cat = hit.collider.GetComponent<CatItem>(); if (cat != null) catClicked = cat; }
            if (itemClicked == null) { PickUp pickUp = hit.collider.GetComponent<PickUp>(); if (pickUp != null) itemClicked = pickUp; }
        }

        if (itemClicked != null)
        {
            itemClicked.OnInteract(this);
        }

        if (catClicked != null)
        {
            PickUp catPickUp = catClicked.GetComponent<PickUp>();
            if (!catPickUp.picked && currentHeldItem == null && IsInPlayerZone(catClicked.transform.position))
            {
                catClicked.PickUpCat();
            }
            return;
        }

        if (currentHeldItem != null && currentHeldItem.GetComponent<CatItem>() != null)
        {
            currentHeldItem.GetComponent<CatItem>().TryPlaceCatAtMouse();
            return;
        }

        if (currentHeldItem != null)
        {
            Vector2Int clickCell = WorldToCell(clickPoint);
            ItemPlace placeInCell = FindItemPlaceInCell(clickCell);

            if (placeInCell != null)
            {
                if (IsCellBlocked(placeInCell.transform.position))
                {
                    Debug.Log("Место за стеной!");
                    return;
                }

                PickUp heldItem = currentHeldItem.GetComponent<PickUp>();
                if (heldItem != null && placeInCell.TryPlaceItem(heldItem)) return;
            }

            DropHeldItemAt(clickPoint);
            return;
        }

        if (currentHeldItem == null && itemClicked != null && !itemClicked.picked && IsInPlayerZone(itemClicked.transform.position))
        {
            if (itemClicked.canBePickedUp)
            {
                if (IsCellBlocked(itemClicked.transform.position))
                {
                    Debug.Log("Предмет за стеной!");
                    return;
                }

                itemClicked.PickUpItem(holdPoint);
                currentHeldItem = itemClicked.gameObject;
            }
        }
    }

    void DropHeldItemAt(Vector3 worldPoint)
    {
        PickUp heldPickUp = currentHeldItem.GetComponent<PickUp>();
        if (heldPickUp == null) return;

        Vector2Int targetCell = WorldToCell(worldPoint);
        if (!IsInPlayerZone(worldPoint)) return;

        float dropY = GetFloorHeight(targetCell);
        Vector3 dropPos = new Vector3(targetCell.x + 0.5f, dropY, targetCell.y + 0.5f);

        if (IsCellBlocked(dropPos))
        {
            Debug.Log("Нельзя выбросить предмет за стену!");
            return;
        }

        heldPickUp.transform.position = dropPos;
        heldPickUp.DropItem();
    }

    ItemPlace FindItemPlaceInCell(Vector2Int cell)
    {
        Vector3 worldPos = CellToWorld(cell, 0);
        RaycastHit[] hits = Physics.RaycastAll(new Vector3(worldPos.x, 20f, worldPos.z), Vector3.down, 40f);
        foreach (var hit in hits)
        {
            ItemPlace place = hit.collider.GetComponent<ItemPlace>();
            if (place != null) return place;
        }
        return null;
    }

    bool IsInPlayerZone(Vector3 worldPoint)
    {
        Vector2Int targetCell = WorldToCell(worldPoint);
        Vector2Int playerCell = WorldToCell(transform.position);
        return Mathf.Abs(targetCell.x - playerCell.x) <= 1 && Mathf.Abs(targetCell.y - playerCell.y) <= 1;
    }

    public void ClearHeldItem()
    {
        currentHeldItem = null;
    }

    bool CheckFloorAt(Vector3 worldPos)
    {
        RaycastHit[] hits = Physics.RaycastAll(new Vector3(worldPos.x, worldPos.y + raycastHeight, worldPos.z), Vector3.down, raycastHeight * 2f);
        foreach (var hit in hits)
        {
            if (hit.collider.CompareTag(floorTag)) return true;
            FloorTile floor = hit.collider.GetComponent<FloorTile>();
            if (floor != null && floor.IsWalkable()) return true;
        }
        return false;
    }

    IEnumerator MoveCoroutine(Vector2Int targetCell, Vector3 targetWorldPos, float targetY)
    {
        isMoving = true;
        Vector3 startPos = transform.position;

        if (Mathf.Abs(targetY - startPos.y) > 0.01f)
        {
            float timer = 0f;
            Vector3 climbStart = transform.position;
            Vector3 climbEnd = new Vector3(startPos.x, targetY, startPos.z);
            while (timer < climbDuration)
            {
                timer += Time.deltaTime;
                transform.position = Vector3.Lerp(climbStart, climbEnd, timer / climbDuration);
                yield return null;
            }
            transform.position = climbEnd;
        }

        float moveTimer = 0f;
        Vector3 horizontalStart = transform.position;
        Vector3 horizontalEnd = new Vector3(targetWorldPos.x, targetY, targetWorldPos.z);
        while (moveTimer < moveDuration)
        {
            moveTimer += Time.deltaTime;
            transform.position = Vector3.Lerp(horizontalStart, horizontalEnd, moveTimer / moveDuration);
            yield return null;
        }

        transform.position = horizontalEnd;
        currentCell = targetCell;
        isMoving = false;
    }

    float GetFloorHeight(Vector2Int cell)
    {
        Vector3 worldPos = CellToWorld(cell, 0);
        RaycastHit[] hits = Physics.RaycastAll(new Vector3(worldPos.x, 20f, worldPos.z), Vector3.down, 40f);
        foreach (var hit in hits)
        {
            FloorTile tile = hit.collider.GetComponent<FloorTile>();
            if (tile != null) return tile.floorHeight;
        }
        return 0f;
    }

    private Vector2Int WorldToCell(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x - 0.5f);
        int z = Mathf.RoundToInt(worldPos.z - 0.5f);
        return new Vector2Int(x, z);
    }

    private Vector3 CellToWorld(Vector2Int cell, float y)
    {
        return new Vector3(cell.x + 0.5f, y, cell.y + 0.5f);
    }
}
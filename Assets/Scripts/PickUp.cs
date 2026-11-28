using UnityEngine;

public class PickUp : MonoBehaviour
{
    public int ID = 0;
    public bool picked = false;

    [Header("Настройки предмета")]
    public bool canBePickedUp = true;

    [Header("Настройки протирания")]
    public bool canBeWiped = false;
    public Color wipedColor = Color.cyan;

    [Header("Настройки квеста")]
    public QuestObjective objective;
    public QuestReward rewardOnComplete;

    private looking lookScript;
    private Collider col;
    private Rigidbody rb;
    private bool isCompleted = false;

    private Renderer rend;
    private Color originalColor;
    private PlayerMovement player;

    void Start()
    {
        lookScript = GetComponent<looking>();
        col = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();

        rend = GetComponent<Renderer>();
        if (rend != null) originalColor = rend.material.color;

        if (rewardOnComplete == null)
        {
            rewardOnComplete = ScriptableObject.CreateInstance<QuestRewardNone>();
        }

        player = FindObjectOfType<PlayerMovement>();
    }

    public void PickUpItem(Transform holdPoint)
    {
        if (picked) return;
        if (holdPoint == null) return;

        if (!canBePickedUp)
        {
            Debug.Log($"{gameObject.name}: Этот предмет нельзя поднять.");
            return;
        }

        picked = true;
        if (rb != null) rb.isKinematic = true;

        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        if (col != null) col.enabled = false;
    }

    public void DropItem()
    {
        picked = false;
        transform.SetParent(null);

        if (rb != null) rb.isKinematic = false;
        if (col != null) col.enabled = true;

        if (player != null) player.ClearHeldItem();
    }

    // ВЫЗЫВАЕТСЯ ИЗ PlayerMovement ПРИ КЛИКЕ ПКМ
    public void OnInteract(PlayerMovement pm)
    {
        if (objective == null)
        {
            Wipe();
            return;
        }

        // --- НОВОЕ: Задание "Переключить клетки пола" ---
        if (objective is QuestObjectiveToggleFloors toggleObjective)
        {
            // Вызываем переключение (включить/выключить)
            toggleObjective.Toggle();
            Wipe(); // Визуальный эффект, если нужно
            return;
        }

        // --- Задание "Уничтожить предмет" ---
        if (isCompleted) return; // Для остальных заданий выполнение одноразовое

        if (objective is QuestObjectiveDestroy destroyObjective)
        {
            Vector2Int myCell = WorldToCell(transform.position);
            Vector2Int playerCell = WorldToCell(pm.transform.position);
            int diffX = Mathf.Abs(myCell.x - playerCell.x);
            int diffY = Mathf.Abs(myCell.y - playerCell.y);

            if (diffX > 1 || diffY > 1)
            {
                Debug.Log("Слишком далеко! Предмет должен быть в зоне 3x3.");
                return;
            }

            if (destroyObjective.requireHeight)
            {
                float playerY = pm.transform.position.y;
                float diff = Mathf.Abs(playerY - destroyObjective.requiredHeight);
                if (diff > destroyObjective.heightTolerance) return;
            }

            Wipe();
            CompleteQuest();
            Destroy(gameObject);
            return;
        }

        // --- Задание "Клик на высоте" ---
        if (objective is QuestObjectiveClickAtHeight clickObjective)
        {
            float playerY = pm.transform.position.y;
            float diff = Mathf.Abs(playerY - clickObjective.requiredHeight);

            if (diff <= clickObjective.heightTolerance)
            {
                Wipe();
                CompleteQuest();
            }
            return;
        }

        Wipe();
    }

    public void Wipe()
    {
        if (!canBeWiped) return;
        if (rend != null) rend.material.color = wipedColor;
    }

    private void CompleteQuest()
    {
        isCompleted = true;
        if (rewardOnComplete != null) rewardOnComplete.Execute();
    }

    private Vector2Int WorldToCell(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x - 0.5f);
        int z = Mathf.RoundToInt(worldPos.z - 0.5f);
        return new Vector2Int(x, z);
    }
}
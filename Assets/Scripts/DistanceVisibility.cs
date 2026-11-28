using UnityEngine;

public class DistanceVisibility : MonoBehaviour
{
    [Header("Настройки видимости")]
    [Tooltip("Расстояние в клетках, дальше которого объект полностью пропадает")]
    public float hideDistance = 4.5f;

    private Transform player;
    private Renderer[] renderers;

    void Start()
    {
        // Ищем ребёнка напрямую по его скрипту движения (тег больше не нужен!)
        PlayerMovement pm = FindFirstObjectByType<PlayerMovement>();
        if (pm != null)
        {
            player = pm.transform;
        }
        else
        {
            Debug.LogError("DistanceVisibility: Не найден объект со скриптом PlayerMovement!");
        }

        renderers = GetComponentsInChildren<Renderer>(true);
    }

    void Update()
    {
        if (player == null) return;

        // Считаем расстояние по X и Z (игнорируя высоту)
        float dx = transform.position.x - player.position.x;
        float dz = transform.position.z - player.position.z;
        float distance = Mathf.Sqrt(dx * dx + dz * dz);

        bool isVisible = distance <= hideDistance;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && renderers[i].enabled != isVisible)
            {
                renderers[i].enabled = isVisible;
            }
        }
    }
}
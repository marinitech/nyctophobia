using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider))]
public class Stairs : MonoBehaviour
{
    [Header("Настройки лестницы")]
    [Tooltip("Высота, на которую нужно поднять игрока (по Y)")]
    public float targetHeight = 1.0f;

    [Tooltip("Скорость подъема/спуска")]
    public float transitionSpeed = 3f;

    private PlayerMovement player;
    private bool isTransitioning = false;
    private float originalY;

    void Start()
    {
        // Ищем игрока на сцене
        player = FindObjectOfType<PlayerMovement>();
        originalY = transform.position.y;

        // Убедимся, что коллайдер — триггер
        BoxCollider col = GetComponent<BoxCollider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isTransitioning)
        {
            StartCoroutine(TransitionToHeight(targetHeight));
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && !isTransitioning)
        {
            StartCoroutine(TransitionToHeight(originalY));
        }
    }

    IEnumerator TransitionToHeight(float targetY)
    {
        if (player == null) yield break;

        isTransitioning = true;

        // Отключаем движение игрока на время анимации
        PlayerMovement pm = player.GetComponent<PlayerMovement>();
        // Если у вас есть флаг isMoving, можно установить его true, чтобы заблокировать клики.
        // Здесь мы просто плавно двигаем игрока.

        Vector3 startPos = player.transform.position;
        Vector3 endPos = new Vector3(startPos.x, targetY, startPos.z);

        float timer = 0f;
        float duration = 1f / transitionSpeed;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            player.transform.position = Vector3.Lerp(startPos, endPos, timer / duration);
            yield return null;
        }

        player.transform.position = endPos;
        isTransitioning = false;
    }
}
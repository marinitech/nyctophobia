using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Transform target;
    private Vector3 offset;

    void Start()
    {
        // Находим игрока по тегу
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            target = player.transform;
            // Запоминаем изначальное смещение камеры относительно игрока
            offset = transform.position - target.position;
        }
    }

    void LateUpdate()
    {
        // Если игрок найден, двигаем камеру вместе с ним
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }
}
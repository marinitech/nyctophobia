using UnityEngine;

public class looking : MonoBehaviour
{
    // Ссылка на камеру. Если не назначить, скрипт найдет главную камеру автоматически.
    public Camera targetCamera;

    void Start()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    // Используем LateUpdate, чтобы поворот происходил после всех вычислений анимации
    void LateUpdate()
    {
        if (targetCamera != null)
        {
            // Поворачиваем объект так, чтобы его передняя ось (Z) смотрела на камеру
            transform.LookAt(targetCamera.transform.position);
        }
    }
}
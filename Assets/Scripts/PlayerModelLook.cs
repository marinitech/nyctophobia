using UnityEngine;

public class PlayerModelLook : MonoBehaviour
{
    [Header("Настройки поворота")]
    [Tooltip("Скорость поворота модели (чем больше, тем быстрее)")]
    public float turnSpeed = 10f;

    [Tooltip("Смещение угла, если модель изначально смотрит не вперед (например, 90, если она смотрит вправо)")]
    public float angleOffset = 0f;

    private Vector3 lastPosition;
    private Vector3 moveDirection;

    void Start()
    {
        // Запоминаем стартовую позицию родителя (игрока)
        lastPosition = transform.parent.position;
    }

    void Update()
    {
        // Если родителя нет, ничего не делаем
        if (transform.parent == null) return;

        // Вычисляем, куда сдвинулся игрок с прошлого кадра
        Vector3 currentPosition = transform.parent.position;
        Vector3 moveDelta = currentPosition - lastPosition;

        // Если игрок сдвинулся (дистанция больше 0.001, чтобы избежать дрожания)
        if (moveDelta.sqrMagnitude > 0.001f)
        {
            moveDirection = moveDelta.normalized;
            lastPosition = currentPosition;
        }

        // Если есть направление движения, плавно поворачиваем модельку
        if (moveDirection != Vector3.zero)
        {
            // Вычисляем угол поворота по осям X и Z (для вида сверху)
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg + angleOffset;

            // Плавно интерполируем текущий угол к целевому
            float currentAngle = transform.eulerAngles.y;
            float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, Time.deltaTime * turnSpeed);

            // Применяем поворот только по оси Y (чтобы модель не наклонялась)
            transform.rotation = Quaternion.Euler(0f, newAngle, 0f);
        }
    }
}
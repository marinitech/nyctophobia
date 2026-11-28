using UnityEngine;
using System.Collections.Generic;

public class ItemPlace : MonoBehaviour
{
    public int placeID = 1;
    public Transform snapPoint;

    [Header("Настройки стопки")]
    [Tooltip("Высота, на которую поднимается каждый следующий предмет (чтобы они не слипались)")]
    public float stackHeightOffset = 0.2f;

    // Список всех предметов, которые стоят на этом месте
    private List<PickUp> placedItems = new List<PickUp>();

    public bool TryPlaceItem(PickUp item)
    {
        if (item == null) return false;
        if (item.GetComponent<CatItem>() != null) return false; // Кота сюда нельзя

        // Проверяем ID
        if (item.ID == placeID)
        {
            // Прикрепляем предмет к точке
            item.transform.SetParent(snapPoint != null ? snapPoint : transform);

            // Вычисляем позицию: центр + смещение по Y в зависимости от количества предметов
            Vector3 targetLocalPos = new Vector3(0, placedItems.Count * stackHeightOffset, 0);
            item.transform.localPosition = targetLocalPos;
            item.transform.localRotation = Quaternion.identity;

            // Отвязываем физику и логику подбора
            item.DropItem();

            // ЗАПРЕЩАЕМ ПОДБИРАТЬ: отключаем логику скрипта
            item.canBePickedUp = false;
            item.enabled = false;

            // НОВОЕ: Отключаем BoxCollider (и любой другой Collider)
            Collider[] colliders = item.GetComponentsInChildren<Collider>();
            foreach (var col in colliders)
            {
                col.enabled = false;
            }

            // Добавляем в список
            placedItems.Add(item);

            Debug.Log($"Предмет {item.name} установлен на место {gameObject.name}. Всего предметов: {placedItems.Count}");

            // Проверка квеста
            if (item.objective != null)
            {
                bool isCompleted = item.objective.CheckCompletion(item, this);
                if (isCompleted)
                {
                    Debug.Log($"Цель выполнена: {item.objective.GetDescription()}");
                    if (item.rewardOnComplete != null) item.rewardOnComplete.Execute();
                }
            }
            return true;
        }

        Debug.Log($"ID не совпал: предмет {item.ID}, место {placeID}.");
        return false;
    }
}
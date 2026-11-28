using UnityEngine;

[CreateAssetMenu(fileName = "ActivateObjectReward", menuName = "Quests/Rewards/Activate Object")]
public class QuestRewardActivateObject : QuestReward
{
    [Header("Активация (Обязательно)")]
    [Tooltip("Имя объекта в сцене, который нужно ВКЛЮЧИТЬ (объект должен быть выключен изначально)")]
    public string targetObjectToActivate;

    [Header("Деактивация (Необязательно)")]
    [Tooltip("Имя объекта в сцене, который нужно ВЫКЛЮЧИТЬ (оставьте пустым, если не нужно)")]
    public string targetObjectToDeactivate;

    public override void Execute()
    {
        // 1. Включаем объект
        if (!string.IsNullOrEmpty(targetObjectToActivate))
        {
            GameObject objToActivate = FindObjectByNameInScene(targetObjectToActivate);
            if (objToActivate != null)
            {
                objToActivate.SetActive(true);
                Debug.Log($"Объект {targetObjectToActivate} успешно активирован!");
            }
            else
            {
                Debug.LogError($"Объект для активации с именем '{targetObjectToActivate}' не найден в сцене!");
            }
        }
        else
        {
            Debug.LogWarning("В награде не указан объект для активации.");
        }

        // 2. Выключаем объект (если указан)
        if (!string.IsNullOrEmpty(targetObjectToDeactivate))
        {
            GameObject objToDeactivate = FindObjectByNameInScene(targetObjectToDeactivate);
            if (objToDeactivate != null)
            {
                objToDeactivate.SetActive(false);
                Debug.Log($"Объект {targetObjectToDeactivate} успешно деактивирован!");
            }
            else
            {
                Debug.LogError($"Объект для деактивации с именем '{targetObjectToDeactivate}' не найден в сцене!");
            }
        }
    }

    // Вспомогательный метод для поиска объекта по имени, даже если он выключен
    private GameObject FindObjectByNameInScene(string name)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (var obj in allObjects)
        {
            // Проверяем, что объект находится в сцене (а не в префабе или папке Assets)
            if (obj.name == name && obj.scene.IsValid())
            {
                return obj;
            }
        }
        return null;
    }
}
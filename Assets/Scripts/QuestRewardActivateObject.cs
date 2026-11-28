using UnityEngine;

[CreateAssetMenu(fileName = "ActivateObjectReward", menuName = "Quests/Rewards/Activate Object")]
public class QuestRewardActivateObject : QuestReward
{
    [Header("Активация (Обязательно)")]
    public string targetObjectToActivate;

    [Header("Деактивация (Необязательно)")]
    public string targetObjectToDeactivate;

    public override void Execute()
    {
        // 1. Начисляем очки (вызов базового метода)
        base.Execute();

        // 2. Включаем объект
        if (!string.IsNullOrEmpty(targetObjectToActivate))
        {
            GameObject obj = FindObjectByNameInScene(targetObjectToActivate);
            if (obj != null)
            {
                obj.SetActive(true);
                Debug.Log($"Объект {targetObjectToActivate} активирован.");
            }
            else Debug.LogError($"Объект '{targetObjectToActivate}' не найден!");
        }

        // 3. Выключаем объект
        if (!string.IsNullOrEmpty(targetObjectToDeactivate))
        {
            GameObject obj = FindObjectByNameInScene(targetObjectToDeactivate);
            if (obj != null)
            {
                obj.SetActive(false);
                Debug.Log($"Объект {targetObjectToDeactivate} деактивирован.");
            }
            else Debug.LogError($"Объект '{targetObjectToDeactivate}' не найден!");
        }
    }

    private GameObject FindObjectByNameInScene(string name)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (var obj in allObjects)
        {
            if (obj.name == name && obj.scene.IsValid()) return obj;
        }
        return null;
    }
}
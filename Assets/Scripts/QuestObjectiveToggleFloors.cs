using UnityEngine;

[CreateAssetMenu(fileName = "ToggleFloorsObjective", menuName = "Quests/Objectives/Toggle Floors")]
public class QuestObjectiveToggleFloors : QuestObjective
{
    [Header("Настройки поиска клеток")]
    [Tooltip("Тег, которым помечены клетки пола")]
    public string floorTag = "ToggleFloor";

    [Header("Объект для включения/выключения")]
    [Tooltip("Точное имя объекта в сцене")]
    public string targetObjectName;

    // Флаг для отслеживания перезапуска игры
    private static bool sessionStarted = false;

    // Внутреннее состояние
    private bool isActive = false;

    public override bool CheckCompletion(PickUp item, ItemPlace place)
    {
        return false;
    }

    public override string GetDescription()
    {
        return "Переключить клетки пола по тегу и объект";
    }

    public void Toggle()
    {
        // При первом вызове в новой сессии сбрасываем состояние
        if (!sessionStarted)
        {
            isActive = false;
            sessionStarted = true;
        }

        // Инвертируем состояние (первый клик сделает true)
        isActive = !isActive;
        Debug.Log($"Переключение. Включено: {isActive}");

        // Находим клетки по тегу
        GameObject[] floorObjects = GameObject.FindGameObjectsWithTag(floorTag);

        int changedCount = 0;

        foreach (var go in floorObjects)
        {
            FloorTile tile = go.GetComponent<FloorTile>();
            if (tile != null)
            {
                if (isActive)
                {
                    tile.ForceEnable();
                }
                else
                {
                    tile.ForceDisable();
                }
                changedCount++;
            }
        }

        Debug.Log($"Переключено клеток: {changedCount}");

        // Включаем/выключаем объект
        if (!string.IsNullOrEmpty(targetObjectName))
        {
            GameObject targetObj = FindObjectByNameInScene(targetObjectName);
            if (targetObj != null)
            {
                targetObj.SetActive(isActive);
            }
            else
            {
                Debug.LogWarning($"Объект с именем '{targetObjectName}' не найден!");
            }
        }
    }

    // Сброс статической переменной при выходе из Play Mode
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticVariables()
    {
        sessionStarted = false;
    }

    private GameObject FindObjectByNameInScene(string name)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (var obj in allObjects)
        {
            if (obj.name == name && obj.scene.IsValid())
            {
                return obj;
            }
        }
        return null;
    }
}
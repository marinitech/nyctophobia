using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ToggleFloorsObjective", menuName = "Quests/Objectives/Toggle Floors")]
public class QuestObjectiveToggleFloors : QuestObjective
{
    [Header("Настройки поиска клеток")]
    [Tooltip("Тег, которым помечены клетки пола (например, ToggleFloor)")]
    public string floorTag = "ToggleFloor";

    [Header("Объект для включения/выключения")]
    [Tooltip("Точное имя объекта в сцене, который нужно включать/выключать")]
    public string targetObjectName;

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
        isActive = !isActive;
        Debug.Log($"Переключение клеток. Состояние: {isActive}");

        // 1. Находим ВСЕ клетки с указанным тегом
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
            else
            {
                Debug.LogWarning($"На объекте {go.name} с тегом {floorTag} нет скрипта FloorTile!");
            }
        }

        Debug.Log($"Переключено клеток: {changedCount}");

        // 2. Включаем/выключаем объект (поиск по имени)
        if (!string.IsNullOrEmpty(targetObjectName))
        {
            GameObject targetObj = FindObjectByNameInScene(targetObjectName);
            if (targetObj != null)
            {
                targetObj.SetActive(isActive);
                Debug.Log($"Объект {targetObjectName} переключен в состояние: {isActive}");
            }
            else
            {
                Debug.LogError($"Объект с именем '{targetObjectName}' не найден в сцене!");
            }
        }
    }

    // Вспомогательный метод для поиска объекта по имени, даже если он выключен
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
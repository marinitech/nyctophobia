using UnityEngine;

[CreateAssetMenu(fileName = "DestroyObjective", menuName = "Quests/Objectives/Destroy Item")]
public class QuestObjectiveDestroy : QuestObjective
{
    [Header("Условия удаления")]
    [Tooltip("Нужно ли проверять высоту игрока для удаления?")]
    public bool requireHeight = false;

    [Tooltip("Требуемая высота игрока (если включена проверка)")]
    public float requiredHeight = 0f;

    [Tooltip("Погрешность высоты")]
    public float heightTolerance = 0.1f;

    public override bool CheckCompletion(PickUp item, ItemPlace place)
    {
        // Для этого типа задания метод не используется (удаление происходит через OnInteract).
        return false;
    }

    public override string GetDescription()
    {
        return requireHeight
            ? $"Удалить предмет на высоте {requiredHeight}"
            : "Удалить предмет кликом";
    }
}
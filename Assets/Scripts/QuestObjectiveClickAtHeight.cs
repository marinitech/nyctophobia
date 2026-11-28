using UnityEngine;

[CreateAssetMenu(fileName = "ClickAtHeightObjective", menuName = "Quests/Objectives/Click at Height")]
public class QuestObjectiveClickAtHeight : QuestObjective
{
    [Header("Условие высоты")]
    [Tooltip("Необходимая высота игрока (Y), чтобы клик по предмету засчитался")]
    public float requiredHeight = 0f;

    [Tooltip("Погрешность высоты (чтобы не было проблем с дробями)")]
    public float heightTolerance = 0.1f;

    public override bool CheckCompletion(PickUp item, ItemPlace place)
    {
        // Этот метод вызывается из ItemPlace, но для этого задания он не нужен.
        // Мы будем обрабатывать завершение прямо в PickUp.
        return false;
    }

    public override string GetDescription()
    {
        return $"Кликнуть по предмету на высоте {requiredHeight}";
    }
}
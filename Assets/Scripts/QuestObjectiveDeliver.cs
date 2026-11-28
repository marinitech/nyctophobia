using UnityEngine;

[CreateAssetMenu(fileName = "DeliverObjective", menuName = "Quests/Objectives/Deliver to Point")]
public class QuestObjectiveDeliver : QuestObjective
{
    public override bool CheckCompletion(PickUp item, ItemPlace place)
    {
        // В этой простой реализации мы просто проверяем, что предмет доставлен.
        // Если нужно проверять ID места, логику можно усложнить.
        return true;
    }

    public override string GetDescription()
    {
        return "Доставить предмет в указанную точку.";
    }
}
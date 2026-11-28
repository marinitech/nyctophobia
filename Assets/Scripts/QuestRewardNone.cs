using UnityEngine;

[CreateAssetMenu(fileName = "NoneReward", menuName = "Quests/Rewards/None")]
public class QuestRewardNone : QuestReward
{
    public override void Execute()
    {
        Debug.Log("Квест выполнен. Наград нет.");
    }
}
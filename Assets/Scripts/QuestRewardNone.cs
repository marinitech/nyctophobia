using UnityEngine;

[CreateAssetMenu(fileName = "NoneReward", menuName = "Quests/Rewards/None")]
public class QuestRewardNone : QuestReward
{
    public override void Execute()
    {
        base.Execute(); // Начислит очки, если указаны
        Debug.Log("Пустая награда выполнена.");
    }
}
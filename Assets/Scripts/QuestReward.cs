using UnityEngine;

public abstract class QuestReward : ScriptableObject
{
    [Header("Награда в очках")]
    [Tooltip("Сколько очков дать при выполнении квеста (0, если не нужно)")]
    public int pointsToGive = 0;

    public virtual void Execute()
    {
        if (pointsToGive > 0)
        {
            ScoreManager manager = FindObjectOfType<ScoreManager>();
            if (manager != null)
            {
                manager.AddPoints(pointsToGive);
            }
            else
            {
                Debug.LogError("Не найден ScoreManager на сцене! Очки не начислены.");
            }
        }
    }
}
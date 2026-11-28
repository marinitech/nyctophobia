using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Настройки очков")]
    public int currentPoints = 0;
    public int requiredPoints = 10;

    [Header("Награда за победу")]
    public GameObject winObject;

    private bool isTriggered = false;

    void Start()
    {
        // Убедимся, что объект победы выключен на старте
        if (winObject != null) winObject.SetActive(false);
        CheckPoints();
    }

    public void AddPoints(int amount)
    {
        if (isTriggered) return;

        currentPoints += amount;
        Debug.Log($"Получено {amount} очков. Всего: {currentPoints}/{requiredPoints}");

        CheckPoints();
    }

    void CheckPoints()
    {
        if (currentPoints >= requiredPoints && !isTriggered)
        {
            isTriggered = true;
            Debug.Log("Набрано достаточно очков! Активируем объект.");

            if (winObject != null)
            {
                winObject.SetActive(true);
            }
        }
    }
}
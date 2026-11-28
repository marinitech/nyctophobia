using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class QuitOnActivate : MonoBehaviour
{
    void Start()
    {
        // Если объект включен при запуске сцены, игра закроется сразу
        // Раскомментируйте, если нужно чтобы игра закрывалась сразу при старте
        // QuitGame();
    }

    void OnEnable()
    {
        QuitGame();
    }

    // Вы можете вызвать этот метод из другого скрипта
    public void QuitGame()
    {
        Debug.Log("Закрытие игры...");

#if UNITY_EDITOR
        // Останавливаем Play Mode в редакторе
        EditorApplication.isPlaying = false;
#else
            // Закрываем игру в билде
            Application.Quit();
#endif
    }
}
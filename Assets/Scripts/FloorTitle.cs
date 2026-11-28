using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class FloorTile : MonoBehaviour
{
    [Header("Настройки пола")]
    public bool isFloor = true;

    [Header("Высота клетки")]
    public float floorHeight = 0f;

    [Header("Настройки цвета")]
    public bool changeColorWhenDisabled = true;
    public Color enabledColor = Color.white;
    public Color disabledColor = Color.red;

    private Renderer rend;
    private Material mat;
    private bool originalIsFloor;
    private bool hasSavedOriginal = false;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        mat = rend.material;
    }

    void Start()
    {
        SaveOriginal();
        UpdateColor();
    }

    void OnValidate()
    {
        if (rend != null && mat != null) UpdateColor();
    }

    void SaveOriginal()
    {
        if (!hasSavedOriginal)
        {
            originalIsFloor = isFloor;
            hasSavedOriginal = true;
        }
    }

    // Делаем публичным, чтобы задание могло обновлять цвет
    public void UpdateColor()
    {
        if (changeColorWhenDisabled)
            mat.color = isFloor ? enabledColor : disabledColor;
        else
            mat.color = Color.white;
    }

    public bool IsWalkable() => isFloor;

    public void ForceEnable()
    {
        SaveOriginal();
        isFloor = true;
        UpdateColor();
    }

    public void RestoreOriginal()
    {
        if (hasSavedOriginal)
        {
            isFloor = originalIsFloor;
            UpdateColor();
        }
    }

    // НОВЫЙ МЕТОД для принудительного выключения
    public void ForceDisable()
    {
        SaveOriginal();
        isFloor = false;
        UpdateColor();
    }
}
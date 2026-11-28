using UnityEngine;

public abstract class QuestObjective : ScriptableObject
{
    // “ип ItemPlace с большой буквы
    public abstract bool CheckCompletion(PickUp item, ItemPlace place);

    public abstract string GetDescription();
}
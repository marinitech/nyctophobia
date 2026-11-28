using UnityEngine;

public class CatPickup : MonoBehaviour
{
    private CatItem catItem;
    private PlayerMovement playerMovement;

    void Start()
    {
        catItem = GetComponent<CatItem>();
        playerMovement = FindObjectOfType<PlayerMovement>();
    }

    void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if (playerMovement != null && playerMovement.currentHeldItem == null)
            {
                catItem.PickUpCat();
            }
            else
            {
                Debug.Log("Руки заняты!");
            }
        }
    }
}
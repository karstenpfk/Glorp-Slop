using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] public ItemData item;
    [SerializeField] private Transform holdPoint;
    [SerializeField] private ItemData empty;
    private GameObject itemModel;
    public bool isHoldingItem = false;

    public void PickUpItem(ItemData data)
    {

        item = data;
        isHoldingItem = true;
        itemModel = Instantiate(item.model, holdPoint.position, holdPoint.rotation, holdPoint.transform);
    }

    public void UseItem()
    {

        item = empty;
        isHoldingItem = false;
        Destroy(itemModel);
    }
}

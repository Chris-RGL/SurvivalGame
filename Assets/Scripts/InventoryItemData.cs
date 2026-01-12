using UnityEngine;

[System.Serializable]
public class InventoryItemData
{
    public string itemName;
    public Sprite itemIcon;
    public int quantity;

    public InventoryItemData(string name, Sprite icon)
    {
        itemName = name;
        itemIcon = icon;
        quantity = 1;
    }
}
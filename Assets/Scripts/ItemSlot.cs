using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    public int slotIndex = -1;
    public bool isEquipmentSlot = false;

    public void OnDrop(PointerEventData eventData)
    {
        // The DraggableItem component handles the actual logic
        // This just marks the slot as a valid drop target
    }
}
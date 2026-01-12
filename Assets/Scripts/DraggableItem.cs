using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int itemIndex;
    public bool isEquipmentSlot = false;

    private Transform originalParent;
    private Vector3 originalPosition;
    private CanvasGroup canvasGroup;
    private Canvas canvas;
    private RectTransform rectTransform;
    private int originalSiblingIndex;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        canvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Store original position and parent
        originalParent = transform.parent;
        originalPosition = rectTransform.anchoredPosition;
        originalSiblingIndex = transform.GetSiblingIndex();

        // Make item semi-transparent while dragging
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;

        // Move to canvas root so it renders on top
        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Follow the cursor
        rectTransform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Restore opacity and raycasts
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        // Check if we dropped on a valid slot
        GameObject dropTarget = eventData.pointerCurrentRaycast.gameObject;
        ItemSlot targetSlot = null;
        bool validDrop = false;

        if (dropTarget != null)
        {
            targetSlot = dropTarget.GetComponent<ItemSlot>();

            // Check parent if direct component not found
            if (targetSlot == null)
            {
                targetSlot = dropTarget.GetComponentInParent<ItemSlot>();
            }
        }

        if (targetSlot != null)
        {
            // Valid drop target found
            ModernInventory inventory = FindObjectOfType<ModernInventory>();

            if (targetSlot.isEquipmentSlot)
            {
                // Dropping into equipment slot
                if (!isEquipmentSlot)
                {
                    // From inventory to equipment
                    inventory.EquipItem(itemIndex);
                    validDrop = true;
                }
            }
            else if (targetSlot.slotIndex >= 0)
            {
                // Dropping into inventory slot
                if (isEquipmentSlot)
                {
                    // From equipment to inventory
                    inventory.UnequipItem();
                    validDrop = true;
                }
                else
                {
                    // From inventory to inventory (swap)
                    inventory.SwapItems(itemIndex, targetSlot.slotIndex);
                    validDrop = true;
                }
            }
        }

        if (!validDrop)
        {
            // No valid target, return to original position
            transform.SetParent(originalParent);
            transform.SetSiblingIndex(originalSiblingIndex);
            rectTransform.anchoredPosition = originalPosition;
        }
        else
        {
            // Valid drop - handle differently for equipment vs inventory
            if (isEquipmentSlot)
            {
                // Equipment slot icon is persistent - return it and let RefreshEquipmentUI handle it
                transform.SetParent(originalParent);
                transform.SetSiblingIndex(originalSiblingIndex);
                rectTransform.anchoredPosition = originalPosition;
                // RefreshInventoryUI (called by UnequipItem) will clean up the components
            }
            else
            {
                // Inventory slots are recreated - safe to destroy
                Destroy(gameObject);
            }
        }
    }
}
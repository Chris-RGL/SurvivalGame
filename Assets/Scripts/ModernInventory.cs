using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ModernInventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    public int maxSlots = 25;
    public List<InventoryItemData> items = new List<InventoryItemData>();

    [Header("Equipment")]
    public InventoryItemData equippedItem = null;

    [Header("UI References")]
    public GameObject canvas;
    public GameObject inventoryPanel;
    public GameObject equipedPanel;
    public GameObject craftingPanel;
    public GameObject itemSlotPrefab;
    public Transform inventoryGrid;
    public Transform equippedSlotTransform;
    public Image equippedItemIcon;
    public Text equippedItemName;
    public Text hudEquippedName;
    public KeyCode inventoryKey = KeyCode.Tab;
    public KeyCode craftingKey = KeyCode.CapsLock;

    [Header("Slot Settings")]
    public int slotsPerRow = 5;

    private bool isOpen = false;
    private bool isRefreshing = false;

    void Start()
    {
        // Canvas stays active now
        if (inventoryPanel != null) inventoryPanel.SetActive(false);
        if (equipedPanel != null) equipedPanel.SetActive(false);
        if (craftingPanel != null) craftingPanel.SetActive(false);

        // Initial HUD update
        UpdateHUD();

        // Ensure equipment slot icon and name start disabled
        if (equippedItemIcon != null)
        {
            equippedItemIcon.gameObject.SetActive(false);
        }

        if (equippedItemName != null)
        {
            equippedItemName.gameObject.SetActive(false);
        }

        // Add ItemSlot component to equipment slot
        ItemSlot equipSlot = equippedSlotTransform.GetComponent<ItemSlot>();
        if (equipSlot == null)
        {
            equipSlot = equippedSlotTransform.gameObject.AddComponent<ItemSlot>();
            equippedItem = null;
        }
        equipSlot.isEquipmentSlot = true;
        equipSlot.slotIndex = -1;
    }

    void Update()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            ToggleInventory();
        }
        if (Input.GetKeyDown(craftingKey))
        {
            ToggleCrafting();
        }
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;

        // Toggle specific panels, NOT the whole canvas
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(isOpen);
            equipedPanel.SetActive(isOpen);
            craftingPanel.SetActive(false);
        }

        HandleCursorState();
        if (isOpen) RefreshInventoryUI();
    }

    public void ToggleCrafting()
    {
        isOpen = !isOpen;

        if (craftingPanel != null)
        {
            craftingPanel.SetActive(isOpen);
            inventoryPanel.SetActive(false);
            equipedPanel.SetActive(false);
        }

        HandleCursorState();
    }

    private void HandleCursorState()
    {
        if (isOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public bool AddItem(string itemName, Sprite itemIcon)
    {
        // Check if item already exists (for stacking)
        foreach (InventoryItemData item in items)
        {
            if (item.itemName == itemName)
            {
                item.quantity++;
                if (!isRefreshing)
                {
                    RefreshInventoryUI();
                }
                Debug.Log($"Added {itemName} to stack. New quantity: {item.quantity}");
                return true;
            }
        }

        // Add new item if there's space
        if (items.Count < maxSlots)
        {
            items.Add(new InventoryItemData(itemName, itemIcon));
            if (!isRefreshing)
            {
                RefreshInventoryUI();
            }
            Debug.Log($"Added new item: {itemName}");
            return true;
        }

        Debug.Log("Inventory is full!");
        return false;
    }

    public void RemoveItem(int index)
    {
        if (index >= 0 && index < items.Count)
        {
            items[index].quantity--;

            if (items[index].quantity <= 0)
            {
                items.RemoveAt(index);
            }

            if (!isRefreshing)
            {
                RefreshInventoryUI();
            }
        }
    }

    public void SwapItems(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= items.Count) return;
        if (toIndex < 0 || toIndex >= maxSlots) return;

        // If target is the same as source, do nothing
        if (fromIndex == toIndex) return;

        // Check if target slot is empty (beyond current items count)
        if (toIndex >= items.Count)
        {
            // Moving to an empty slot - just reorder in the list
            InventoryItemData itemToMove = items[fromIndex];
            items.RemoveAt(fromIndex);

            // If we removed an item before the target index, adjust the target
            int adjustedTarget = toIndex > fromIndex ? toIndex - 1 : toIndex;

            // Make sure we don't exceed the list bounds
            if (adjustedTarget > items.Count)
            {
                items.Add(itemToMove);
            }
            else
            {
                items.Insert(adjustedTarget, itemToMove);
            }
        }
        else
        {
            // Swapping with an occupied slot
            InventoryItemData temp = items[fromIndex];
            items[fromIndex] = items[toIndex];
            items[toIndex] = temp;
        }

        RefreshInventoryUI();
    }

    public void EquipItem(int index)
    {
        if (index < 0 || index >= items.Count) return;

        isRefreshing = true;

        // If something is already equipped, unequip it first
        if (equippedItem != null)
        {
            AddItem(equippedItem.itemName, equippedItem.itemIcon);
        }

        // Equip the new item
        equippedItem = new InventoryItemData(items[index].itemName, items[index].itemIcon);

        // Remove from inventory (only remove 1)
        RemoveItem(index);

        isRefreshing = false;
        RefreshInventoryUI();
        Debug.Log($"Equipped: {equippedItem.itemName}");
    }

    public void UnequipItem()
    {
        if (equippedItem == null) return;

        isRefreshing = true;

        // Add back to inventory
        bool success = AddItem(equippedItem.itemName, equippedItem.itemIcon);

        if (success)
        {
            equippedItem = null;
            isRefreshing = false;
            RefreshInventoryUI();
            Debug.Log("Item unequipped");
        }
        else
        {
            isRefreshing = false;
            Debug.Log("Inventory full! Cannot unequip item.");
        }
    }

    void UpdateHUD()
    {
        if (hudEquippedName != null)
        {
            if (equippedItem != null)
            {
                hudEquippedName.text = "Equipped: " + equippedItem.itemName;
                hudEquippedName.gameObject.SetActive(true);
            }
            else
            {
                hudEquippedName.text = "";
                hudEquippedName.gameObject.SetActive(false); // Or keep active but empty
            }
        }
    }

    public void RefreshInventoryUI()
    {
        if (inventoryGrid == null) return;

        isRefreshing = true;

        // Clear existing slots
        foreach (Transform child in inventoryGrid)
        {
            Destroy(child.gameObject);
        }

        // Create slots for all items
        for (int i = 0; i < maxSlots; i++)
        {
            GameObject slot = Instantiate(itemSlotPrefab, inventoryGrid);

            // Add ItemSlot component to the slot itself
            ItemSlot itemSlot = slot.GetComponent<ItemSlot>();
            if (itemSlot == null)
            {
                itemSlot = slot.AddComponent<ItemSlot>();
            }
            itemSlot.slotIndex = i;
            itemSlot.isEquipmentSlot = false;

            if (i < items.Count)
            {
                // Slot has an item
                InventoryItemData item = items[i];

                Image iconImage = slot.transform.Find("Icon").GetComponent<Image>();
                Text quantityText = slot.transform.Find("Quantity").GetComponent<Text>();

                if (iconImage != null)
                {
                    iconImage.sprite = item.itemIcon;
                    iconImage.enabled = true;
                    iconImage.color = new Color(1, 1, 1, 1);

                    // Add DraggableItem component to the icon's GameObject
                    GameObject iconGO = iconImage.gameObject;
                    DraggableItem draggable = iconGO.GetComponent<DraggableItem>();
                    if (draggable == null)
                    {
                        draggable = iconGO.AddComponent<DraggableItem>();
                    }
                    draggable.itemIndex = i;
                    draggable.isEquipmentSlot = false;

                    // Ensure the icon has a CanvasGroup
                    CanvasGroup cg = iconGO.GetComponent<CanvasGroup>();
                    if (cg == null)
                    {
                        cg = iconGO.AddComponent<CanvasGroup>();
                    }
                    cg.alpha = 1f;
                    cg.blocksRaycasts = true;
                }

                if (quantityText != null)
                {
                    if (item.quantity > 1)
                    {
                        quantityText.text = item.quantity.ToString();
                        quantityText.enabled = true;
                    }
                    else
                    {
                        quantityText.enabled = false;
                    }
                }
            }
            else
            {
                // Empty slot
                Image iconImage = slot.transform.Find("Icon").GetComponent<Image>();
                Text quantityText = slot.transform.Find("Quantity").GetComponent<Text>();

                if (iconImage != null)
                {
                    iconImage.enabled = false;

                    // Remove any DraggableItem component from empty slots
                    DraggableItem draggable = iconImage.GetComponent<DraggableItem>();
                    if (draggable != null)
                    {
                        Destroy(draggable);
                    }
                }

                if (quantityText != null)
                {
                    quantityText.enabled = false;
                }
            }
        }

        // Update equipped slot

        RefreshEquipmentUI();

        isRefreshing = false;

        // Update crafting UI
        CraftingManager craftingManager = FindObjectOfType<CraftingManager>();
        if (craftingManager != null)
        {
            craftingManager.RefreshAllCraftingSlots();
        }
    }

    void RefreshEquipmentUI()
    {
        if (equippedSlotTransform == null) return;

        ItemSlot equipSlot = equippedSlotTransform.GetComponent<ItemSlot>();
        if (equipSlot == null)
        {
            equipSlot = equippedSlotTransform.gameObject.AddComponent<ItemSlot>();
        }
        equipSlot.isEquipmentSlot = true;
        equipSlot.slotIndex = -1;

        if (equippedItem != null)
        {
            // Show equipped item
            if (equippedItemIcon != null)
            {
                equippedItemIcon.gameObject.SetActive(true);
                equippedItemIcon.sprite = equippedItem.itemIcon;
                equippedItemIcon.enabled = true;
                equippedItemIcon.color = new Color(1, 1, 1, 1);

                // Add draggable component to the icon's GameObject
                GameObject iconGO = equippedItemIcon.gameObject;
                DraggableItem draggable = iconGO.GetComponent<DraggableItem>();
                if (draggable == null)
                {
                    draggable = iconGO.AddComponent<DraggableItem>();
                }
                draggable.itemIndex = -1;
                draggable.isEquipmentSlot = true;

                // Ensure the icon has a CanvasGroup
                CanvasGroup cg = iconGO.GetComponent<CanvasGroup>();
                if (cg == null)
                {
                    cg = iconGO.AddComponent<CanvasGroup>();
                }
                cg.alpha = 1f;
                cg.blocksRaycasts = true;
            }

            // Show item name
            if (equippedItemName != null)
            {
                equippedItemName.gameObject.SetActive(true);
                equippedItemName.text = equippedItem.itemName;
                equippedItemName.enabled = true;
            }
        }
        else
        {
            // No equipped item - FORCE DISABLE THE GAMEOBJECTS
            if (equippedItemIcon != null)
            {
                // Remove draggable if exists
                DraggableItem draggable = equippedItemIcon.GetComponent<DraggableItem>();
                if (draggable != null)
                {
                    Destroy(draggable);
                }

                equippedItemIcon.sprite = null;
                equippedItemIcon.enabled = false;
                equippedItemIcon.gameObject.SetActive(false);
            }

            if (equippedItemName != null)
            {
                equippedItemName.text = "";
                equippedItemName.enabled = false;
                equippedItemName.gameObject.SetActive(false);
            }
        }
        UpdateHUD();
    }
}
using UnityEngine;
using System.Collections.Generic;

public class CraftingManager : MonoBehaviour
{
    [Header("References")]
    public ModernInventory inventory;
    public Transform craftingGrid;
    public GameObject craftingSlotPrefab;

    [Header("Recipes")]
    public List<CraftingRecipe> availableRecipes;

    private List<CraftingSlotUI> craftingSlots = new List<CraftingSlotUI>();

    void Start()
    {
        InitializeCraftingUI();
    }

    void InitializeCraftingUI()
    {
        // Clear existing slots
        foreach (Transform child in craftingGrid)
        {
            Destroy(child.gameObject);
        }
        craftingSlots.Clear();

        // Create a slot for each recipe
        foreach (CraftingRecipe recipe in availableRecipes)
        {
            GameObject slotObj = Instantiate(craftingSlotPrefab, craftingGrid);
            CraftingSlotUI slotUI = slotObj.GetComponent<CraftingSlotUI>();

            if (slotUI != null)
            {
                slotUI.Setup(recipe, this);
                craftingSlots.Add(slotUI);
            }
        }
    }

    public int GetItemQuantity(string itemName)
    {
        foreach (InventoryItemData item in inventory.items)
        {
            if (item.itemName == itemName)
            {
                return item.quantity;
            }
        }
        return 0;
    }

    public void CraftItem(CraftingRecipe recipe)
    {
        // Check if we have enough resources
        if (!CanCraft(recipe))
        {
            Debug.Log("Not enough resources to craft!");
            return;
        }

        // Remove required resources
        foreach (var requirement in recipe.requiredResources)
        {
            RemoveItemFromInventory(requirement.resourceName, requirement.requiredQuantity);
        }

        // Add crafted item to inventory
        bool success = inventory.AddItem(recipe.craftedItemName, recipe.craftedItemIcon);

        if (success)
        {
            Debug.Log($"Crafted: {recipe.craftedItemName}");
            RefreshAllCraftingSlots();
        }
        else
        {
            Debug.Log("Inventory full! Could not add crafted item.");
            // Optionally: return resources here
        }
    }

    bool CanCraft(CraftingRecipe recipe)
    {
        foreach (var requirement in recipe.requiredResources)
        {
            if (GetItemQuantity(requirement.resourceName) < requirement.requiredQuantity)
            {
                return false;
            }
        }
        return true;
    }

    void RemoveItemFromInventory(string itemName, int quantity)
    {
        for (int i = 0; i < inventory.items.Count; i++)
        {
            if (inventory.items[i].itemName == itemName)
            {
                inventory.items[i].quantity -= quantity;

                if (inventory.items[i].quantity <= 0)
                {
                    inventory.items.RemoveAt(i);
                }
                break;
            }
        }

        inventory.RefreshInventoryUI();
    }

    public void RefreshAllCraftingSlots()
    {
        foreach (CraftingSlotUI slot in craftingSlots)
        {
            slot.UpdateResourceDisplay();
        }
    }
}
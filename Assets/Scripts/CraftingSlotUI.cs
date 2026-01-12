using UnityEngine;
using UnityEngine.UI;

public class CraftingSlotUI : MonoBehaviour
{
    [Header("UI References")]
    public Image itemIcon;
    public Text itemNameText;
    public Text resourcesText;
    public Button craftButton;

    private CraftingRecipe recipe;
    private CraftingManager craftingManager;

    public void Setup(CraftingRecipe recipeData, CraftingManager manager)
    {
        recipe = recipeData;
        craftingManager = manager;

        // Set static info
        itemIcon.sprite = recipe.craftedItemIcon;
        itemNameText.text = recipe.craftedItemName;

        // Set button listener
        craftButton.onClick.RemoveAllListeners();
        craftButton.onClick.AddListener(OnCraftButtonClicked);

        // Update resource display
        UpdateResourceDisplay();
    }

    public void UpdateResourceDisplay()
    {
        if (recipe == null || craftingManager == null) return;

        string resourceString = "";
        bool canCraft = true;

        foreach (var requirement in recipe.requiredResources)
        {
            int currentAmount = craftingManager.GetItemQuantity(requirement.resourceName);

            resourceString += $"{currentAmount}/{requirement.requiredQuantity} {requirement.resourceName}\n";

            if (currentAmount < requirement.requiredQuantity)
            {
                canCraft = false;
            }
        }

        resourcesText.text = resourceString.TrimEnd('\n');

        // Enable/disable button based on resources
        craftButton.interactable = canCraft;
    }

    void OnCraftButtonClicked()
    {
        if (craftingManager != null)
        {
            craftingManager.CraftItem(recipe);
        }
    }
}
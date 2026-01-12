using UnityEngine;

[CreateAssetMenu(fileName = "New Recipe", menuName = "Crafting/Recipe")]
public class CraftingRecipe : ScriptableObject
{
    public string craftedItemName;
    public Sprite craftedItemIcon;

    [System.Serializable]
    public class ResourceRequirement
    {
        public string resourceName;
        public int requiredQuantity;
    }

    public ResourceRequirement[] requiredResources;
}
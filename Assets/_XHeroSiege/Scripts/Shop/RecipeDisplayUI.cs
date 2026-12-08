
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecipeDisplayUI : MonoBehaviour
{
    [System.Serializable]
    public class RecipeSlot
    {
        public GameObject slotObject;
        public Image componentIcon;
        public TMP_Text componentName;
        public TMP_Text componentPrice;
    }

    [Header("Recipe Component Slots")]
    [SerializeField] private RecipeSlot[] recipeSlots = new RecipeSlot[3];

    [Header("Total Recipe Cost")]
    [SerializeField] private TMP_Text totalCostText;

    public void DisplayRecipe(ItemData item)
    {
        if (item == null)
        {
            ClearRecipe();
            return;
        }

        ItemData[] components =
        {
            item.component1,
            item.component2,
            item.component3
        };

        int totalCost = 0;

        for (int i = 0; i < recipeSlots.Length; i++)
        {
            RecipeSlot slot = recipeSlots[i];

            if (slot == null)
                continue;

            ItemData component =
                i < components.Length ? components[i] : null;

            bool hasComponent = component != null;

            if (slot.slotObject != null)
                slot.slotObject.SetActive(hasComponent);

            if (!hasComponent)
                continue;

            totalCost += component.goldCost;

            if (slot.componentIcon != null)
            {
                slot.componentIcon.sprite = component.itemIcon;
                slot.componentIcon.enabled =
                    component.itemIcon != null;
            }

            if (slot.componentName != null)
                slot.componentName.text = component.itemName;

            if (slot.componentPrice != null)
                slot.componentPrice.text =
                    component.goldCost + " GOLD";
        }

        if (totalCostText != null)
            totalCostText.text = "TOTAL COST: " + totalCost + " GOLD";
    }

    public void ClearRecipe()
    {
        foreach (RecipeSlot slot in recipeSlots)
        {
            if (slot == null)
                continue;

            if (slot.slotObject != null)
                slot.slotObject.SetActive(false);
        }

        if (totalCostText != null)
            totalCostText.text = "TOTAL COST: 0 GOLD";
    }
}

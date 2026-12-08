
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ShopManager : MonoBehaviour
{
    [Header("Shop Panel")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Button closeButton;

    [Header("Shop Categories")]
    [SerializeField] private ShopCategoryData[] categories;
    [SerializeField] private Button[] categoryButtons;

    [Header("Item Grid")]
    [SerializeField] private GameObject itemCardPrefab;
    [SerializeField] private Transform itemGridContent;

    [Header("Selected Item Details")]
    [SerializeField] private Image selectedItemIcon;
    [SerializeField] private TMP_Text selectedItemName;
    [SerializeField] private TMP_Text selectedItemPrice;
    [SerializeField] private TMP_Text itemStatsText;

    [Header("Recipe Display")]
    [SerializeField] private RecipeDisplayUI recipeDisplay;

    private readonly List<GameObject> spawnedCards = new();

    private ShopCategoryData currentCategory;
    private ItemData selectedItem;

    private void Start()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseShop);
        }

        SetupCategoryButtons();

        if (categories != null && categories.Length > 0)
        {
            SelectCategory(0);
        }
    }

    public void OpenShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(true);
    }

    public void CloseShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);
    }

    private void SetupCategoryButtons()
    {
        if (categoryButtons == null)
            return;

        for (int i = 0; i < categoryButtons.Length; i++)
        {
            int index = i;

            if (categoryButtons[i] == null)
                continue;

            categoryButtons[i].onClick.RemoveAllListeners();
            categoryButtons[i].onClick.AddListener(
                () => SelectCategory(index)
            );
        }
    }

    public void SelectCategory(int index)
    {
        if (categories == null ||
            index < 0 ||
            index >= categories.Length)
            return;

        currentCategory = categories[index];

        if (currentCategory == null)
            return;

        ClearItemGrid();
        ClearItemDetails();

        if (currentCategory.items == null)
            return;

        foreach (ItemData item in currentCategory.items)
        {
            if (item == null)
                continue;

            CreateItemCard(item);
        }
    }

    private void CreateItemCard(ItemData item)
    {
        if (itemCardPrefab == null || itemGridContent == null)
        {
            Debug.LogError(
                "ShopManager: Item prefab or grid content is missing."
            );
            return;
        }

        GameObject card = Instantiate(
            itemCardPrefab,
            itemGridContent
        );

        spawnedCards.Add(card);

        TMP_Text nameText = card.transform.Find("ItemName")
            ?.GetComponent<TMP_Text>();

        TMP_Text priceText = card.transform.Find("ItemPrice")
            ?.GetComponent<TMP_Text>();

        Image icon = card.transform.Find("ItemIcon")
            ?.GetComponent<Image>();

        if (nameText != null)
            nameText.text = item.itemName;

        if (priceText != null)
            priceText.text = item.goldCost + " GOLD";

        if (icon != null)
            icon.sprite = item.itemIcon;

        Button button = card.GetComponent<Button>();

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(
                () => SelectItem(item)
            );
        }
    }

    private void SelectItem(ItemData item)
    {
        if (item == null)
            return;

        selectedItem = item;

        if (recipeDisplay != null)
            recipeDisplay.DisplayRecipe(item);

        if (selectedItemIcon != null)
        {
            selectedItemIcon.sprite = item.itemIcon;
            selectedItemIcon.enabled = item.itemIcon != null;
        }

        if (selectedItemName != null)
            selectedItemName.text = item.itemName;

        if (selectedItemPrice != null)
            selectedItemPrice.text = item.goldCost + " GOLD";

        if (itemStatsText != null)
        {
            string stats = "";

            if (item.statLines != null)
            {
                foreach (string stat in item.statLines)
                {
                    if (!string.IsNullOrWhiteSpace(stat))
                        stats += stat + "\n";
                }
            }

            if (!string.IsNullOrWhiteSpace(item.effects))
            {
                stats += "\nEFFECTS\n";
                stats += item.effects;
            }

            itemStatsText.text = stats;
        }
    }

    private void ClearItemGrid()
    {
        foreach (GameObject card in spawnedCards)
        {
            if (card != null)
                Destroy(card);
        }

        spawnedCards.Clear();
    }

    private void ClearItemDetails()
    {
        selectedItem = null;

        if (recipeDisplay != null)
            recipeDisplay.ClearRecipe();

        if (selectedItemIcon != null)
        {
            selectedItemIcon.sprite = null;
            selectedItemIcon.enabled = false;
        }

        if (selectedItemName != null)
            selectedItemName.text = "SELECT AN ITEM";

        if (selectedItemPrice != null)
            selectedItemPrice.text = "";

        if (itemStatsText != null)
            itemStatsText.text = "";
    }
}

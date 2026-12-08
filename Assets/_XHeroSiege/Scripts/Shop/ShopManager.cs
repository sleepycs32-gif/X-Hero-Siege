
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

    [Header("Purchase and Selling")]
    [SerializeField] private Button purchaseButton;
    [SerializeField] private Button sellButton;
    [SerializeField] private GoldManager goldManager;
    [SerializeField] private InventoryManager inventoryManager;

    private readonly List<GameObject> spawnedCards = new();

    private ItemData selectedItem;
    private int selectedInventorySlot = -1;
    private bool selectedItemIsOwned;

    private void Start()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(CloseShop);
        }

        if (purchaseButton != null)
        {
            purchaseButton.onClick.RemoveAllListeners();
            purchaseButton.onClick.AddListener(PurchaseSelectedItem);
        }

        if (sellButton != null)
        {
            sellButton.onClick.RemoveAllListeners();
            sellButton.onClick.AddListener(SellSelectedItem);
        }

        if (inventoryManager != null)
        {
            inventoryManager.OnItemSelected += OnInventoryItemSelected;
        }

        SetupCategoryButtons();

        if (categories != null && categories.Length > 0)
            SelectCategory(0);

        ClearItemDetails();
    }

    private void OnDestroy()
    {
        if (inventoryManager != null)
            inventoryManager.OnItemSelected -= OnInventoryItemSelected;
    }

    public void OpenShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(true);

        UpdateActionButtons();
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

        ShopCategoryData category = categories[index];

        if (category == null)
            return;

        ClearItemGrid();
        ClearItemDetails();

        if (category.items == null)
            return;

        foreach (ItemData item in category.items)
        {
            if (item != null)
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
        {
            icon.sprite = item.itemIcon;
            icon.enabled = item.itemIcon != null;
        }

        Button button = card.GetComponent<Button>();

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(
                () => SelectShopItem(item)
            );
        }
    }

    private void SelectShopItem(ItemData item)
    {
        if (item == null)
            return;

        selectedItem = item;
        selectedInventorySlot = -1;
        selectedItemIsOwned = false;

        DisplayItemDetails(item);
        UpdateActionButtons();
    }

    private void OnInventoryItemSelected(int slotIndex, ItemData item)
    {
        if (item == null)
            return;

        selectedItem = item;
        selectedInventorySlot = slotIndex;
        selectedItemIsOwned = true;

        DisplayItemDetails(item);
        UpdateActionButtons();
    }

    private void DisplayItemDetails(ItemData item)
    {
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

        if (recipeDisplay != null)
            recipeDisplay.DisplayRecipe(item);
    }

    private void PurchaseSelectedItem()
    {
        if (selectedItem == null || selectedItemIsOwned)
            return;

        if (goldManager == null || inventoryManager == null)
        {
            Debug.LogError(
                "ShopManager: GoldManager or InventoryManager is missing."
            );
            return;
        }

        if (!inventoryManager.HasFreeSlot())
        {
            Debug.LogWarning("Inventory is full. Purchase cancelled.");
            return;
        }

        if (!goldManager.HasEnoughGold(selectedItem.goldCost))
        {
            Debug.LogWarning("Not enough gold.");
            return;
        }

        ItemData purchasedItem = selectedItem;

        if (!inventoryManager.TryAddItem(purchasedItem))
            return;

        if (!goldManager.SpendGold(purchasedItem.goldCost))
        {
            Debug.LogError("Gold deduction failed after adding item.");
            return;
        }

        Debug.Log("Purchased: " + purchasedItem.itemName);

        ClearItemDetails();
    }

    private void SellSelectedItem()
    {
        if (!selectedItemIsOwned ||
            selectedItem == null ||
            selectedInventorySlot < 0)
            return;

        if (goldManager == null || inventoryManager == null)
        {
            Debug.LogError(
                "ShopManager: GoldManager or InventoryManager is missing."
            );
            return;
        }

        ItemData itemToSell = selectedItem;
        int slotToSell = selectedInventorySlot;
        int refund = itemToSell.sellGoldValue;

        if (refund < 0)
        {
            Debug.LogWarning("Invalid item sell value.");
            return;
        }

        if (inventoryManager.GetItem(slotToSell) != itemToSell)
        {
            Debug.LogWarning("Selected inventory item is no longer valid.");
            ClearItemDetails();
            return;
        }

        if (!inventoryManager.RemoveItem(slotToSell))
            return;

        goldManager.AddGold(refund);

        Debug.Log(
            "Sold " + itemToSell.itemName +
            " for " + refund + " gold."
        );

        ClearItemDetails();
    }

    private void UpdateActionButtons()
    {
        bool canPurchase =
            selectedItem != null &&
            !selectedItemIsOwned &&
            goldManager != null &&
            inventoryManager != null &&
            goldManager.HasEnoughGold(selectedItem.goldCost) &&
            inventoryManager.HasFreeSlot();

        bool canSell =
            selectedItem != null &&
            selectedItemIsOwned &&
            selectedInventorySlot >= 0 &&
            inventoryManager != null &&
            inventoryManager.GetItem(selectedInventorySlot) == selectedItem;

        if (purchaseButton != null)
            purchaseButton.interactable = canPurchase;

        if (sellButton != null)
            sellButton.interactable = canSell;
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
        selectedInventorySlot = -1;
        selectedItemIsOwned = false;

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

        if (recipeDisplay != null)
            recipeDisplay.ClearRecipe();

        UpdateActionButtons();
    }
}

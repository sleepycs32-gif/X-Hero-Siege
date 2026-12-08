
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("Inventory References")]
    [SerializeField] private InventoryManager inventoryManager;

    [Header("Six Inventory Buttons")]
    [SerializeField] private Button[] slotButtons = new Button[6];

    [Header("Six Inventory Icons")]
    [SerializeField] private Image[] slotIcons = new Image[6];

    private void Start()
    {
        if (inventoryManager == null)
        {
            Debug.LogError("InventoryUI: InventoryManager is missing.");
            return;
        }

        inventoryManager.OnSlotChanged += UpdateSlot;

        ResolveSlotReferences();
        SetupSlotButtons();
        RefreshInventory();
    }

    private void OnDestroy()
    {
        if (inventoryManager != null)
            inventoryManager.OnSlotChanged -= UpdateSlot;
    }

    private void SetupSlotButtons()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            if (slotButtons[i] == null)
                continue;

            int slotIndex = i;

            slotButtons[i].onClick.RemoveAllListeners();

            slotButtons[i].onClick.AddListener(
                () => SelectInventorySlot(slotIndex)
            );
        }
    }

    private void ResolveSlotReferences()
    {
        // The scene may leave these arrays unassigned. InventoryPanel's direct
        // children are the six slot buttons, each with a child named ItemIcon.
        int slotCount = Mathf.Min(InventoryManager.InventorySize, transform.childCount);
        if (slotButtons == null || slotButtons.Length != InventoryManager.InventorySize)
            slotButtons = new Button[InventoryManager.InventorySize];
        if (slotIcons == null || slotIcons.Length != InventoryManager.InventorySize)
            slotIcons = new Image[InventoryManager.InventorySize];

        for (int i = 0; i < slotCount; i++)
        {
            Transform slot = transform.GetChild(i);
            if (slotButtons[i] == null)
                slotButtons[i] = slot.GetComponent<Button>();

            if (slotIcons[i] == null)
            {
                Transform icon = slot.Find("ItemIcon");
                if (icon != null)
                    slotIcons[i] = icon.GetComponent<Image>();
            }
        }
    }

    private void SelectInventorySlot(int index)
    {
        if (inventoryManager == null)
            return;

        inventoryManager.SelectSlot(index);
    }

    private void RefreshInventory()
    {
        if (inventoryManager == null)
            return;

        for (int i = 0; i < InventoryManager.InventorySize; i++)
        {
            UpdateSlot(i, inventoryManager.GetItem(i));
        }
    }

    private void UpdateSlot(int index, ItemData item)
    {
        if (index < 0 || index >= slotIcons.Length)
            return;

        Image icon = slotIcons[index];

        if (icon == null)
            return;

        if (item == null || item.itemIcon == null)
        {
            icon.sprite = null;
            icon.enabled = false;
            return;
        }

        icon.sprite = item.itemIcon;
        icon.enabled = true;
    }
}

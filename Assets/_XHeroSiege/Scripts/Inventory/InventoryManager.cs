
using UnityEngine;
using System;

public class InventoryManager : MonoBehaviour
{
    public const int InventorySize = 6;

    [Header("Inventory")]
    [SerializeField] private ItemData[] slots =
        new ItemData[InventorySize];

    public event Action<int, ItemData> OnSlotChanged;
    public event Action<int, ItemData> OnItemSelected;

    public ItemData[] Slots => slots;
    public int SelectedSlotIndex { get; private set; } = -1;

    private void Awake()
    {
        if (slots == null || slots.Length != InventorySize)
            Array.Resize(ref slots, InventorySize);
    }

    public bool HasFreeSlot()
    {
        foreach (ItemData item in slots)
        {
            if (item == null)
                return true;
        }

        return false;
    }

    public bool TryAddItem(ItemData item)
    {
        if (item == null)
            return false;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null)
                continue;

            slots[i] = item;
            OnSlotChanged?.Invoke(i, item);

            return true;
        }

        return false;
    }

    public void SelectSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return;

        if (slots[slotIndex] == null)
            return;

        SelectedSlotIndex = slotIndex;

        OnItemSelected?.Invoke(
            slotIndex,
            slots[slotIndex]
        );
    }

    public bool RemoveItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return false;

        if (slots[slotIndex] == null)
            return false;

        slots[slotIndex] = null;

        if (SelectedSlotIndex == slotIndex)
            SelectedSlotIndex = -1;

        OnSlotChanged?.Invoke(slotIndex, null);

        return true;
    }

    public ItemData GetItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return null;

        return slots[slotIndex];
    }

    public bool MoveItem(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= slots.Length ||
            toIndex < 0 || toIndex >= slots.Length)
            return false;

        if (fromIndex == toIndex || slots[fromIndex] == null)
            return false;

        ItemData temporary = slots[toIndex];

        slots[toIndex] = slots[fromIndex];
        slots[fromIndex] = temporary;

        if (SelectedSlotIndex == fromIndex)
            SelectedSlotIndex = toIndex;
        else if (SelectedSlotIndex == toIndex)
            SelectedSlotIndex = fromIndex;

        OnSlotChanged?.Invoke(fromIndex, slots[fromIndex]);
        OnSlotChanged?.Invoke(toIndex, slots[toIndex]);

        return true;
    }
}

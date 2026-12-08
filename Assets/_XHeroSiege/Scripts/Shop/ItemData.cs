
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "X-Hero Siege/Item Data"
)]
public class ItemData : ScriptableObject
{
    [Header("Basic Information")]
    public string itemName;
    public Sprite itemIcon;
    public int goldCost;

    [Header("Selling")]
    public int sellGoldValue;

    [Header("Item Stats")]
    public string[] statLines;

    [Header("Effects")]
    [TextArea(3, 6)]
    public string effects;

    [Header("Recipe Components (Maximum 3)")]
    public ItemData component1;
    public ItemData component2;
    public ItemData component3;
}

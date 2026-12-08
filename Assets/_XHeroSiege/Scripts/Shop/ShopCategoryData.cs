
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewShopCategory",
    menuName = "X-Hero Siege/Shop Category"
)]
public class ShopCategoryData : ScriptableObject
{
    [Header("Category Information")]
    public string categoryName;

    [Header("Category Items")]
    public ItemData[] items;
}

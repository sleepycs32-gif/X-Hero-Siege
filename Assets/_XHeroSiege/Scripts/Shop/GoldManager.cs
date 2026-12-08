
using UnityEngine;
using TMPro;

public class GoldManager : MonoBehaviour
{
    [Header("Gold Settings")]
    [SerializeField] private int startingGold = 1000;
    [SerializeField] private TMP_Text goldText;

    private int currentGold;

    public int CurrentGold => currentGold;

    private void Awake()
    {
        currentGold = startingGold;
        UpdateGoldDisplay();
    }

    public bool HasEnoughGold(int amount)
    {
        return amount >= 0 && currentGold >= amount;
    }

    public bool SpendGold(int amount)
    {
        if (amount < 0 || currentGold < amount)
            return false;

        currentGold -= amount;
        UpdateGoldDisplay();

        return true;
    }

    public void AddGold(int amount)
    {
        if (amount <= 0)
            return;

        currentGold += amount;
        UpdateGoldDisplay();
    }

    private void UpdateGoldDisplay()
    {
        if (goldText != null)
            goldText.text = "Gold: " + currentGold;
    }
}

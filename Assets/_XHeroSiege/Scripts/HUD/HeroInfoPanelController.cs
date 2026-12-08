
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeroInfoPanelController : MonoBehaviour
{
    [Header("Panel References")]
    [SerializeField] private GameObject expandedStatsPanel;
    [SerializeField] private Button statsToggleButton;
    [SerializeField] private TMP_Text arrowText;

    [Header("Arrow Symbols")]
    [SerializeField] private string closedArrow = "▲";
    [SerializeField] private string openedArrow = "▼";

    private bool isExpanded;

    private void Start()
    {
        if (expandedStatsPanel == null)
        {
            Debug.LogError("Expanded Stats Panel is not assigned!");
            return;
        }

        if (statsToggleButton == null)
        {
            Debug.LogError("Stats Toggle Button is not assigned!");
            return;
        }

        isExpanded = false;
        expandedStatsPanel.SetActive(false);

        statsToggleButton.onClick.AddListener(ToggleStatsPanel);

        UpdateArrow();
    }

    private void ToggleStatsPanel()
    {
        isExpanded = !isExpanded;

        expandedStatsPanel.SetActive(isExpanded);

        UpdateArrow();
    }

    private void UpdateArrow()
    {
        if (arrowText != null)
        {
            arrowText.text = isExpanded
                ? openedArrow
                : closedArrow;
        }
    }

    private void OnDestroy()
    {
        if (statsToggleButton != null)
        {
            statsToggleButton.onClick.RemoveListener(ToggleStatsPanel);
        }
    }
}

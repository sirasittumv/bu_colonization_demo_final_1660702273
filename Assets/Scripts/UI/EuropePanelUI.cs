using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages dynamic header, faction crest, and colonial dark-walnut/brass styling for EuropePanel.
/// Matches TownPanel's 1600s colonial aesthetic while keeping all drag-and-drop gameplay slots intact.
/// </summary>
public class EuropePanelUI : MonoBehaviour
{
    private TMP_Text portTitleText;
    private TMP_Text crestNationText;
    private TMP_Text crestMetaText;
    private Image crestFlagImage;
    private Image crestLeaderImage;

    void OnEnable()
    {
        CacheRefs();
        RefreshHeader();
        EnsureModalCloseButtons();
    }

    void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Transform purchase = transform.Find("PurchasePanel");
            if (purchase != null && purchase.gameObject.activeSelf)
            {
                CloseModal(purchase);
                return;
            }
            Transform train = transform.Find("TrainPanel");
            if (train != null && train.gameObject.activeSelf)
            {
                CloseModal(train);
                return;
            }
        }
    }

    private void EnsureModalCloseButtons()
    {
        FixModalExit(transform.Find("PurchasePanel"));
        FixModalExit(transform.Find("TrainPanel"));
    }

    private void FixModalExit(Transform modal)
    {
        if (modal == null) return;

        Transform labelPanel = modal.Find("LabelPanel");
        if (labelPanel != null)
        {
            Image lImg = labelPanel.GetComponent<Image>();
            if (lImg != null) lImg.raycastTarget = false;
        }

        Transform exitTr = modal.Find("ExitButton") ?? modal.Find("LabelPanel/ExitButton");
        if (exitTr != null)
        {
            exitTr.SetAsLastSibling();
            Button btn = exitTr.GetComponent<Button>();
            if (btn != null && btn.onClick.GetPersistentEventCount() == 0)
                btn.onClick.AddListener(() => CloseModal(modal));
        }
    }

    private void CloseModal(Transform modal)
    {
        if (modal != null) modal.gameObject.SetActive(false);
        Transform block = transform.Find("BlockImage");
        if (block != null) block.gameObject.SetActive(false);
    }

    private void CacheRefs()
    {
        Transform namePanel = transform.Find("NamePanel");
        if (namePanel != null)
            portTitleText = namePanel.Find("PortTitleText")?.GetComponent<TMP_Text>();

        Transform crest = transform.Find("PortCrestCard");
        if (crest != null)
        {
            crestNationText = crest.Find("CrestNationText")?.GetComponent<TMP_Text>();
            crestMetaText = crest.Find("CrestMetaText")?.GetComponent<TMP_Text>();
            crestFlagImage = crest.Find("CrestFlagImage")?.GetComponent<Image>();
            crestLeaderImage = crest.Find("CrestLeaderImage")?.GetComponent<Image>();
        }
    }

    private void RefreshHeader()
    {
        if (GameManager.instance == null)
            return;

        Faction player = GameManager.instance.PlayerFaction;
        string nationName = player != null ? player.DisplayName : "Royal Empire";
        string leaderName = player != null && !string.IsNullOrEmpty(player.LeaderName)
            ? player.LeaderName
            : "Royal Governor";
        int year = GameManager.instance.Year;
        int turn = GameManager.instance.GameTurn;

        if (portTitleText != null)
            portTitleText.text = $"{nationName.ToUpper()}  •  ROYAL HOME PORT";

        if (crestNationText != null)
            crestNationText.text = nationName;

        if (crestMetaText != null)
            crestMetaText.text =
                $"<b><color=#F7D67A>{leaderName}</color></b>  •  Year {year} (Turn {turn})\n" +
                $"<size=14><color=#DFD1B4>• Drag Goods between Market & Ship Cargo to Buy/Sell\n" +
                $"• Drop a Ship into Sail to New World to depart</color></size>";

        if (crestFlagImage != null && player != null && player.FlagIcon != null)
        {
            crestFlagImage.sprite = player.FlagIcon;
            crestFlagImage.enabled = true;
        }

        if (crestLeaderImage != null && player != null && player.LeaderSprite != null)
        {
            crestLeaderImage.sprite = player.LeaderSprite;
            crestLeaderImage.preserveAspect = true;
            crestLeaderImage.enabled = true;
        }
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectNation : MonoBehaviour
{
    [SerializeField]
    private Sprite[] leaderSprites;

    [SerializeField]
    private FactionData[] factionData;

    [SerializeField]
    private Image leaderImage;

    [SerializeField]
    private string nextScene = "Map01";

    [SerializeField]
    private int index = 0;

    [SerializeField]
    private GameObject blackPanel;

    [SerializeField]
    private GameObject[] panels;

    private TMP_Text leaderNameText;
    private TMP_Text leaderNationText;
    private Image selectedFlagImage;
    private Image selectedTownImage;
    private TMP_Text nationTitleText;
    private TMP_Text nationDescText;

    private static readonly Color GoldTitle       = new Color(0.97f, 0.84f, 0.48f, 1.00f);
    private static readonly Color ParchmentText   = new Color(0.96f, 0.91f, 0.80f, 1.00f);
    private static readonly Color BrassGoldBorder = new Color(0.76f, 0.58f, 0.28f, 0.95f);

    void Awake()
    {
        SetupResponsiveBackground();
        BindNavigationAndStoryButtons();
        CacheDynamicWidgets();
        SyncNationCardsFromSO();
    }

    void Start()
    {
        SelectEuropeNation(Settings.playerNationId);
    }

    private void SetupResponsiveBackground()
    {
        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        GameObject worldBg = GameObject.Find("Background");
        Sprite bgSprite = null;
        if (worldBg != null)
        {
            SpriteRenderer sr = worldBg.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                bgSprite = sr.sprite;
                sr.enabled = false;
            }
        }

        if (transform.Find("UIBackground") == null && bgSprite != null)
        {
            GameObject bgObj = new GameObject("UIBackground");
            bgObj.transform.SetParent(transform, false);
            bgObj.transform.SetSiblingIndex(0);

            RectTransform rt = bgObj.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image bgImg = bgObj.AddComponent<Image>();
            bgImg.sprite = bgSprite;
            bgImg.preserveAspect = true;
            bgImg.raycastTarget = false;

            AspectRatioFitter fitter = bgObj.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = bgSprite.rect.width / Mathf.Max(1f, bgSprite.rect.height);
        }
    }

    private void BindNavigationAndStoryButtons()
    {
        // BackButton lives under Canvas/DownPanel/BackButton
        Transform backBtnTr = transform.Find("DownPanel/BackButton") ?? transform.Find("FramePanel/DownPanel/BackButton");
        if (backBtnTr != null)
        {
            Button backBtn = backBtnTr.GetComponent<Button>();
            if (backBtn != null && backBtn.onClick.GetPersistentEventCount() == 0)
                backBtn.onClick.AddListener(ReturnToMainMenu);
        }

        // Style story progression >> buttons with high-contrast dark walnut & gold
        if (panels != null)
        {
            foreach (GameObject panel in panels)
            {
                if (panel == null) continue;
                Button[] btns = panel.GetComponentsInChildren<Button>(true);
                foreach (Button btn in btns)
                {
                    Image img = btn.GetComponent<Image>();
                    if (img != null)
                    {
                        img.color = new Color(0.16f, 0.10f, 0.06f, 0.92f);
                        Outline o = img.GetComponent<Outline>() ?? img.gameObject.AddComponent<Outline>();
                        o.effectColor = BrassGoldBorder;
                        o.effectDistance = new Vector2(2f, -2f);
                    }
                    TMP_Text t = btn.GetComponentInChildren<TMP_Text>(true);
                    if (t != null)
                        t.color = GoldTitle;
                }
            }
        }
    }

    private void CacheDynamicWidgets()
    {
        Transform leaderPanel = transform.Find("FramePanel/LeaderPanel");
        if (leaderPanel != null)
        {
            leaderNameText = leaderPanel.Find("LeaderNameText")?.GetComponent<TMP_Text>();
            leaderNationText = leaderPanel.Find("LeaderNationText")?.GetComponent<TMP_Text>();
            selectedFlagImage = leaderPanel.Find("SelectedFlagImage")?.GetComponent<Image>();
            selectedTownImage = leaderPanel.Find("SelectedTownImage")?.GetComponent<Image>();
        }

        Transform attrPanel = transform.Find("FramePanel/NationAttributesPanel");
        if (attrPanel != null)
        {
            Transform card = attrPanel.Find("NationInfoCard");
            if (card != null)
            {
                nationTitleText = card.Find("NationTitle")?.GetComponent<TMP_Text>();
                nationDescText = card.Find("NationSummary")?.GetComponent<TMP_Text>();
            }
        }
    }

    private void SyncNationCardsFromSO()
    {
        if (factionData == null || factionData.Length == 0)
            return;

        Transform content = transform.Find("FramePanel/ChooseNationPanel/Scroll View/Viewport/Content");
        if (content == null)
            return;

        for (int i = 0; i < content.childCount && i < factionData.Length; i++)
        {
            FactionData fd = factionData[i];
            if (fd == null) continue;

            Transform card = content.GetChild(i);
            Image flagImg = card.Find("FlagImage")?.GetComponent<Image>();
            if (flagImg != null && fd.flagIcon != null)
                flagImg.sprite = fd.flagIcon;

            Image ldrImg = card.Find("LeaderImage")?.GetComponent<Image>();
            if (ldrImg != null && fd.leaderSprite != null)
            {
                ldrImg.sprite = fd.leaderSprite;
                ldrImg.preserveAspect = true;
            }

            TMP_Text txt = card.Find("NationText (TMP)")?.GetComponent<TMP_Text>();
            if (txt != null)
                txt.text = $"<b><color=#F7D67A>{fd.displayName}</color></b>\n<size=17><color=#DFD1B4>{fd.leaderName}</color></size>";

            Toggle toggle = card.GetComponent<Toggle>();
            if (toggle != null)
            {
                int capturedIndex = i;
                toggle.onValueChanged.AddListener(isOn =>
                {
                    if (isOn) SelectEuropeNation(capturedIndex);
                });
            }
        }
    }

    public void SelectEuropeNation(int i)
    {
        int maxCount = factionData != null && factionData.Length > 0
            ? factionData.Length
            : (leaderSprites != null ? leaderSprites.Length : 0);

        if (maxCount == 0)
            return;

        if (i < 0 || i >= maxCount)
            i = 0;

        index = i;
        Settings.playerNationId = index;

        FactionData fd = (factionData != null && index < factionData.Length) ? factionData[index] : null;
        Sprite portrait = (fd != null && fd.leaderSprite != null)
            ? fd.leaderSprite
            : ((leaderSprites != null && index < leaderSprites.Length) ? leaderSprites[index] : null);

        if (leaderImage != null && portrait != null)
        {
            leaderImage.sprite = portrait;
            leaderImage.preserveAspect = true;
        }

        if (selectedFlagImage != null && fd != null && fd.flagIcon != null)
        {
            selectedFlagImage.sprite = fd.flagIcon;
            selectedFlagImage.enabled = true;
        }

        if (selectedTownImage != null && fd != null && fd.townIcon != null)
        {
            selectedTownImage.sprite = fd.townIcon;
            selectedTownImage.preserveAspect = true;
            selectedTownImage.enabled = true;
        }

        if (leaderNameText != null && fd != null)
            leaderNameText.text = string.IsNullOrEmpty(fd.leaderName) ? fd.nation.ToString() : fd.leaderName;

        if (leaderNationText != null && fd != null)
        {
            string disp = string.IsNullOrEmpty(fd.displayName) ? fd.nation.ToString() : fd.displayName;
            string cap = string.IsNullOrEmpty(fd.capitalName) ? "" : $"  •  Capital: {fd.capitalName}";
            leaderNationText.text = $"{disp}{cap}";
        }

        if (nationTitleText != null && fd != null)
        {
            string disp = string.IsNullOrEmpty(fd.displayName) ? fd.nation.ToString() : fd.displayName;
            nationTitleText.text = $"{disp.ToUpper()}  •  ROYAL CHARTER";
        }

        if (nationDescText != null && fd != null)
        {
            nationDescText.text =
                $"<b><color=#F7D67A>HISTORICAL BANNER</color></b>\n" +
                $"<color=#E6D9BE>{fd.flagDescription}</color>\n\n" +
                $"<b><color=#F7D67A>LEADER TRAITS — {fd.leaderName}</color></b>\n" +
                $"{fd.leaderTraits}\n\n" +
                $"<b><color=#F7D67A>NATIONAL TRAIT — {fd.nationalTraitName}</color></b>\n" +
                $"{fd.nationalTraitDescription}\n\n" +
                $"<b><color=#F7D67A>UNIQUE UNIT — {fd.uniqueUnitName}</color></b>\n" +
                $"{fd.uniqueUnitDescription}\n\n" +
                $"<b><color=#F7D67A>STARTING EXPEDITION</color></b>\n" +
                $"1 Caravel  •  1 Veteran Soldiers  •  1 Hardy Pioneers  •  1,000 Gold";
            nationDescText.color = ParchmentText;
        }
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void StartGame()
    {
        SceneManager.LoadScene(nextScene);
    }

    public void ShowKingsCommand()
    {
        blackPanel.SetActive(true);
        panels[0].SetActive(true);
    }

    public void ShowPrepareToLeave()
    {
        panels[0].SetActive(false);
        panels[1].SetActive(true);
    }

    public void ShowLeftThePort()
    {
        panels[1].SetActive(false);
        panels[2].SetActive(true);
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    private string nextScene = "SelectNation";

    private GameObject optionsOverlay;
    private GameObject noticeOverlay;
    private TMP_Text noticeText;

    // Shared 1600s Colonial Dark-Walnut & Antique-Gold Palette
    private static readonly Color WalnutModal     = new Color(0.13f, 0.08f, 0.05f, 0.96f);
    private static readonly Color PrimaryCtaBg    = new Color(0.42f, 0.14f, 0.10f, 0.96f);
    private static readonly Color SecondaryBtnBg  = new Color(0.21f, 0.13f, 0.08f, 0.94f);
    private static readonly Color ExitBtnBg       = new Color(0.15f, 0.10f, 0.07f, 0.92f);
    private static readonly Color BrassGoldBorder = new Color(0.76f, 0.58f, 0.28f, 0.95f);
    private static readonly Color GoldTitle       = new Color(0.97f, 0.84f, 0.48f, 1.00f);
    private static readonly Color ParchmentText   = new Color(0.96f, 0.91f, 0.80f, 1.00f);
    private static readonly Color ParchmentBtn    = new Color(0.86f, 0.76f, 0.56f, 1.00f);
    private static readonly Color DarkInk         = new Color(0.16f, 0.10f, 0.05f, 1.00f);

    void Awake()
    {
        SetupResponsiveBackground();
        BindAndStyleButtons();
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

        if (transform.Find("UIBackgroundOverlay") == null)
        {
            GameObject overlayObj = new GameObject("UIBackgroundOverlay");
            overlayObj.transform.SetParent(transform, false);
            overlayObj.transform.SetSiblingIndex(1);

            RectTransform oRt = overlayObj.AddComponent<RectTransform>();
            oRt.anchorMin = Vector2.zero;
            oRt.anchorMax = Vector2.one;
            oRt.offsetMin = Vector2.zero;
            oRt.offsetMax = Vector2.zero;

            Image oImg = overlayObj.AddComponent<Image>();
            oImg.color = new Color(0.06f, 0.04f, 0.03f, 0.34f);
            oImg.raycastTarget = false;
        }
    }

    private void BindAndStyleButtons()
    {
        Transform frame = transform.Find("FramePanel");
        if (frame == null)
            return;

        Sprite btnSprite = Resources.Load<Sprite>("Art Deco GUI/btn_bg_1");
        Button[] buttons = frame.GetComponentsInChildren<Button>(true);
        foreach (Button btn in buttons)
        {
            string bName = btn.gameObject.name;
            bool isPrimary = bName == "NewGameButton";
            bool isExit = bName == "ExitButton";

            Image img = btn.GetComponent<Image>();
            if (img != null)
            {
                if (btnSprite != null)
                {
                    img.sprite = btnSprite;
                    img.type = Image.Type.Sliced;
                }
                img.color = isPrimary ? PrimaryCtaBg : (isExit ? ExitBtnBg : SecondaryBtnBg);
                EnsureOutline(img.gameObject, isPrimary ? GoldTitle : BrassGoldBorder, isPrimary ? 2f : 1.5f);
            }

            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.22f, 1.08f, 0.80f, 1f);
            cb.pressedColor = new Color(0.76f, 0.64f, 0.42f, 1f);
            btn.colors = cb;

            TMP_Text lbl = btn.GetComponentInChildren<TMP_Text>(true);
            if (lbl != null)
                lbl.color = isPrimary ? GoldTitle : ParchmentText;

            if (bName == "LoadGameButton" && btn.onClick.GetPersistentEventCount() == 0)
                btn.onClick.AddListener(ShowLoadNotice);
            else if (bName == "OptionsButton" && btn.onClick.GetPersistentEventCount() == 0)
                btn.onClick.AddListener(ToggleOptionsOverlay);
            else if (bName == "ExitButton" && btn.onClick.GetPersistentEventCount() == 0)
                btn.onClick.AddListener(ExitGame);
        }
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene(nextScene);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ShowLoadNotice()
    {
        EnsureOverlayPanels();
        if (noticeText != null)
            noticeText.text = "No saved colony found yet.\nChoose <b>New Game</b> to launch your 1600s expedition!";
        if (noticeOverlay != null)
            noticeOverlay.SetActive(true);
    }

    public void ToggleOptionsOverlay()
    {
        EnsureOverlayPanels();
        if (optionsOverlay != null)
            optionsOverlay.SetActive(!optionsOverlay.activeSelf);
    }

    private void EnsureOverlayPanels()
    {
        if (noticeOverlay == null)
        {
            noticeOverlay = CreateModalOverlay("NoticeOverlay", "Expedition Log",
                "No saved colony found yet.", out noticeText);
        }

        if (optionsOverlay == null)
        {
            optionsOverlay = CreateModalOverlay("OptionsOverlay", "Controls & Guide",
                "• <b>Right-Click</b> adjacent tile: Move / Attack\n" +
                "• <b>Tab</b>: Next Unit   |   <b>Backspace</b>: End Turn\n" +
                "• <b>P</b>: Clear Forest  |   <b>B</b>: Build Settlement\n" +
                "• <b>E</b>: Europe Port   |   <b>Enter</b>: Open Town\n" +
                "• <b>Z / X</b>: Zoom Camera  |  <b>H</b>: Toggle Controls HUD", out _);
        }
    }

    private GameObject CreateModalOverlay(string objName, string title, string body, out TMP_Text bodyTmp)
    {
        GameObject overlay = new GameObject(objName);
        overlay.transform.SetParent(transform, false);

        RectTransform oRt = overlay.AddComponent<RectTransform>();
        oRt.anchorMin = Vector2.zero;
        oRt.anchorMax = Vector2.one;
        oRt.offsetMin = Vector2.zero;
        oRt.offsetMax = Vector2.zero;

        Image bg = overlay.AddComponent<Image>();
        bg.color = new Color(0.03f, 0.02f, 0.01f, 0.78f);

        GameObject card = new GameObject("Card");
        card.transform.SetParent(overlay.transform, false);
        RectTransform cRt = card.AddComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0.5f);
        cRt.anchorMax = new Vector2(0.5f, 0.5f);
        cRt.sizeDelta = new Vector2(720f, 430f);

        Image cardImg = card.AddComponent<Image>();
        Sprite frameSprite = Resources.Load<Sprite>("Art Deco GUI/window_frame_4");
        if (frameSprite != null)
        {
            cardImg.sprite = frameSprite;
            cardImg.type = Image.Type.Sliced;
        }
        cardImg.color = WalnutModal;
        EnsureOutline(card, BrassGoldBorder, 2f);

        TMP_FontAsset defaultFont = GetComponentInChildren<TMP_Text>(true)?.font;

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(card.transform, false);
        RectTransform tRt = titleObj.AddComponent<RectTransform>();
        tRt.anchorMin = new Vector2(0.5f, 1f);
        tRt.anchorMax = new Vector2(0.5f, 1f);
        tRt.anchoredPosition = new Vector2(0f, -48f);
        tRt.sizeDelta = new Vector2(620f, 54f);
        TMP_Text titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
        titleTmp.font = defaultFont;
        titleTmp.fontSize = 36f;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.alignment = TextAlignmentOptions.Center;
        titleTmp.color = GoldTitle;
        titleTmp.text = title;

        GameObject bodyObj = new GameObject("Body");
        bodyObj.transform.SetParent(card.transform, false);
        RectTransform bRt = bodyObj.AddComponent<RectTransform>();
        bRt.anchorMin = new Vector2(0.5f, 0.5f);
        bRt.anchorMax = new Vector2(0.5f, 0.5f);
        bRt.anchoredPosition = new Vector2(0f, 10f);
        bRt.sizeDelta = new Vector2(620f, 220f);
        bodyTmp = bodyObj.AddComponent<TextMeshProUGUI>();
        bodyTmp.font = defaultFont;
        bodyTmp.fontSize = 22f;
        bodyTmp.alignment = TextAlignmentOptions.Center;
        bodyTmp.textWrappingMode = TextWrappingModes.Normal;
        bodyTmp.color = ParchmentText;
        bodyTmp.text = body;

        GameObject closeObj = new GameObject("CloseButton");
        closeObj.transform.SetParent(card.transform, false);
        RectTransform clRt = closeObj.AddComponent<RectTransform>();
        clRt.anchorMin = new Vector2(0.5f, 0f);
        clRt.anchorMax = new Vector2(0.5f, 0f);
        clRt.anchoredPosition = new Vector2(0f, 48f);
        clRt.sizeDelta = new Vector2(210f, 52f);

        Image closeImg = closeObj.AddComponent<Image>();
        closeImg.color = ParchmentBtn;
        EnsureOutline(closeObj, new Color(0.28f, 0.17f, 0.09f, 1f), 2f);
        Button closeBtn = closeObj.AddComponent<Button>();
        closeBtn.onClick.AddListener(() => overlay.SetActive(false));

        GameObject closeTxtObj = new GameObject("Text");
        closeTxtObj.transform.SetParent(closeObj.transform, false);
        RectTransform ctRt = closeTxtObj.AddComponent<RectTransform>();
        ctRt.anchorMin = Vector2.zero;
        ctRt.anchorMax = Vector2.one;
        ctRt.offsetMin = Vector2.zero;
        ctRt.offsetMax = Vector2.zero;
        TMP_Text closeTmp = closeTxtObj.AddComponent<TextMeshProUGUI>();
        closeTmp.font = defaultFont;
        closeTmp.fontSize = 24f;
        closeTmp.fontStyle = FontStyles.Bold;
        closeTmp.alignment = TextAlignmentOptions.Center;
        closeTmp.color = DarkInk;
        closeTmp.text = "Close";

        overlay.SetActive(false);
        return overlay;
    }

    private static void EnsureOutline(GameObject obj, Color color, float dist)
    {
        Outline outline = obj.GetComponent<Outline>();
        if (outline == null)
            outline = obj.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = new Vector2(dist, -dist);
    }
}

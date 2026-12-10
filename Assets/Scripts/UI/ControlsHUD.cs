using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Context-aware Controls HUD displayed in Map01.
/// Shows what the player can currently do, its hotkey, and provides clickable action buttons.
/// </summary>
public class ControlsHUD : MonoBehaviour
{
    private struct ActionItem
    {
        public string Hotkey;
        public string Label;
        public bool Highlight;
        public Action OnClick;
    }

    private GameManager gameMgr;
    private UIManager uiMgr;

    private RectTransform rootPanel;
    private TMP_Text headerText;
    private TMP_Text unitStatusText;
    private RectTransform actionsContainer;
    private Button toggleCollapseBtn;
    private TMP_Text toggleCollapseText;

    private readonly List<GameObject> rowPool = new List<GameObject>();
    private readonly List<ActionItem> currentActions = new List<ActionItem>();

    private bool isCollapsed = false;
    private string lastSignature = "";
    private TMP_FontAsset uiFont;

    void Start()
    {
        gameMgr = GameManager.instance;
        uiMgr = UIManager.instance;
        BuildHUD();
        RefreshHUD(force: true);
    }

    void Update()
    {
        if (gameMgr == null) gameMgr = GameManager.instance;
        if (uiMgr == null) uiMgr = UIManager.instance;
        if (gameMgr == null || uiMgr == null) return;

        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
            ToggleCollapse();

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (uiMgr.TownPanel != null && uiMgr.TownPanel.activeInHierarchy)
                uiMgr.ToggleTownPanel(false);
            else if (uiMgr.InEurope)
                uiMgr.ToggleEuropePanel(false);
        }

        RefreshHUD(force: false);
    }

    private void BuildHUD()
    {
        if (rootPanel != null)
            return;

        uiFont = GetComponentInParent<Canvas>()?.GetComponentInChildren<TMP_Text>(true)?.font;

        GameObject panelObj = new GameObject("ControlsHUDPanel");
        panelObj.transform.SetParent(transform, false);
        rootPanel = panelObj.AddComponent<RectTransform>();
        rootPanel.anchorMin = new Vector2(0f, 0f);
        rootPanel.anchorMax = new Vector2(0f, 0f);
        rootPanel.pivot = new Vector2(0f, 0f);
        rootPanel.anchoredPosition = new Vector2(20f, 20f);
        rootPanel.sizeDelta = new Vector2(360f, 0f);

        Image bg = panelObj.AddComponent<Image>();
        Sprite frameSprite = Resources.Load<Sprite>("Art Deco GUI/window_frame_4");
        if (frameSprite != null)
        {
            bg.sprite = frameSprite;
            bg.type = Image.Type.Sliced;
        }
        bg.color = new Color(0.08f, 0.07f, 0.06f, 0.90f);

        VerticalLayoutGroup vlg = panelObj.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(14, 14, 12, 12);
        vlg.spacing = 6f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        ContentSizeFitter csf = panelObj.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Top Bar: Year / Turn / Gold + [H] Hide button
        GameObject topBar = new GameObject("TopBar");
        topBar.transform.SetParent(panelObj.transform, false);
        HorizontalLayoutGroup topHlg = topBar.AddComponent<HorizontalLayoutGroup>();
        topHlg.spacing = 6f;
        topHlg.childControlWidth = true;
        topHlg.childControlHeight = true;
        topHlg.childForceExpandWidth = false;
        topHlg.childForceExpandHeight = false;

        GameObject headerObj = new GameObject("HeaderText");
        headerObj.transform.SetParent(topBar.transform, false);
        LayoutElement hLe = headerObj.AddComponent<LayoutElement>();
        hLe.flexibleWidth = 1f;
        hLe.preferredHeight = 28f;
        headerText = headerObj.AddComponent<TextMeshProUGUI>();
        headerText.font = uiFont;
        headerText.fontSize = 18f;
        headerText.fontStyle = FontStyles.Bold;
        headerText.color = new Color(0.96f, 0.82f, 0.42f, 1f);
        headerText.alignment = TextAlignmentOptions.MidlineLeft;

        GameObject toggleObj = new GameObject("ToggleButton");
        toggleObj.transform.SetParent(topBar.transform, false);
        LayoutElement tLe = toggleObj.AddComponent<LayoutElement>();
        tLe.preferredWidth = 62f;
        tLe.preferredHeight = 26f;
        Image toggleImg = toggleObj.AddComponent<Image>();
        toggleImg.color = new Color(0.24f, 0.20f, 0.14f, 0.95f);
        toggleCollapseBtn = toggleObj.AddComponent<Button>();
        toggleCollapseBtn.onClick.AddListener(ToggleCollapse);

        GameObject toggleTxtObj = new GameObject("Text");
        toggleTxtObj.transform.SetParent(toggleObj.transform, false);
        RectTransform ttRt = toggleTxtObj.AddComponent<RectTransform>();
        ttRt.anchorMin = Vector2.zero;
        ttRt.anchorMax = Vector2.one;
        ttRt.offsetMin = Vector2.zero;
        ttRt.offsetMax = Vector2.zero;
        toggleCollapseText = toggleTxtObj.AddComponent<TextMeshProUGUI>();
        toggleCollapseText.font = uiFont;
        toggleCollapseText.fontSize = 13f;
        toggleCollapseText.fontStyle = FontStyles.Bold;
        toggleCollapseText.color = new Color(0.96f, 0.88f, 0.65f, 1f);
        toggleCollapseText.alignment = TextAlignmentOptions.Center;
        toggleCollapseText.text = "[H] Hide";

        // Selected Unit / Context Subtitle
        GameObject subObj = new GameObject("UnitStatusText");
        subObj.transform.SetParent(panelObj.transform, false);
        LayoutElement subLe = subObj.AddComponent<LayoutElement>();
        subLe.preferredHeight = 22f;
        unitStatusText = subObj.AddComponent<TextMeshProUGUI>();
        unitStatusText.font = uiFont;
        unitStatusText.fontSize = 15f;
        unitStatusText.color = new Color(0.88f, 0.90f, 0.92f, 1f);
        unitStatusText.alignment = TextAlignmentOptions.MidlineLeft;

        // Actions Container
        GameObject actObj = new GameObject("ActionsContainer");
        actObj.transform.SetParent(panelObj.transform, false);
        actionsContainer = actObj.AddComponent<RectTransform>();
        VerticalLayoutGroup actVlg = actObj.AddComponent<VerticalLayoutGroup>();
        actVlg.spacing = 4f;
        actVlg.childControlWidth = true;
        actVlg.childControlHeight = true;
        actVlg.childForceExpandWidth = true;
        actVlg.childForceExpandHeight = false;
    }

    public void ToggleCollapse()
    {
        isCollapsed = !isCollapsed;
        if (actionsContainer != null)
            actionsContainer.gameObject.SetActive(!isCollapsed);
        if (toggleCollapseText != null)
            toggleCollapseText.text = isCollapsed ? "[H] Show" : "[H] Hide";
    }

    private void RefreshHUD(bool force)
    {
        if (gameMgr == null || uiMgr == null || rootPanel == null)
            return;

        bool townOpen = uiMgr.TownPanel != null && uiMgr.TownPanel.activeInHierarchy;
        bool europeOpen = uiMgr.InEurope;

        // Hide the bottom-left Controls HUD whenever TownPanel or EuropePanel is open so it never overlaps panel UI.
        bool showHud = !townOpen && !europeOpen;
        if (rootPanel.gameObject.activeSelf != showHud)
            rootPanel.gameObject.SetActive(showHud);

        if (!showHud)
            return;

        bool playerTurn = gameMgr.PlayerTurn;
        Unit curUnit = gameMgr.CurUnit;
        LandUnit landUnit = curUnit as LandUnit;
        NavalUnit navalUnit = curUnit as NavalUnit;

        int money = gameMgr.PlayerFaction != null ? gameMgr.PlayerFaction.Money : 0;
        Hex curHex = curUnit != null ? curUnit.CurHex : null;

        string sig = $"{gameMgr.Year}|{gameMgr.GameTurn}|{money}|{playerTurn}|{townOpen}|{europeOpen}|" +
                     $"{(curUnit != null ? curUnit.GetEntityId().ToString() : "0")}|{(curUnit != null ? curUnit.MovePoint : -1)}|" +
                     $"{(curUnit != null ? (int)curUnit.UnitStatus : -1)}|{(landUnit != null ? landUnit.ToolsNum : -1)}|" +
                     $"{(navalUnit != null ? navalUnit.Passengers.Count : -1)}|" +
                     $"{(curHex != null ? $"{curHex.X},{curHex.Y},{curHex.HasForest},{curHex.HasTown},{curHex.SpecialHex}" : "none")}";

        if (!force && sig == lastSignature)
            return;

        lastSignature = sig;

        // Update Header
        headerText.text = $"Year {gameMgr.Year}  •  Turn {gameMgr.GameTurn}  •  {money}g";

        // Update Context Subtitle & Action List
        currentActions.Clear();

        if (!playerTurn)
        {
            unitStatusText.text = "Status: AI Nations Moving...";
            currentActions.Add(new ActionItem { Hotkey = "WAIT", Label = "Other factions taking turns", Highlight = false });
        }
        else if (townOpen)
        {
            string townName = gameMgr.CurTown != null ? $"{gameMgr.CurTown.Faction.Nation} Colony" : "Town";
            unitStatusText.text = $"Town View: {townName}";

            currentActions.Add(new ActionItem { Hotkey = "Drag", Label = "Colonist -> Tile (Harvest x2/x4)", Highlight = true });
            currentActions.Add(new ActionItem { Hotkey = "L-Click", Label = "Building: Assign Worker / Craft", Highlight = true });
            currentActions.Add(new ActionItem { Hotkey = "R-Click", Label = "Building: Unassign Worker", Highlight = false });
            currentActions.Add(new ActionItem { Hotkey = "Drag", Label = "Stock <-> Ship Cargo Hold", Highlight = false });
            currentActions.Add(new ActionItem
            {
                Hotkey = "Esc",
                Label = "Close Town Panel",
                Highlight = false,
                OnClick = () => uiMgr.ToggleTownPanel(false)
            });
        }
        else if (europeOpen)
        {
            unitStatusText.text = "Europe Port: Royal Market & Harbor";

            currentActions.Add(new ActionItem { Hotkey = "Drag", Label = "Market -> Ship (Buy Goods)", Highlight = true });
            currentActions.Add(new ActionItem { Hotkey = "Drag", Label = "Ship -> Market (Sell Goods)", Highlight = true });
            currentActions.Add(new ActionItem { Hotkey = "Drag", Label = "Ship -> Sail Box (To New World)", Highlight = false });
            currentActions.Add(new ActionItem
            {
                Hotkey = "E / Esc",
                Label = "Close Europe Port",
                Highlight = false,
                OnClick = () => uiMgr.ToggleEuropePanel(false)
            });
        }
        else
        {
            // World Map View
            if (curUnit != null)
            {
                string extra = "";
                if (landUnit != null && landUnit.LandUnitType == LandUnitType.HardyPioneers)
                    extra = $" | Tools: {landUnit.ToolsNum}";
                else if (navalUnit != null)
                    extra = $" | Crew: {navalUnit.Passengers.Count}/{navalUnit.CargoHoldNum}";

                unitStatusText.text = $"{curUnit.UnitName} (MP: {curUnit.MovePoint}/{curUnit.MovePointMax}{extra})";
            }
            else
            {
                unitStatusText.text = "No unit selected";
            }

            // Context-sensitive unit actions
            if (curHex != null && curHex.HasTown && curHex.Town != null && curHex.Town.Faction == gameMgr.PlayerFaction)
            {
                Town town = curHex.Town;
                currentActions.Add(new ActionItem
                {
                    Hotkey = "Enter",
                    Label = "Open Colony Town Panel",
                    Highlight = true,
                    OnClick = () => gameMgr.SetupCurrentTown(town)
                });
            }

            if (landUnit != null && landUnit.LandUnitType == LandUnitType.HardyPioneers && curHex != null && landUnit.UnitStatus == UnitStatus.None)
            {
                bool canClear = curHex.HasForest && curHex.HexType != HexType.Ocean
                    && curHex.HexType != HexType.Mountains && curHex.HexType != HexType.Hills;
                if (canClear)
                {
                    currentActions.Add(new ActionItem
                    {
                        Hotkey = "P",
                        Label = "Clear Forest (20 Tools)",
                        Highlight = true,
                        OnClick = () => landUnit.ClearingLand()
                    });
                }

                bool canBuild = !curHex.HasForest && !curHex.HasTown
                    && curHex.HexType != HexType.Ocean && curHex.HexType != HexType.Mountains
                    && !gameMgr.CheckIfAroundHexHasTown(curHex);
                if (canBuild)
                {
                    currentActions.Add(new ActionItem
                    {
                        Hotkey = "B",
                        Label = "Build Settlement (20 Tools)",
                        Highlight = true,
                        OnClick = () => landUnit.BuildSettlement()
                    });
                }
            }

            if (navalUnit != null && navalUnit.Passengers.Count > 0 && curHex != null && gameMgr.CheckIfHexAroundHasLand(curHex))
            {
                currentActions.Add(new ActionItem
                {
                    Hotkey = "Tab",
                    Label = "Select Passenger -> R-Click Land",
                    Highlight = true,
                    OnClick = () => gameMgr.SelectNextPlayerUnit()
                });
            }

            // General Map Actions
            currentActions.Add(new ActionItem { Hotkey = "R-Click", Label = "Move / Attack Adjacent Hex", Highlight = false });
            currentActions.Add(new ActionItem
            {
                Hotkey = "Tab",
                Label = "Next Unit",
                Highlight = false,
                OnClick = () => gameMgr.SelectNextPlayerUnit()
            });
            currentActions.Add(new ActionItem
            {
                Hotkey = "E",
                Label = "Open Europe Port",
                Highlight = false,
                OnClick = () => gameMgr.EuropePanel()
            });
            currentActions.Add(new ActionItem
            {
                Hotkey = "I",
                Label = "Toggle Hex Coordinates",
                Highlight = false,
                OnClick = () => gameMgr.ToggleHexText()
            });
            currentActions.Add(new ActionItem { Hotkey = "Z / X", Label = "Zoom Camera In / Out", Highlight = false });
            currentActions.Add(new ActionItem
            {
                Hotkey = "Bksp",
                Label = "End Turn",
                Highlight = false,
                OnClick = () => gameMgr.Endturn()
            });
        }

        RenderActions();
    }

    private void RenderActions()
    {
        while (rowPool.Count < currentActions.Count)
            rowPool.Add(CreateActionRow());

        for (int i = 0; i < rowPool.Count; i++)
        {
            if (i >= currentActions.Count)
            {
                rowPool[i].SetActive(false);
                continue;
            }

            GameObject row = rowPool[i];
            row.SetActive(true);
            ActionItem item = currentActions[i];

            Image rowBg = row.GetComponent<Image>();
            Button btn = row.GetComponent<Button>();
            TMP_Text keyTxt = row.transform.Find("KeyBadge/KeyText").GetComponent<TMP_Text>();
            TMP_Text labelTxt = row.transform.Find("LabelText").GetComponent<TMP_Text>();

            keyTxt.text = item.Hotkey;
            labelTxt.text = item.Label;

            if (item.Highlight)
            {
                rowBg.color = new Color(0.32f, 0.24f, 0.08f, 0.92f);
                labelTxt.color = new Color(1f, 0.94f, 0.72f, 1f);
            }
            else
            {
                rowBg.color = new Color(0.14f, 0.13f, 0.12f, 0.85f);
                labelTxt.color = new Color(0.90f, 0.90f, 0.88f, 1f);
            }

            btn.onClick.RemoveAllListeners();
            btn.interactable = item.OnClick != null;
            if (item.OnClick != null)
            {
                Action callback = item.OnClick;
                btn.onClick.AddListener(() => callback());
            }
        }
    }

    private GameObject CreateActionRow()
    {
        GameObject row = new GameObject("ActionRow");
        row.transform.SetParent(actionsContainer, false);

        LayoutElement le = row.AddComponent<LayoutElement>();
        le.preferredHeight = 28f;

        Image bg = row.AddComponent<Image>();
        bg.color = new Color(0.14f, 0.13f, 0.12f, 0.85f);

        Button btn = row.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.15f, 1.10f, 0.95f, 1f);
        cb.pressedColor = new Color(0.85f, 0.80f, 0.70f, 1f);
        cb.disabledColor = Color.white;
        btn.colors = cb;

        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(6, 8, 3, 3);
        hlg.spacing = 8f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = true;

        // Keycap badge
        GameObject badge = new GameObject("KeyBadge");
        badge.transform.SetParent(row.transform, false);
        LayoutElement bLe = badge.AddComponent<LayoutElement>();
        bLe.preferredWidth = 74f;
        Image bImg = badge.AddComponent<Image>();
        bImg.color = new Color(0.45f, 0.34f, 0.14f, 1f);

        GameObject keyObj = new GameObject("KeyText");
        keyObj.transform.SetParent(badge.transform, false);
        RectTransform kRt = keyObj.AddComponent<RectTransform>();
        kRt.anchorMin = Vector2.zero;
        kRt.anchorMax = Vector2.one;
        kRt.offsetMin = Vector2.zero;
        kRt.offsetMax = Vector2.zero;
        TMP_Text keyTmp = keyObj.AddComponent<TextMeshProUGUI>();
        keyTmp.font = uiFont;
        keyTmp.fontSize = 13f;
        keyTmp.fontStyle = FontStyles.Bold;
        keyTmp.alignment = TextAlignmentOptions.Center;
        keyTmp.color = new Color(1f, 0.95f, 0.78f, 1f);

        // Action description label
        GameObject labelObj = new GameObject("LabelText");
        labelObj.transform.SetParent(row.transform, false);
        LayoutElement lLe = labelObj.AddComponent<LayoutElement>();
        lLe.flexibleWidth = 1f;
        TMP_Text labelTmp = labelObj.AddComponent<TextMeshProUGUI>();
        labelTmp.font = uiFont;
        labelTmp.fontSize = 14f;
        labelTmp.alignment = TextAlignmentOptions.MidlineLeft;
        labelTmp.color = Color.white;

        return row;
    }
}

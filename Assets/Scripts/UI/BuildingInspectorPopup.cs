using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Clean, easy-to-understand inspector card shown when the player clicks a building in TownPanel.
/// Displays the building icon, recipe with product sprites & warehouse stock, worker status,
/// and clear Assign/Remove Worker + Craft Now buttons.
/// </summary>
public class BuildingInspectorPopup : MonoBehaviour
{
    public static BuildingInspectorPopup instance;

    private GameObject overlayRoot;
    private Image buildingIconImg;
    private TMP_Text titleText;
    private TMP_Text descText;

    private GameObject recipeRow;
    private Image inputIconImg;
    private TMP_Text inputLabelText;
    private Image outputIconImg;
    private TMP_Text outputLabelText;

    private TMP_Text workerStatusText;
    private Image workerIconImg;
    private TMP_Text feedbackText;

    private Button assignBtn;
    private TMP_Text assignBtnText;
    private Button craftBtn;
    private TMP_Text craftBtnText;

    private Town currentTown;
    private string currentBuildingName;
    private Sprite currentBuildingSprite;
    private TMP_FontAsset uiFont;

    public static BuildingInspectorPopup GetOrCreate(Transform townPanelRoot)
    {
        if (instance != null)
            return instance;

        GameObject host = new GameObject("BuildingInspectorPopup", typeof(RectTransform), typeof(BuildingInspectorPopup));
        host.transform.SetParent(townPanelRoot, false);
        RectTransform rt = host.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        instance = host.GetComponent<BuildingInspectorPopup>();
        instance.BuildUI();
        return instance;
    }

    public static void HideIfOpen()
    {
        if (instance != null && instance.overlayRoot != null)
            instance.overlayRoot.SetActive(false);
    }

    private void BuildUI()
    {
        if (overlayRoot != null)
            return;

        uiFont = GetComponentInParent<Canvas>()?.GetComponentInChildren<TMP_Text>(true)?.font;

        overlayRoot = new GameObject("Overlay");
        overlayRoot.transform.SetParent(transform, false);
        RectTransform oRt = overlayRoot.AddComponent<RectTransform>();
        oRt.anchorMin = Vector2.zero;
        oRt.anchorMax = Vector2.one;
        oRt.offsetMin = Vector2.zero;
        oRt.offsetMax = Vector2.zero;

        Image dimImg = overlayRoot.AddComponent<Image>();
        dimImg.color = new Color(0f, 0f, 0f, 0.58f);
        Button dimBtn = overlayRoot.AddComponent<Button>();
        dimBtn.transition = Selectable.Transition.None;
        dimBtn.onClick.AddListener(Hide);

        // Card
        GameObject card = new GameObject("Card");
        card.transform.SetParent(overlayRoot.transform, false);
        RectTransform cRt = card.AddComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0.5f, 0.5f);
        cRt.anchorMax = new Vector2(0.5f, 0.5f);
        cRt.sizeDelta = new Vector2(600f, 400f);

        Image cardBg = card.AddComponent<Image>();
        Sprite frameSprite = Resources.Load<Sprite>("Art Deco GUI/window_frame_4");
        if (frameSprite != null)
        {
            cardBg.sprite = frameSprite;
            cardBg.type = Image.Type.Sliced;
        }
        cardBg.color = new Color(0.11f, 0.09f, 0.07f, 0.98f);

        // Header Row (Building Icon + Title + Close X)
        GameObject header = CreateChild("Header", card.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -52f), new Vector2(-36f, 76f));
        HorizontalLayoutGroup hHlg = header.AddComponent<HorizontalLayoutGroup>();
        hHlg.spacing = 14f;
        hHlg.childAlignment = TextAnchor.MiddleLeft;
        hHlg.childControlWidth = true;
        hHlg.childControlHeight = true;
        hHlg.childForceExpandWidth = false;
        hHlg.childForceExpandHeight = false;

        GameObject bIconObj = new GameObject("BuildingIcon");
        bIconObj.transform.SetParent(header.transform, false);
        LayoutElement biLe = bIconObj.AddComponent<LayoutElement>();
        biLe.preferredWidth = 64f;
        biLe.preferredHeight = 64f;
        buildingIconImg = bIconObj.AddComponent<Image>();
        buildingIconImg.preserveAspect = true;

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(header.transform, false);
        LayoutElement tLe = titleObj.AddComponent<LayoutElement>();
        tLe.flexibleWidth = 1f;
        tLe.preferredHeight = 56f;
        titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.font = uiFont;
        titleText.fontSize = 30f;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = new Color(0.96f, 0.82f, 0.44f, 1f);
        titleText.alignment = TextAlignmentOptions.MidlineLeft;

        Button closeBtn = CreateStyledButton("CloseBtn", header.transform, "X", new Color(0.45f, 0.16f, 0.14f, 1f), 46f, 46f, out _);
        closeBtn.onClick.AddListener(Hide);

        // Description
        GameObject descObj = CreateChild("Description", card.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -110f), new Vector2(-44f, 44f));
        descText = descObj.AddComponent<TextMeshProUGUI>();
        descText.font = uiFont;
        descText.fontSize = 18f;
        descText.color = new Color(0.90f, 0.88f, 0.82f, 1f);
        descText.textWrappingMode = TextWrappingModes.Normal;
        descText.alignment = TextAlignmentOptions.MidlineLeft;

        // Visual Recipe Box
        recipeRow = CreateChild("RecipeBox", card.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -182f), new Vector2(-44f, 76f));
        Image recBg = recipeRow.AddComponent<Image>();
        recBg.color = new Color(0.06f, 0.05f, 0.04f, 0.90f);
        HorizontalLayoutGroup rHlg = recipeRow.AddComponent<HorizontalLayoutGroup>();
        rHlg.padding = new RectOffset(14, 14, 10, 10);
        rHlg.spacing = 10f;
        rHlg.childAlignment = TextAnchor.MiddleCenter;
        rHlg.childControlWidth = true;
        rHlg.childControlHeight = true;
        rHlg.childForceExpandWidth = false;
        rHlg.childForceExpandHeight = false;

        GameObject inIconObj = new GameObject("InputIcon");
        inIconObj.transform.SetParent(recipeRow.transform, false);
        LayoutElement inLe = inIconObj.AddComponent<LayoutElement>();
        inLe.preferredWidth = 44f;
        inLe.preferredHeight = 44f;
        inputIconImg = inIconObj.AddComponent<Image>();
        inputIconImg.preserveAspect = true;

        GameObject inTxtObj = new GameObject("InputText");
        inTxtObj.transform.SetParent(recipeRow.transform, false);
        LayoutElement itLe = inTxtObj.AddComponent<LayoutElement>();
        itLe.flexibleWidth = 1f;
        itLe.preferredHeight = 48f;
        inputLabelText = inTxtObj.AddComponent<TextMeshProUGUI>();
        inputLabelText.font = uiFont;
        inputLabelText.fontSize = 17f;
        inputLabelText.color = new Color(0.95f, 0.92f, 0.85f, 1f);
        inputLabelText.alignment = TextAlignmentOptions.MidlineLeft;

        GameObject arrowObj = new GameObject("Arrow");
        arrowObj.transform.SetParent(recipeRow.transform, false);
        LayoutElement arLe = arrowObj.AddComponent<LayoutElement>();
        arLe.preferredWidth = 36f;
        arLe.preferredHeight = 44f;
        TMP_Text arrowTmp = arrowObj.AddComponent<TextMeshProUGUI>();
        arrowTmp.font = uiFont;
        arrowTmp.fontSize = 26f;
        arrowTmp.fontStyle = FontStyles.Bold;
        arrowTmp.color = new Color(0.96f, 0.82f, 0.44f, 1f);
        arrowTmp.alignment = TextAlignmentOptions.Center;
        arrowTmp.text = "=>";

        GameObject outIconObj = new GameObject("OutputIcon");
        outIconObj.transform.SetParent(recipeRow.transform, false);
        LayoutElement outLe = outIconObj.AddComponent<LayoutElement>();
        outLe.preferredWidth = 44f;
        outLe.preferredHeight = 44f;
        outputIconImg = outIconObj.AddComponent<Image>();
        outputIconImg.preserveAspect = true;

        GameObject outTxtObj = new GameObject("OutputText");
        outTxtObj.transform.SetParent(recipeRow.transform, false);
        LayoutElement otLe = outTxtObj.AddComponent<LayoutElement>();
        otLe.flexibleWidth = 1f;
        otLe.preferredHeight = 48f;
        outputLabelText = outTxtObj.AddComponent<TextMeshProUGUI>();
        outputLabelText.font = uiFont;
        outputLabelText.fontSize = 17f;
        outputLabelText.fontStyle = FontStyles.Bold;
        outputLabelText.color = new Color(0.55f, 0.96f, 0.58f, 1f);
        outputLabelText.alignment = TextAlignmentOptions.MidlineLeft;

        // Worker Row
        GameObject workerRow = CreateChild("WorkerRow", card.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -256f), new Vector2(-44f, 54f));
        HorizontalLayoutGroup wHlg = workerRow.AddComponent<HorizontalLayoutGroup>();
        wHlg.spacing = 12f;
        wHlg.childAlignment = TextAnchor.MiddleLeft;
        wHlg.childControlWidth = true;
        wHlg.childControlHeight = true;
        wHlg.childForceExpandWidth = false;
        wHlg.childForceExpandHeight = false;

        GameObject wIconObj = new GameObject("WorkerIcon");
        wIconObj.transform.SetParent(workerRow.transform, false);
        LayoutElement wiLe = wIconObj.AddComponent<LayoutElement>();
        wiLe.preferredWidth = 44f;
        wiLe.preferredHeight = 44f;
        workerIconImg = wIconObj.AddComponent<Image>();
        workerIconImg.preserveAspect = true;

        GameObject wTxtObj = new GameObject("WorkerText");
        wTxtObj.transform.SetParent(workerRow.transform, false);
        LayoutElement wtLe = wTxtObj.AddComponent<LayoutElement>();
        wtLe.flexibleWidth = 1f;
        wtLe.preferredHeight = 48f;
        workerStatusText = wTxtObj.AddComponent<TextMeshProUGUI>();
        workerStatusText.font = uiFont;
        workerStatusText.fontSize = 18f;
        workerStatusText.color = Color.white;
        workerStatusText.alignment = TextAlignmentOptions.MidlineLeft;

        // Feedback line
        GameObject fbObj = CreateChild("FeedbackText", card.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 88f), new Vector2(-44f, 28f));
        feedbackText = fbObj.AddComponent<TextMeshProUGUI>();
        feedbackText.font = uiFont;
        feedbackText.fontSize = 16f;
        feedbackText.fontStyle = FontStyles.Bold;
        feedbackText.alignment = TextAlignmentOptions.Center;
        feedbackText.color = new Color(1f, 0.88f, 0.4f, 1f);

        // Action Buttons Row
        GameObject btnRow = CreateChild("ButtonsRow", card.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 42f), new Vector2(-44f, 50f));
        HorizontalLayoutGroup bHlg = btnRow.AddComponent<HorizontalLayoutGroup>();
        bHlg.spacing = 16f;
        bHlg.childAlignment = TextAnchor.MiddleCenter;
        bHlg.childControlWidth = true;
        bHlg.childControlHeight = true;
        bHlg.childForceExpandWidth = true;
        bHlg.childForceExpandHeight = true;

        assignBtn = CreateStyledButton("AssignBtn", btnRow.transform, "Assign Colonist", new Color(0.24f, 0.42f, 0.24f, 1f), 220f, 46f, out assignBtnText);
        assignBtn.onClick.AddListener(OnAssignOrRemoveClicked);

        craftBtn = CreateStyledButton("CraftBtn", btnRow.transform, "Craft Now", new Color(0.62f, 0.45f, 0.14f, 1f), 220f, 46f, out craftBtnText);
        craftBtn.onClick.AddListener(OnCraftNowClicked);

        overlayRoot.SetActive(false);
    }

    public void Show(Town town, string buildingName, Sprite buildingSprite)
    {
        currentTown = town;
        currentBuildingName = buildingName;
        currentBuildingSprite = buildingSprite;

        if (feedbackText != null)
            feedbackText.text = "";

        transform.SetAsLastSibling();
        overlayRoot.SetActive(true);
        RefreshContent();
    }

    public void Hide()
    {
        if (overlayRoot != null)
            overlayRoot.SetActive(false);
    }

    public void RefreshContent()
    {
        if (currentTown == null || string.IsNullOrEmpty(currentBuildingName))
            return;

        GameManager gameMgr = GameManager.instance;
        buildingIconImg.sprite = currentBuildingSprite;
        titleText.text = currentBuildingName;

        bool hasRecipe = Town.TryGetBuildingRecipe(currentBuildingName, out TownBuildingRecipe recipe);
        descText.text = GetFriendlyDescription(currentBuildingName);

        if (!hasRecipe || !recipe.canAssignWorker)
        {
            recipeRow.SetActive(false);
            workerIconImg.gameObject.SetActive(false);
            workerStatusText.text = "Passive Colony Building (No worker needed)";
            assignBtn.gameObject.SetActive(false);
            craftBtn.gameObject.SetActive(false);
            return;
        }

        recipeRow.SetActive(true);
        assignBtn.gameObject.SetActive(true);
        craftBtn.gameObject.SetActive(true);

        TownBuildingState state = currentTown.GetOrCreateBuildingState(currentBuildingName);
        int idleCount = CountIdleColonists(currentTown);

        // Input visuals
        if (recipe.inputProductId >= 0 && recipe.inputProductId < gameMgr.ProductData.Length)
        {
            ProductData inProd = gameMgr.ProductData[recipe.inputProductId];
            int have = currentTown.Warehouse[recipe.inputProductId];
            inputIconImg.gameObject.SetActive(true);
            inputIconImg.sprite = inProd.icons[0];
            inputLabelText.text = $"{inProd.productName}\nIn Stock: <color={(have > 0 ? "#8CF096" : "#FF7A66")}>{have}</color>";
        }
        else
        {
            inputIconImg.gameObject.SetActive(false);
            inputLabelText.text = "No Raw Material\nRequired";
        }

        // Output visuals
        int previewAmount = state.worker != null
            ? currentTown.GetBuildingOutputAmount(recipe, state.worker, out bool isExpert)
            : recipe.baseOutput;
        bool expertBonus = state.worker != null && previewAmount > recipe.baseOutput;

        if (recipe.outputProductId >= 0 && recipe.outputProductId < gameMgr.ProductData.Length)
        {
            ProductData outProd = gameMgr.ProductData[recipe.outputProductId];
            outputIconImg.gameObject.SetActive(true);
            outputIconImg.sprite = outProd.icons[0];
            string bonusTxt = expertBonus ? " <color=#FFE066>(★x2)</color>" : "";
            outputLabelText.text = $"+{previewAmount} {outProd.productName}/turn{bonusTxt}";
        }
        else
        {
            outputIconImg.gameObject.SetActive(false);
            string meterName = recipe.outputProductId == 17 ? $"Crosses (Total: {currentTown.CrossNum})"
                : recipe.outputProductId == 18 ? $"Liberty Bells (Total: {currentTown.BellNum})"
                : $"Hammers (Total: {currentTown.HammerNum})";
            string bonusTxt = expertBonus ? " <color=#FFE066>(★x2)</color>" : "";
            outputLabelText.text = $"+{previewAmount} {meterName}{bonusTxt}";
        }

        // Worker section & buttons
        string requiredJob = gameMgr.GetRequiredJobNameForBuilding(currentBuildingName);

        if (state.worker != null)
        {
            workerIconImg.gameObject.SetActive(true);
            workerIconImg.sprite = state.worker.UnitSprite.sprite;
            workerStatusText.text = expertBonus
                ? $"Worker: <color=#FFE066>{state.worker.UnitName} (★ x2 Job Match!)</color>"
                : $"Worker: <color=#FFE066>{state.worker.UnitName}</color>  •  x2 Job: {requiredJob}";

            assignBtnText.text = "Remove Worker";
            assignBtn.GetComponent<Image>().color = new Color(0.48f, 0.22f, 0.18f, 1f);
            assignBtn.interactable = true;

            bool hasEnoughInput = recipe.inputProductId < 0 || currentTown.Warehouse[recipe.inputProductId] > 0;
            if (state.producedThisTurn)
            {
                craftBtnText.text = "Produced This Turn";
                craftBtn.interactable = false;
            }
            else if (!hasEnoughInput)
            {
                craftBtnText.text = $"Need {gameMgr.ProductData[recipe.inputProductId].productName}";
                craftBtn.interactable = false;
            }
            else
            {
                craftBtnText.text = $"Craft Now (+{previewAmount})";
                craftBtn.interactable = true;
            }
        }
        else
        {
            workerIconImg.gameObject.SetActive(false);
            workerStatusText.text = $"Idle Colonists: <color=#FFE066>{idleCount}</color>  •  x2 Job: <color=#FFE066>{requiredJob}</color>";

            assignBtnText.text = idleCount > 0 ? "Assign Idle Colonist" : "No Idle Colonist";
            assignBtn.GetComponent<Image>().color = idleCount > 0
                ? new Color(0.24f, 0.45f, 0.24f, 1f)
                : new Color(0.25f, 0.25f, 0.25f, 0.8f);
            assignBtn.interactable = idleCount > 0;

            craftBtnText.text = "Assign Worker First";
            craftBtn.interactable = false;
        }
    }

    private void OnAssignOrRemoveClicked()
    {
        if (currentTown == null) return;

        TownBuildingState state = currentTown.GetOrCreateBuildingState(currentBuildingName);
        if (state.worker != null)
        {
            currentTown.UnassignWorkerFromBuilding(currentBuildingName);
            feedbackText.color = new Color(0.95f, 0.85f, 0.55f, 1f);
            feedbackText.text = "Worker returned outside town.";
        }
        else
        {
            LandUnit idle = FindIdleColonist(currentTown);
            if (idle != null)
            {
                currentTown.AssignWorkerToBuilding(currentBuildingName, idle);
                feedbackText.color = new Color(0.55f, 0.96f, 0.58f, 1f);
                feedbackText.text = $"Assigned {idle.UnitName} to {currentBuildingName}!";
            }
        }

        UIManager.instance.RefreshTownUnitsAndBuildings();
        RefreshContent();
    }

    private void OnCraftNowClicked()
    {
        if (currentTown == null) return;

        int produced = currentTown.ProduceBuildingBatch(currentBuildingName);
        if (produced > 0)
        {
            UIManager.instance.SetupStockSlots(currentTown.CurHex);
            UIManager.instance.SetupTownBuildings(currentTown);
            feedbackText.color = new Color(0.55f, 0.96f, 0.58f, 1f);
            feedbackText.text = $"Produced +{produced} successfully!";
        }
        else
        {
            feedbackText.color = new Color(1f, 0.50f, 0.40f, 1f);
            feedbackText.text = "Not enough raw materials in warehouse.";
        }

        RefreshContent();
    }

    private static int CountIdleColonists(Town town)
    {
        if (town == null || town.CurHex == null) return 0;
        int count = 0;
        foreach (Unit u in town.CurHex.UnitsInHex)
        {
            if (u.UnitType == UnitType.Land && u.UnitStatus == UnitStatus.None && u.Faction == town.Faction)
                count++;
        }
        return count;
    }

    private static LandUnit FindIdleColonist(Town town)
    {
        if (town == null || town.CurHex == null) return null;
        foreach (Unit u in town.CurHex.UnitsInHex)
        {
            if (u.UnitType == UnitType.Land && u.UnitStatus == UnitStatus.None && u.Faction == town.Faction)
                return u as LandUnit;
        }
        return null;
    }

    private static string GetFriendlyDescription(string bName)
    {
        switch (bName)
        {
            case "Rum Distiller": return "Refines raw Sugar into high-value Rum for colonial & European trade.";
            case "Tobacconist": return "Cures raw Tobacco into Cigars worth double in the European market.";
            case "Weaver": return "Spins raw Cotton into Cloth for profitable export.";
            case "Fur Trader": return "Tailors raw Furs into warm Coats prized in Europe.";
            case "Blacksmith": return "Forges Iron Ores into Tools needed for clearing land & settlements.";
            case "Armory": return "Converts Tools into Muskets to arm your colonial soldiers.";
            case "Stable": return "Breeds Horses using colony Food for scouts and cavalry.";
            case "Carpenters Shop": return "Crafts Lumber into Trade Goods and builds town Hammers.";
            case "Church": return "Generates Crosses to attract immigrants from Europe.";
            case "Townhall": return "Generates Liberty Bells to grow colonial self-governance.";
            case "Printing Press": return "Publishes colonial pamphlets to boost Liberty Bell production.";
            case "Custom House": return "Supports colonial trade and European export operations.";
            case "Warehouse": return "Safely stores harvested raw resources and manufactured goods.";
            case "Schoolhouse": return "Allows experienced colonists to train specialists in your colony.";
            case "Stockade": return "Fortifies the settlement perimeter against hostile raids.";
            case "Dock": return "Provides coastal harbor access for ships and fishing crews.";
            default: return "Colonial town building.";
        }
    }

    private static GameObject CreateChild(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return go;
    }

    private Button CreateStyledButton(string name, Transform parent, string label, Color bgColor, float w, float h, out TMP_Text txtOut)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        LayoutElement le = obj.AddComponent<LayoutElement>();
        le.preferredWidth = w;
        le.preferredHeight = h;

        Image img = obj.AddComponent<Image>();
        img.color = bgColor;
        Button btn = obj.AddComponent<Button>();

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(obj.transform, false);
        RectTransform tRt = txtObj.AddComponent<RectTransform>();
        tRt.anchorMin = Vector2.zero;
        tRt.anchorMax = Vector2.one;
        tRt.offsetMin = Vector2.zero;
        tRt.offsetMax = Vector2.zero;

        txtOut = txtObj.AddComponent<TextMeshProUGUI>();
        txtOut.font = uiFont;
        txtOut.fontSize = 18f;
        txtOut.fontStyle = FontStyles.Bold;
        txtOut.alignment = TextAlignmentOptions.Center;
        txtOut.color = Color.white;
        txtOut.text = label;

        return btn;
    }
}

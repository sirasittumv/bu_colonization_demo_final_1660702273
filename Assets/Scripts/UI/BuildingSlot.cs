using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuildingSlot : MonoBehaviour, IDropHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private TMP_Text nameText;

    private Town town;
    private string buildingName;
    private TownBuildingRecipe recipe;
    private bool hasRecipe;

    private Image buildingImage;
    private GameObject activeBadgeRoot;
    private TMP_Text activeBadgeText;
    private Image workerPreviewImage;

    private UIManager uiMgr;
    private GameManager gameMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
        gameMgr = GameManager.instance;
        buildingImage = GetComponent<Image>();

        if (nameText == null)
            nameText = GetComponentInChildren<TMP_Text>(true);
    }

    public void Init(Town targetTown, string bName)
    {
        if (uiMgr == null) uiMgr = UIManager.instance;
        if (gameMgr == null) gameMgr = GameManager.instance;
        if (buildingImage == null) buildingImage = GetComponent<Image>();

        town = targetTown;
        buildingName = string.IsNullOrEmpty(bName) ? gameObject.name : bName;
        hasRecipe = Town.TryGetBuildingRecipe(buildingName, out recipe);

        if (nameText == null)
            nameText = GetComponentInChildren<TMP_Text>(true);

        EnsureOverlayUI();
        RefreshUI();
    }

    private void EnsureOverlayUI()
    {
        // Clean up any legacy cluttered status text if present.
        Transform oldStatus = transform.Find("BuildingStatusText");
        if (oldStatus != null)
            Destroy(oldStatus.gameObject);

        if (workerPreviewImage == null)
        {
            Transform existing = transform.Find("WorkerPreview");
            if (existing != null)
            {
                workerPreviewImage = existing.GetComponent<Image>();
            }
            else
            {
                GameObject iconObj = new GameObject("WorkerPreview");
                iconObj.transform.SetParent(transform, false);
                RectTransform rt = iconObj.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-18f, -18f);
                rt.sizeDelta = new Vector2(36f, 36f);

                workerPreviewImage = iconObj.AddComponent<Image>();
                workerPreviewImage.preserveAspect = true;
                workerPreviewImage.raycastTarget = false;
                workerPreviewImage.gameObject.SetActive(false);
            }
        }

        if (activeBadgeRoot == null)
        {
            Transform existingBadge = transform.Find("ActiveBadge");
            if (existingBadge != null)
            {
                activeBadgeRoot = existingBadge.gameObject;
                activeBadgeText = existingBadge.GetComponentInChildren<TMP_Text>(true);
            }
            else
            {
                activeBadgeRoot = new GameObject("ActiveBadge");
                activeBadgeRoot.transform.SetParent(transform, false);
                RectTransform rt = activeBadgeRoot.AddComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(4f, -4f);
                rt.sizeDelta = new Vector2(64f, 22f);

                Image pillBg = activeBadgeRoot.AddComponent<Image>();
                pillBg.color = new Color(0.06f, 0.05f, 0.04f, 0.88f);
                pillBg.raycastTarget = false;

                GameObject txtObj = new GameObject("Text");
                txtObj.transform.SetParent(activeBadgeRoot.transform, false);
                RectTransform tRt = txtObj.AddComponent<RectTransform>();
                tRt.anchorMin = Vector2.zero;
                tRt.anchorMax = Vector2.one;
                tRt.offsetMin = Vector2.zero;
                tRt.offsetMax = Vector2.zero;

                activeBadgeText = txtObj.AddComponent<TextMeshProUGUI>();
                if (nameText != null)
                    activeBadgeText.font = nameText.font;
                activeBadgeText.fontSize = 13f;
                activeBadgeText.fontStyle = FontStyles.Bold;
                activeBadgeText.alignment = TextAlignmentOptions.Center;
                activeBadgeText.raycastTarget = false;

                activeBadgeRoot.SetActive(false);
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buildingImage != null)
            buildingImage.color = new Color(1.15f, 1.12f, 1.02f, 1f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (buildingImage != null)
            buildingImage.color = Color.white;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (town == null || !hasRecipe || !recipe.canAssignWorker)
            return;

        if (eventData.pointerDrag == null)
            return;

        UnitDrag unitDrag = eventData.pointerDrag.GetComponent<UnitDrag>();
        if (unitDrag == null || unitDrag.LandUnit == null)
            return;

        TownBuildingState state = town.GetOrCreateBuildingState(buildingName);
        if (state.worker != null && state.worker != unitDrag.LandUnit)
            town.UnassignWorkerFromBuilding(buildingName);

        unitDrag.QuitOldTerrainSlot();
        unitDrag.QuitOldBuildingSlot();
        unitDrag.WorkAtNewBuildingSlot(this);

        town.AssignWorkerToBuilding(buildingName, unitDrag.LandUnit);
        uiMgr.RefreshTownUnitsAndBuildings();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (town == null)
            return;

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (hasRecipe && recipe.canAssignWorker)
            {
                TownBuildingState state = town.GetOrCreateBuildingState(buildingName);
                if (state.worker != null)
                {
                    town.UnassignWorkerFromBuilding(buildingName);
                    uiMgr.RefreshTownUnitsAndBuildings();
                }
            }
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (uiMgr != null && uiMgr.TownPanel != null)
            {
                BuildingInspectorPopup popup = BuildingInspectorPopup.GetOrCreate(uiMgr.TownPanel.transform);
                popup.Show(town, buildingName, buildingImage != null ? buildingImage.sprite : null);
            }
        }
    }

    public void RefreshUI()
    {
        if (town == null)
            return;

        if (!hasRecipe || !recipe.canAssignWorker)
        {
            if (workerPreviewImage != null)
                workerPreviewImage.gameObject.SetActive(false);
            if (activeBadgeRoot != null)
                activeBadgeRoot.SetActive(false);
            return;
        }

        TownBuildingState state = town.GetOrCreateBuildingState(buildingName);

        if (state.worker != null)
        {
            if (workerPreviewImage != null)
            {
                workerPreviewImage.sprite = state.worker.UnitSprite.sprite;
                workerPreviewImage.gameObject.SetActive(true);
            }

            if (activeBadgeRoot != null && activeBadgeText != null)
            {
                int amount = town.GetBuildingOutputAmount(recipe, state.worker, out bool isExpert);
                activeBadgeRoot.SetActive(true);
                activeBadgeText.color = isExpert
                    ? new Color(1f, 0.88f, 0.30f, 1f)
                    : new Color(0.55f, 0.98f, 0.58f, 1f);
                activeBadgeText.text = state.producedThisTurn
                    ? "✓ Done"
                    : (isExpert ? $"★+{amount}/t" : $"+{amount}/t");
            }
        }
        else
        {
            // Keep unoccupied building icons completely clean (click to inspect/assign).
            if (workerPreviewImage != null)
                workerPreviewImage.gameObject.SetActive(false);
            if (activeBadgeRoot != null)
                activeBadgeRoot.SetActive(false);
        }
    }
}

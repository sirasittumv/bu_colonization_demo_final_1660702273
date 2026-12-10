using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[System.Serializable]
public struct TownBuildingRecipe
{
    public string buildingName;
    public int inputProductId;  // -1 if no raw input consumed
    public int outputProductId; // 0..15 warehouse item, 16=Hammers, 17=Crosses, 18=Bells, -1=passive
    public int baseOutput;
    public string summary;
    public bool canAssignWorker;
}

[System.Serializable]
public class TownBuildingState
{
    public string buildingName;
    public LandUnit worker;
    public bool producedThisTurn;
}

public class Town : MonoBehaviour, IPointerClickHandler
{
    [SerializeField]
    protected Faction faction;
    public Faction Faction { get { return faction; } }

    [SerializeField]
    protected int visualRange;
    public int VisualRange { get { return visualRange; } }

    [SerializeField]
    private Vector2 curPos;
    public Vector2 CurPos { get { return curPos; } set { curPos = value; } }

    [SerializeField]
    protected Hex curHex;
    public Hex CurHex { get { return curHex; } set { curHex = value; } }

    [Header("Town")]
    [SerializeField]
    protected SpriteRenderer townSprite;
    public SpriteRenderer TownSprite { get { return townSprite; } }

    [Header("Border")]
    [SerializeField]
    protected SpriteRenderer borderSprite;

    [Header("Flag")]
    [SerializeField]
    protected SpriteRenderer flagSprite;

    [SerializeField]
    private int[] warehouse = new int[16];
    public int[] Warehouse { get { return warehouse; } set { warehouse = value; } }

    [SerializeField]
    private int[] totalYieldThisTurn = new int[16]; //no. of all resource production this turn
    public int[] TotalYieldThisTurn { get { return totalYieldThisTurn; } set { totalYieldThisTurn = value; } }

    [SerializeField]
    private int crossNum; //no. of crosses produced in this turn
    public int CrossNum { get { return crossNum; } set { crossNum = value; } }

    [SerializeField]
    private int bellNum; //no. of bells produced in this turn
    public int BellNum { get { return bellNum; } set { bellNum = value; } }

    [SerializeField]
    private int hammerNum; //no. of hammers produced
    public int HammerNum { get { return hammerNum; } set { hammerNum = value; } }

    [SerializeField]
    private List<TownBuildingState> buildingStates = new List<TownBuildingState>();
    public List<TownBuildingState> BuildingStates { get { return buildingStates; } }

    private static readonly Dictionary<string, TownBuildingRecipe> RecipeTable =
        new Dictionary<string, TownBuildingRecipe>
        {
            { "Rum Distiller", new TownBuildingRecipe { buildingName = "Rum Distiller", inputProductId = 1, outputProductId = 9, baseOutput = 3, summary = "Sugar -> Rum", canAssignWorker = true } },
            { "Tobacconist", new TownBuildingRecipe { buildingName = "Tobacconist", inputProductId = 2, outputProductId = 10, baseOutput = 3, summary = "Tobacco -> Cigar", canAssignWorker = true } },
            { "Weaver", new TownBuildingRecipe { buildingName = "Weaver", inputProductId = 3, outputProductId = 11, baseOutput = 3, summary = "Cotton -> Cloth", canAssignWorker = true } },
            { "Fur Trader", new TownBuildingRecipe { buildingName = "Fur Trader", inputProductId = 4, outputProductId = 12, baseOutput = 3, summary = "Furs -> Coat", canAssignWorker = true } },
            { "Blacksmith", new TownBuildingRecipe { buildingName = "Blacksmith", inputProductId = 6, outputProductId = 14, baseOutput = 3, summary = "Iron -> Tools", canAssignWorker = true } },
            { "Armory", new TownBuildingRecipe { buildingName = "Armory", inputProductId = 14, outputProductId = 15, baseOutput = 3, summary = "Tools -> Muskets", canAssignWorker = true } },
            { "Stable", new TownBuildingRecipe { buildingName = "Stable", inputProductId = 0, outputProductId = 8, baseOutput = 2, summary = "Food -> Horse", canAssignWorker = true } },
            { "Carpenters Shop", new TownBuildingRecipe { buildingName = "Carpenters Shop", inputProductId = 5, outputProductId = 13, baseOutput = 3, summary = "Lumber -> Goods", canAssignWorker = true } },
            { "Church", new TownBuildingRecipe { buildingName = "Church", inputProductId = -1, outputProductId = 17, baseOutput = 3, summary = "+Crosses", canAssignWorker = true } },
            { "Townhall", new TownBuildingRecipe { buildingName = "Townhall", inputProductId = -1, outputProductId = 18, baseOutput = 3, summary = "+Liberty Bells", canAssignWorker = true } },
            { "Printing Press", new TownBuildingRecipe { buildingName = "Printing Press", inputProductId = -1, outputProductId = 18, baseOutput = 2, summary = "+Bells Boost", canAssignWorker = true } },
            { "Custom House", new TownBuildingRecipe { buildingName = "Custom House", inputProductId = -1, outputProductId = -1, baseOutput = 0, summary = "Trade Export", canAssignWorker = false } },
            { "Warehouse", new TownBuildingRecipe { buildingName = "Warehouse", inputProductId = -1, outputProductId = -1, baseOutput = 0, summary = "Goods Storage", canAssignWorker = false } },
            { "Schoolhouse", new TownBuildingRecipe { buildingName = "Schoolhouse", inputProductId = -1, outputProductId = -1, baseOutput = 0, summary = "Colonist Study", canAssignWorker = false } },
            { "Stockade", new TownBuildingRecipe { buildingName = "Stockade", inputProductId = -1, outputProductId = -1, baseOutput = 0, summary = "Town Defense", canAssignWorker = false } },
            { "Dock", new TownBuildingRecipe { buildingName = "Dock", inputProductId = -1, outputProductId = -1, baseOutput = 0, summary = "Harbor Access", canAssignWorker = false } }
        };

    [SerializeField]
    protected GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TownInit(GameManager gameMgr, Faction fact)
    {
        gameManager = gameMgr;
        faction = fact;
        flagSprite.sprite = fact.FlagIcon;
        townSprite.sprite = fact.TownIcon;
    }

    public void AccumulateToWarehouse()
    {
        for (int i = 0; i < 16; i++)
        {
            warehouse[i] += totalYieldThisTurn[i];
        }

        ProcessAllBuildings(resetTurnFlags: true);
    }

    public static bool TryGetBuildingRecipe(string buildingName, out TownBuildingRecipe recipe)
    {
        if (string.IsNullOrEmpty(buildingName))
        {
            recipe = default;
            return false;
        }

        return RecipeTable.TryGetValue(buildingName, out recipe);
    }

    public TownBuildingState GetOrCreateBuildingState(string buildingName)
    {
        for (int i = 0; i < buildingStates.Count; i++)
        {
            if (buildingStates[i].buildingName == buildingName)
                return buildingStates[i];
        }

        TownBuildingState created = new TownBuildingState
        {
            buildingName = buildingName,
            worker = null,
            producedThisTurn = false
        };
        buildingStates.Add(created);
        return created;
    }

    public void AssignWorkerToBuilding(string buildingName, LandUnit worker)
    {
        if (worker == null)
            return;

        // Remove worker from any previous building in this town.
        for (int i = 0; i < buildingStates.Count; i++)
        {
            if (buildingStates[i].worker == worker)
                buildingStates[i].worker = null;
        }

        TownBuildingState state = GetOrCreateBuildingState(buildingName);
        state.worker = worker;
        worker.UnitStatus = UnitStatus.WorkInTown;
    }

    public void UnassignWorkerFromBuilding(string buildingName)
    {
        TownBuildingState state = GetOrCreateBuildingState(buildingName);
        if (state.worker != null)
        {
            state.worker.UnitStatus = UnitStatus.None;
            state.worker = null;
        }
    }

    public int GetBuildingOutputAmount(TownBuildingRecipe recipe, LandUnit worker, out bool isExpertDoubled)
    {
        isExpertDoubled = false;
        if (!recipe.canAssignWorker || worker == null)
            return 0;

        isExpertDoubled = gameManager != null
            && gameManager.IsJobMatchingBuildingTask(worker, recipe.buildingName);

        return isExpertDoubled ? recipe.baseOutput * 2 : recipe.baseOutput;
    }

    /// <summary>
    /// Runs a single production cycle for a building if it has a worker, hasn't produced this turn,
    /// and has sufficient raw input in the town warehouse.
    /// </summary>
    public int ProduceBuildingBatch(string buildingName)
    {
        if (!TryGetBuildingRecipe(buildingName, out TownBuildingRecipe recipe) || !recipe.canAssignWorker)
            return 0;

        TownBuildingState state = GetOrCreateBuildingState(buildingName);
        if (state.worker == null || state.producedThisTurn)
            return 0;

        int amount = GetBuildingOutputAmount(recipe, state.worker, out _);
        if (amount <= 0)
            return 0;

        if (recipe.inputProductId >= 0)
        {
            int available = warehouse[recipe.inputProductId];
            if (available <= 0)
                return 0;

            amount = Mathf.Min(amount, available);
            warehouse[recipe.inputProductId] -= amount;
        }

        if (recipe.outputProductId >= 0 && recipe.outputProductId < warehouse.Length)
        {
            warehouse[recipe.outputProductId] += amount;
            if (recipe.buildingName == "Carpenters Shop")
                hammerNum += amount;
        }
        else if (recipe.outputProductId == 16)
        {
            hammerNum += amount;
        }
        else if (recipe.outputProductId == 17)
        {
            crossNum += amount;
        }
        else if (recipe.outputProductId == 18)
        {
            bellNum += amount;
        }

        state.producedThisTurn = true;
        SoundManager.PlayCraft();
        return amount;
    }

    private void ProcessAllBuildings(bool resetTurnFlags)
    {
        for (int i = 0; i < buildingStates.Count; i++)
        {
            TownBuildingState state = buildingStates[i];
            if (state.worker != null && !state.producedThisTurn)
                ProduceBuildingBatch(state.buildingName);

            if (resetTurnFlags)
                state.producedThisTurn = false;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Debug.Log("Mouse Click");
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (faction == gameManager.PlayerFaction)
                gameManager.SetupCurrentTown(this);
        }

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (gameManager.CurUnit == null || gameManager.CurUnit.CurHex == null)
                return;

            //Debug.Log($"To Move Hex:{curHex.X}, {curHex.Y}");
            if (gameManager.CheckIfHexIsAdjacent(gameManager.CurUnit.CurHex, curHex))
            {
                if (faction == gameManager.PlayerFaction)//same side unit
                {
                    //Debug.Log("True");
                    gameManager.CurUnit.PrepareMoveToHex(curHex);
                }
                else//diff side unit
                {
                    //Debug.Log($"{gameMgr.CurUnit} Attacks {townName}");
                }
            }
        }
    }
}

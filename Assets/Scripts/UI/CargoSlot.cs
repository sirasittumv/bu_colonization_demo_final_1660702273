using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class CargoSlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private NavalUnit ship;

    [SerializeField]
    private int holdId;

    [SerializeField]
    private CargoDrag cargoDrag;
    public CargoDrag CargoDrag { get { return cargoDrag; } set { cargoDrag = value; } }

    [SerializeField]
    private UIManager uiMgr;

    [SerializeField]
    private GameManager gameMgr;

    [SerializeField]
    private EuropeManager EUMgr;

    void Awake()
    {
        uiMgr = UIManager.instance;
        gameMgr = GameManager.instance;
        EUMgr = EuropeManager.instance;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SlotInit(NavalUnit ship, int holdId)
    {
        this.ship = ship;
        this.holdId = holdId;
    }

    public void OnDrop(PointerEventData eventData)
    {
        //Debug.Log($"Drop on Slot:{holdId}");

        if (ship.CargoList.Count > holdId)//there's something in this hold
        {
            if (ship.CargoList[holdId].Quantity >= 100)
                return;
        }
        GameObject obj = eventData.pointerDrag;
        StockDrag stockDrag = obj.GetComponent<StockDrag>();

        if (stockDrag == null)
            return;

        /*cargoDrag.IconParent = transform;
        cargoObj.transform.position = transform.position;*/

        if (uiMgr.InEurope)
        {
            int askPrice = EUMgr.EuropeStocks[stockDrag.Cargo.ProductID].AskPrice;
            int totalCost = stockDrag.Cargo.Quantity * askPrice;

            if (gameMgr.PlayerFaction.Money < totalCost)
            {
                // Prevent negative gold purchases in Europe market.
                return;
            }
        }

        int cargoLeft = ship.AddCargo(holdId, stockDrag.Cargo);
        int boughtQty = stockDrag.Cargo.Quantity - cargoLeft;

        if (uiMgr.InEurope)
        {
            uiMgr.UpdateCargoSlots(ship, uiMgr.CargoSlotsEurope);
            //Buy from market
            if (boughtQty > 0)
            {
                gameMgr.PlayerFaction.Money -=
                    boughtQty * EUMgr.EuropeStocks[stockDrag.Cargo.ProductID].AskPrice;

                uiMgr.UpdateMoneyEuropeText();
                EUMgr.UpdateEuropePrice(stockDrag.Cargo.ProductID);
                uiMgr.SetupStockSlotsEurope();
                SoundManager.PlayGoldTrade();
            }
        }
        else
            uiMgr.UpdateCargoSlots(ship, uiMgr.CargoSlots);

        stockDrag.Cargo.Quantity = cargoLeft;
    }
}

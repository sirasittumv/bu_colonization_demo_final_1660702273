using System.Collections;
using UnityEngine;

public class AIManager : MonoBehaviour
{
    public static AIManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void AutoMoveToHex(Unit unit)
    {
        unit.ShowHideSprite(true);

        if (unit.DestinationHex != null)
            unit.CheckMoveToDestination();
        else if (unit.Faction.AtPeaceWithPlayer == false)
        {
            Unit playerUnit = TryToFindPlayerUnit(unit);

            if (playerUnit != null)
                unit.AttackUnit(playerUnit.CurHex, playerUnit);
            else
                RandomMoveOneHex(unit);
        }
        else
            RandomMoveOneHex(unit);
    }

    private IEnumerator EnemyUnitMoves()
    {
        Faction[] allFactions = GameManager.instance.Factions;
        int totalAiFactions = 0;
        foreach (Faction f in allFactions)
        {
            if (f != GameManager.instance.PlayerFaction)
                totalAiFactions++;
        }

        int processedFactions = 0;

        foreach (Faction faction in allFactions)
        {
            GameManager.instance.ResetAllUnits(faction);

            if (faction == GameManager.instance.PlayerFaction)
                continue;

            DialogManager.instance.UpdateAiMoveProgress(faction.Nation.ToString(), processedFactions, totalAiFactions);

            for (int i = 0; i < faction.Units.Count; i++)
            {
                Unit aiUnit = faction.Units[i];
                if (aiUnit == null || aiUnit.UnitStatus == UnitStatus.OnBoard)
                    continue;

                GameManager.instance.SelectAiUnit(aiUnit);

                if (aiUnit.Visible)
                    CameraController.instance.MoveCamera(aiUnit.CurPos);

                AutoMoveToHex(aiUnit);

                // Only pause briefly for units visible to the player; hidden AI units move immediately.
                if (aiUnit.Visible)
                    yield return new WaitForSeconds(0.05f);
            }

            processedFactions++;
            DialogManager.instance.UpdateAiMoveProgress(faction.Nation.ToString(), processedFactions, totalAiFactions);

            // Yield one frame per faction so the progress bar animates smoothly.
            yield return null;
        }

        GameManager.instance.GameTurn++;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GameManager.instance.StartNewTurn();
    }

    public void StartAITurn()
    {
        StartCoroutine(EnemyUnitMoves());
    }

    public void RandomMoveOneHex(Unit unit)
    {
        Hex anyHex = null;

        int n = Random.Range(0, 6);

        //Move
        anyHex = HexCalculator.FindHexByDir(unit.CurHex, (HexDirection)n, GameManager.instance.AllHexes);

        if (anyHex == null)
            return;

        Unit otherUnit = HexCalculator.CheckIfThisHexHasOtherFactionUnit(anyHex, unit.Faction);

        if (otherUnit == null) //No other faction's unit in that hex
        {
            AIUnitPrepareToMove(unit, anyHex);
        }
        else if (otherUnit.Faction == GameManager.instance.PlayerFaction)//that other unit is player
        {
            if (unit.Faction.AtPeaceWithPlayer)
                AIUnitStayOnHex(unit);
            else
                unit.AttackUnit(anyHex, otherUnit);
        }
        else //other AI faction's unit in that hex
        {
            unit.AttackUnit(anyHex, otherUnit);//attack other AI
        }
    }

    private void AIUnitPrepareToMove(Unit unit, Hex targetHex)
    {
        switch (unit.UnitType)
        {
            case UnitType.Land:
                LandUnit landUnit = (LandUnit)unit;
                landUnit.PrepareMoveToHex(targetHex);
                break;
            case UnitType.Naval:
                NavalUnit navalUnit = (NavalUnit)unit;
                navalUnit.PrepareMoveToHex(targetHex);
                break;
        }
    }

    private void AIUnitStayOnHex(Unit unit)
    {
        switch (unit.UnitType)
        {
            case UnitType.Land:
                LandUnit landUnit = (LandUnit)unit;
                landUnit.StayOnHex(landUnit.CurHex);
                break;
            case UnitType.Naval:
                NavalUnit navalUnit = (NavalUnit)unit;
                navalUnit.StayOnHex(navalUnit.CurHex);
                break;
        }
    }

    private Unit TryToFindPlayerUnit(Unit unit)
    {
        Unit otherUnit = HexCalculator.CheckIfThisHexHasOtherFactionUnit(unit.CurHex, unit.Faction);

        if (otherUnit == null)
            return null;

        if (otherUnit.Faction == GameManager.instance.PlayerFaction)
            return otherUnit;
        else
            return null;
    }
}

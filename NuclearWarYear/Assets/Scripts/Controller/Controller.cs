using Assets.Scripts.Model;
using Assets.Scripts.Model.param;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller
{
    private MainModel _mainModel;

    public Controller(MainModel MainModel)
    {
        _mainModel = MainModel;
    }

    public void LiderTargetPlayer(int FlagId)
    {
        _mainModel.SetLiderTargetPlayer(FlagId);
    }
    public void Defence(CountryLider country, GlobalParam.TypeEvent nameEvent)
    {
        _mainModel.SetDefencePlayer(country, nameEvent);
    }
    public void Credit(CountryLider country, Incident cardAction)
    {
        _mainModel.SetCreditPlayer(country, cardAction);
    }
    public void Hacker(CountryLider country, Incident cardAction)
    {
        _mainModel.SetHackerPlayer(country, cardAction);
    }
    public void Building(CountryLider country)
    {
        _mainModel.SetBuildingPlayer(country);

    }

    public void Propaganda(CountryLider country)
    {
        _mainModel.SetPropagandPlayer(country);
    }

    public void SelectCityEnemyTargetPlayer(int? CityId, int FlagId)
    {
        _mainModel.SelectCityEnemyTargetPlayer(CityId, FlagId);
    }

    public void ResetSelectCityEnemyTargetPlayer()
    {
        _mainModel.ResetSelectCityEnemyTargetPlayer();
    }


    public void ChangeCurrentPlayer()
    {
        _mainModel.ChangeCurrentPlayer();
    }
  
    public void SetMissle(CountryLider country, GlobalParam.TypeEvent nameEvent)
    {
        
        _mainModel.SetMisslePlayer(country, nameEvent);
        return;
    }
    public void SetBomber(CountryLider FlagId, GlobalParam.TypeEvent nameEvent)
    {
        _mainModel.SetBomberPlayer(FlagId, nameEvent);
        return;
    }
    public void TurnAi()
    {
        _mainModel.TurnAi();
    }
    public TurnFinally TurnFinality()
    {
        return _mainModel.TurnFinality();
    }

    public Incident TurnSatisfyOneLider(CountryLider lider, Incident CommandIncident)
    {
        return _mainModel.SatisfyOneLiderTurn(lider, CommandIncident);
    }
    public void ReleasePopulationEvent(Incident CommandIncident)
    {
        _mainModel.ReleasePopulationEvent(CommandIncident);
    }
    public void RefreshPreparedTurnPlayer()
    {
        _mainModel.RefreshPreparedTurnPlayer();
    }
    public void ChangeEnergyCard(int cost)
    {
        _mainModel._preparedTurnPlayer.ChangeEnergyCard(cost);
    }
    public void RefundEnergyCard(Incident card)
    {
        _mainModel.RefundEnergyCard(card);
    }
}

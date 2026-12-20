using Assets.Scripts.Model;
using Assets.Scripts.Model.AiTurn;
using Assets.Scripts.Model.param;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Assets.Scripts.Model.param.GlobalParam;

public class CommandLider
{

    private List<Incident> _MissleList;

    public TargetCityModel _TargetCity { private set; get; }

    private IWeapon _AttackMissle;
    private IWeapon _AttackBomber;
    public Incident IncidentCommand { private set; get; }
    public CountryLider LiderFiend { get; private set; }
    public List<string> _reportProducedWeaponList { get; private set; }
    List<GlobalParam.TypeEvent> VisibleList;
    public CountryLider Lider { get; private set; }
    private int _year;
    // Имя карты из руки, разыгранной этой командой. Может отличаться от имени команды:
    // защитные карты Grain/Metal/Peace механически выполняются как Defence,
    // но расходоваться должна именно разыгранная карта.
    private GlobalParam.TypeEvent? _playedCardName;
    public CommandLider(
        //GlobalParam.TypeEvent nameCommand,
        Incident incidentCommand,
        CountryLider liderFiend,
        int Year,
        TargetCityModel TargetCity,
        CountryLider Lider,
        Incident secondIncident = null
        )
    {
        this._MissleList = new List<Incident>();
        //this.IncidentCommand = new DictionaryEssence().BuildIncident(nameCommand, Year);
        this.IncidentCommand = incidentCommand;

        this.IncidentCommand.SetSecondIncident(secondIncident);

        this.VisibleList = new List<GlobalParam.TypeEvent>();
        this.LiderFiend = liderFiend;
        _TargetCity = TargetCity;
        this.Lider = Lider;
        _year = Year;
        if (secondIncident != null)
        {
            Debug.Log("0603   SelectLiderScene   нельзя выбра  лидер "  + Lider.Name+" = "+ secondIncident.Name);
            if (secondIncident.Name== GlobalParam.TypeEvent.Drone)
            {
                this.IncidentCommand.SetMessage("От массовых атак дронами население {0} уменьшилось на ");
            }
        }
    }
    public bool GetNameExecute(GlobalParam.TypeEvent Name)
    {
        if (this.IncidentCommand?.Name == Name)
        {
            return true;
        }
        if (this.VisibleList.Contains(Name))
        {
            return true;
        }

        return false;
    }


    public void SetVisibleEventList(GlobalParam.TypeEvent Key, bool Value)
    {
        this.VisibleList.Add(Key);
    }

    public void SetVisibleMissle(bool visibleMissle)
    {
        this.VisibleList.Add(GlobalParam.TypeEvent.Missle);
    }
    public bool GetVisibleMissle()
    {
        return new GroupWeapon().GroupWeaponPresence(GlobalParam.GroupMissleList ,IncidentCommand);
    }
    public void SetVisibleBomber(bool visibleBomber)
    {
        this.VisibleList.Add(GlobalParam.TypeEvent.Bomber);
        this.VisibleList.Add(GlobalParam.TypeEvent.Airport);
    }

    public bool GetVisibleBomber()
    {
        return new GroupWeapon().GroupWeaponPresence(GlobalParam.GroupBomberList, IncidentCommand);
    }
    public void SetVisibleAttackBomber(bool visibleAttackBomber)
    {
        this.VisibleList.Add(GlobalParam.TypeEvent.AttackBomber);
        this.VisibleList.Add(GlobalParam.TypeEvent.AttackAirport);
    }
    public bool GetVisibleAttackBomber()
    {
        return this.IncidentCommand?.Name == GlobalParam.TypeEvent.AttackBomber;
    }
    public bool GetVisibleAttackRocket()
    {
        return this.IncidentCommand?.Name == GlobalParam.TypeEvent.AttackMissle;
    }
    public void SetNameCommand(GlobalParam.TypeEvent nameCommand)
    {
        this.IncidentCommand = new DictionaryEssence().BuildIncident(nameCommand, _year);
    }
    public GlobalParam.TypeEvent GetNameCommand()
    {
        return IncidentCommand.Name;
    }

    /// <summary>
    /// Имя карты, которая должна быть израсходована из руки лидера за эту команду.
    /// По умолчанию совпадает с именем команды. Для защитных карт (Grain/Metal/Peace),
    /// которые выполняются как Defence, здесь хранится именно разыгранная карта.
    /// </summary>
    public GlobalParam.TypeEvent GetPlayedCardName()
    {
        return _playedCardName ?? IncidentCommand.Name;
    }
    public void SetPlayedCardName(GlobalParam.TypeEvent name)
    {
        _playedCardName = name;
    }

    public bool GetDefence()
    {

        return new GroupWeapon().GroupWeaponPresence(GlobalParam.GroupDefenceList, this.IncidentCommand);
    }

    public void SetAttackBomber(IWeapon AttackBomber)
    {
        _AttackBomber = AttackBomber;
    }


    public List<Incident> GetMissle()
    {
        return this._MissleList;
    }
    public void AddMissle(List<Incident> MissleList)
    {
        this._MissleList = MissleList;
    }
    public void AddReportProducedWeaponList(List<string> ReportProducedWeaponList)
    {
        _reportProducedWeaponList = ReportProducedWeaponList;

    }

    public void SetTargetLider(CountryLider nameLiderFiend)
    {

        this.LiderFiend = nameLiderFiend;
    }

    public void SetAttackMissle(IWeapon AttackMissle)
    {
        this._AttackMissle = AttackMissle;
    }
}

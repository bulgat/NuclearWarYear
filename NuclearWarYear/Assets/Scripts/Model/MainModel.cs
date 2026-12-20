using Assets.Scripts;
using Assets.Scripts.Model;
using Assets.Scripts.Model.AiTurn;
using Assets.Scripts.Model.createCommand;
using Assets.Scripts.Model.param;
using Assets.Scripts.Model.paramTable;
using Assets.Scripts.View;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using UnityEngine;
using static Assets.Scripts.Model.param.GlobalParam;

public class MainModel
{

	public List<CountryLider> CountryLiderList;
	public List<GameObject> CountryLiderPropagandaBuildingList;
	public List<CityModel> TownList;
	private List<CountryLider> FlagIdPlayerList { get; set; }
	public bool EndGame;
	private int CityIncrementId;
	private CountryLider CurrenPlayer { set; get; }
	public GameParam _gameParam = new GameParam(1);
	public PreparedTurnPlayer _preparedTurnPlayer;
	public List<CommandLider> MainStackCommandLiderList { private set; get; }

	public MainModel(List<GameObject> countryLiderPropagandaBuildingList) {
		InitModel(countryLiderPropagandaBuildingList);
		MainStackCommandLiderList = new List<CommandLider>();
		_preparedTurnPlayer = new PreparedTurnPlayer(CurrenPlayer.EnergyCard);

	}

	private void InitModel(List<GameObject> countryLiderPropagandaBuildingList) {

		BindCity bindCity = new BindCity();
		this.TownList = bindCity.GetBindCity(this);

		this.CountryLiderPropagandaBuildingList = countryLiderPropagandaBuildingList;

		this.CountryLiderList = new BindLider().GetBindLider(
			this.TownList,
			_gameParam.CountYear,
			CountryLiderPropagandaBuildingList,
			GlobalParam.SelectLiderIdList);


		this.FlagIdPlayerList = new List<CountryLider>();
		foreach (var item in this.CountryLiderList)
		{
			if (item.Player)
			{
				this.FlagIdPlayerList.Add(item);

			}
		}
		this.CurrenPlayer = this.FlagIdPlayerList[0];

		LiderCountryHelper.Init(this.CountryLiderList);

		foreach (var Lider in this.CountryLiderList)
		{
			Lider._RelationFeind.InitRelationContry(this.CountryLiderList);

		}
	}
	public bool EveryonePlayerWent()
	{
		foreach (CountryLider lider in this.CountryLiderList)
		{

			if (this.FlagIdPlayerList.Contains(lider))
			{

				if (lider.MoveMade == false)
				{
					return false;
				}

			}
		}

		return true;
	}

	public CountryLider GetCurrenPlayer()
	{
		return this.CurrenPlayer;

	}
	public CountryLider GetLiderOne(int FlagId)
	{
		return new LiderHelperOne().GetLiderOne(this.CountryLiderList, FlagId);

	}
	public void ChangeCurrentPlayer()
	{
		if (this.FlagIdPlayerList.Count > 1)
		{
			var index = this.FlagIdPlayerList.FindIndex(a => a == this.CurrenPlayer);
			index++;
			if (index >= this.FlagIdPlayerList.Count)
			{
				this.CurrenPlayer = this.FlagIdPlayerList[0];
				return;
			}
			this.CurrenPlayer = this.FlagIdPlayerList[index];


		}


	}
	public CountryLider GetCurrentPlayer()
	{
		return this.CurrenPlayer;

	}
	public int GetIncrementCityId()
	{
		return this.CityIncrementId++;
	}
	public void ResetDoneMoveAll()
	{
		foreach (var item in this.CountryLiderList)
		{
			item.DoneMoveMade(false);
		}
	}

	public List<CityModel> GetAllTownList() {
		return this.TownList.Where(a => a.GetPopulation() > 0).ToList();
	}
	public List<CountryLider> GetCountryLiderList() {
		return this.CountryLiderList;
	}
	public List<CountryLider> GetFiendCountryLiderList()
	{
		return this.CountryLiderList.Where(a => a.FlagId != this.GetCurrentPlayer().FlagId).ToList();
	}

	private int GetFutureYear()
	{
		return _gameParam.CountYear + 1;

    }

	/// <summary>
	/// Единая точка создания команды лидера. Устраняет дублирование между
	/// пропагандой, строительством, защитой и разыгрыванием карты-инцидента:
	/// все они разрешают лидера и города одинаково и создают <see cref="CommandLider"/>
	/// с разными именем команды и обработкой.
	/// </summary>
	private CommandLider SetPlayerCommand(CountryLider country, TypeEvent nameEvent, GlobalParam.TypeEvent commandType)
	{
        Debug.Log("179   com Lid DEAD ROCK  GetDefence  typ  = " + nameEvent+" = "+ commandType);
        CountryLider countryLider = new LiderHelperOne().GetLiderOne(CountryLiderList, country.FlagId);

		CityModel enemyTownCity = this.GetAllTownList().Where(a => a.FlagId != country.FlagId).FirstOrDefault();
		CityModel myCity = this.GetAllTownList().Where(a => a.FlagId == country.FlagId).FirstOrDefault();

		bool isIncidentFlow = commandType == GlobalParam.TypeEvent.None;

		// Пропаганда/строительство/защита целятся во враждебного лидера лидера-инициатора,
		// а разыгрываемая карта-инцидент — в лидера города-цели.
		CountryLider fiendLider = isIncidentFlow
			? new LiderHelperOne().GetLiderOne(CountryLiderList, enemyTownCity.FlagId)
			: countryLider.FiendLider;

		// Имя события команды: для потока разыгранной карты-инцидента (commandType == None)
		// берём имя самой карты (nameEvent), а для остальных команд — их тип. Раньше сюда
		// всегда передавался commandType, из-за чего для ракет/бомбардировщиков приходил
		// GlobalParam.TypeEvent.None и BuildIncident падал с NullReferenceException.
		GlobalParam.TypeEvent commandEventName = isIncidentFlow ? nameEvent : commandType;

		CommandLider commandLider = new CommandLider(
		          //commandEventName,
                  new DictionaryEssence().BuildIncident(commandEventName, GetFutureYear()),
                  countryLider._RelationFeind.GetHighlyHatredLiderRandom(),
			GetFutureYear(),
			new TargetCityModel(enemyTownCity, myCity, fiendLider),
			countryLider);

		// Разыгранная защитная карта (Grain/Metal/Peace/HeavyDefence) должна быть израсходована,
		// хотя команда механически выполняется как Defence.
		if (commandType == GlobalParam.TypeEvent.Defence)
		{
			commandLider.SetPlayedCardName(nameEvent);
		}

		if (commandType == GlobalParam.TypeEvent.Credit)
		{
			ApplyCreditCommand(commandLider);
		}
		else if (commandType == GlobalParam.TypeEvent.Hacker)
		{
			ApplyHackerCommand(commandLider);
		}
		else if (isIncidentFlow)
		{
			ApplyIncidentCommand(commandLider, countryLider);
		}
		else
		{
			ApplyActionCommand(commandLider, countryLider, commandType);
		}
        Debug.Log("0602    L   ");
        return commandLider;
	}

	/// <summary>
	/// Поток обработки нейтральных команд (пропаганда/строительство/защита):
	/// разыгрывает случайное событие-«фортуну» и формирует список команд через
	/// <see cref="ActionCommandHelper"/>, после чего списывает стоимость карты.
	/// </summary>
	private void ApplyActionCommand(CommandLider commandLider, CountryLider countryLider, GlobalParam.TypeEvent commandType)
	{
		ResetActionCheckVictory();

		// Строительство — нейтральная команда: фортуна не показывает враждебного лидера,
		// а действие выполняется от имени самого лидера.
		bool fortuneShowFiend = commandType != GlobalParam.TypeEvent.Build
			&& countryLider.FlagId != GetCurrenPlayer().FlagId;
		int actionFlagId = commandType == GlobalParam.TypeEvent.Build
			? countryLider.FlagId
			: GetCurrenPlayer().FlagId;

		CommandLider commandLiderFortune = new CreateFortune().FortuneEvent(
			fortuneShowFiend, countryLider, _gameParam.CountYear);

		MainStackCommandLiderList.AddRange(new ActionCommandHelper().CreateAction(
			CountryLiderList,
			TownList,
			actionFlagId,
			commandLider,
			this.GetCurrenPlayer(),
			GetFutureYear(),
			countryLider.FiendLider,
			commandLiderFortune));

		_preparedTurnPlayer.ChangeEnergyCard(commandLider.IncidentCommand.Cost);
	}

	/// <summary>
	/// Поток обработки разыгранной карты-инцидента: ставит команду в стек,
	/// помечает карту разыгранной и формирует автоматическую команду лидера.
	/// </summary>
	private void ApplyIncidentCommand(CommandLider commandLider, CountryLider countryLider)
	{
		MainStackCommandLiderList.Add(commandLider);
		countryLider.SetCommandRealise(commandLider.IncidentCommand);

		ResetActionCheckVictory();

		new CreateCommandLider().GetCommandOneLiderList(
			countryLider,
			CountryLiderList,
			TownList,
			this.GetCurrenPlayer(),
			GetFutureYear(),
			this);
	}

	// Количество карт, которые команда-кредит выдаёт лидеру.
	private const int CreditCardCount = 2;

	// Пул карт, из которого кредит выбирает случайные карточки.
	private static readonly TypeEvent[] CreditCardPool =
	{
		TypeEvent.Missle, TypeEvent.HeavyMissle, TypeEvent.SuperMissle, TypeEvent.MegaMissle,
		TypeEvent.Bomber, TypeEvent.HeavyBomber, TypeEvent.Defence, TypeEvent.HeavyDefence,
	};

	/// <summary>
	/// Поток обработки команды-кредита: кладёт команду в стек на будущий год,
	/// приложив к ней случайные карты. На следующем ходу они будут выданы лидеру
	/// (обрабатывается при розыгрыше события).
	/// </summary>
	private void ApplyCreditCommand(CommandLider commandLider)
	{
		commandLider.AddMissle(CreateRandomCreditCards(CreditCardCount));
		MainStackCommandLiderList.Add(commandLider);
	}

	/// <summary>
	/// Поток обработки карты-команды Hacker: кладёт команду в стек на будущий год.
	/// На следующем ходу <see cref="MenuScript.TurnOneLider"/> исполнит её и
	/// автоматически откроет модальное окно с информацией о противнике.
	/// </summary>
	private void ApplyHackerCommand(CommandLider commandLider)
	{
        
        MainStackCommandLiderList.Add(commandLider);
	}

	/// <summary>
	/// Возвращает список из <paramref name="count"/> случайных карт-оружий.
	/// </summary>
	private static List<Incident> CreateRandomCreditCards(int count)
	{
		List<Incident> cards = new List<Incident>(count);
		for (int i = 0; i < count; i++)
		{
			TypeEvent card = CreditCardPool[UnityEngine.Random.Range(0, CreditCardPool.Length)];
			cards.Add(new DictionaryEssence().GetIncident(card));
		}
		return cards;
	}

	public void SetPropagandPlayer(CountryLider country)
	{
		SetPlayerCommand(country, default, GlobalParam.TypeEvent.Propaganda);
	}

	public void SetBuildingPlayer(CountryLider countryLider)
	{
		SetPlayerCommand(countryLider, default, GlobalParam.TypeEvent.Build);
	}

	public void SetDefencePlayer(CountryLider country, TypeEvent nameEvent)
	{
		SetPlayerCommand(country, nameEvent, GlobalParam.TypeEvent.Defence);
	}

	public void SetCreditPlayer(CountryLider country, Incident cardAction)
	{
		// Кредит создаёт команду на будущий ход, которая выдаст лидеру две случайные карты.
		SetPlayerCommand(country, cardAction.GetName(), GlobalParam.TypeEvent.Credit);
	}
    public void SetHackerPlayer(CountryLider country, Incident cardAction)
    {
        
        
        // Карта Hacker создаёт команду на будущий ход. Команда не меняет население:
        // на следующем ходу MenuScript.TurnOneLider исполнит её и автоматически
        // откроет модальное окно с информацией о противнике (ButtonResourceMethod).
        SetPlayerCommand(country, cardAction.GetName(), GlobalParam.TypeEvent.Hacker);
    }

    public CommandLider SetCommandIncident(CountryLider country, TypeEvent nameEvent)
	{
		return SetPlayerCommand(country, nameEvent, GlobalParam.TypeEvent.None);
    }

	public void SetMisslePlayer(CountryLider country, TypeEvent nameEvent) {
        
        
        CommandLider commandLider = SetCommandIncident(country, nameEvent);
        _preparedTurnPlayer.ChangeEnergyCard(commandLider.IncidentCommand.Cost);
    }
	
	public void SetBomberPlayer(CountryLider country, TypeEvent nameEvent) {
	       Debug.Log("0609 Состояние переклю  : "+ nameEvent);
	       CommandLider commandLider = SetCommandIncident(country, nameEvent);
	       _preparedTurnPlayer.ChangeEnergyCard(commandLider.IncidentCommand.Cost);
	   }

	/// <summary>
	/// Возвращает игроку энергию, списанную за карту при её выборе.
	/// Используется, когда игрок повторным кликом отменяет выбор карты.
	/// Учёт и трата энергии ведутся только здесь, в модели (MainModel).
	/// </summary>
	public void RefundEnergyCard(Incident card)
	{
		if (card == null)
		{
			return;
		}
		_preparedTurnPlayer.ChangeEnergyCard(-card.Cost);
	}

	public void SetLiderTargetPlayer(int FlagId) {
		CountryLider liderPlayer = new LiderHelperOne().GetLiderOne(this.CountryLiderList, this.GetCurrenPlayer().FlagId);
		liderPlayer.FlagIdAttack = FlagId;
	}

	public Incident SatisfyOneLiderTurn(CountryLider country, Incident CommandIncident)
	{
        return new MainSetTurnLider().SatisfyEventOneLiderTurn(country, CountryLiderList,
			TownList, CommandIncident, _gameParam.CountYear, this);
	}
	public CommandLider GetCommandLider(int CountYear, CountryLider lider)
	{

		return this.MainStackCommandLiderList.FirstOrDefault(a => a.IncidentCommand.Year == CountYear && a.Lider.FlagId == lider.FlagId);
	}
    public List<int> GetYearLiderCount()
	{
		return this.MainStackCommandLiderList.GroupBy(a => a.IncidentCommand.Year).Select(a=>a.FirstOrDefault().IncidentCommand.Year).ToList();

    }


    public List<CommandLider> GetCommandLiderList(int CountYear, CountryLider FlagId)
	{
		return this.MainStackCommandLiderList.Where(a => a.IncidentCommand.Year == CountYear && a.Lider.FlagId == FlagId.FlagId).ToList();
	}

	private CityModel GetGuaranteeEnemyCity(int? CityId, int FlagId)
	{
		CityModel enemyTownCity = this.GetAllTownList().FirstOrDefault(a => a.GetId() == CityId);
		if (enemyTownCity == null)
		{
			enemyTownCity = this.GetAllTownList().FirstOrDefault(a => a.FlagId != FlagId);
		}
		return enemyTownCity;
	}

	public void SelectCityEnemyTargetPlayer(int? CityId, int FlagId) {

		CityModel selectCityTarget = null;
		CountryLider countryLider = new LiderHelperOne().GetLiderOne(this.CountryLiderList, FlagId);


		CityModel enemyTownCity = GetGuaranteeEnemyCity(CityId, FlagId);
		CityModel myCity = this.GetAllTownList().FirstOrDefault(a => a.FlagId == FlagId);


		CountryLider enemyliderPlayer = new LiderHelperOne().GetLiderOne(this.CountryLiderList, enemyTownCity.FlagId);

		selectCityTarget = enemyTownCity;


		this.MainStackCommandLiderList.AddRange(new List<CommandLider>() {
			new CommandLider(
				//GlobalParam.TypeEvent.Propaganda,
            new DictionaryEssence().BuildIncident(GlobalParam.TypeEvent.Propaganda, _gameParam.CountYear),
            countryLider._RelationFeind.GetHighlyHatredLiderRandom(),
            _gameParam.CountYear,
			new TargetCityModel(enemyTownCity,myCity, enemyliderPlayer),
            countryLider) });

		CommandLider command0 = GetCommandLider(
            _gameParam.CountYear,
			countryLider);

		countryLider.SetTargetCity(new TargetCityModel(enemyTownCity, myCity, enemyliderPlayer));



		if (this.GetCurrenPlayer().FlagId != selectCityTarget.FlagId) {

		} else {
			// auto Set attack

			CountryLider fiendLider1 = new BuildingCentralHelper().GetFiendLider(CountryLiderList, this.GetCurrenPlayer().FlagId);
			CityModel targetCityPlayer = new TargetHelper().GetRandomCity(TownList, countryLider, this.GetCurrenPlayer().FlagId, false);

			new TargetHelper().SetTargetBuilding(
			   CountryLiderList, fiendLider1, true, myCity, targetCityPlayer);

			countryLider.SetTargetCity(new TargetCityModel(targetCityPlayer, myCity, fiendLider1));
		}


	}
	public void ResetSelectCityEnemyTargetPlayer() {
		CountryLider liderPlayer = new LiderHelperOne().GetLiderOne(this.CountryLiderList, this.GetCurrenPlayer().FlagId);
		liderPlayer.ResetTargetCity();

	}
	public void ResetActionCheckVictory() {


		CheckVictory checkVictory = new CheckVictory(CountryLiderList, this.TownList);
		EndGame = checkVictory.GetEndGame();

	}
	public void ReleasePopulationEvent(Incident CommandIncident)
	{
		new DamagePopulationHelper().SetDamagePopulation(CommandIncident.PopulationEvent.MyCity, CommandIncident.PopulationEvent.MyPopulation);
		new DamagePopulationHelper().SetDamagePopulation(CommandIncident.PopulationEvent.FiendCity, CommandIncident.PopulationEvent.FiendPopulation);
	}

	public List<IWeapon> GetPlayerCardList()
	{
        List<IWeapon> missleList = GetEternalWeapon();
        missleList.AddRange(GetCurrentWeapon());
		return missleList;
    }

    public List<IWeapon> GetEternalWeapon()
	{

		List<IWeapon> missleList = new List<IWeapon>();
		missleList.Add(new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Build));
		missleList.Add(new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Propaganda));
		return missleList;
	}
	public List<Incident> GetCurrentWeapon()
	{

		return this.GetLiderOne(this.CurrenPlayer.FlagId).GetAllWeapon();
	}
	public void TurnAi()
	{
		RefreshPreparedTurnPlayer();
        _gameParam.IncrementYear();
		ResetActionCheckVictory();


        new AICreateCommand().EstimationCreateCommandAiAll(
			CountryLiderList,
		   GetAllTownList(),
		   GetCurrenPlayer(),
           _gameParam.CountYear,
		   this);

		//AddRain Event
		new CreateFalloutRain(this,CountryLiderList);

        //economic
        foreach (CountryLider lider in CountryLiderList)
		{

            foreach (CommandLider commandLider in GetCommandLiderList(_gameParam.CountYear, lider))
            {
     lider.RemoveWeapon(commandLider.GetPlayedCardName());
            }
			lider.TurnRefresh();
        }

        this.CurrenPlayer.DoneMoveMade(true);

	}
	public void RefreshPreparedTurnPlayer()
	{
        
        _preparedTurnPlayer = new PreparedTurnPlayer(this.CurrenPlayer.EnergyCard);

	}
	public bool VisibleCardLaunchWeapon()
	{
        CommandLider commandLider = GetCommandLider(_gameParam.CountYear, GetCurrenPlayer());
		if (commandLider != null)
		{
			return (commandLider.GetVisibleMissle() == true || commandLider.GetVisibleBomber() == true)==false;

        }
		return true;
    }

	public TurnFinally TurnFinality(){
        TurnFinally turnFinally = new TurnFinally();
        StringBuilder printMessage = new StringBuilder();

        CountryLider liderPlayerOne = new LiderHelperOne().GetLiderOne(this.CountryLiderList, GetCurrenPlayer().FlagId);
		CommandLider commandLider = GetCommandLider(_gameParam.CountYear, liderPlayerOne);

        if (commandLider != null)
        {

            if (commandLider.GetVisibleMissle())
            {

                var cityTarget = liderPlayerOne.TargetCitySelectPlayer;
                if (cityTarget == null)
                {
                    printMessage.Append("\n Ready. Not target for missle. Select Target!");
                }
                else
                {
                    printMessage.Append("\n Ready. Select target for missle");
                }
				turnFinally.TypeAttack = 1;
				turnFinally.Attack = true;
				turnFinally.Missle = true;
                turnFinally.OldIncident = commandLider.IncidentCommand;
            }
 
            if (commandLider.GetVisibleBomber())
            {
                var cityTarget = liderPlayerOne.TargetCitySelectPlayer;
                if (cityTarget == null)
                {

                    printMessage.Append("\n not target. Select Target!");
                }
                else
                {

                    printMessage.Append("\n select target bomber");
                }

				turnFinally.TypeAttack = 0;
                turnFinally.Attack = true;
                turnFinally.Missle = false;
                turnFinally.OldIncident = commandLider.IncidentCommand;
            }
        }
        turnFinally.Message = printMessage.ToString();

        if (turnFinally.Attack)
        {
            new CreateAttackMissle().SetAttackMisslePlayer(this,GetCurrenPlayer(), turnFinally);
        }


        return turnFinally;
	}

	public List<string> GetAllMessageTurn(bool debug=false)
	{

  


        var textList = new List<string>();
		foreach (var year in GetYearLiderCount())
		{

            var text = "";
			foreach (CountryLider lider in this.CountryLiderList)
			{

				foreach (CommandLider commandLider in GetCommandLiderList(year, lider))
				{
					text += "\n" + commandLider.IncidentCommand.FullMessage(lider);
				}

			}
			textList.Add(text);
		}
        

        return textList;
    }
}

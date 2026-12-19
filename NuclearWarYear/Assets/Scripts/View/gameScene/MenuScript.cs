using Assets.Scripts.Model;
using Assets.Scripts.Model.AiTurn;
using Assets.Scripts.Model.param;
using Assets.Scripts.Model.paramTable;
using Assets.Scripts.Model.weapon;
using Assets.Scripts.View;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;
using TMPro;
public class MenuScript : MonoBehaviour
{
    public Text TurnYear;
    public TextMeshProUGUI EnergyCard;
    [SerializeField, FormerlySerializedAs("CardWeapon")]
    public GameObject Card;
    [SerializeField, Tooltip("список портретов лидеров")]
    public List<Sprite> LiderPortraitList;
    [TextArea(1, 3)]
    public string weaponHelp = "список карточек оружия";
    [SerializeField,Tooltip("список карточек оружия")]
    public List<Sprite> IconCardList;
    //[Space(10)]
    public List<GameObject> UICardTownList;

    public GameObject tempMessage;
    public GameObject panelMain;
    public GameObject CanvasTacticRealPrefabs;
    public GameObject CanTacticReal;
    public GameObject CanResPlayerPrefabs;
    public GameObject NewPaperPrefabs;
    public GameObject BlockBackgroundPrefabs;
    public Image CanvasResourcePlayerImageLider;
    public Image CanvasResourceFlagImageLider;
    public Text CanvasResourcePlayerTextLider;
    public GameObject CanvasReportPrefabs;
    public List<GameObject> MapNationFlagList;
    public Text CanvasResourcePlayerPopulation;

    public GameObject NuclearMap;
    private Vector3 _targetNuclearMap;

    public GameObject Canvas;
    public GameObject CircleReady;

    public GameObject TownCard;

    public Button ButtonResource;
    public Button TurnButton;
    public Button LiderButton_1;
    public Button LiderButton_2;
    public Button LiderButton_3;
    public Button LiderButton_4;
    public Button LiderButton_5;
    public Button NewPaperButton;

    [SerializeField, Tooltip("список флагов")]
    public List<Sprite> FlagImageList;
    public List<Sprite> IconCircleReadyList;

    public List<GameObject> CountryLiderPropagandaBuildingList;

    public List<Sprite> TownSpriteList;

    float waitTime = 4.0f;
    float waitTurnTime = 3.0f;
    float _animationTime = 2.0f;
    bool _visiblePanel = true;

    private List<GameObject> TownViewList;

    [SerializeField]
    List<CountryLider> CountryLiderList;

    public Controller _controller;
    MainModel _mainModel;
    private int flagIdPlayer;
    public Text TextTypeWriter;

    float NuclearMapLeftX = 2.5f;

    float NuclearMapTopY = -1.2f;

    private List<GameObject> CardButtonList;
    // Карты, уже разыгранные активным игроком в текущем ходу. Каждая физическая
    // карта оружия (уникальный объект Incident) может быть разыграна лишь один раз,
    // поэтому две одинаковые карты в руке остаются независимыми и обе доступны.
    private readonly List<Incident> _playedCardList = new List<Incident>();
    public GameObject[] CountryList;
    public GameObject[] CountryLineList;
    public FixedJoystick Joystick;
    GameObject blockBackground;
    void Awake()
    {
        this.CountryLiderList = null;

        _mainModel = new MainModel(CountryLiderPropagandaBuildingList);
        this.flagIdPlayer = _mainModel.GetCurrentPlayer().FlagId;
        this.CountryLiderList = _mainModel.GetCountryLiderList();

    }

    void Start()
    {
        _controller = new Controller(_mainModel);

        _targetNuclearMap = new Vector3(0, 0, 0);

        ButtonResource.onClick.AddListener(() => ButtonResourceMethod(_mainModel.GetCurrenFlagPlayer()));

        TurnButton.onClick.AddListener(() => TurnButtonMethod(TurnButton));

        LiderButton_1.onClick.AddListener(() => LiderButton_1_Method(LiderButton_1));
        LiderButton_2.onClick.AddListener(() => LiderButton_2_Method(LiderButton_2));
        LiderButton_3.onClick.AddListener(() => LiderButton_3_Method(LiderButton_3));
        LiderButton_4.onClick.AddListener(() => LiderButton_4_Method(LiderButton_4));
        LiderButton_5.onClick.AddListener(() => LiderButton_5_Method(LiderButton_5));

        NewPaperButton.onClick.AddListener(() => ButtonNewPaper());

        _controller.SelectCityEnemyTargetPlayer(null, _mainModel.GetCurrenFlagPlayer().FlagId);
        _controller.TurnAi();
   
        SelectCountryOne();

        SetImageLiderButton();
        ChangeImageLider();

        VisibleMarkerPlayer();

        CircleImageReadyParam(0, false,null);

        GlueTownListView();

        RefreshViewCard();

        ResetCountryOutline();

        CreateTownInfoList();
        tempMessage.SetActive(false);
        _controller.RefreshPreparedTurnPlayer();
        RefreshInfoPlayer();
    }
    void CreateTownInfoList()
    {
        this.UICardTownList = new List<GameObject>();
        foreach (var town in this.TownViewList)
        {
            GameObject CardTown = Instantiate(TownCard, new Vector2(100, 100), Quaternion.identity);
            TownCardInfo townCardInfo = CardTown.GetComponent<TownCardInfo>();
            CityView townCity = town.GetComponent<CityView>();
            townCardInfo.SetParam(this.FlagImageList, townCity);

            this.UICardTownList.Add(CardTown);

        }
    }

    void RefreshViewCard(Incident selectIncident = null)
    {
        if (this.CardButtonList == null)
        {
            this.CardButtonList = new List<GameObject>();
        }
        foreach (var item in this.CardButtonList)
        {
            Destroy(item);
        }
        this.CardButtonList.Clear();
        //CardWeapon

        //List<IWeapon> missleList = _mainModel.GetPlayerCardList();

        float sizeWidth = (Screen.width/3) / _mainModel.GetPlayerCardList().Count;

        
        if (_mainModel.VisibleCardLaunchWeapon())
        {
            int count = 0;
            foreach (Incident incident in _mainModel.GetPlayerCardList())
            {
                
                GameObject CardWing = Instantiate(Card, new Vector2(10 + (count * sizeWidth), Screen.height / UIparam.CardCoefHeight), Quaternion.identity);
                CardWing.transform.SetParent(panelMain.transform);
                CardWing.transform.localScale = UIparam.CardScale;
                ViewCardWeapon viewCardWeapon = CardWing.GetComponent<ViewCardWeapon>();

                viewCardWeapon.SetParam(IconCardList, incident);
                viewCardWeapon.SetPlayed(_playedCardList.Contains(incident));
                viewCardWeapon.SetCallback(ClickCardPlayer);
                viewCardWeapon.SetRefreshViewCallback(RefreshViewCard);
                this.CardButtonList.Add(CardWing);
                count++;
            }

            // Раскладываем все разыгранные в этом ходу карты в центр стола со сдвигом.
            LayoutPlayedCards();
        }
        Destroy(blockBackground);
    }

    /// <summary>
    /// Раскладывает все разыгранные в текущем ходу карты в центр стола со сдвигом,
    /// чтобы они лежали рядом, а не перекрывали друг друга.
    /// </summary>
    private void LayoutPlayedCards()
    {
        List<ViewCardWeapon> placedCards = new List<ViewCardWeapon>();

        foreach (Incident played in _playedCardList)
        {
            ViewCardWeapon match = FindUnplacedCard(placedCards, played);
            if (match != null)
            {
                placedCards.Add(match);
            }
        }

        float spacing = Screen.width * 0.16f;
        int total = placedCards.Count;
        for (int i = 0; i < total; i++)
        {
            // Центрируем группу карт относительно середины экрана.
            float offsetX = (i - (total - 1) / 2f) * spacing;
            placedCards[i].AnimateToCenter(offsetX);
        }
    }

    /// <summary>
    /// Находит карту на столе, соответствующую разыгранной: сначала по ссылке,
    /// затем (для вечных карт Build/Propaganda, которые пересоздаются) по имени и иконке.
    /// </summary>
    private ViewCardWeapon FindUnplacedCard(List<ViewCardWeapon> placedCards, Incident played)
    {
        ViewCardWeapon nameMatch = null;

        foreach (var card in this.CardButtonList)
        {
            ViewCardWeapon view = card.GetComponent<ViewCardWeapon>();
            if (view == null || placedCards.Contains(view))
            {
                continue;
            }
            if (view.IsSameIncident(played))
            {
                return view;
            }
            if (nameMatch == null && view.MatchesIncident(played))
            {
                nameMatch = view;
            }
        }

        return nameMatch;
    }
    void SetImageLiderButton()
    {
        List<CountryLider> fiendLider_ar = _mainModel.GetFiendCountryLiderList();

        ViewLiderButton viewLiderButton = LiderButton_1.GetComponent<ViewLiderButton>();
        viewLiderButton.Init(LiderPortraitList, FlagImageList, _mainModel,
            this.IconCircleReadyList, this.IconCardList, fiendLider_ar[0]);

        ViewLiderButton viewLiderButton_2 = LiderButton_2.GetComponent<ViewLiderButton>();
        viewLiderButton_2.Init(LiderPortraitList, FlagImageList, _mainModel,
            this.IconCircleReadyList, this.IconCardList, fiendLider_ar[1]);



        ViewLiderButton viewLiderButton_3 = LiderButton_3.GetComponent<ViewLiderButton>();
        viewLiderButton_3.Init(LiderPortraitList, FlagImageList, _mainModel,
        this.IconCircleReadyList, this.IconCardList, fiendLider_ar[2]);


        ViewLiderButton viewLiderButton_4 = LiderButton_4.GetComponent<ViewLiderButton>();
        viewLiderButton_4.Init(LiderPortraitList, FlagImageList, _mainModel,
            this.IconCircleReadyList, this.IconCardList, fiendLider_ar[3]);

        SetFlagNation();
    }
    void SetFlagNation()
    {
        List<CountryLider> fiendLider_ar = _mainModel.GetCountryLiderList();

    }
    private void ChangeImageLider()
    {

        ViewLiderButton viewLiderButton = LiderButton_1.GetComponent<ViewLiderButton>();
        viewLiderButton.ButtonLiderFrame(viewLiderButton.Lider);

        ViewLiderButton viewLiderButton_2 = LiderButton_2.GetComponent<ViewLiderButton>();
        viewLiderButton_2.ButtonLiderFrame(viewLiderButton_2.Lider);


        ViewLiderButton viewLiderButton_3 = LiderButton_3.GetComponent<ViewLiderButton>();
        viewLiderButton_3.ButtonLiderFrame(viewLiderButton_3.Lider);

        ViewLiderButton viewLiderButton_4 = LiderButton_4.GetComponent<ViewLiderButton>();
        viewLiderButton_4.ButtonLiderFrame(viewLiderButton_4.Lider);
    }

    private void GlueTownListView()
    {

        this.TownViewList = new List<GameObject>();

        List<CityModel> cityModelList = _mainModel.GetAllTownList();

            foreach (CityModel cityModel in cityModelList)
            {
                GameObject townView = GetTownCity(cityModel.GetId());
                CityView townCity = townView.GetComponent<CityView>();

                if (townCity.ViewId == cityModel.GetId())
                {
    
                    townCity.SetCityModelView(cityModel);
                    townCity.SetId(cityModel.GetId(), SelectCityTargetIdPlayer, TownSpriteList);

                    this.TownViewList.Add(townView);
                }
            }

    }
    GameObject GetTownCity(int cityId)
    {
        GameObject[] TownListView = GameObject.FindGameObjectsWithTag("Town");
        for (int i = 0; i < TownListView.Length; i++)
        {
            CityView townCity = TownListView[i].GetComponent<CityView>();
            if (townCity.ViewId == cityId)
            {
                return TownListView[i];
            }
        }
        return null;
    }


    private void SelectCityTargetIdPlayer(int CityId)
    {

        CityView selectCityTarget = ClearCityTargetMark(CityId, true);

        _controller.SelectCityEnemyTargetPlayer(CityId, _mainModel.GetCurrentPlayer().FlagId);

        // TargetSity
        if (_mainModel.GetCurrentPlayer().FlagId != selectCityTarget.FlagId)
        {
            selectCityTarget.SetTargetAim(true);
        }
        else
        {
            // auto Set attack

            selectCityTarget.SetTargetAim(false);

        }

    }
    private CityView ClearCityTargetMark(int CityId, bool Player)
    {

        CityView selectCityTarget = null;
        foreach (GameObject city in TownViewList)
        {
            if (city != null)
            {

                CityView townCity = city.GetComponent<CityView>();
                townCity.ClearTargetAim();

                if (townCity.GetId() == CityId)
                {
                    selectCityTarget = townCity;

                }
            }

        }
        if (Player)
        {
            
            //reset?
            _controller.ResetSelectCityEnemyTargetPlayer();
        }
        return selectCityTarget;
    }
    void MoveMapNuclear()
    {
        if (_visiblePanel==false)
        {
            NuclearMap.transform.position = new Vector3(0, 0, 0);
        }
    }

    void ButtonResourceMethod(CountryLider countryLider)
    {
        //_mainModel.GetCurrenFlagPlayer()
        Debug.Log("0610   SelectLiderS    "  );
        GameObject CanResPlayer = Instantiate(CanResPlayerPrefabs, new Vector2(100, 100), Quaternion.identity);
        CanResPlayer.transform.parent = panelMain.transform;
        ViewResourcуBase viewResourceMethod = CanResPlayer.GetComponent<ViewResourcуBase>();

        viewResourceMethod.SetResourceMethodTable(this, this.LiderPortraitList, this.FlagImageList, countryLider);
    }

    void RefreshPlayerView()
    {
        this.flagIdPlayer = this._mainModel.GetCurrentPlayer().FlagId;

        // Активный игрок сменился — начинаем его ход с полным запасом энергии
        // и пустым списком уже разыгранных карт.
        _controller.RefreshPreparedTurnPlayer();
        _playedCardList.Clear();

        SetImageLiderButton();
        ChangeImageLider();

        RefreshInfoPlayer();
    }
    void TacticReal(string EventMessage, int idImage, CountryLider lider)
    {


        if (this.CanTacticReal == null)
        {
            this.CanTacticReal = Instantiate(CanvasTacticRealPrefabs, new Vector2(100, 100), Quaternion.identity);
        }

        ViewTacticReal viewTacticReal = this.CanTacticReal.AddComponent<ViewTacticReal>();
        viewTacticReal.Init(this.FlagImageList, this.IconCardList, this.TownViewList, this.UICardTownList);
        viewTacticReal.CanvasTacticRealSetText(EventMessage, idImage, this.LiderPortraitList, 
            this._mainModel, lider);
    }

    void TurnButtonMethod(Button turnButton)
    {
        tempMessage.SetActive(false);
        turnButton.enabled = true;
        _controller.TurnAi();
        //Ходы игроков.

        if (this._mainModel.EveryonePlayerWent() == false)
        {
            //Переключится на другого игрока.

            _controller.ChangeCurrentPlayer();
            RefreshPlayerView();
            return;
        }

        _visiblePanel = false;
        MoveMapNuclear();

        TacticReal("Начало хода", GlobalParam.StartTurnIdImage, _mainModel.CountryLiderList.FirstOrDefault());

        
        // accept animation Central Building Propagation
        int indexLiderTime = 0;
        foreach (CountryLider lider in _mainModel.CountryLiderList)
        {
            foreach (CommandLider commandLider in this._mainModel.GetCommandLiderList(_mainModel._gameParam.CountYear, lider))
            {
                Debug.Log("0609  - FIEND Command  tDamagePo GetNameFiendLider  = " + commandLider.IncidentCommand);
                StartCoroutine(TurnOneLider(lider, indexLiderTime, commandLider.IncidentCommand));
                indexLiderTime++;
            }

        }
        // openWaitTime считаем по фактическому числу запущенных ходов (indexLiderTime), а не по
        // числу лидеров: у одного лидера может быть несколько команд (например, добавочная карта-фортуна
        // или авто-команда после ракеты/бомбардировщика). Иначе меню открывается раньше, чем
        // последние лидеры успевают отобразиться, и их «теряют».
        float openWaitTime = waitTime + this.waitTurnTime * indexLiderTime;

        StartCoroutine(
            OpenMenu(openWaitTime)
            );
        StartCoroutine(
            AnimationPlayerEndTurn(openWaitTime + _animationTime)
            );

        // reset view

        CircleImageReadyParam(0, false,null);

        
        blockBackground =  Instantiate(BlockBackgroundPrefabs, new Vector2(Canvas.transform.position.x, Canvas.transform.position.y), Quaternion.identity);
        blockBackground.transform.parent = Canvas.transform;
        RefreshInfoPlayer();
    }
    private void RefreshInfoPlayer()
    {
        EnergyCard.text = _mainModel._preparedTurnPlayer.GetEnergyCard().ToString();
    }
    private IEnumerator TurnOneLider(CountryLider lider, int indexLider, Incident incident)
    {
        yield return new WaitForSeconds(this.waitTime + (this.waitTurnTime * indexLider));

        // Карта Hacker создаёт команду, которая на следующем ходу автоматически
        // открывает модальное окно с информацией о противнике. Команда не меняет
        // население, поэтому обычный поток исполнения для неё пропускаем.
        if (incident != null && incident.GetName() == GlobalParam.TypeEvent.Hacker)
        {
            ButtonResourceMethod(_mainModel.GetCurrenFlagPlayer().FiendLider);
            yield break;
        }

        incident = _controller.TurnSatisfyOneLider(lider, incident);

        this.TacticReal(incident.FullMessage(lider), incident.IdImage,
            lider);

        BuildingCentral buildingCentral = lider.GetCentralBuildingPropogation().GetComponent<BuildingCentral>();
        buildingCentral.ViewStartStateObject(TownViewList, waitTime + (this.waitTurnTime * indexLider),
            lider, incident);

   
        if (incident.PopulationEvent.GreatTarget != null)
        {
            buildingCentral.SetTargetModel(new TargetModel(incident.PopulationEvent.MyCity), new TargetModel(incident.PopulationEvent.FiendCity));
        } else
        {

            buildingCentral.SetTargetModel(new TargetModel(incident.PopulationEvent.MyCity), new TargetModel(TargetManager(lider)));
        }


        StartCoroutine(AfterTurnOneLider(incident, lider));
    }
    private IEnumerator AfterTurnOneLider(Incident CommandIncident, CountryLider lider)
    {
        yield return new WaitForSeconds(this.waitTurnTime - 1.0f);
        
        _controller.ReleasePopulationEvent(CommandIncident);
        BuildingCentral buildingCentral = lider.GetCentralBuildingPropogation().GetComponent<BuildingCentral>();
        buildingCentral.ViewEndState();
        
        if (CommandIncident.PopulationEvent!=null)
        {
            if (CommandIncident.PopulationEvent.FiendCity != null)
            {
                if (CommandIncident.PopulationEvent.FiendPopulation > 0)
                {
                    if (CommandIncident.ExplodeNuclear)
                    {
                        GameObject cityViewObj = GetTownCity(CommandIncident.PopulationEvent.FiendCity.GetId());
                        CityView cityView = cityViewObj.GetComponent<CityView>();
                        cityView.SetVisibleExplode(true);
                        //defence
                        CountryLider enemyLider = new LiderHelperOne().GetLiderOne(CountryLiderList, CommandIncident.PopulationEvent.FiendCity.FlagId);
                        if (enemyLider != null)
                        {

                            foreach (var incident in enemyLider.ReleaseCommandList)
                            {
                                
                                if (new GroupWeapon().GroupWeaponPresence(GlobalParam.GroupDefenceList, incident))
                                {
                                    cityView.SetVisibleDefence(true);
                                }

                            }
                        }
                    }
                }
            }
        }

        //Дать анимацию ядерного взрыва.
    }
    private CityModel TargetManager(CountryLider lider)
    {
        CityModel cityTown = this._mainModel.GetCommandLider(_mainModel._gameParam.CountYear, lider)._TargetCity.TargetCity;

        if (cityTown != null)
        {
            GameObject viewTown = new ViewTown().GetTownViewWithId(TownViewList, cityTown);
            CityView city = viewTown.GetComponent<CityView>();

            GameObject targetCityObj = new CityGameObjHelper().GetCityCameObjectWithId(TownViewList, cityTown.GetId());

        }
        return cityTown;
    }

    void ClickCardPlayer(Incident cardAction)
    {
        int idImageEvent = cardAction.GetImageId();

        // Повторный клик по уже выбранной карте отменяет выбор: карта убирается
        // из списка разыгранных, возвращается из центра стола в руку, а энергия,
        // списанная за неё, возвращается игроку (учёт энергии — в модели MainModel).
        if (_playedCardList.Contains(cardAction))
        {
            _playedCardList.Remove(cardAction);
            _controller.RefundEnergyCard(cardAction);
            RefreshInfoPlayer();
            CanvasReportWindow("Выбор карты отменён", idImageEvent);
            return;
        }

        // Сбрасываем раскладку карт в руку перед розыгрышем новой карты.
        foreach (var item in this.CardButtonList)
        {
            item.transform.localScale = UIparam.CardScale;
            item.transform.position = new Vector2(item.transform.position.x, Screen.height / UIparam.CardCoefHeight);
        }

        // Игрок разыгрывает карты до тех пор, пока хватает запаса энергии.
        if (!HasEnoughEnergy(cardAction))
        {
            CanvasReportWindow("Недостаточно энергии для этой карты", idImageEvent);
            return;
        }

        CountryLider liderPlayer = new LiderHelperOne().GetLiderOne(this.CountryLiderList, _mainModel.GetCurrenFlagPlayer().FlagId);

        var missleBomberIncident = new DictionaryEssence().GetIncident(idImageEvent);
        if (new GroupWeapon().GroupWeaponPresence(GlobalParam.GroupMissleList, cardAction))
        {

            _controller.SetMissle(_mainModel.GetCurrenFlagPlayer(), missleBomberIncident.Name);
        }

        if (new GroupWeapon().GroupWeaponPresence(GlobalParam.GroupBomberList, cardAction))
        {

            _controller.SetBomber(_mainModel.GetCurrenFlagPlayer(), missleBomberIncident.Name);

        }
        if (new GroupWeapon().GroupWeaponPresence(GlobalParam.GroupDefenceList, cardAction))
        {
            
            _controller.Defence(_mainModel.GetCurrenFlagPlayer(), cardAction.GetName());

        }
        if (cardAction.GetName() == GlobalParam.TypeEvent.Propaganda)
        {


            if (_mainModel.GetCurrentPlayer().TargetCitySelectPlayer.TargetCity.GetId() == 0)
            {
                
                if (UIparam.HelpSelectTargetPropaganda == false)
                {
                    //_controller.Propaganda(_mainModel.GetCurrenFlagPlayer());
                    CanvasReportWindow("Выберете страну для действия пропаганды", idImageEvent);
                    UIparam.HelpSelectTargetPropaganda = true;
                    //return;
                }
            }
            _controller.Propaganda(_mainModel.GetCurrenFlagPlayer());

        }
        if (cardAction.GetName() == GlobalParam.TypeEvent.Build)
        {

            _controller.Building(_mainModel.GetCurrenFlagPlayer());

        }
        if (cardAction.GetName() == GlobalParam.TypeEvent.Credit)
        {
 
            Debug.Log("0601 Count  Town "+ cardAction.GetMessage() + " GetTarget  " + idImageEvent);
            CanvasReportWindow(cardAction.GetMessage(), idImageEvent);
            _controller.Credit(_mainModel.GetCurrenFlagPlayer(), cardAction);
        }
        if (cardAction.GetName() == GlobalParam.TypeEvent.Hacker)
        {

            Debug.Log("0601 Count  Town " + cardAction.GetMessage() + " GetTarget  " + idImageEvent);
            CanvasReportWindow(cardAction.GetMessage(), idImageEvent);
            _controller.Hacker(_mainModel.GetCurrenFlagPlayer(), cardAction);
        }
        // Карта разыграна — помечаем её использованной в этом ходу.
        _playedCardList.Add(cardAction);

        if (cardAction.Mortal)
        {
            CanvasReportWindow(String.Format(cardAction.PrepareMessage + " {0} ", (cardAction.Damage > 0 ? "\n Damage: " + cardAction.Damage + " килотонн" : "")), idImageEvent);
        } else
        {
            CanvasReportWindow(String.Format(cardAction.PrepareMessage), idImageEvent);
        }
        
        RefreshInfoPlayer();
    }

    /// <summary>
    /// Хватает ли текущему игроку запаса энергии на разыгрывание карты.
    /// </summary>
    private bool HasEnoughEnergy(Incident cardAction)
    {
        return _mainModel._preparedTurnPlayer.GetEnergyCard() >= cardAction.Cost;
    }

    void SelectCountryOne()
    {
        _targetNuclearMap = new Vector3(NuclearMapLeftX, NuclearMapTopY, 0);
    }
    void LiderButton_1_Method(Button buttonPressed)
    {
        ResetCountryOutline();
  
        _controller.LiderTargetPlayer(1);

        SelectCountryOne();

        ClearCityTargetMark(0, false);
        CountryLineList[4].SetActive(true);
    }
    void LiderButton_2_Method(Button buttonPressed)
    {
        ResetCountryOutline();

        _controller.LiderTargetPlayer(2);

        ClearCityTargetMark(0, false);
        CountryLineList[2].SetActive(true);
    }
    void LiderButton_3_Method(Button buttonPressed)
    {
        ResetCountryOutline();
   
        _controller.LiderTargetPlayer(3);

        ClearCityTargetMark(0, false);
        CountryLineList[3].SetActive(true);
    }
    void LiderButton_4_Method(Button buttonPressed)
    {
        ResetCountryOutline();
  
        _controller.LiderTargetPlayer(4);

        ClearCityTargetMark(0, false);
        CountryLineList[1].SetActive(true);
    }
    void LiderButton_5_Method(Button buttonPressed)
    {
        ResetCountryOutline();
        CountryLineList[0].SetActive(true);
    }
    void ButtonNewPaper()
    {
        
        GameObject CanResPlayer = Instantiate(NewPaperPrefabs, new Vector2(100, 100), Quaternion.identity);
        ViewNewPaperMethod viewResourceMethod = CanResPlayer.GetComponent<ViewNewPaperMethod>();
        viewResourceMethod.SetResourceMethodTable(this, this.LiderPortraitList, this.FlagImageList, _mainModel.GetCurrenFlagPlayer());
        viewResourceMethod.SetMessageList(_mainModel.GetAllMessageTurn());

    }

    void ResetCountryOutline()
    {
        CountryLineList[0].SetActive(false);
        CountryLineList[1].SetActive(false);
        CountryLineList[2].SetActive(false);
        CountryLineList[3].SetActive(false);
        CountryLineList[4].SetActive(false);
    }

    void ResetAction()
    {
        _mainModel.ResetActionCheckVictory();
    }
    // Main time
    private IEnumerator OpenMenu(float WaitTimeOpen)
    {
        yield return new WaitForSeconds(WaitTimeOpen);
        _visiblePanel = true;
        NuclearMap.transform.position = _targetNuclearMap;
    }
    // fast time
    private IEnumerator AnimationPlayerEndTurn(float AnimationTime)
    {
        yield return new WaitForSeconds(AnimationTime);

        _controller.ChangeCurrentPlayer();

        // Ход переходит к следующему игроку — обновляем запас энергии и список карт.
        _controller.RefreshPreparedTurnPlayer();
        _playedCardList.Clear();
        RefreshInfoPlayer();

        _mainModel.ResetDoneMoveAll();

        //button player
        VisibleMarkerPlayer();

        ResetAction();

        ChangeImageLider();
    }
    void VisibleMarkerPlayer()
    {
        StringBuilder printMessage = new StringBuilder("");

        TurnFinally turnFinally = _controller.TurnFinality();
        printMessage.Append(turnFinally.Message);
        CircleImageReadyParam(turnFinally.TypeAttack, turnFinally.Attack, turnFinally.OldIncident);

        ManagerButton();

        CanvasReportWindow(printMessage.ToString(), 0);

        RefreshViewCard();
    }
    private void CanvasReportWindow(string PrintMessage, int IdEvent)
    {
        if (0 == PrintMessage.Length)
        {
            return;
        }
        tempMessage.SetActive(true);
        TempMessage viewTempMessage = tempMessage.GetComponent<TempMessage>();
        viewTempMessage.SetMessage(PrintMessage);
        viewTempMessage.SetParam(this.IconCardList, IdEvent);

    }

    private void ManagerButton()
    {
        new ViewManageWeapon().ManagerButton(this, this._mainModel);
    }


    private void CircleImageReadyParam(int IndexImage, bool Visible,Incident incident)
    {

        ViewCircleReady viewCircleReady = CircleReady.GetComponent<ViewCircleReady>();
                                    
        viewCircleReady.SetParam(Visible, IconCircleReadyList[IndexImage], incident);

    }

    private void UpdatePanelVisible()
    {
        panelMain.GetComponent<Canvas>().enabled = _visiblePanel;
        if (_visiblePanel)
        {
            Destroy(this.CanTacticReal);
        }
    }
    private void SetAllCityVisibleLabelView(bool Visible)
    {
        if (TownViewList != null)
        {
            foreach (GameObject city in TownViewList)
            {
                if (city)
                {
                    CityView townCity = city.GetComponent<CityView>();
                    townCity.SetVisibleLabel(Visible);
                }

            }
        }
    }
    void Update()
    {
        UpdatePanelVisible();
        CountryLider fiendLider = new BuildingCentralHelper().GetFiendLider(_mainModel.CountryLiderList, _mainModel.GetCurrenFlagPlayer().FlagId);
        BuildingCentral buildingCentral = new BuildingCentralHelper().GetBuildingCentral(fiendLider);

        //player
        CountryLider liderPLayer = _mainModel.GetCurrenPlayer();

        MoveAi();
        SetAllCityVisibleLabelView(_visiblePanel == false);
        MoveMapNuclear();

        if (_mainModel.EndGame)
        {
            SceneManager.LoadScene(GlobalParam.Scene.Victory.ToString(), LoadSceneMode.Single);
        }
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 mousePos2D = new Vector2(mousePos.x, mousePos.y);
            RaycastHit2D hit2D = Physics2D.Raycast(mousePos2D, Vector2.zero);
            if (hit2D)
            {
                CityView city = hit2D.transform.gameObject.GetComponent<CityView>();
                SelectCityTargetIdPlayer(city.GetId());

                ViewCardWeapon viewCardWeapon = hit2D.transform.gameObject.GetComponent<ViewCardWeapon>();
            }
        }
        DrawTownInfoList();
        UpdateJoystick();
        TurnYear.text = _mainModel._gameParam.CountYear.ToString();
    }
    void DrawTownInfoList()
    {
        float height = gameObject.GetComponent<RectTransform>().rect.height;
        int count = 0;
        foreach (var town in this.TownViewList)
        {
            Vector3 coordinates = Camera.main.WorldToScreenPoint(town.transform.position);
            UICardTownList[count].transform.SetParent(gameObject.transform.GetChild(0));
            UICardTownList[count].transform.position = new Vector3(coordinates.x, coordinates.y - height / 10, coordinates.z);

            //Population
            count++;
        }
    }
    void UpdateJoystick()
    {
        //_targetNuclearMap 
        if (Joystick.Horizontal != 0 || Joystick.Vertical != 0)
        {
            _targetNuclearMap = new Vector3(
            _targetNuclearMap.x - Joystick.Horizontal / 50,
            _targetNuclearMap.y - Joystick.Vertical / 50,
            _targetNuclearMap.z);
        }
        NuclearMap.transform.position = _targetNuclearMap;
    }
    private void MoveAi()
    {
        foreach (CountryLider lider in _mainModel.CountryLiderList)
        {

            if (lider.FlagId != _mainModel.GetCurrenFlagPlayer().FlagId)
            {
                CountryLider fiendLider = new BuildingCentralHelper().GetFiendLider(_mainModel.CountryLiderList, lider.FlagId);
                BuildingCentral buildingCentral = new BuildingCentralHelper().GetBuildingCentral(fiendLider);

            }
        }
    }

}

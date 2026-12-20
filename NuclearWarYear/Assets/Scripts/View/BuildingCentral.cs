using Assets.Scripts.Model.AiTurn;
using Assets.Scripts.Model.param;
using Assets.Scripts.Model.paramTable;
using Assets.Scripts.View;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Центральное здание лидера: показывает атакующую технику (бомбардировщик,
/// ракету, НЛО и т.п.) и анимирует её полёт к цели во время хода.
/// </summary>
public class BuildingCentral : MonoBehaviour
{
    // Скорость перемещения объектов на сцене.
    private const int Speed = 5;
    // Скорость вращения бомбардировщика по орбите вокруг здания, град/сек.
    private const float BomberOrbitSpeed = 100.0f;

    // Типы событий, для которых ведётся учёт видимости движущихся объектов.
    private static readonly GlobalParam.TypeEvent[] TrackedVisibleEvents =
    {
        GlobalParam.TypeEvent.Bomber,
        GlobalParam.TypeEvent.AttackBomber,
        GlobalParam.TypeEvent.AttackMissle,
        GlobalParam.TypeEvent.Defectors,
        GlobalParam.TypeEvent.Ufo,
        GlobalParam.TypeEvent.Baby,
        GlobalParam.TypeEvent.RocketRich,
        GlobalParam.TypeEvent.CrazyCow,
        GlobalParam.TypeEvent.Rain,
    };

    public GameObject BomberObjectPrefabs;
    public GameObject BomberObject;
    public GameObject WingMisslePrefabs;
    public GameObject UfoPrefabs;
    public GameObject WingMissle;

    private GameObject _propaganda;
    private GameObject _buildingIndustry;
    private GameObject _defenceObject;
    private GameObject _missleObject;
    private GameObject _missleOpenObject;
    private GameObject _airport;
    private GameObject _airportAttack;
    private GameObject _ufoObject;

    private readonly Dictionary<GlobalParam.TypeEvent, bool> _visibleObjList =
        new Dictionary<GlobalParam.TypeEvent, bool>();

    private bool _setAnglePosition;

    // Данные для баллистической траектории ракеты.
    private Vector3 _missleStartPos;
    private bool _missleStartPosInited;

    private bool _animationProcess;
    private float _animationTimeProcess;

    public TargetModel MyCity { get; private set; }
    public TargetModel FiendCity { get; private set; }

    private List<GameObject> _townList;

    public void Awake()
    {
        _buildingIndustry = transform.GetChild(0).gameObject;
        _defenceObject = transform.GetChild(1).gameObject;
        _missleObject = transform.GetChild(2).gameObject;
        _propaganda = transform.GetChild(3).gameObject;
        _airport = transform.GetChild(4).gameObject;
        _airportAttack = transform.GetChild(5).gameObject;
        _missleOpenObject = transform.GetChild(6).gameObject;

        _buildingIndustry.SetActive(false);
        _defenceObject.SetActive(false);
        _missleObject.SetActive(false);
        _propaganda.SetActive(false);
        _airport.SetActive(false);
        _airportAttack.SetActive(false);
        _missleOpenObject.SetActive(false);

        foreach (GlobalParam.TypeEvent type in TrackedVisibleEvents)
        {
            _visibleObjList[type] = false;
        }
    }

    public void SetTargetModel(TargetModel myCity, TargetModel targetBuildingModel)
    {
        MyCity = myCity;
        FiendCity = targetBuildingModel;

        if (FiendCity != null && _visibleObjList[GlobalParam.TypeEvent.RocketRich] && _ufoObject != null)
        {
            _ufoObject.transform.position = GetTarget(MyCity);
        }
    }

    public void UpdateVisibleBuilding(Incident incident)
    {
        GlobalParam.TypeEvent nameCommand = incident.GetName();

        _propaganda.SetActive(nameCommand == GlobalParam.TypeEvent.Propaganda);
        _buildingIndustry.SetActive(nameCommand == GlobalParam.TypeEvent.Build);
        _defenceObject.SetActive(nameCommand == GlobalParam.TypeEvent.Defence);
        _missleObject.SetActive(new GroupWeapon().GroupWeaponPresence(GlobalParam.GroupMissleList, incident));
        _airport.SetActive(nameCommand == GlobalParam.TypeEvent.Airport);
        _airportAttack.SetActive(nameCommand == GlobalParam.TypeEvent.AttackAirport);

        SetTrackedVisibility(nameCommand);

        if (WingMissle != null)
        {
            WingMissle.SetActive(nameCommand == GlobalParam.TypeEvent.AttackMissle);
            _missleOpenObject.SetActive(nameCommand == GlobalParam.TypeEvent.AttackMissle);
        }

        UpdateBomberVisibility(incident, nameCommand);
        UpdateUfoVisibility(incident, nameCommand);
    }

    /// <summary>
    /// Обновляет флаги видимости движущихся объектов по текущей команде.
    /// Флаг бомбардировщика обновляется отдельно в <see cref="UpdateBomberVisibility"/>.
    /// </summary>
    private void SetTrackedVisibility(GlobalParam.TypeEvent nameCommand)
    {
        _visibleObjList[GlobalParam.TypeEvent.AttackBomber] = nameCommand == GlobalParam.TypeEvent.AttackBomber;
        _visibleObjList[GlobalParam.TypeEvent.AttackMissle] = nameCommand == GlobalParam.TypeEvent.AttackMissle;
        _visibleObjList[GlobalParam.TypeEvent.Defectors] = nameCommand == GlobalParam.TypeEvent.Defectors;
        _visibleObjList[GlobalParam.TypeEvent.Ufo] = nameCommand == GlobalParam.TypeEvent.Ufo;
        _visibleObjList[GlobalParam.TypeEvent.Baby] = nameCommand == GlobalParam.TypeEvent.Baby;
        _visibleObjList[GlobalParam.TypeEvent.RocketRich] = nameCommand == GlobalParam.TypeEvent.RocketRich;
        _visibleObjList[GlobalParam.TypeEvent.CrazyCow] = nameCommand == GlobalParam.TypeEvent.CrazyCow;
        _visibleObjList[GlobalParam.TypeEvent.Rain] = nameCommand == GlobalParam.TypeEvent.Rain;
    }

    private void UpdateBomberVisibility(Incident incident, GlobalParam.TypeEvent nameCommand)
    {
        if (BomberObject == null)
        {
            return;
        }

        if (new GroupWeapon().GroupWeaponPresence(GlobalParam.GroupBomberList, incident)
            || nameCommand == GlobalParam.TypeEvent.AttackBomber)
        {
            BomberObject.SetActive(true);
            _visibleObjList[GlobalParam.TypeEvent.Bomber] = true;
        }

        ViewNucklearBomber bomber = BomberObject.GetComponent<ViewNucklearBomber>();
        if (bomber != null)
        {
            bomber.SetParam(nameCommand);
        }
    }

    private void UpdateUfoVisibility(Incident incident, GlobalParam.TypeEvent nameCommand)
    {
        if (!IsUfoCommand(nameCommand))
        {
            _ufoObject.SetActive(false);
            return;
        }

        _ufoObject.SetActive(true);
        

        // Для ракеты (AttackMissle) показываем второй инцидент, для остальных — саму команду.
        GlobalParam.TypeEvent visibleEvent = nameCommand == GlobalParam.TypeEvent.AttackMissle
            ? incident.SecondIncident.GetName()
            : nameCommand;
        Debug.Log("0681    G Target    = "+ visibleEvent);
        UFOmodel movePrefabsModel = _ufoObject.GetComponent<UFOmodel>();
        movePrefabsModel.SetVisible(visibleEvent);
    }

    private static bool IsUfoCommand(GlobalParam.TypeEvent nameCommand)
    {
        switch (nameCommand)
        {
            case GlobalParam.TypeEvent.Ufo:
            case GlobalParam.TypeEvent.Baby:
            case GlobalParam.TypeEvent.CrazyCow:
            case GlobalParam.TypeEvent.RocketRich:
            case GlobalParam.TypeEvent.Defectors:
            case GlobalParam.TypeEvent.AttackMissle:
            case GlobalParam.TypeEvent.Rain:
                return true;
            default:
                return false;
        }
    }

    private void Update()
    {
        if (!_animationProcess)
        {
            return;
        }

        UpdateBomber();
        UpdateUfoObjects();
    }

    private void UpdateBomber()
    {
        if (!_visibleObjList[GlobalParam.TypeEvent.Bomber])
        {
            return;
        }

        if (_visibleObjList[GlobalParam.TypeEvent.AttackBomber])
        {
            new ViewAttackBomber().SendBomberAndWingState(BomberObject,
                Speed, transform, _animationTimeProcess, _townList, FiendCity);
        }
        else
        {
            AnimateBomberOrbit();
        }
    }

    /// <summary>
    /// Вращает бомбардировщик по орбите вокруг здания, предварительно
    /// выставив начальную позицию и ориентацию (только один раз).
    /// </summary>
    private void AnimateBomberOrbit()
    {
        if (BomberObject == null)
        {
            return;
        }

        if (!_setAnglePosition)
        {
            BomberObject.transform.position = new Vector3(
                _propaganda.transform.position.x, _propaganda.transform.position.y + 1, 0);
            BomberObject.transform.Rotate(new Vector3(0, 0, 90));
            _setAnglePosition = true;
        }

        Vector3 pivot = new Vector3(transform.position.x, transform.position.y, 0);
        BomberObject.transform.RotateAround(pivot, Vector3.forward, BomberOrbitSpeed * Time.deltaTime);
    }

    private void UpdateUfoObjects()
    {
        Vector3 targetBomber = GetTarget(FiendCity);

        if (_visibleObjList[GlobalParam.TypeEvent.Defectors])
        {
            _ufoObject.transform.position = new WithToInMove().SendWithToInMoveState(
                _ufoObject.transform.position,
                Speed, transform, _animationTimeProcess, _townList, false, FiendCity);
        }

        if (_visibleObjList[GlobalParam.TypeEvent.Ufo]
            || _visibleObjList[GlobalParam.TypeEvent.Baby]
            || _visibleObjList[GlobalParam.TypeEvent.CrazyCow]
            || _visibleObjList[GlobalParam.TypeEvent.Rain])
        {
            _ufoObject.transform.position = new ViewMoveDeflectors().SendBomberAndWingState(
                _ufoObject.transform.position,
                Speed, transform, _animationTimeProcess, _townList, false, GetTarget(MyCity));
        }

        if (_visibleObjList[GlobalParam.TypeEvent.AttackMissle])
        {
            UpdateAttackMissle(targetBomber);
        }

        if (_visibleObjList[GlobalParam.TypeEvent.RocketRich])
        {
            Vector3 targetBomberRich = new Vector3(
                targetBomber.x + UIparam.OutFieldCosmic.x,
                targetBomber.y + UIparam.OutFieldCosmic.y,
                targetBomber.z);

            _ufoObject.transform.position = new ViewMoveDeflectors().SendBomberAndWingState(
                _ufoObject.transform.position,
                Speed, transform, _animationTimeProcess, _townList, false, targetBomberRich);
        }
    }

    private void UpdateAttackMissle(Vector3 targetBomber)
    {
        // Сохраняем стартовую позицию ракеты один раз при начале полёта.
        if (!_missleStartPosInited)
        {
            _missleStartPos = _ufoObject.transform.position;
            _missleStartPosInited = true;
        }

        // Баллистическая траектория вверх: прямолинейное движение + параболическая добавка по Y.
        _ufoObject.transform.position = SendMissleBallistic(
            _ufoObject.transform.position,
            _missleStartPos,
            targetBomber,
            Speed);

        // Поворачиваем ракету носом к цели.
        // missleRotationOffset компенсирует исходную ориентацию спрайта (обычно нос смотрит вверх, поэтому -90).
        // Если спрайт нарисован иначе — подберите это значение.
        const float missleRotationOffset = -90f;
        Vector2 missleDirection = (Vector2)targetBomber - (Vector2)_ufoObject.transform.position;
        if (missleDirection.sqrMagnitude > 0.01f)
        {
            float missleAngle = Mathf.Atan2(missleDirection.y, missleDirection.x) * Mathf.Rad2Deg;
            _ufoObject.transform.rotation = Quaternion.Euler(Vector3.forward * (missleAngle + missleRotationOffset));
        }
    }

    // Плавно двигает ракету к цели по небольшой параболической дуге вверх.
    private Vector3 SendMissleBallistic(Vector3 currentPos, Vector3 startPos, Vector3 targetPos, int speed)
    {
        float step = speed * Time.deltaTime;

        Vector3 toTarget = targetPos - startPos;
        float totalDistance = toTarget.magnitude;
        if (totalDistance < 0.0001f)
        {
            return targetPos;
        }

        // Текущий прогресс полёта 0..1.
        float progress = Vector3.Distance(startPos, currentPos) / totalDistance;
        // Следующая позиция с той же скоростью (чтобы не замедлять сам полёт — считаем по горизонтали/расстоянию).
        Vector3 nextPos = Vector3.MoveTowards(currentPos, targetPos, step);
        float nextProgress = Vector3.Distance(startPos, nextPos) / totalDistance;

        // Параболическая высота: 4*h*progress*(1-progress), максимум в середине пути.
        // Очень малая дуга, чтобы баллистика была едва заметной на скорости ракеты.
        float arcHeight = Mathf.Abs(Vector3.Distance(startPos, targetPos)) * 0.003f;
        float curveProgress = 0.2f * (progress + nextProgress); // средняя точка для плавности
        float heightOffset = 0.2f * arcHeight * curveProgress * (1f - curveProgress);

        nextPos.y += heightOffset;
        return nextPos;
    }

    private Vector3 GetTarget(TargetModel buildingCentral)
    {
        if (buildingCentral == null || buildingCentral.GetTarget() == null)
        {
            return Vector3.zero;
        }

        GameObject cityTown = new SearchTownObject().GetTownViewWithId(buildingCentral.GetTarget(), _townList);
        if (cityTown == null)
        {
            return Vector3.zero;
        }

        return cityTown.transform.position;
    }

    public void ViewStartStateObject(
        List<GameObject> townList,
        float TimeDelete,
        CountryLider lider,
        Incident CommandIncident)
    {
        _animationProcess = true;
        _animationTimeProcess = Time.time;
        _setAnglePosition = false;
        _missleStartPosInited = false;

        _townList = townList;
        CreateObject(CommandIncident.GetName());

        DestroyObject(TimeDelete);
        UpdateVisibleBuilding(CommandIncident);
    }

    public void ViewEndState()
    {
        _animationProcess = false;
        _missleStartPosInited = false;

        // Скрываем все движущиеся объекты сразу после завершения хода,
        // чтобы они не оставались видимыми на сцене до отложенного Destroy(TimeDelete).
        if (WingMissle != null) WingMissle.SetActive(false);
        if (BomberObject != null) BomberObject.SetActive(false);
        if (_ufoObject != null) _ufoObject.SetActive(false);
    }

    private void CreateObject(GlobalParam.TypeEvent nameCommand)
    {
        WingMissle = Instantiate(WingMisslePrefabs, _propaganda.transform.position, Quaternion.identity);
        WingMissle.transform.parent = transform;
        BomberObject = Instantiate(BomberObjectPrefabs, _propaganda.transform.position, Quaternion.identity);
        BomberObject.transform.parent = transform;

        Vector3 startPosition = new Vector3(0, 4, 24);

        if (nameCommand == GlobalParam.TypeEvent.Defectors
            && MyCity != null
            && MyCity.GetTarget() != null)
        {
            startPosition = new SearchTownObject().GetTownViewWithId(MyCity.GetTarget(), _townList).transform.position;
        }

        // Ракета должна вылетать из атакующей страны (позиции здания пропаганды),
        // поэтому без смещения.
        if (nameCommand == GlobalParam.TypeEvent.AttackMissle)
        {
            startPosition = Vector3.zero;
        }

        _ufoObject = Instantiate(UfoPrefabs, _propaganda.transform.position + startPosition, Quaternion.identity);
    }

    private void DestroyObject(float timeDelete)
    {
        Destroy(WingMissle, timeDelete);
        Destroy(BomberObject, timeDelete);
        Destroy(_ufoObject, timeDelete);

        WingMissle.SetActive(false);
        BomberObject.SetActive(false);
    }
}

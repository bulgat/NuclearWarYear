using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Assets.Scripts.View;
using System.Linq;
using Assets.Scripts.Model.scenario;
using Assets.Scripts.Model.param;

public class ViewLiderButton : MonoBehaviour, IPointerEnterHandler
{
    List<Sprite> LiderImageList;
    List<Sprite> FlagImageList;
    List<Sprite> IconCircleReadyList;
    List<Sprite> IconCardList;
    MainModel _mainModel;
    public CountryLider Lider;
    ScenarioLider _scenarioLider;
    Image[] _allImage_ar;

    public void Init(
        List<Sprite> liderImageList,
        List<Sprite> flagImageList,
        MainModel mainModel,
        List<Sprite> iconCircleReadyList,
        List<Sprite> iconCardList,
        CountryLider Lider)
    {
        this.LiderImageList = liderImageList;
        this.FlagImageList = flagImageList;
        this._mainModel = mainModel;
        this.Lider = Lider;
        this.IconCircleReadyList = iconCircleReadyList;
        this.IconCardList = iconCardList;
        _allImage_ar = GetComponentsInChildren<Image>();
        
    }
    public void InitPierce(
        List<Sprite> liderImageList,
        List<Sprite> flagImageList,
        ScenarioLider scenarioLider)
    {
        this.LiderImageList = liderImageList;
        this.FlagImageList = flagImageList;
        _scenarioLider = scenarioLider;
        _allImage_ar = GetComponentsInChildren<Image>();
        CircleReadyAttack(null);
    }
    public void LiderPierce()
    {
        
        RenderFlag(_scenarioLider.FlagId-1);
        RenderLider(0, _scenarioLider.Id);
        RenderName(_scenarioLider.Name);
    }

    private void CircleReadyAttack(CountryLider lider) {
        var circleReady = _allImage_ar[5].GetComponent<Image>();
        circleReady.enabled = false;
        
        if (lider != null)
        {
            if (_mainModel.GetCommandLider(_mainModel._gameParam.CountYear, lider) != null)
            {
                if (_mainModel.GetCommandLider(_mainModel._gameParam.CountYear, lider).GetVisibleBomber())
                {
                    if (this.IconCircleReadyList != null)
                    {
                        circleReady.enabled = true;
                        circleReady.sprite = this.IconCircleReadyList[0];
                    }
                }

                if (_mainModel.GetCommandLider(_mainModel._gameParam.CountYear, lider).GetVisibleMissle())
                {
                    if (this.IconCircleReadyList != null)
                    {
                        circleReady.enabled = true;
                        circleReady.sprite = IconCircleReadyList[1];
                    }
                }
            }
        }
    }

    public void ButtonLiderFrame(CountryLider lider)
    {
        if (lider.GetDead())
        {
            gameObject.SetActive(false);
            return;
        }

        CircleReadyAttack(lider);

        CountryLider countryLider = _mainModel.CountryLiderList.FirstOrDefault(a=>a.FlagId == lider.FlagId);
        
        int moodLider = countryLider.GetMood();
        
        int imageMood = 0;
        if (moodLider > 90)
        {
            imageMood = 2;
        }
        if (moodLider < 50)
        {
            imageMood = 5;
        }
        if (moodLider < 20)
        {
            imageMood = 7;
        }

        RenderLider(imageMood, countryLider.Id);

        RenderFlag(countryLider.GetIndexLider());

        RenderName(this.Lider.Name +  " (" + this.Lider.GetAllOwnPopulation() + ")");
        RenderRating(this.Lider.Rating.ToString());

        if (this.IconCardList != null)
        {
            var imageEvent = gameObject.transform.GetChild(7).GetComponent<Image>();
            imageEvent.sprite = this.IconCardList[countryLider.GetEventTotalTurn().IdEvent];
        }
    }
    private void RenderFlag(int index)
    {
        var flagImage = _allImage_ar[3].GetComponent<Image>();
        flagImage.sprite = FlagImageList[index];
    }
    private void RenderLider(int moodLider, int id)
    {
        
        var LiderImage_1 = _allImage_ar[2].GetComponent<Image>();
        LiderImage_1.sprite = LiderImageList[new ViewLiderHelper().GetNumberSpriteLider(GlobalParam.ParamLiderList.FirstOrDefault(a=>a.Id==id).GraphicId, moodLider)];
    }
    private void RenderName(string name)
    {
        
        Debug.Log("0605 cidentComma =   na  = " + GetComponentsInChildren<UnityEngine.UI.Text>()[1]);
        GetComponentInChildren<UnityEngine.UI.Text>().text = name;
        
    }
    private void RenderRating(string name) {
        GetComponentsInChildren<UnityEngine.UI.Text>()[1].text = "rating: " + name;
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        
    }
}

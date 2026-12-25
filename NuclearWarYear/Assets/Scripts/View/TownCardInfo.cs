using Assets.Scripts.Model.paramTable;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TownCardInfo : MonoBehaviour
{

    private CityView TownCity { get; set; }
    private List<Sprite> FlagImageList { get; set; }
    Text InfoText;
    private TMP_Text NameCityText { get; set; }

    public TownCardInfo()
    {
    }
    public void SetParam(List<Sprite> FlagImageList, CityView townCity)
    {
        this.TownCity = townCity;
        this.FlagImageList = FlagImageList;
    }
    void Start()
    {
        Image flagImage = gameObject.transform.GetChild(1).GetComponent<Image>();
        if (this.FlagImageList != null
            && this.TownCity != null
            && this.TownCity.FlagId >= 0
            && this.TownCity.FlagId < this.FlagImageList.Count)
        {
            flagImage.sprite = this.FlagImageList[this.TownCity.FlagId];
        }
        else
        {
            Debug.LogError("TownCardInfo: некорректный FlagId=" + (this.TownCity != null ? this.TownCity.FlagId : -1)
                + " при количестве флагов=" + (this.FlagImageList != null ? this.FlagImageList.Count : 0)
                + ". Флаг города не установлен.");
        }
        this.InfoText = gameObject.transform.GetChild(2).GetComponent<Text>();
        this.NameCityText = gameObject.transform.GetChild(3).GetComponent<TMP_Text>();
        gameObject.transform.localScale = new Vector2(UIparam.TownCardSize.x, UIparam.TownCardSize.y);
    }

    void Update()
    {
        InfoText.text = this.TownCity.CityTownModel.GetPopulation().ToString();
        this.NameCityText.text = this.TownCity.CityTownModel.Name;
        if (this.TownCity.CityTownModel.GetPopulation() <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}

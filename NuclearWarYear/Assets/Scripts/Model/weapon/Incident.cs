using Assets.Scripts.Model;
using Assets.Scripts.Model.param;
using Assets.Scripts.Model.paramTable;
using Assets.Scripts.Model.weapon;
using System;
using UnityEngine;

public class Incident : Weapon, IWeapon
{
    public int UnicalId = 0;
    public string ReleaseMessage { get; private set; }
    public string PrepareMessage { get; private set; }
    public int ReleasePopulation { get; private set; }
    public PopulationEvent PopulationEvent { get; private set; }
    private bool ShowLider { get; set; }
    public int Year {private set; get;}
    public bool ExplodeNuclear { private set; get; }
    public Incident SecondIncident { private set; get; }
    public EventFortuneIncident Fortune { private set; get; }
    public CityModel RainFromCity { private set; get; }
    public LiderRating LiderRating { private set; get; }

    public Incident(
        GlobalParam.TypeEvent name,
        GlobalParam.TypeEvent type,
        int id,
        string message,
        DamageParam damageParam,
        bool explodeNuclear,
        EventFortuneIncident fortune,
        string prepareMessage,
        bool mortal,
        int cost,
        LiderRating liderRating
        ) 
    {
		this.Name=name;
		this.Id = id;
        this.Message = message;
        this.IdImage = damageParam.IdImage;
        this.Type = type;
        this.Damage = damageParam.Damage;
        
        this.ExplodeNuclear = explodeNuclear;
        this.Fortune = fortune;
        this.PrepareMessage = prepareMessage;
        this.UnicalId = DictionaryEssence.GetUnicalId();
        this.Mortal = mortal;
        this.Cost = cost;
        this.LiderRating = liderRating;
     }
    public int MutationDamage()
    {
        
        return UnityEngine.Random.Range(1, this.Damage);
    }
    public int GetDamage()
    {
        return this.Damage;
    }

    public int GetId()
    {
        return this.Id;
    }

    public GlobalParam.TypeEvent GetName()
    {
        return this.Name;
    }

    public int GetSize()
    {
        return 1;
    }

    public GlobalParam.TypeEvent GetTypeWeapon()
    {
        return this.Type;
    }
    public void SetTypeWeapon(GlobalParam.TypeEvent valueType)
    {
        this.Type = valueType;
    }
    public void SetDamage(int damage)
    {
        this.Damage = damage;
    }
    public string GetMessage()
    {
        return this.Message;
    }
    public string FullMessage(CountryLider lider)
    {
   

        string message = MutationMessage();
        if (this.PopulationEvent == null)
        {
            return message;
        }
        // Расчет фактического уменьшения населения, а не урона оружия.
        // Настоящее уменьшение ограничено текущим населением города (не может уйти ниже 0).
        int damagePopulation = Mathf.Max(Mathf.Abs(this.PopulationEvent.MyPopulation), Mathf.Abs(this.PopulationEvent.FiendPopulation));
        CityModel targetCity = this.PopulationEvent.GreatTarget ?? this.PopulationEvent.FiendCity;
        int population = damagePopulation;
        if (targetCity != null)
        {
            population = Mathf.Min(damagePopulation, targetCity.GetPopulation());
        }

        return $"{lider.Name}   : {message} {(population>0? ":"+population:"")} {GetNameFiendLider()}.";
    }
    string MutationMessage()
    {
        Debug.Log("0600  message incident = " + GetMessage()+ " PopulationEvent = "+ PopulationEvent+" name = "+Name);
        if (PopulationEvent?.MyCity == null && PopulationEvent?.FiendCity == null)
        {
            // Города не определены — подставляем пустые строки вместо {0}/{1},
            // чтобы в новостях не показывался сырой шаблон "население {0} сбежало в {1}".
            return String.Format(GetMessage(), "", "");
        }
        if (this.Name == GlobalParam.TypeEvent.Rain && RainFromCity != null)
        {
            // {0} — город, где взорвалась ракета (откуда прилетело облако);
            // {1} — город, который накрыло радиоактивным дождём.
            string fiendedCity = PopulationEvent?.FiendCity?.Name ?? PopulationEvent?.MyCity?.Name ?? "";
            return String.Format(GetMessage(), RainFromCity.Name, fiendedCity);
        }
        if (PopulationEvent?.MyCity != null && PopulationEvent?.FiendCity != null)
        {
            return String.Format(GetMessage(), PopulationEvent.MyCity.Name, PopulationEvent.FiendCity.Name);
        }
        if (PopulationEvent?.MyCity != null) {
            return String.Format(GetMessage(), PopulationEvent.MyCity.Name, "");
        }
        if (PopulationEvent?.FiendCity != null)
        {
            Debug.Log("0601"+this.Name+" message incident = " + GetMessage());
            return String.Format(GetMessage(), PopulationEvent?.FiendCity.Name);
        }
        // Города не определены — подставляем пустые строки вместо {0}/{1},
        // чтобы в новостях не показывался сырой шаблон "население {0} сбежало в {1}".
        return String.Format(GetMessage(), "", "");
    }
    public void SetMessage(string newMessage)
    {
        
        this.Message = newMessage;
    }
    string GetNameFiendLider() {
        

        if (this.PopulationEvent?.FiendCountryLider == null)
        {
            return "";
        }

        if (GlobalParam.MessageDictionary[this.Name].ShowFiend == false)
        {
            return "";
        }
        
        return this.PopulationEvent.FiendCountryLider.Name; 
    }
   
    public int GetYear()
    {
        return this.Year;
    }
    public void SetYear(int value)
    {
        this.Year = value;
        this.Uid = UnicalId++;
    }
    public Incident Copy()
    {
        return this.MemberwiseClone() as Incident;
    }
    public void SetReleaseMessage(bool showFiend)
    {
        this.ShowLider = showFiend;
    }
    public void SetPopulationEvent(PopulationEvent statePopulationEvent)
    {
        this.PopulationEvent = statePopulationEvent;

    }
    public void SetRainFromCity(CityModel city)
    {
        this.RainFromCity = city;
    }


    public int GetImageId()
    {
        return this.IdImage;
    }
    public void SetSecondIncident(Incident secondIncident)
    {
        SecondIncident = secondIncident;
    }
}

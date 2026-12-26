using Assets.Scripts.Model.param;
using Assets.Scripts.Model.paramTable;
using Assets.Scripts.Model.weapon;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DictionaryEssence 
{
    private static int IdEssence = 0;
    public enum TypeWeapon { Missle, Bomber, Defence, Incident }

    private static List<Incident> allEssenceList = new List<Incident>() {

        new Incident(GlobalParam.TypeEvent.Missle, GlobalParam.TypeEvent.Missle, 0,
            "Ракеты приведены в готовность",new DamageParam(10,0),false,
            null,"Подготовка ракет",
            true,1,new LiderRating(1,-1)),



        new Incident(GlobalParam.TypeEvent.HeavyMissle, GlobalParam.TypeEvent.Missle, 1, 
            "Ракеты приведены в готовность",new DamageParam(40,1),false,
            null,"Подготовка ракет",
            true,2,new LiderRating(1,-1)),
        new Incident(GlobalParam.TypeEvent.SuperMissle, GlobalParam.TypeEvent.Missle, 2, 
            "Ракеты приведены в готовность",new DamageParam(50,2), false,
            null, "Подготовка ракет",
            true,3,new LiderRating(1,-1)),
        new Incident(GlobalParam.TypeEvent.MegaMissle, GlobalParam.TypeEvent.Missle, 3, 
            "Ракеты приведены в готовность",new DamageParam(100, 3), false,
            null, "Подготовка ракет",
            true,4,new LiderRating(1,-1)),

        new Incident(GlobalParam.TypeEvent.Bomber, GlobalParam.TypeEvent.Bomber, 4,
            "Бомбардировщики приведены в готовность",new DamageParam(10,4),false,
            null,"Подготовка бомбандировщиков",
            true,1,new LiderRating(1,-1)),
        new Incident(GlobalParam.TypeEvent.HeavyBomber, GlobalParam.TypeEvent.Bomber, 5, 
            "Бомбардировщики приведены в готовность",new DamageParam(50,5), false,
            null,"Подготовка бомбандировщиков",
            true,2,new LiderRating(1,-1)),
        new Incident(GlobalParam.TypeEvent.Defence, GlobalParam.TypeEvent.Defence, 6, 
            "Защитные системы приведены в готовность",new DamageParam(0,7), false,
            null,"Подготовка системы перехвата ракет",
            false,1,new LiderRating(1,0)),
        new Incident(GlobalParam.TypeEvent.HeavyDefence, GlobalParam.TypeEvent.Defence, 7, 
            "Защитные системы приведены в готовность",new DamageParam(0, 7), false,
            null,"Подготовка системы перехвата ракет",
            false,1,new LiderRating(1,0)),

        new Incident(GlobalParam.TypeEvent.Propaganda, GlobalParam.TypeEvent.Defence, 9, 
            "Под воздействием пропаганды, население {0} сбежало в {1}",new DamageParam(6,10), false,
            null,"Подготовка сенсаций в СМИ",
            false,1,new LiderRating(1,-1)),

        new Incident(GlobalParam.TypeEvent.Ufo, GlobalParam.TypeEvent.Incident, 10, 
            "Ufo инопланитяне прибыли в город {0}",new DamageParam(-5,12), false,
            new EventFortuneIncident(GlobalParam.TypeEvent.Ufo,32),"",
            false,0,new LiderRating(1,0)),
        new Incident(GlobalParam.TypeEvent.Baby, GlobalParam.TypeEvent.Incident, 11, 
            "Бэбибум прибавка населения {0}",new DamageParam(-5, 13), false,
            new EventFortuneIncident(GlobalParam.TypeEvent.Baby,32),"",
            false,0,new LiderRating(1,0)),
        new Incident(GlobalParam.TypeEvent.RocketRich, GlobalParam.TypeEvent.Incident, 12, 
            "Богатые граждане {0} с помощью Маска постороили ракету на Луну ",new DamageParam(5, 14), false,
            new EventFortuneIncident(GlobalParam.TypeEvent.RocketRich, 30),"",
            false,0,new LiderRating(-1,0)),
        new Incident(GlobalParam.TypeEvent.CrazyCow, GlobalParam.TypeEvent.Incident, 13,
            "Ковид-безумие сумашедшедших коров, поразило {0} ",new DamageParam(5, 15), false, 
            new EventFortuneIncident(GlobalParam.TypeEvent.CrazyCow,30),"",
            true,0,new LiderRating(-1,0)),
        new Incident(GlobalParam.TypeEvent.Credit, GlobalParam.TypeEvent.Incident, 24,
            "Очень выгодный кредит, можно обменять на две карточки ",new DamageParam(0, 23), false,
            new EventFortuneIncident(GlobalParam.TypeEvent.Credit, 30),"",
            false,1,new LiderRating(1,0)),
        new Incident(GlobalParam.TypeEvent.Hacker, GlobalParam.TypeEvent.Incident, 25,
            "Узнать информацию о противнике",new DamageParam(0, 24), false,
            new EventFortuneIncident(GlobalParam.TypeEvent.Hacker, 30),"",
            false,1,new LiderRating(0,0)),

        new Incident(GlobalParam.TypeEvent.Build, GlobalParam.TypeEvent.Incident, 14, 
            "Производство вооружения ",new DamageParam(0, 6), false,
            null,"Производство вооружения",
            false,1,new LiderRating(-1,0)),

        new Incident(GlobalParam.TypeEvent.AttackBomber, GlobalParam.TypeEvent.Incident, 15, 
            "От ядерного взрыва с бомбардировщика население {0} уменьшилось на ",new DamageParam(10,11),true,
            null,"Попытка атаки",
            true,1,new LiderRating(1,-1)),
        new Incident(GlobalParam.TypeEvent.AttackMissle, GlobalParam.TypeEvent.Incident, 16, 
            "От ядерного взрыва ракеты население {0} уменьшилось на ",new DamageParam(10,16),true,
            null,"Попытка атаки",
            true,1,new LiderRating(1,-1)),
        
        new Incident(GlobalParam.TypeEvent.Missle, GlobalParam.TypeEvent.Incident, 17, 
            "Ракеты приведены в готовность",new DamageParam(0, 0), false,
            null, "Подготовка ракет",
            true,1,new LiderRating(1,-1)),

        new Incident(GlobalParam.TypeEvent.Defectors, GlobalParam.TypeEvent.Incident, 18, 
            "Иноагенты сбежали из {0} в {1}",new DamageParam(5, 17), false,
            new EventFortuneIncident(GlobalParam.TypeEvent.Defectors,30),"",
            false,0,new LiderRating(1,0)),
        new Incident(GlobalParam.TypeEvent.Airport, GlobalParam.TypeEvent.Defence, 19, 
            "Бомбардировщики приведены в готовность",new DamageParam(0, 4), false,
            null,"Подготовка бомбандировщиков",
            false,1,new LiderRating(1,-1)),
        new Incident(GlobalParam.TypeEvent.Rain, GlobalParam.TypeEvent.Incident, 20,
            "Радиоктивный дождь, от взорванной ядерной ракеты в {0} накрыл {1}",new DamageParam(5, 20), false,
            new EventFortuneIncident(GlobalParam.TypeEvent.Baby,32),"",
            false,0,new LiderRating(-1,0)),
        new Incident(GlobalParam.TypeEvent.Peace, GlobalParam.TypeEvent.Defence, 21,
            "Переговоры о мире",new DamageParam(0,20), false,
            null,"Подготовка к переговорам о мире",
            false,1,new LiderRating(-1,-1)),
        new Incident(GlobalParam.TypeEvent.Grain, GlobalParam.TypeEvent.Defence, 22,
            "Зерновая сделка",new DamageParam(0,21), false,
            null,"Зерновая сделка",
            false,1,new LiderRating(-1,-1)),
        new Incident(GlobalParam.TypeEvent.Metal, GlobalParam.TypeEvent.Defence, 23,
            "Сделка по микроэлементам",new DamageParam(0,22), false,
            null,"Сделка по микроэлементам",
            false,1,new LiderRating(-1,-1)),
        new Incident(GlobalParam.TypeEvent.Drone, GlobalParam.TypeEvent.Missle, 26,
            "Дроны приведены в готовность",new DamageParam(5,25),false,
            null,"Подготовка дронов",
            true,1,new LiderRating(1,-1)),
    };
     
	public int GetIdEventName(GlobalParam.TypeEvent Name)
	{
        
        return allEssenceList.Where(a=>a.Name== Name).FirstOrDefault().IdImage;

    }
    public List<Incident> GetIdTypeEventList(GlobalParam.TypeEvent type)
    {
        return allEssenceList.Where(a => a.Type == type).ToList();

    }

    public Incident GetIncident(int Id)
    {
        
        return (allEssenceList.FirstOrDefault(a => a.Id == Id) as Incident).Copy();
    }
    public Incident GetIncident(GlobalParam.TypeEvent type)
    {
        
        return (allEssenceList.FirstOrDefault(a => a.Name == type) as Incident).Copy();
    }
    public Incident BuildIncident(GlobalParam.TypeEvent Name,int Year)
    {
        
        Incident incident = (allEssenceList.FirstOrDefault(a => a.Name == Name) as Incident).Copy();
        
        incident.SetYear(Year);
        incident.MutationDamage();
        incident.UnicalId = DictionaryEssence.GetUnicalId();
        return incident;
    }
    public static List<Incident> GetFortune()
    {
        return allEssenceList.Where(a=>a.Fortune!=null).ToList();
    }

    public static int GetUnicalId()
    {
        return IdEssence += 1;
    }
}

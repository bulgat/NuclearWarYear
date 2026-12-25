using Assets.Scripts.Model.paramTable;
using Assets.Scripts.Model.scenario;
using Assets.Scripts.Model.turnEvent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.Model.param
{
    public class GlobalParam
    {
        public static bool TestMode = false;
        public static int StartTurnIdImage = 18;
        public static int StartTurnIdFlag = 5;
        // Количество слотов ИИ-лидеров (без лидера игрока)
        public static int MaxAiLider = 4;
        // id первого лидера-страны
        public static int MinLiderId = 1;
        // id лидера игрока - он всегда остается неизменным и не может быть убит
        public static int PlayerLiderId = 7;
        public static List<Incident> PlayerStartKitList = new List<Incident>() {
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Missle),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.HeavyMissle),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Bomber),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.HeavyBomber),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Defence),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.HeavyDefence),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Hacker),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Drone)
        };

        public static List<TypeEvent> GroupDefenceList = new List<TypeEvent>()
        {
            TypeEvent.Defence,TypeEvent.HeavyDefence,TypeEvent.Peace, TypeEvent.Grain, TypeEvent.Metal
        };

        public static List<TypeEvent> GroupMissleList = new List<TypeEvent>()
        {
            TypeEvent.Missle,TypeEvent.HeavyMissle,TypeEvent.SuperMissle, TypeEvent.MegaMissle, TypeEvent.Drone
        };

        public static List<TypeEvent> GroupBomberList = new List<TypeEvent>()
        {
            TypeEvent.Bomber,TypeEvent.HeavyBomber
        };

        public enum TypeEvent
        {
            Build, Bomber, HeavyBomber, 
            Defence, HeavyDefence, Peace, Grain, Metal,
            Propaganda, Ufo, Baby, RocketRich,
            CrazyCow, Credit, Hacker,
            Defectors, Missle, HeavyMissle, SuperMissle,MegaMissle,
            AttackBomber, AttackMissle, Airport, AttackAirport, Incident, Rain, 
            Drone,
            None
        }

        public enum Scene
        {
            MenuStart, Victory, GameScene, SelectLiderScene
        }

        public static Dictionary<GlobalParam.TypeEvent, TurnEventExecute> MessageDictionary = 
            new Dictionary<GlobalParam.TypeEvent, TurnEventExecute>() {
            { TypeEvent.RocketRich, new TurnEventExecute(null,0,false,true,false,false, false,false)},
            { TypeEvent.Baby, new TurnEventExecute( null, 0,false, true, false,false, false,false) },
            {TypeEvent.Ufo, new TurnEventExecute( null, 0, false,true, false,false, false,false) },
            {TypeEvent.Credit, new TurnEventExecute( null, 0, false,true, false,false, false,false) },
            {TypeEvent.CrazyCow, new TurnEventExecute( null, 0, false,true, false,false, false,false) },
            {TypeEvent.Defectors, new TurnEventExecute( null, 5,false, true, false,false, false,true) },
            {TypeEvent.Build, new TurnEventExecute(null, 5, true, false, false,false, false,false) },
            {TypeEvent.Propaganda, new TurnEventExecute(
                " сбежав от ", 5, false, true,true,false, false,true)},
            { TypeEvent.AttackBomber, new TurnEventExecute(null, 0, false, true, false,false, false,true) },
            { TypeEvent.AttackMissle, new TurnEventExecute( null, 0,false, true, false,false, false,true) },
            {TypeEvent.Defence, new TurnEventExecute( null, 0, false, true, false,true, false,false) },
            {TypeEvent.Airport, new TurnEventExecute( null, 0, false, true, false,false, true,false) },
            {TypeEvent.Missle, new TurnEventExecute( null, 0, false, true, false, false, true,false) },
            {TypeEvent.HeavyMissle, new TurnEventExecute( null, 0, false, true, false, false, true,false) },
            {TypeEvent.SuperMissle, new TurnEventExecute( null, 0, false, true, false, false, true,false) },
            {TypeEvent.MegaMissle, new TurnEventExecute( null, 0, false, true, false, false, true,false) },
            {TypeEvent.Bomber, new TurnEventExecute( null, 0, false, true, false, false, true,false) } ,
            {TypeEvent.HeavyBomber, new TurnEventExecute( null, 0, false, true, false, false, true,false) },
            {TypeEvent.Rain, new TurnEventExecute( null, 0, false,true, false,false, false,false) },
            {TypeEvent.Peace, new TurnEventExecute( null, 0, false, true, false,true, false,false) },
            {TypeEvent.Drone, new TurnEventExecute( null, 0, false, true, false, false, true,false) },
        };

        /// <summary>
        /// Список id лидеров, выбранных игроком в сцене SelectLiderScene.
        /// Используется при построении модели (MainModel/BindLider) в игровой сцене.
        /// null означает, что выбор не задавался (например, запуск игровой сцены напрямую) -
        /// тогда сохраняется поведение по умолчанию (все лидеры живы).
        /// </summary>
        public static List<int> SelectLiderIdList = null;

        public static List<ScenarioLider> ParamLiderList = new List<ScenarioLider>()
        {
            new ScenarioLider(1, 1, "Путин", 0, new List<string>(){"Moscow","Peterburg","Vladivostok","Novosibirsk","Sevastopol"}),
            new ScenarioLider(2, 2, "Зеленс", 1, new List<string>(){"Kiev","Odessa","Lvov","Harkov","Nikolaev"}),
            new ScenarioLider(3, 3, "Трамп", 2, new List<string>(){"Vashington","New-York","Los angeles","Chicago","Houston"}),
            new ScenarioLider(4, 4, "Си Цзип", 3, new List<string>(){"Pekin","Shanghai","Chongqing","Beijing","Chengdu"}),
            new ScenarioLider(5, 5, "Макрон", 5, new List < string >() { "Rome", "Konstantinopol", "Alexandria", "Siracuse", "Efes" }),
            new ScenarioLider(6, 5, "Урсула", 6, new List < string >() { "Moscow", "Peterburg", "Vladivostok", "Novosibirsk", "Sevastopol" }),
            new ScenarioLider(7, 5, "Сталин", 4, new List < string >() { "Moscow", "Peterburg", "Vladivostok", "Novosibirsk", "Sevastopol" }),
            new ScenarioLider(8, 5, "Аноним", 8, new List < string >() { "District 1", "District 2", "District 3", "District 4", "District 5" }),
        };
    }
}

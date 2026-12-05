using Assets.Scripts.Model.param;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Model
{
    public class BindLider
    {
        public BindLider() { }

        // Количество слотов ИИ-лидеров (без лидера игрока)
        private const int MaxAiLider = 4;
        // id первого лидера-страны
        private const int MinLiderId = 1;
        // id лидера игрока - он всегда остается неизменным и не может быть убит
        private const int PlayerLiderId = 5;

        public List<CountryLider> GetBindLider(
            List<CityModel> TownList,
            int CountYear,
            List<GameObject> countryLiderPropagandaBuildingList)
        {
            return GetBindLider(TownList, CountYear, countryLiderPropagandaBuildingList, null);
        }

        public List<CountryLider> GetBindLider(
            List<CityModel> TownList,
            int CountYear,
            List<GameObject> countryLiderPropagandaBuildingList,
            List<int> selectLiderIdList)
        {

            List<CountryLider> CountryLiderList = new List<CountryLider>();

            // ИИ-лидеры строятся в фиксированном порядке (id = номер слота + 1),
            // чтобы порядок списка соответствовал FlagId (CountryLiderList[FlagId - 1]).
            for (int i = 0; i < MaxAiLider; i++)
            {
                int liderId = MinLiderId + i;

                CountryLider lider = new CountryLider(
                    false,
                    new List<Incident>()
                    {
                        new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Missle),
                        new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Bomber)
                    },
                    countryLiderPropagandaBuildingList[i],
                    TownList,
                    liderId);

                // Лидер, которого игрок не выбрал, считается убитым:
                // он и все его города (население = 0).
                // Если выбор не задавался (selectLiderIdList == null) - сохраняем поведение по умолчанию.
                if (selectLiderIdList != null && !selectLiderIdList.Contains(liderId))
                {
                    lider.SetDead();
                    lider.KillOwnCityPopulation();
                }

                CountryLiderList.Add(lider);
            }

            // Лидер игрока всегда остается неизменным
            CountryLiderList.Add(new CountryLider(true,
                new List<Incident>() { new DictionaryEssence().BuildIncident(
                GlobalParam.TypeEvent.Missle,
                CountYear),

            new DictionaryEssence().BuildIncident(GlobalParam.TypeEvent.HeavyMissle, CountYear),
            new DictionaryEssence().GetIncident (GlobalParam.TypeEvent.Bomber),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.HeavyBomber),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Defence),
            new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.HeavyDefence)
                },
                countryLiderPropagandaBuildingList[MaxAiLider],
                TownList,
                PlayerLiderId));

            return CountryLiderList;
        }
    }
}

using Assets.Scripts.Model.param;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Model
{
    public class BindLider
    {
        public BindLider() { }

        // Максимальное число ИИ-лидеров (без лидера игрока)
        private const int MaxAiLider = 4;
        // id лидера игрока - он всегда остается неизменным
        private const int PlayerLiderId = 5;
        // Допустимый диапазон id лидеров, для которых существуют города
        private const int MinLiderId = 1;
        private const int MaxLiderId = 5;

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

            // id ИИ-лидеров, выбранных в SelectLiderScene (с дополнением до MaxAiLider по умолчанию)
            List<int> aiLiderIdList = BuildAiLiderIdList(selectLiderIdList);

            for (int i = 0; i < aiLiderIdList.Count; i++)
            {
                CountryLiderList.Add(new CountryLider(
                    false,
                    new List<Incident>()
                    {
                        new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Missle),
                        new DictionaryEssence().GetIncident(GlobalParam.TypeEvent.Bomber)
                    },
                    countryLiderPropagandaBuildingList[i],
                    TownList,
                    aiLiderIdList[i]));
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

        /// <summary>
        /// Формирует список id ИИ-лидеров из выбора игрока.
        /// Лидер игрока исключается, дубликаты и недопустимые id отбрасываются,
        /// при нехватке лидеров список дополняется значениями по умолчанию.
        /// </summary>
        private List<int> BuildAiLiderIdList(List<int> selectLiderIdList)
        {
            List<int> aiLiderIdList = new List<int>();

            if (selectLiderIdList != null)
            {
                foreach (int id in selectLiderIdList)
                {
                    if (aiLiderIdList.Count >= MaxAiLider) break;
                    if (id == PlayerLiderId) continue;               // лидер игрока не трогается
                    if (id < MinLiderId || id > MaxLiderId) continue; // нет городов для такого id
                    if (aiLiderIdList.Contains(id)) continue;         // без дубликатов
                    aiLiderIdList.Add(id);
                }
            }

            // Дополняем по умолчанию, если выбрано меньше MaxAiLider лидеров
            for (int id = MinLiderId; id <= MaxLiderId; id++)
            {
                if (aiLiderIdList.Count >= MaxAiLider) break;
                if (id == PlayerLiderId) continue;
                if (aiLiderIdList.Contains(id)) continue;
                aiLiderIdList.Add(id);
            }

            return aiLiderIdList;
        }
    }
}

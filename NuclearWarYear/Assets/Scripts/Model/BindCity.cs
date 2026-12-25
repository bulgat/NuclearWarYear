using Assets.Scripts.Model.param;
using Assets.Scripts.Model.scenario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.View
{
    public class BindCity
    {
        public List<CityModel> GetBindCity( MainModel mainModel) {
            List<CityModel> TownList = new List<CityModel>();

            // Страны строятся по фактически создаваемым лидерам (BindLider):
            // слоты ИИ (MinLiderId .. MinLiderId + MaxAiLider - 1) плюс лидер игрока (PlayerLiderId).
            // CountryId города совпадает с Id лидера, поэтому каждый город обязательно
            // получает владельца и корректный FlagId (иначе FlagId остаётся 0, а CityView.FlagId = -1).
            List<int> liderIdList = new List<int>();
            for (int i = 0; i < GlobalParam.MaxAiLider; i++)
            {
                liderIdList.Add(GlobalParam.MinLiderId + i);
            }
            liderIdList.Add(GlobalParam.PlayerLiderId);

            foreach (int liderId in liderIdList)
            {
                ScenarioLider scenarioLider = GlobalParam.ParamLiderList.FirstOrDefault(a => a.Id == liderId);
                if (scenarioLider == null)
                {
                    continue;
                }

                for (int z = 0; z < scenarioLider.NameCity.Count; z++)
                {
                    TownList.Add(new CityModel(liderId, mainModel.GetIncrementCityId(), scenarioLider.NameCity[z]));
                }
            }

            return TownList;
        }
    }
}

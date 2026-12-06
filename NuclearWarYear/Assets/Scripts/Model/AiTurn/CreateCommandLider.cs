using Assets.Scripts.Model.createCommand;
using Assets.Scripts.Model.param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Model.AiTurn
{
    public class CreateCommandLider
    {
        public List<CommandLider> GetCommandOneLiderList(
            CountryLider lider,
            List<CountryLider> CountryLiderList,
            List<CityModel> TownList,
            CountryLider flagPlayer,
            int CountYear,
            MainModel mainModel,
            int energyBudget = int.MaxValue)
        {
            GlobalParam.TypeEvent actionNameCommand = GlobalParam.TypeEvent.None;

            CityModel myCity = lider.GetFirstCityHelper();

            IncidentAttack incidentAttack = null;

            if (lider.ReleaseCommandList != null)
            {
                var list = mainModel.GetCommandLiderList(mainModel._gameParam.CountYear - 1, lider);

                incidentAttack = new ChangeIncident().MutationIncidentCommand(
                    lider,
                    actionNameCommand,
                    CountYear,
                    mainModel);

                if (incidentAttack != null)
                {
                    actionNameCommand = incidentAttack.TypeEvent;
                }

            }

            if (actionNameCommand == GlobalParam.TypeEvent.None)
            {
                if (lider.FlagId != flagPlayer.FlagId)
                {
                    actionNameCommand = new RandomActionCommand().GetRandomActionCommand();
                }
                else
                {
                    actionNameCommand = GlobalParam.TypeEvent.Propaganda;
                }
            }

            CountryLider fiendLider1 = lider._RelationFeind.GetHighlyHatredLiderRandom();

            // Живых врагов не осталось — игра окончена, ход формировать не из чего.
            if (fiendLider1 == null)
            {
                return new List<CommandLider>();
            }

            CityModel targetTownCity = new TargetHelper().GetRandomCity(
                    TownList,
                    lider,
                    fiendLider1.FlagId,
                    true);

            new TargetHelper()
                .SetTargetBuilding(
                CountryLiderList,
                fiendLider1,
                true,
                myCity,
                targetTownCity
                );

            TargetCityModel targetCityModel
                = new TargetCityModel(targetTownCity, myCity, fiendLider1);

            if (lider.FlagId != flagPlayer.FlagId)
            {

                lider.SetTargetCity(targetCityModel);
            }

            // Счастливая карта!
            CommandLider commandLiderFortune = new CreateFortune().FortuneEvent(
                lider.FlagId != flagPlayer.FlagId, lider, CountYear);



            CommandLider commandLider = new CommandLider(
                actionNameCommand,
                fiendLider1,
                CountYear,
                targetCityModel,
                lider,
                incidentAttack?.SecondIncident
                );


            List<CommandLider> commandLidersList = new ActionCommandHelper().CreateAction(
                CountryLiderList,
                TownList,
                flagPlayer.FlagId,
                commandLider,
                lider,
                CountYear,
                fiendLider1,
                 commandLiderFortune,
                 energyBudget);

            return commandLidersList;
        }
        
    }
}
